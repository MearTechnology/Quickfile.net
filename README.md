# Quickfile.Net

A .NET 10 client for the Quickfile REST API, with webhook parsing and signature checking.

Version 3 removes the v1.2 JSON/XML API. Use 2.0.0 if you still need it.

## Features

- **.NET 10.0**.
- **REST API**: typed requests and responses with Bearer token authentication, pagination and multi-part document uploads.
- **Dependency Injection** through `Microsoft.Extensions.DependencyInjection`.
- **Webhooks**: payload parsing and MD5 signature validation.

## Installation

```bash
dotnet add package Quickfile.Net
```

## Configuration

Add to your `Program.cs` or `Startup.cs`:

```csharp
builder.Services.AddQuickfile(options =>
{
    options.BearerToken = "YOUR_REST_BEARER_TOKEN";
    // Optional: defaults to "https://api-beta.quickfile.co.uk"
    // options.RestBaseUrl = "https://api-beta.quickfile.co.uk";

    // Only for webhooks
    options.WebhookSecret = "YOUR_WEBHOOK_SECRET";
    options.AccountNumber = "YOUR_ACCOUNT_NUMBER";
});
```

## REST API Endpoints

`QuickfileClient` exposes all v2 REST endpoints (prefixed with `Rest...`):

### Account
- `RestGetAccountMeAsync()`: Get connected account business details and stats.

### Bank
- `RestGetBankAccountsAsync(parameters)`: List bank accounts with optional nominal/type filters.
- `RestCreateBankAccountAsync(request)`: Create a new bank account.
- `RestGetBankBalanceAsync(accountId)`: Get bank balance for an account.
- `RestGetBankTransactionsAsync(accountId, parameters)`: Query bank transactions with date, nominal, amount filters.
- `RestCreateBankTransactionsAsync(accountId, request)`: Create untagged bank transactions.
- `RestGetSupportedBanksAsync()`: List supported bank institutions.

### Clients
- `RestSearchClientsAsync(parameters)`: Search client records with pagination.
- `RestCreateClientAsync(request)`: Create a client.
- `RestGetClientAsync(id, parameters)`: Retrieve full client & contact details.
- `RestUpdateClientAsync(id, request)`: Update an existing client.
- `RestDeleteClientAsync(id)`: Delete a client record.
- `RestGetClientContactsAsync(id)`: Get client contacts.
- `RestCreateClientContactAsync(id, request)`: Add a client contact.
- `RestUpdateClientContactAsync(id, contactId, request)`: Update a client contact.
- `RestDeleteClientContactAsync(id, contactId)`: Delete a client contact.
- `RestCreateClientLoginUrlAsync(id, request)`: Generate tokenized client login URL.
- `RestCreateClientDirectDebitAsync(id, request)`: Initiate Direct Debit collection.
- `RestGetClientTradingStylesAsync()`: Retrieve client trading styles.

### Client & Supplier Payments
- `RestSearchClientPaymentsAsync(parameters)` / `RestSearchSupplierPaymentsAsync(parameters)`: Search payments with filters & pagination.
- `RestCreateClientPaymentAsync(request)` / `RestCreateSupplierPaymentAsync(request)`: Create payment records.
- `RestGetClientPaymentAsync(id)` / `RestGetSupplierPaymentAsync(id)`: Retrieve payment details.
- `RestDeleteClientPaymentAsync(id)` / `RestDeleteSupplierPaymentAsync(id)`: Delete payment records.

### Documents & Receipt Hub
- `RestUploadReceiptAsync(stream, fileName, captureDate, purchaseId, receiptName)`: Upload receipt to Receipt Hub.
- `RestUploadSalesDocumentAsync(stream, fileName, invoiceId, notes)`: Attach document to sales invoice.
- `RestUploadGeneralDocumentAsync(stream, fileName, collectionName)`: Upload document to Document Management.

### Inventory
- `RestSearchInventoryAsync(parameters)`: Search inventory items.
- `RestCreateInventoryItemAsync(request)`: Create inventory item.
- `RestGetInventoryItemAsync(id)`: Get inventory item.
- `RestDeleteInventoryItemAsync(id)`: Delete inventory item.

