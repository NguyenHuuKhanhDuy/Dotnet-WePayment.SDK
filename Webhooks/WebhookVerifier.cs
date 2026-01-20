using System.Text.Json;
using Microsoft.Extensions.Options;
using WePayment.SDK.Internal;
using WePayment.SDK.Options;

namespace WePayment.SDK.Webhooks;

internal class WebhookVerifier : IWebhookVerifier
{
    private const string ApiKeyHeader = "X-API-KEY";
    private const string SignatureHeader = "X-Signature";

    private readonly WePaymentOptions _options;

    public WebhookVerifier(IOptions<WePaymentOptions> options)
    {
        _options = options.Value;
    }

    public WebhookVerifyResult Verify(IDictionary<string, string> headers, string rawBody)
    {
        if (!headers.TryGetValue(ApiKeyHeader, out var apiKey))
            return WebhookVerifyResult.Fail(WebhookVerifyError.MissingHeader);

        if (!headers.TryGetValue(SignatureHeader, out var signature))
            return WebhookVerifyResult.Fail(WebhookVerifyError.MissingHeader);

        if (!string.Equals(apiKey, _options.ApiKey, StringComparison.Ordinal))
            return WebhookVerifyResult.Fail(WebhookVerifyError.InvalidApiKey);

        WebhookPayloadV2? payload;
        try
        {
            payload = JsonSerializer.Deserialize<WebhookPayloadV2>(rawBody);
        }
        catch
        {
            return WebhookVerifyResult.Fail(WebhookVerifyError.InvalidPayload);
        }

        if (payload is null)
            return WebhookVerifyResult.Fail(WebhookVerifyError.InvalidPayload);

        var parameters = payload.ToDictionary();
        var expectedSignature = SignatureHelper.CreateSignature(
            parameters,
            _options.SecretKey);

        if (!CryptographicEquals(signature!, expectedSignature))
            return WebhookVerifyResult.Fail(WebhookVerifyError.InvalidSignature);

        return WebhookVerifyResult.Success(payload);
    }

    private static bool CryptographicEquals(string a, string b)
    {
        var aBytes = System.Text.Encoding.UTF8.GetBytes(a);
        var bBytes = System.Text.Encoding.UTF8.GetBytes(b);

        return System.Security.Cryptography.CryptographicOperations
            .FixedTimeEquals(aBytes, bBytes);
    }
}