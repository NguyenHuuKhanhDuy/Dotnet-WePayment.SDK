namespace WePayment.SDK.Internal;

internal static class NonceGenerator
{
    public static string Generate()
    {
        return Guid.NewGuid().ToString("N");
    }
}