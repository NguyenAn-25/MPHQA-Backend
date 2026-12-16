using System.Text.Json.Serialization;

namespace DotNetSkeleton.Modules.WalletModule.DTOs.Requests;

public sealed record ZaloPayEmbedDataDto(
    [property: JsonPropertyName("orderCode")] string OrderCode,
    [property: JsonPropertyName("redirecturl")] string RedirectUrl,
    [property: JsonPropertyName("preferred_payment_method")] IReadOnlyList<string> PreferredPaymentMethod);
