using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Responses;

public sealed record ZaloPayQueryOrderResponseDto(
    [property: JsonPropertyName("return_code")] int? ReturnCode,
    [property: JsonPropertyName("return_message")] string? ReturnMessage,
    [property: JsonPropertyName("sub_return_code")] int? SubReturnCode,
    [property: JsonPropertyName("sub_return_message")] string? SubReturnMessage,
    [property: JsonPropertyName("is_processing")] bool? IsProcessing,
    [property: JsonPropertyName("amount")] long? Amount,
    [property: JsonPropertyName("zp_trans_id")] long? ZaloPayTransactionId,
    [property: JsonPropertyName("server_time")] long? ServerTime,
    [property: JsonPropertyName("discount_amount")] long? DiscountAmount);
