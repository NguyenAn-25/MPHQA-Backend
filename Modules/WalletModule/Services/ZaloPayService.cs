using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using DotNetSkeleton.Modules.WalletModule.Configuration;
using DotNetSkeleton.Modules.WalletModule.DTOs.Requests;
using DotNetSkeleton.Modules.WalletModule.DTOs.Responses;
using DotNetSkeleton.Modules.WalletModule.Entities;
using DotNetSkeleton.Modules.WalletModule.Helpers;
using DotNetSkeleton.Modules.WalletModule.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace DotNetSkeleton.Modules.WalletModule.Services;

public sealed class ZaloPayService(
    IOptions<ZaloPayConfiguration> options,
    IOptions<PaymentCallbackConfiguration> callbackOptions,
    HttpClient httpClient,
    TopUpSettlementService settlement,
    ILogger<ZaloPayService> logger) : IZaloPayService
{
    private readonly ZaloPayConfiguration configuration = options.Value;
    private readonly PaymentCallbackConfiguration callbacks = callbackOptions.Value;

    public string Code => "ZALOPAY";

    public bool IsConfigured => configuration.AppId > 0
        && !string.IsNullOrWhiteSpace(configuration.Key1)
        && !string.IsNullOrWhiteSpace(configuration.Key2)
        && PaymentSignature.ValidHttpsUrl(configuration.CreateOrderUrl)
        && PaymentSignature.ValidHttpsUrl(configuration.QueryOrderUrl)
        && PaymentSignature.ValidHttpsUrl(callbacks.PublicBaseUrl)
        && IsRelativeGatewayPath(configuration.CallbackUrl)
        && IsRelativeGatewayPath(configuration.RedirectUrl);

    public async Task<(string Url, string? QrCode)> CreatePaymentAsync(
        TopUpOrderEntity order,
        string ipAddress,
        CancellationToken ct)
    {
        if (order.MoneyAmount != decimal.Truncate(order.MoneyAmount))
            throw new InvalidOperationException("ZaloPay requires whole VND amounts.");

        var vietnamTime = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh"));
        var appTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        // ZaloPay remembers app_trans_id values across deployments. Include a per-attempt
        // suffix so a reset/reused database identity (or a retried order) cannot collide.
        var uniqueAttempt = $"{appTime.ToString(CultureInfo.InvariantCulture)}{Guid.NewGuid().ToString("N")[..6]}";
        var appTransId = $"{vietnamTime.ToString("yyMMdd", CultureInfo.InvariantCulture)}_{order.Id.ToString("D10", CultureInfo.InvariantCulture)}{uniqueAttempt}";
        var amount = checked((long)order.MoneyAmount);
        var publicBaseUrl = callbacks.PublicBaseUrl.TrimEnd('/');
        var callbackUrl = publicBaseUrl + configuration.CallbackUrl;
        var redirectUrl = publicBaseUrl + configuration.RedirectUrl;
        var item = "[]";
        var embedData = JsonSerializer.Serialize(new ZaloPayEmbedDataDto(
            order.OrderCode,
            redirectUrl,
            Array.Empty<string>()));
        var appUser = order.WalletId.ToString(CultureInfo.InvariantCulture);
        var macData = $"{configuration.AppId}|{appTransId}|{appUser}|{amount}|{appTime}|{embedData}|{item}";
        var request = new ZaloPayCreateOrderRequestDto(
            configuration.AppId,
            appUser,
            appTransId,
            appTime,
            900,
            amount,
            $"Nap xu {order.OrderCode}",
            callbackUrl,
            item,
            embedData,
            PaymentSignature.Sign(macData, configuration.Key1, false),
            string.Empty);

        logger.LogInformation(
            "Creating ZaloPay order {OrderCode}; callback URL is {CallbackUrl}.",
            order.OrderCode,
            callbackUrl);
        using var response = await httpClient.PostAsJsonAsync(configuration.CreateOrderUrl, request, ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ZaloPayCreateOrderResponseDto>(cancellationToken: ct);
        if (result is null || result.ReturnCode != 1 || string.IsNullOrWhiteSpace(result.OrderUrl))
        {
            logger.LogWarning(
                "ZaloPay rejected create-order request for {OrderCode}; return code {ReturnCode}, sub return code {SubReturnCode}, return message {ReturnMessage}, sub return message {SubReturnMessage}.",
                order.OrderCode,
                result?.ReturnCode,
                result?.SubReturnCode,
                result?.ReturnMessage,
                result?.SubReturnMessage);
            throw new InvalidOperationException(result?.ReturnMessage ?? "ZaloPay rejected payment creation.");
        }

        return (result.OrderUrl, result.QrCode);
    }

    public async Task<ZaloPayCallbackResponseDto> HandleCallbackAsync(
        ZaloPayCallbackRequestDto request,
        CancellationToken ct)
    {
        logger.LogInformation("Received ZaloPay payment callback.");

        if (!IsConfigured)
        {
            logger.LogError("Rejected ZaloPay callback because gateway configuration is incomplete.");
            return new(-1, "Invalid callback signature.");
        }

        if (string.IsNullOrWhiteSpace(request.Data) || string.IsNullOrWhiteSpace(request.Mac))
        {
            logger.LogWarning("Rejected ZaloPay callback because data or MAC is missing.");
            return new(-1, "Invalid callback signature.");
        }

        var expectedMac = PaymentSignature.Sign(request.Data, configuration.Key2, false);
        if (!PaymentSignature.EqualsHex(expectedMac, request.Mac))
        {
            logger.LogWarning("Rejected ZaloPay callback because its MAC is invalid.");
            return new(-1, "Invalid callback signature.");
        }

        ZaloPayCallbackDataDto? callbackData;
        ZaloPayEmbedDataDto? embedData;
        try
        {
            callbackData = JsonSerializer.Deserialize<ZaloPayCallbackDataDto>(request.Data);
            embedData = string.IsNullOrWhiteSpace(callbackData?.EmbedData)
                ? null
                : JsonSerializer.Deserialize<ZaloPayEmbedDataDto>(callbackData.EmbedData);
        }
        catch (JsonException)
        {
            return new(-1, "Invalid callback payload.");
        }

        if (callbackData is null || callbackData.AppId != configuration.AppId
            || callbackData.Amount <= 0 || callbackData.ZaloPayTransactionId <= 0
            || string.IsNullOrWhiteSpace(embedData?.OrderCode))
            return new(-1, "Invalid callback payload.");

        var result = await settlement.CompleteAsync(
            embedData.OrderCode,
            Code,
            callbackData.Amount,
            true,
            callbackData.ZaloPayTransactionId.ToString(CultureInfo.InvariantCulture),
            ct,
            callbackData.ServerTime > 0
                ? DateTimeOffset.FromUnixTimeMilliseconds(callbackData.ServerTime)
                : null);

        if (result is "ok" or "already_processed")
            logger.LogInformation("ZaloPay callback settled order {OrderCode} with result {SettlementResult}.", embedData.OrderCode, result);
        else
            logger.LogWarning("ZaloPay callback could not settle order {OrderCode}: {SettlementResult}.", embedData.OrderCode, result);

        return result switch
        {
            "ok" or "already_processed" => new(1, "success"),
            "not_found" => new(2, "order_not_found"),
            "invalid_amount" => new(2, "invalid_amount"),
            _ => new(0, result)
        };
    }

    public bool VerifyRedirectSignature(ZaloPayRedirectRequestDto request)
    {
        if (!IsConfigured || request.Appid != configuration.AppId.ToString(CultureInfo.InvariantCulture)
            || string.IsNullOrWhiteSpace(request.Apptransid)
            || request.Pmcid is null || request.Bankcode is null || request.Amount is null
            || request.Discountamount is null || request.Status is null || string.IsNullOrWhiteSpace(request.Checksum))
            return false;

        var data = $"{request.Appid}|{request.Apptransid}|{request.Pmcid}|{request.Bankcode}"
            + $"|{request.Amount}|{request.Discountamount}|{request.Status}";
        var expected = PaymentSignature.Sign(data, configuration.Key2, false);
        return PaymentSignature.EqualsHex(expected, request.Checksum);
    }

    public async Task<bool> ReconcileSuccessfulRedirectAsync(
        ZaloPayRedirectRequestDto request,
        string orderCode,
        CancellationToken ct)
    {
        if (request.Status != "1" || !VerifyRedirectSignature(request)
            || !long.TryParse(request.Amount, NumberStyles.None, CultureInfo.InvariantCulture, out var redirectAmount)
            || string.IsNullOrWhiteSpace(request.Apptransid))
            return false;

        var macInput = $"{configuration.AppId}|{request.Apptransid}|{configuration.Key1}";
        var queryRequest = new ZaloPayQueryOrderRequestDto(
            configuration.AppId,
            request.Apptransid,
            PaymentSignature.Sign(macInput, configuration.Key1, false));

        ZaloPayQueryOrderResponseDto? queryResult;
        try
        {
            using var response = await httpClient.PostAsJsonAsync(configuration.QueryOrderUrl, queryRequest, ct);
            response.EnsureSuccessStatusCode();
            queryResult = await response.Content.ReadFromJsonAsync<ZaloPayQueryOrderResponseDto>(cancellationToken: ct);
        }
        catch (HttpRequestException ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "ZaloPay order status query failed for top-up order {OrderCode}.", orderCode);
            return false;
        }
        catch (JsonException ex)
        {
            logger.LogWarning(ex, "ZaloPay order status response was invalid for top-up order {OrderCode}.", orderCode);
            return false;
        }

        if (queryResult?.ReturnCode != 1 || queryResult.Amount is not > 0
            || queryResult.ZaloPayTransactionId is not > 0
            || queryResult.Amount != redirectAmount)
        {
            logger.LogWarning(
                "ZaloPay order query did not confirm payment for top-up order {OrderCode}; return code {ReturnCode}, sub code {SubReturnCode}.",
                orderCode,
                queryResult?.ReturnCode,
                queryResult?.SubReturnCode);
            return false;
        }

        var settlementResult = await settlement.CompleteAsync(
            orderCode,
            Code,
            queryResult.Amount.Value,
            true,
            queryResult.ZaloPayTransactionId.Value.ToString(CultureInfo.InvariantCulture),
            ct,
            queryResult.ServerTime is > 0
                ? DateTimeOffset.FromUnixTimeMilliseconds(queryResult.ServerTime.Value)
                : null);

        if (settlementResult is "ok" or "already_processed")
            logger.LogInformation("ZaloPay status query settled top-up order {OrderCode} with result {SettlementResult}.", orderCode, settlementResult);
        else
            logger.LogWarning("ZaloPay status query could not settle top-up order {OrderCode}: {SettlementResult}.", orderCode, settlementResult);

        return settlementResult is "ok" or "already_processed";
    }

    public int? GetTopUpOrderId(string? appTransId)
    {
        if (string.IsNullOrWhiteSpace(appTransId) || appTransId.Length < 8
            || appTransId[6] != '_' || !appTransId.AsSpan(0, 6).ToString().All(char.IsAsciiDigit))
            return null;

        var suffix = appTransId.AsSpan(7);
        // New IDs start with a zero-padded 10-digit top-up ID, followed by a unique
        // attempt suffix. Keep accepting legacy IDs, whose suffix was just the DB ID.
        var idPart = suffix.Length > 10 ? suffix[..10] : suffix;
        return int.TryParse(idPart, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            && id > 0 ? id : null;
    }

    private static bool IsRelativeGatewayPath(string value) =>
        !string.IsNullOrWhiteSpace(value)
        && value.StartsWith('/')
        && !value.StartsWith("//", StringComparison.Ordinal)
        && !value.Contains('?')
        && !value.Contains('#');

}
