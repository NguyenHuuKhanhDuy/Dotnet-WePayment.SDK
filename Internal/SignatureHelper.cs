using System.Security.Cryptography;
using System.Text;
using WePayment.SDK.Extensions;

namespace WePayment.SDK.Internal;

internal static class SignatureHelper
{
    public static string CreateSignature(
        IDictionary<string, string> parameters,
        string secretKey)
    {
        var canonical = parameters.BuildCanonicalString();
        return ComputeHmacSha256(canonical, secretKey);
    }

    private static string ComputeHmacSha256(string data, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var dataBytes = Encoding.UTF8.GetBytes(data);

        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(dataBytes);

        return ConvertToHex(hash);
    }

    private static string ConvertToHex(byte[] bytes)
    {
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
    }
}