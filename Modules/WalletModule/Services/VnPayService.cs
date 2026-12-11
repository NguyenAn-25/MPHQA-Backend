using System.Globalization;
using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class VnPayService(
    IOptions<VnPayConfiguration> options,
    IOptions<PaymentCallbackConfiguration> callbackOptions,
    TopUpSettlementService settlement) : IVnPayService
{
    private readonly VnPayConfiguration configuration = options.Value;
    private readonly PaymentCallbackConfiguration callbacks = callbackOptions.Value;

    public string Code => "VNPAY";

    public bool IsConfigured => PaymentSignature.ValidHttpsUrl(configuration.PaymentUrl)
        && PaymentSignature.ValidHttpsUrl(callbacks.PublicBaseUrl)
        && !string.IsNullOrWhiteSpace(configuration.TmnCode)
        && !string.IsNullOrWhiteSpace(configuration.HashSecret);

    public Task<(string Url, string? QrCode)> CreatePaymentAsync(
        TopUpOrderEntity order,
        string ipAddress,
        CancellationToken cancellationToken)
    {
        var now = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh"));
        var request = new VnPayPaymentRequestDto(
            configuration.TmnCode,
            order.OrderCode,
            order.MoneyAmount,
            now,
            now.AddMinutes(15),
            ipAddress,
            $"Nap xu {order.OrderCode}",
            callbacks.PublicBaseUrl.TrimEnd('/') + "/api/v1/payments/vnpay/return");
        var fields = request.ToParameters();
        var url = configuration.PaymentUrl + "?" + Encode(fields)
            + "&vnp_SecureHash=" + Sign(fields);
        return Task.FromResult<(string, string?)>((url, null));
    }

    public bool VerifySignature(IReadOnlyDictionary<string, string> values)
    {
        if (!IsConfigured || !values.TryGetValue("vnp_SecureHash", out var signature)
            || !values.TryGetValue("vnp_TmnCode", out var code) || code != configuration.TmnCode)
            return false;

        var fields = values.Where(item => item.Key.StartsWith("vnp_", StringComparison.Ordinal)
                && item.Key is not "vnp_SecureHash" and not "vnp_SecureHashType")
            .ToDictionary(item => item.Key, item => item.Value);
        return PaymentSignature.EqualsHex(Sign(fields), signature);
    }

    public async Task<VnPayIpnResponseDto> HandleIpnAsync(
        IReadOnlyDictionary<string, string> values,
        CancellationToken ct)
    {
        if (!VerifySignature(values))
            return new("97", "Invalid signature");

        if (!values.TryGetValue("vnp_TxnRef", out var orderCode)
            || !values.TryGetValue("vnp_Amount", out var rawAmount)
            || !decimal.TryParse(rawAmount, NumberStyles.None, CultureInfo.InvariantCulture, out var amount))
            return new("04", "Invalid amount");

        var success = values.GetValueOrDefault("vnp_ResponseCode") == "00"
            && values.GetValueOrDefault("vnp_TransactionStatus") == "00";
        var result = await settlement.CompleteAsync(
            orderCode,
            Code,
            amount / 100m,
            success,
            values.GetValueOrDefault("vnp_TransactionNo"),
            ct);
        var responseCode = result switch
        {
            "ok" => "00",
            "not_found" => "01",
            "already_processed" => "02",
            "invalid_amount" => "04",
            _ => "99"
        };
        return new(responseCode, result);
    }

    private string Sign(IEnumerable<KeyValuePair<string, string>> fields) =>
        PaymentSignature.Sign(Encode(fields), configuration.HashSecret, true);

    private static string Encode(IEnumerable<KeyValuePair<string, string>> fields) =>
        string.Join("&", fields.OrderBy(item => item.Key, StringComparer.Ordinal)
            .Select(item => Uri.EscapeDataString(item.Key) + "="
                + Uri.EscapeDataString(item.Value).Replace("%20", "+", StringComparison.Ordinal)));
}
