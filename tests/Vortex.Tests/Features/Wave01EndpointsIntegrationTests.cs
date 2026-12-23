using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave01EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave01EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = CompanyOne
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        if (!_client.DefaultRequestHeaders.Contains("X-Company-Id"))
            _client.DefaultRequestHeaders.Add("X-Company-Id", CompanyOne.ToString());
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();
        var gets = new[]
        {
            $"/api/v1/general-ledger/legacy/in-process-policies-report?companyId={CompanyOne}",
            $"/api/v1/general-ledger/legacy/daily-journal-book-report?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/legacy/vacation-incidents-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tire-inspections-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tires-master-report?companyId={CompanyOne}",
            $"/api/v1/driver-settlement-payroll/legacy/driver-settlements-report?companyId={CompanyOne}",
            $"/api/v1/driver-settlement-payroll/legacy/stamped-or-negative-settlements-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/lasher-raya-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-concepts-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-scheduled-deductions-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-settlement-integration-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/operators-by-tax-type-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/receipts-origin-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/weekly-maintenance-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-by-day-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-by-unit-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/order-amount-modifications-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/operational-orders-report?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/yard-movements-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/debit-notes-report?companyId={CompanyOne}",
            $"/api/v1/credit-notes-rep/legacy/credit-notes-report?companyId={CompanyOne}",
            $"/api/v1/customer-payment-applications/legacy/client-payments-stamping-report?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/legacy/ap-payment-confirmations-report?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await anon.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await anon.PostAsJsonAsync($"/api/v1/general-ledger/legacy/in-process-policies-report/print?companyId={CompanyOne}", new BatchPrintPoliciesLegacyRequest(CompanyOne, new[] { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/driver-settlement-payroll/legacy/driver-settlements-report/batch-action?companyId={CompanyOne}", new BatchSettlementOperationLegacyRequest(CompanyOne, new[] { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/customer-payment-applications/legacy/client-payments-stamping-report/batch-action?companyId={CompanyOne}", new BatchClientPaymentRepActionLegacyRequest(CompanyOne, new[] { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllWave01Screens()
    {
        int entryId;
        int liqId;
        int orderId;
        long debitDocId;
        int creditNoteId;
        int repId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var entry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-INT-W01", Series = "D", EntryType = JournalEntryType.Diario, EntryDateUtc = nowUtc, FiscalYear = nowUtc.Year, FiscalMonth = nowUtc.Month, Concept = "Poliza Int W01", TotalDebits = 1000m, TotalCredits = 1000m, Status = JournalEntryStatus.Draft, OriginSource = "LIQ", CryptographicHash = new string('B', 64), CreatedAtUtc = nowUtc, CreatedBy = "seed" };
            db.AccountingJournalEntries.Add(entry);

            var liq = new DriverPayrollSettlement { CompanyId = CompanyOne, SettlementFolio = "LIQ-INT-W01", PeriodNumber = 25, PeriodStartDateUtc = nowUtc.AddDays(-7), PeriodEndDateUtc = nowUtc, DriverEmployeeId = 2401, DriverFullName = "Operador Int W01", TractorUnitCode = "TR-2401", SettlementDateUtc = nowUtc, TotalPerceptions = 5000m, TotalDeductions = 500m, NetPayableAmount = 4500m, Status = DriverPayrollSettlementStatus.Authorized };
            db.DriverPayrollSettlements.Add(liq);

            var tire = new TireMaster { CompanyId = CompanyOne, Folio = "TIR-INT-W01", EconomicNumber = "LL-INT-W01", SerialNumber = "SN-INT-W01", WarehouseName = "Almacen Int", CurrentTreadDepthMm = 8m, TotalCost = 5000m, Status = "DISPONIBLE", CreatedAtUtc = nowUtc, CreatedBy = "seed" };
            db.TireMasters.Add(tire);

            var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-INT-W01", CustomerId = 2402, CustomerName = "Cliente Int W01", OriginLocationName = "MTY", DestinationLocationName = "CDMX", OrderDateUtc = nowUtc, FreightRateAmount = 12000m, VatPercentage = 16m, VatRetentionPercentage = 4m, TotalAmount = 13440m, CreatedBy = "seed" };
            db.CustomerFreightOrders.Add(order);

            var debitDoc = new CfdiBillingDocument { CompanyId = CompanyOne, Serie = "NCAR", Folio = "INT-W01", TipoComprobante = "ND", RfcReceptor = "CLI010101AA1", RazonSocialReceptor = "Cliente NCargo Int", Moneda = "MXN", Subtotal = 1000m, Total = 1160m, EstadoTimbrado = "Cancelado", FechaEmision = nowUtc };
            db.CfdiBillingDocuments.Add(debitDoc);

            var cn = new CreditNote { CompanyId = CompanyOne, Serie = "NC", Folio = "INT-W01", CustomerId = 2403, CustomerName = "Cliente NC Int", CustomerRfc = "CNC010101AA1", Currency = "MXN", Subtotal = 500m, VatAmount = 80m, TotalAmount = 580m, AvailableBalance = 580m, Status = CreditNoteStatus.Stamped, CreatedAtUtc = nowUtc };
            db.CreditNotes.Add(cn);

            var dep = new CustomerBankDepositRecord { CompanyId = CompanyOne, Folio = "DEP-INT-W01", BeneficiarioId = 2404, ClienteNombre = "Cliente Pag Int", BancoNombre = "BBVA", ReferenciaSpei = "SPEI-INT-W01", FechaDeposito = nowUtc, ImporteTotal = 2320m, Estatus = "Aplicado", CreatedBy = "seed" };
            db.CustomerBankDepositRecords.Add(dep);
            await db.SaveChangesAsync();

            var app = new CustomerPaymentApplicationRecord { CompanyId = CompanyOne, DepositoId = dep.Id, Folio = "APP-INT-W01", BeneficiarioId = 2404, ClienteNombre = "Cliente Pag Int", FechaAplicacion = nowUtc, MontoTotalAplicado = 2320m, Estatus = "Aplicado", CreatedBy = "seed" };
            db.CustomerPaymentApplicationRecords.Add(app);
            await db.SaveChangesAsync();

            var rep = new CfdiPaymentComplementRep { CompanyId = CompanyOne, AplicacionId = app.Id, Folio = "CP-INT-W01", RfcEmisor = "VTX010101VTX", NombreEmisor = "Vortex", RfcReceptor = "CPI010101AA1", NombreReceptor = "Cliente Pag Int", MontoTotal = 2320m, EstatusTimbrado = "Pendiente" };
            db.CfdiPaymentComplementReps.Add(rep);
            await db.SaveChangesAsync();

            entryId = entry.Id;
            liqId = liq.Id;
            orderId = order.Id;
            debitDocId = debitDoc.Id;
            creditNoteId = cn.Id;
            repId = rep.Id;
        }

        var gets = new[]
        {
            $"/api/v1/general-ledger/legacy/in-process-policies-report?companyId={CompanyOne}",
            $"/api/v1/general-ledger/legacy/daily-journal-book-report?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/legacy/vacation-incidents-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tire-inspections-report?companyId={CompanyOne}",
            $"/api/v1/tire-lifecycle/legacy/tires-master-report?companyId={CompanyOne}",
            $"/api/v1/driver-settlement-payroll/legacy/driver-settlements-report?companyId={CompanyOne}",
            $"/api/v1/driver-settlement-payroll/legacy/stamped-or-negative-settlements-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/lasher-raya-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-concepts-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-scheduled-deductions-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/payroll-settlement-integration-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/operators-by-tax-type-report?companyId={CompanyOne}",
            $"/api/v1/payroll/legacy/receipts-origin-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/weekly-maintenance-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-by-day-report?companyId={CompanyOne}",
            $"/api/v1/work-orders/legacy/maintenance-by-unit-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/order-amount-modifications-report?companyId={CompanyOne}",
            $"/api/v1/freight-orders/legacy/operational-orders-report?companyId={CompanyOne}",
            $"/api/v1/yard-operations/legacy/yard-movements-report?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/legacy/debit-notes-report?companyId={CompanyOne}",
            $"/api/v1/credit-notes-rep/legacy/credit-notes-report?companyId={CompanyOne}",
            $"/api/v1/customer-payment-applications/legacy/client-payments-stamping-report?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/legacy/ap-payment-confirmations-report?companyId={CompanyOne}"
        };

        foreach (var route in gets)
            (await _client.GetAsync(route)).StatusCode.Should().Be(HttpStatusCode.OK, $"GET {route}");

        (await _client.PostAsJsonAsync($"/api/v1/general-ledger/legacy/in-process-policies-report/print?companyId={CompanyOne}", new BatchPrintPoliciesLegacyRequest(CompanyOne, new[] { entryId }))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/driver-settlement-payroll/legacy/driver-settlements-report/batch-action?companyId={CompanyOne}", new BatchSettlementOperationLegacyRequest(CompanyOne, new[] { liqId }, "STAMP"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/driver-settlement-payroll/legacy/stamped-or-negative-settlements-report/batch-stamp?companyId={CompanyOne}", new BatchStampPositiveNegativeLegacyRequest(CompanyOne, new[] { new BatchStampOriginItemLegacyDto(liqId, "LI") }, true))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-orders/legacy/order-amount-modifications-report/modify-amount?companyId={CompanyOne}", new ModifyOrderBillingAmountLegacyRequest(CompanyOne, orderId, 15000m, 16m, 4m))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-orders/legacy/operational-orders-report/delay-observation?companyId={CompanyOne}", new SaveOrderDelayObservationLegacyRequest(CompanyOne, orderId, "Transito fluido"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/billing-cfdi/legacy/debit-notes-report/recover-policy?companyId={CompanyOne}", new RecoverCancelledDebitNotePolicyLegacyRequest(CompanyOne, debitDocId))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/credit-notes-rep/legacy/credit-notes-report/{creditNoteId}/rebuild-pdf?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/customer-payment-applications/legacy/client-payments-stamping-report/batch-action?companyId={CompanyOne}", new BatchClientPaymentRepActionLegacyRequest(CompanyOne, new[] { repId }, "STAMP"))).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
