using System.Security.Cryptography;
using System.Text;

namespace VisaInstallmentMvc.Services;

public static class CyberSourceHttpSignature
{
    public static void AddHttpSignatureHeaders(
        HttpRequestMessage request,
        string host,
        string merchantId,
        string keyId,
        string sharedSecretKeyBase64,
        string requestTarget // e.g. "post /fin/v1/plans/"
    )
    {
        // Date header (RFC1123)
        var date = DateTime.UtcNow.ToString("r");

        request.Headers.Host = host;
        request.Headers.TryAddWithoutValidation("v-c-merchant-id", merchantId);
        request.Headers.TryAddWithoutValidation("Date", date);

        // Digest header for POST with body
        string? digestHeader = null;
        if (request.Content != null)
        {
            var body = request.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            var sha256 = SHA256.HashData(Encoding.UTF8.GetBytes(body));
            var digest = Convert.ToBase64String(sha256);
            digestHeader = $"SHA-256={digest}";
            request.Headers.TryAddWithoutValidation("Digest", digestHeader);
        }

        // Build signature string (order matters)
        // Common CyberSource pattern: host, date, (request-target), digest, v-c-merchant-id
        var headersToSign = new List<(string Name, string Value)>();

        headersToSign.Add(("host", host));
        headersToSign.Add(("date", date));
        headersToSign.Add(("(request-target)", requestTarget));

        if (digestHeader != null)
            headersToSign.Add(("digest", digestHeader));

        headersToSign.Add(("v-c-merchant-id", merchantId));

        var signatureString = string.Join("\n", headersToSign.Select(h => $"{h.Name}: {h.Value}"));

        var secretBytes = Convert.FromBase64String(sharedSecretKeyBase64);
        using var hmac = new HMACSHA256(secretBytes);
        var signatureBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureString));
        var signatureBase64 = Convert.ToBase64String(signatureBytes);

        var headersList = string.Join(" ", headersToSign.Select(h => h.Name));

        var signatureHeader =
            $"keyid=\"{keyId}\"," +
            $" algorithm=\"HmacSHA256\"," +
            $" headers=\"{headersList}\"," +
            $" signature=\"{signatureBase64}\"";

        request.Headers.TryAddWithoutValidation("Signature", signatureHeader);
    }
}