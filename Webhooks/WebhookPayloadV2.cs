using System.Globalization;
using System.Text.Json.Serialization;
using WePayment.SDK.Enums;
using WePayment.SDK.Extensions;

namespace WePayment.SDK.Webhooks;

public class WebhookPayloadV2
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("referenceId")]
    public string ReferenceId { get; set; } = default!;
    [JsonPropertyName("amount")] public string AmountRaw { get; set; }

    [JsonIgnore]
    public decimal Amount =>
        decimal.TryParse(
            AmountRaw,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : 0m;

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = default!;
    
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }
    
    [JsonPropertyName("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }
    
    [JsonPropertyName("status")] 
    public string StatusRaw { get; set; }

    [JsonIgnore]
    public PaymentStatus Status =>
        Enum.TryParse<PaymentStatus>(StatusRaw, true, out var s)
            ? s
            : PaymentStatus.Unknown;

    [JsonPropertyName("returnUrl")] 
    public string ReturnUrl { get; set; } = default!;
    
    [JsonPropertyName("callbackUrl")] 
    public string CallbackUrl { get; set; } = default!;
    
    [JsonPropertyName("createdAt")] 
    public string CreatedAt { get; set; } = default!;

    internal IDictionary<string, string> ToDictionary()
    {
        return new Dictionary<string, string>
        {
            { "id", Id.ToString() },
            { "amount", Amount.ToString(CultureInfo.InvariantCulture) },
            { "currency", Currency },
            { "referenceId", ReferenceId },
            { "returnUrl", ReturnUrl },
            { "callbackUrl", CallbackUrl },
            { "userId", UserId ?? string.Empty },
            { "status", StatusRaw },
            { "createdAt", CreatedAt },
            { "metadata", Metadata is null ? string.Empty : Metadata.BuildCanonicalString() }
        };
    }
}