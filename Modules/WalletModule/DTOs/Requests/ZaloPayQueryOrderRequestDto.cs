using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayQueryOrderRequestDto(
    [property: JsonPropertyName("app_id")] int AppId,
    [property: JsonPropertyName("app_trans_id")] string AppTransId,
    [property: JsonPropertyName("mac")] string Mac);
