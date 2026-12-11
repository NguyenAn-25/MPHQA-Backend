using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record ZaloPayCallbackResponseDto(
    [property: JsonPropertyName("return_code")] int ReturnCode,
    [property: JsonPropertyName("return_message")] string ReturnMessage);
