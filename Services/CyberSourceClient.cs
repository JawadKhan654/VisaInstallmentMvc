using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using VisaInstallmentMvc.Models;

namespace VisaInstallmentMvc.Services;

public sealed class CyberSourceClient
{
    private readonly CyberSourceOptions _opt;
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json;

    public CyberSourceClient(IOptions<CyberSourceOptions> opt, HttpClient http)
    {
        _opt = opt.Value;
        _http = http;

        _json = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
            WriteIndented = false
        };
    }

    // POST /fin/v1/plans/ :contentReference[oaicite:5]{index=5}
    public async Task<GetPlansResponse> GetPlansAsync(GetPlansRequest req, CancellationToken ct = default)
    {
        var host = _opt.GetHost();
        var path = "/fin/v1/plans/";
        var url = $"https://{host}{path}";
        var body = JsonSerializer.Serialize(req, _json);

        using var msg = new HttpRequestMessage(HttpMethod.Post, url);
        msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        msg.Content = new StringContent(body, Encoding.UTF8, "application/json");

        CyberSourceHttpSignature.AddHttpSignatureHeaders(
            request: msg,
            host: host,
            merchantId: _opt.MerchantId,
            keyId: _opt.KeyId,
            sharedSecretKeyBase64: _opt.SharedSecretKeyBase64,
            requestTarget: $"post {path}"
        );

        using var res = await _http.SendAsync(msg, ct);
        var resBody = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"CyberSource GetPlans failed ({(int)res.StatusCode}): {resBody}");

        return JsonSerializer.Deserialize<GetPlansResponse>(resBody, _json)
               ?? new GetPlansResponse { Status = "DESERIALIZE_FAILED" };
    }

    // POST /fin/v1/plan-acceptance/ :contentReference[oaicite:6]{index=6}
    public async Task<SelectPlanResponse> SelectPlanAsync(SelectPlanRequest req, CancellationToken ct = default)
    {
        var host = _opt.GetHost();
        var path = "/fin/v1/plan-acceptance/";
        var url = $"https://{host}{path}";
        var body = JsonSerializer.Serialize(req, _json);

        using var msg = new HttpRequestMessage(HttpMethod.Post, url);
        msg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        msg.Content = new StringContent(body, Encoding.UTF8, "application/json");

        CyberSourceHttpSignature.AddHttpSignatureHeaders(
            request: msg,
            host: host,
            merchantId: _opt.MerchantId,
            keyId: _opt.KeyId,
            sharedSecretKeyBase64: _opt.SharedSecretKeyBase64,
            requestTarget: $"post {path}"
        );

        using var res = await _http.SendAsync(msg, ct);
        var resBody = await res.Content.ReadAsStringAsync(ct);

        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException($"CyberSource SelectPlan failed ({(int)res.StatusCode}): {resBody}");

        return JsonSerializer.Deserialize<SelectPlanResponse>(resBody, _json)
               ?? new SelectPlanResponse { Status = "DESERIALIZE_FAILED" };
    }
}