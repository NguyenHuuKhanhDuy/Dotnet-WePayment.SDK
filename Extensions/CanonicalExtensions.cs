using System.Text;

namespace WePayment.SDK.Extensions;

internal static class CanonicalExtensions
{
    public static string BuildCanonicalString(this IDictionary<string, string> parameters)
    {
        var sb = new StringBuilder();
        foreach (var (key, value) in parameters.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            if (sb.Length > 0)
            {
                sb.Append('&');
            }

            sb.Append(key);
            sb.Append('=');
            sb.Append(Uri.EscapeDataString(value));
        }

        return sb.ToString();
    }
}