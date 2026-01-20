namespace WePayment.SDK.Exceptions;

/// <summary>
/// Represents errors returned from WePayment API.
/// </summary>
public class WePaymentException : Exception
{
    /// <summary>
    /// WePayment error code.
    /// </summary>
    public string ErrorCode { get; }

    public WePaymentException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public WePaymentException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}