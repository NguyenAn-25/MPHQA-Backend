using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record VnPayIpnResponseDto(
    [property: JsonPropertyName("RspCode")] string RspCode,
    [property: JsonPropertyName("Message")] string Message);
