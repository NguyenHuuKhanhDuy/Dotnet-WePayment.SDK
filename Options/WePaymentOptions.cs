namespace WePayment.SDK.Options;

/// <summary>
/// Configuration options for WePayment SDK.
/// </summary>
public class WePaymentOptions
{
    /// <summary>
    /// Base URL of WePayment API.
    /// Example: https://api.wepayment.com
    /// </summary>
    public string BaseUrl { get; set; }

    /// <summary>
    /// API key provided by WePayment.
    /// </summary>
    public string ApiKey { get; set; }

    /// <summary>
    /// Secret key used for signature generation.
    /// </summary>
    public string SecretKey { get; set; }

    /// <summary>
    /// HTTP request timeout in seconds.
    /// Default is 30 seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}