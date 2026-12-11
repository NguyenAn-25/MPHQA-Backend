using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayCreateOrderRequestDto(
    [property: JsonPropertyName("app_id")] int AppId,
    [property: JsonPropertyName("app_user")] string AppUser,
    [property: JsonPropertyName("app_trans_id")] string AppTransId,
    [property: JsonPropertyName("app_time")] long AppTime,
    [property: JsonPropertyName("expire_duration_seconds")] int ExpireDurationSeconds,
    [property: JsonPropertyName("amount")] long Amount,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("callback_url")] string CallbackUrl,
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("embed_data")] string EmbedData,
    [property: JsonPropertyName("mac")] string Mac,
    [property: JsonPropertyName("bank_code")] string BankCode);
