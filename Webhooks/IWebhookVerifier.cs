namespace WePayment.SDK.Webhooks;

public interface IWebhookVerifier
{
    WebhookVerifyResult Verify(IDictionary<string, string> headers, string rawBody);
}