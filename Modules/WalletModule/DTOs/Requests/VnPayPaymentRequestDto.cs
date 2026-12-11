using System.Globalization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record VnPayPaymentRequestDto(
    string TmnCode,
    string OrderCode,
    decimal MoneyAmount,
    DateTimeOffset CreatedAt,
    DateTimeOffset ExpiresAt,
    string IpAddress,
    string OrderInfo,
    string ReturnUrl)
{
    public IReadOnlyDictionary<string, string> ToParameters() => new Dictionary<string, string>
    {
        ["vnp_Version"] = "2.1.0",
        ["vnp_Command"] = "pay",
        ["vnp_TmnCode"] = TmnCode,
        ["vnp_Amount"] = (MoneyAmount * 100).ToString("0", CultureInfo.InvariantCulture),
        ["vnp_CreateDate"] = CreatedAt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
        ["vnp_ExpireDate"] = ExpiresAt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
        ["vnp_CurrCode"] = "VND",
        ["vnp_IpAddr"] = IpAddress,
        ["vnp_Locale"] = "vn",
        ["vnp_OrderInfo"] = OrderInfo,
        ["vnp_OrderType"] = "other",
        ["vnp_ReturnUrl"] = ReturnUrl,
        ["vnp_TxnRef"] = OrderCode
    };
}
