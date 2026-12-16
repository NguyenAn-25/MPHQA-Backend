using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayCallbackRequestDto(
    [property: JsonPropertyName("data")] string? Data,
    [property: JsonPropertyName("mac")] string? Mac);
