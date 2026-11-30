using System.Security.Cryptography;
using System.Text;
using Quickfile.Net;
using Quickfile.Net.Webhook;
using Xunit;

namespace Quickfile.Net.Tests;

public sealed class WebhookTests
{
    private static readonly QuickfileOptions Options = new() { AccountNumber = "123", WebhookSecret = "secret" };

    private static Stream Payload(string signature) => new MemoryStream(Encoding.UTF8.GetBytes(
        """{"PayLoad":{"Hookid":"hook-1","Signature":"SIGNATURE","PaymentsCreated":[{"Id":7,"Amount":12.5}]}}""".Replace("SIGNATURE", signature)));

    [Fact]
    public async Task A_correctly_signed_webhook_is_parsed()
    {
        var signature = Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes("hook-1secret123"))).ToLowerInvariant();

        var data = await new QuickfileWebhookParser(Options).ParseAndValidateAsync(Payload(signature));

        Assert.Equal(7, Assert.Single(data.PaymentsCreated!).Id);
    }

    [Fact]
    public async Task A_wrong_signature_is_refused()
    {
        await Assert.ThrowsAsync<QuickfileWebhookException>(
            () => new QuickfileWebhookParser(Options).ParseAndValidateAsync(Payload("0000")));
    }
}
