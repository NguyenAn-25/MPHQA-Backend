using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayCallbackDataDto(
    [property: JsonPropertyName("app_id")] int AppId,
    [property: JsonPropertyName("app_trans_id")] string? AppTransId,
    [property: JsonPropertyName("amount")] long Amount,
    [property: JsonPropertyName("embed_data")] string? EmbedData,
    [property: JsonPropertyName("zp_trans_id")] long ZaloPayTransactionId,
    [property: JsonPropertyName("server_time")] long ServerTime);