### Invoices & Estimates
- `RestSearchInvoicesAsync(parameters)`: Search invoices/estimates with filters and pagination.
- `RestCreateInvoiceAsync(request)`: Create invoice, estimate, or recurring template.
- `RestGetInvoiceAsync(id)`: Retrieve invoice/estimate details.
- `RestUpdateInvoiceAsync(id, request)`: Update invoice/estimate.
- `RestDeleteInvoiceAsync(id, request)`: Delete invoice/estimate.
- `RestGetInvoicePdfAsync(id)`: Get PDF document URL for invoice.
- `RestSendInvoiceAsync(request)`: Send invoice/estimate via email.
- `RestSendSingleInvoiceAsync(id, request)`: Send one invoice, estimate or recurring template.
- `RestBatchSendInvoicesAsync(request)`: Send several documents.
- `RestChangeEstimateStatusAsync(id, request)`: Accept, decline or return an estimate to draft.
- `RestConvertEstimateToInvoiceAsync(id)`: Convert an estimate into an invoice.

### Journals & Ledgers
- `RestSearchJournalsAsync(parameters)`: Search manual journals.
- `RestCreateJournalAsync(request)`: Create a journal entry.
- `RestGetJournalAsync(id)`: Retrieve journal by ID.
- `RestDeleteJournalAsync(id)`: Delete a journal entry.
- `RestQueryLedgerAsync(parameters)`: Query nominal ledger.
- `RestGetNominalsAsync(parameters)`: List chart of accounts nominal ledgers.

### Projects
- `RestSearchProjectsAsync(parameters)`: Search project tags.
- `RestAttachProjectTagsAsync(request)`: Attach tag to invoice/purchase/estimate.
- `RestDeleteProjectTagsAsync(request)`: Delete project tag.

### Purchases & Purchase Orders
- `RestSearchPurchasesAsync(parameters)` / `RestSearchPurchaseOrdersAsync(parameters)`: Search purchases or purchase orders.
- `RestCreatePurchaseAsync(request)` / `RestCreatePurchaseOrderAsync(request)`: Create purchase / purchase order.
- `RestGetPurchaseAsync(id)` / `RestGetPurchaseOrderAsync(id)`: Retrieve purchase / purchase order.
- `RestUpdatePurchaseAsync(id, request)` / `RestUpdatePurchaseOrderAsync(id, request)`: Update purchase / purchase order.
- `RestDeletePurchaseAsync(id, request)` / `RestDeletePurchaseOrderAsync(id)`: Delete purchase / purchase order.

### Reports
- `RestGetChartOfAccountsReportAsync(parameters)`: Retrieve Chart of Accounts.
- `RestGetBalanceSheetReportAsync(dateTo)`: Retrieve Balance Sheet report.
- `RestGetAgeingReportAsync(parameters)`: Retrieve aged debtors/creditors report.
- `RestGetProfitAndLossReportAsync(parameters)`: Retrieve Profit & Loss report.
- `RestGetVatObligationsReportAsync(parameters)`: Retrieve HMRC VAT returns.
- `RestGetSubscriptionsReportAsync()`: Retrieve account subscriptions.
- `RestGetEventLogReportAsync(parameters)`: Query system event log.

### Suppliers
- `RestSearchSuppliersAsync(parameters)`: Search supplier records.
- `RestCreateSupplierAsync(request)`: Create a supplier.
- `RestGetSupplierAsync(id)`: Retrieve supplier details.
- `RestUpdateSupplierAsync(id, request)`: Update supplier.
- `RestDeleteSupplierAsync(id)`: Delete supplier.
- `RestGetSupplierContactsAsync(id)`: Retrieve supplier contacts.
- `RestCreateSupplierContactAsync(id, request)`: Create supplier contact.
- `RestUpdateSupplierContactAsync(id, contactId, request)`: Update supplier contact.
- `RestDeleteSupplierContactAsync(id, contactId)`: Delete supplier contact.

## Usage

```csharp
public class BillingService(QuickfileClient quickfile)
{
    public Task<InvoiceSingleModel?> GetAsync(long id, CancellationToken cancellationToken)
        => quickfile.RestGetInvoiceAsync(id, cancellationToken);
}
```

A registration holds one token. For several accounts, create a `QuickfileClient` per account with its own `QuickfileOptions`.

## Webhooks

`QuickfileWebhookParser.ParseAndValidateAsync(stream)` reads a webhook body and checks its signature using `WebhookSecret` and `AccountNumber`.

## License

MIT
