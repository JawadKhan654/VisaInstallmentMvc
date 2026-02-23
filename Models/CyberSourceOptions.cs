namespace VisaInstallmentMvc.Models;

public sealed class CyberSourceOptions
{
    public string Environment { get; set; } = "Test"; // Test | Production
    public string MerchantId { get; set; } = "qnb_skipc_qar";
    public string KeyId { get; set; } = "eeda26ad-f17f-4328-bc48-5ca9d62318de";
    public string SharedSecretKeyBase64 { get; set; } = "8XEH9qepW1Ieta5zRvA5cxhGVxIIb8fia46UZK0GakE=";

    public string TestHost { get; set; } = "apitest.cybersource.com";
    public string ProdHost { get; set; } = "api.cybersource.com";

    public string GetHost() =>
        string.Equals(Environment, "Production", StringComparison.OrdinalIgnoreCase)
            ? ProdHost
            : TestHost;
}
//"MerchantId": "qnb_skipc_qar",
//"KeyId": "eeda26ad-f17f-4328-bc48-5ca9d62318de",
//"SecretKey": "8XEH9qepW1Ieta5zRvA5cxhGVxIIb8fia46UZK0GakE="