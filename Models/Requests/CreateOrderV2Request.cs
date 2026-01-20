using System.Globalization;
using WePayment.SDK.Extensions;
using WePayment.SDK.Internal;

namespace WePayment.SDK.Models.Requests;

public class CreateOrderV2Request
{
    public string Nonce { get; set; }
    public long Timestamp { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = default!;
    public string ReferenceId { get; set; } = default!;
    public Dictionary<string, string>? Metadata { get; set; }
    public string? UserId { get; set; } = string.Empty;
    public string ReturnUrl { get; set; } = default!;
    public string CallbackUrl { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string UserCountryCode { get; set; } = default!;
    public bool UseUserCountryAsResident { get; set; }
    public string? Description { get; set; }

    internal IDictionary<string, string> ToDictionary()
    {
        return new Dictionary<string, string>
        {
            { "nonce", Nonce },
            { "amount", Amount.ToString(CultureInfo.InvariantCulture) },
            { "currency", Currency },
            { "referenceId", ReferenceId },
            { "returnUrl", ReturnUrl },
            { "callbackUrl", CallbackUrl },
            { "userId", UserId ?? string.Empty },
            { "email", Email },
            { "firstName", FirstName },
            { "lastName", LastName },
            { "userCountryCode", UserCountryCode },
            { "timestamp", Timestamp.ToString() },
            { "useUserCountryAsResident", UseUserCountryAsResident.ToString().ToLower() },
            { "description", Description ?? string.Empty },
            { "metadata", Metadata is null ? string.Empty : Metadata.BuildCanonicalString() }
        };
    }
}