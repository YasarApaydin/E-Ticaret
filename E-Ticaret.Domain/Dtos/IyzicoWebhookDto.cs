using System.Text.Json.Serialization;

namespace E_Ticaret.Domain.Dtos;
public sealed class IyzicoWebhookDto
{

    // success | failure
    [JsonPropertyName("status")]
    public string Status { get; init; } = default!;

    // Senin tarafında orderId / conversationId olarak kullandığın değer
    [JsonPropertyName("conversationId")]
    public string ConversationId { get; init; } = default!;

    // Iyzico paymentId
    [JsonPropertyName("paymentId")]
    public string? PaymentId { get; init; }

    // Hata varsa gönderilir
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    // Opsiyonel – hata kodu
    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; init; }

    // Webhook gönderim zamanı
    [JsonPropertyName("eventTime")]
    public long? EventTime { get; init; }
}
