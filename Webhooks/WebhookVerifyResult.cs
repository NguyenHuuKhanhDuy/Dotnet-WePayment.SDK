namespace WePayment.SDK.Webhooks;

public sealed class WebhookVerifyResult
{
    public bool IsValid { get; }
    public WebhookVerifyError? Error { get; }
    public WebhookPayloadV2? Payload { get; }

    private WebhookVerifyResult(
        bool isValid,
        WebhookVerifyError? error,
        WebhookPayloadV2? payload)
    {
        IsValid = isValid;
        Error = error;
        Payload = payload;
    }

    public static WebhookVerifyResult Success(WebhookPayloadV2 payload)
        => new(true, null, payload);

    public static WebhookVerifyResult Fail(WebhookVerifyError error)
        => new(false, error, null);
}

public enum WebhookVerifyError
{
    MissingHeader = 1,
    InvalidApiKey = 2,
    InvalidSignature = 3,
    TimestampExpired = 4,
    ReplayDetected = 5,
    InvalidPayload = 6
}