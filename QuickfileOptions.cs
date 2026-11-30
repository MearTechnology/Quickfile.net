namespace Quickfile.Net;

public class QuickfileOptions
{
    public string? BearerToken { get; set; }
    public string RestBaseUrl { get; set; } = "https://api-beta.quickfile.co.uk";

    // Webhook signature checking
    public string WebhookSecret { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
}
