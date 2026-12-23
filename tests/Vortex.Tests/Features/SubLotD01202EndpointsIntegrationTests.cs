using System;
using System.Collections.Generic;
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
public class SubLotD01202EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01202EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/treasury/accounts/legacy/logistics-billing-balances-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report/additional-data?companyId={CompanyOne}", new UpdateMasterInvoiceAdditionalDataLegacyRequest(CompanyOne, new List<long> { 1 }, "R1"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report/1/cancel-policy?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/decide-validation?companyId={CompanyOne}", new DecideVendorSubmittedCxpInvoiceLegacyRequest(CompanyOne, 1, true, DateTime.UtcNow))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/schedule-payment?companyId={CompanyOne}", new ScheduleCxpPaymentWithAdvanceLegacyRequest(CompanyOne, 1, 100m))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/contra-receipt?companyId={CompanyOne}", new GenerateCxpContraReceiptLegacyRequest(CompanyOne, new List<int> { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/comments?companyId={CompanyOne}", new AddCxpInvoiceCommentLegacyRequest(CompanyOne, 1, "Nota"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/1/comments?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01202Screens()
    {
        long cfdiDocId;
        int cxpInvId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            db.LogisticsAgingBalanceItems.Add(new LogisticsAgingBalanceItem
            {
                CompanyId = CompanyOne,
                ClientId = 2201,
                ClientName = "Cliente Logistica Int 202",
                InvoiceId = 2201,
                InvoiceFolio = "LOG-INT-202",
                FiscalUuid = "UUID-LOG-INT-202",
                InvoiceDateUtc = nowUtc,
                DueDateUtc = nowUtc.AddDays(15),
                TotalAmountMxn = 4500m,
                CurrentBalanceMxn = 4500m,
                DaysOverdue = 5,
                AgingBucket = "1_A_15"
            });

            var cfdi = new CfdiBillingDocument
            {
                CompanyId = CompanyOne,
                Serie = "MI",
                Folio = "INT-202",
                TipoComprobante = "I",
                RfcReceptor = "MI2020101AA1",
                RazonSocialReceptor = "Master Int 202",
                Moneda = "MXN",
                TipoCambio = 1.0m,
                Subtotal = 3000m,
                Total = 3480m,
                EstadoTimbrado = "TimbradoSAT",
                FechaEmision = nowUtc
            };
            db.CfdiBillingDocuments.Add(cfdi);

            var cxpInv = new VendorPayableInvoice
            {
                CompanyId = CompanyOne,
                BeneficiaryId = 2202,
                VendorRfc = "CXP2020101AA1",
                VendorName = "Proveedor CXP Int 202",
                InvoiceSeries = "C",
                InvoiceFolio = "INT-202",
                IssueDate = nowUtc,
                DueDate = nowUtc.AddDays(15),
                ReceptionDate = nowUtc,
                Currency = "MXN",
                Subtotal = 2000m,
                TaxIva = 320m,
                TotalAmount = 2320m,
                CurrentBalance = 2320m,
                PaidAmount = 0m,
                Status = "REGISTERED",
                CreatedBy = "admin"
            };
            db.VendorPayableInvoices.Add(cxpInv);

            await db.SaveChangesAsync();
            cfdiDocId = cfdi.Id;
            cxpInvId = cxpInv.Id;
        }

        // L1094
        var logResp = await _client.GetAsync($"/api/v1/treasury/accounts/legacy/logistics-billing-balances-report?companyId={CompanyOne}&alias=LOG-INT-202");
        logResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1095 - L1097
        (await _client.PostAsJsonAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report/additional-data?companyId={CompanyOne}", new UpdateMasterInvoiceAdditionalDataLegacyRequest(CompanyOne, new List<long> { cfdiDocId }, "REQ-INT", "PO-INT"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report?companyId={CompanyOne}&additionalRefFilter=PO-INT")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/billing-cfdi/legacy/master-invoices-report/{cfdiDocId}/cancel-policy?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1098 - L1099
        (await _client.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report?companyId={CompanyOne}&folio=INT-202")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/decide-validation?companyId={CompanyOne}", new DecideVendorSubmittedCxpInvoiceLegacyRequest(CompanyOne, cxpInvId, true, nowUtc.AddDays(5), "Ok Int"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/schedule-payment?companyId={CompanyOne}", new ScheduleCxpPaymentWithAdvanceLegacyRequest(CompanyOne, cxpInvId, 1000m, null, "SPEI-INT-202"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/contra-receipt?companyId={CompanyOne}", new GenerateCxpContraReceiptLegacyRequest(CompanyOne, new List<int> { cxpInvId }))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/comments?companyId={CompanyOne}", new AddCxpInvoiceCommentLegacyRequest(CompanyOne, cxpInvId, "Nota Int 202"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/accounts-payable/invoices/legacy/cxp-invoices-report/{cxpInvId}/comments?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
