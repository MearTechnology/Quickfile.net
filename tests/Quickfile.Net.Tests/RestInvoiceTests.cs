using System.Net;
using System.Text;
using Quickfile.Net;
using Quickfile.Net.Models.Rest;
using Xunit;

namespace Quickfile.Net.Tests;

internal sealed class RecordingHandler(string response) : HttpMessageHandler
{
    public List<(HttpMethod Method, string Url, string? Authorization, string? Body)> Calls { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
        Calls.Add((request.Method, request.RequestUri!.ToString(), request.Headers.Authorization?.ToString(), body));
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(response, Encoding.UTF8, "application/json") };
    }
}

public sealed class RestInvoiceTests
{
    private static (QuickfileClient Client, RecordingHandler Handler) Create(string response, string token = "token-1")
    {
        var handler = new RecordingHandler(response);
        var options = new QuickfileOptions { BearerToken = token, RestBaseUrl = "https://rest.test" };
        return (new QuickfileClient(new HttpClient(handler), options), handler);
    }

    [Fact]
    public async Task Changing_an_estimate_status_posts_the_action()
    {
        var (client, handler) = Create("""{"id":42,"status":"declined"}""");

        var result = await client.RestChangeEstimateStatusAsync(42, new EstimateChangeStatusRequest
        {
            Action = "decline", Comments = "Expired", NotifyClient = false
        });

        var call = Assert.Single(handler.Calls);
        Assert.Equal((HttpMethod.Post, "https://rest.test/estimates/42/change-status"), (call.Method, call.Url));
        Assert.Equal("""{"action":"decline","comments":"Expired","notify_client":false}""", call.Body);
        Assert.Equal((42L, "declined"), (result!.Id!.Value, result.Status));
    }

    [Fact]
    public async Task Converting_an_estimate_returns_the_new_invoice()
    {
        var (client, handler) = Create("""{"invoice_id":900,"invoice_number":"001234","invoice_total":120.5}""");

        var result = await client.RestConvertEstimateToInvoiceAsync(42);

        var call = Assert.Single(handler.Calls);
        Assert.Equal((HttpMethod.Post, "https://rest.test/estimates/42/convert-to-invoice"), (call.Method, call.Url));
        Assert.Null(call.Body);
        Assert.Equal(900L, result!.InvoiceId);
        Assert.Equal("001234", result.InvoiceNumber);
        Assert.Equal(120.5, result.InvoiceTotal);
    }

    [Fact]
    public async Task Sending_one_invoice_uses_its_own_route()
    {
        var (client, handler) = Create("""{"success":true}""");

        var result = await client.RestSendSingleInvoiceAsync(900, new InvoiceSendSingleRequest { ByEmail = true, BySnailMail = false });

        var call = Assert.Single(handler.Calls);
        Assert.Equal((HttpMethod.Post, "https://rest.test/invoices/900/send"), (call.Method, call.Url));
        Assert.Equal("""{"by_email":true,"by_snail_mail":false}""", call.Body);
        Assert.True(result!.Success);
    }

    [Fact]
    public async Task Batch_sending_posts_a_list()
    {
        var (client, handler) = Create("""{"success":true}""");

        await client.RestBatchSendInvoicesAsync([new InvoiceSendRequest { InvoiceId = 900, ByEmail = true }]);

        var call = Assert.Single(handler.Calls);
        Assert.Equal((HttpMethod.Post, "https://rest.test/invoices-batch-send"), (call.Method, call.Url));
        Assert.Equal("""[{"invoice_id":900,"by_email":true}]""", call.Body);
    }

    [Fact]
    public async Task An_invoice_reports_its_credit_notes()
    {
        var (client, _) = Create("""
            {"id":900,"credit_note":{"type":"refund","invoice_id":800},
             "credit_notes_applied":[{"id":901,"amount":20.25,"type":"void"}]}
            """);

        var invoice = await client.RestGetInvoiceAsync(900);

        Assert.Equal(("refund", 800L), (invoice!.CreditNote!.Type, invoice.CreditNote.InvoiceId!.Value));
        var applied = Assert.Single(invoice.CreditNotesApplied!);
        Assert.Equal((901L, 20.25, "void"), (applied.Id!.Value, applied.Amount!.Value, applied.Type));
    }

    [Fact]
    public async Task Without_a_bearer_token_the_api_key_is_still_used_as_in_2_0()
    {
        var handler = new RecordingHandler("{}");
        var client = new QuickfileClient(new HttpClient(handler), new QuickfileOptions { ApiKey = "api-key", RestBaseUrl = "https://rest.test" });

        await client.RestGetInvoiceAsync(900);

        Assert.Equal("Bearer api-key", Assert.Single(handler.Calls).Authorization);
    }

    [Fact]
    public async Task The_legacy_api_is_still_available()
    {
        var handler = new RecordingHandler("{}");
        var client = new QuickfileClient(new HttpClient(handler), new QuickfileOptions
        {
            AccountNumber = "123", ApiKey = "api-key", ApplicationId = "app"
        });

        await client.GetClientAsync(new Quickfile.Net.Models.ClientGetRequest());

        Assert.Equal("https://api.quickfile.co.uk/1_2/Client_Get", Assert.Single(handler.Calls).Url);
    }

    [Fact]
    public async Task Each_client_sends_its_own_token()
    {
        var (first, firstHandler) = Create("{}", "partner-one");
        var (second, secondHandler) = Create("{}", "partner-two");

        await first.RestGetInvoiceAsync(1);
        await second.RestGetInvoiceAsync(1);

        Assert.Equal("Bearer partner-one", Assert.Single(firstHandler.Calls).Authorization);
        Assert.Equal("Bearer partner-two", Assert.Single(secondHandler.Calls).Authorization);
    }
}
