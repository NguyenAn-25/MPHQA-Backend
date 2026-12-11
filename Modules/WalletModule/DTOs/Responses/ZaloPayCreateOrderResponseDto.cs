using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record ZaloPayCreateOrderResponseDto(
    [property: JsonPropertyName("return_code")] int? ReturnCode,
    [property: JsonPropertyName("return_message")] string? ReturnMessage,
    [property: JsonPropertyName("sub_return_code")] int? SubReturnCode,
    [property: JsonPropertyName("sub_return_message")] string? SubReturnMessage,
    [property: JsonPropertyName("order_url")] string? OrderUrl,
    [property: JsonPropertyName("zp_trans_token")] string? ZpTransToken,
    [property: JsonPropertyName("qr_code")] string? QrCode);
