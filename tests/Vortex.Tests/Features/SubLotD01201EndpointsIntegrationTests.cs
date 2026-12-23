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
public class SubLotD01201EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01201EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report/refresh-status?companyId={CompanyOne}", new RefreshCanceledInvoiceSatStatusLegacyRequest(CompanyOne, 1, "CANCELADO"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report/cancel?companyId={CompanyOne}", new SendInvoiceCancellationLegacyRequest(CompanyOne, 1))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/freight-billing/legacy/billing-operations-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/freight-billing/legacy/billing-operations-report/control-metadata?companyId={CompanyOne}", new UpdateBillingInvoiceControlMetadataLegacyRequest(CompanyOne, new List<int> { 1 }, "SET_REVISION_DATE", DateTime.UtcNow))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/freight-billing/legacy/billing-operations-report/batch-contra-receipt?companyId={CompanyOne}", new GenerateBatchContraReceiptFromBillingLegacyRequest(CompanyOne, 1, "Cliente", new List<int> { 1 }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/billing-cfdi/legacy/assets-billing-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsync($"/api/v1/billing-cfdi/legacy/assets-billing-report/1/recover?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/treasury/accounts/legacy/billing-balances-report/series?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/treasury/accounts/legacy/billing-balances-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01201Screens()
    {
        int invCancelId;
        int invOpId;
        long cfdiDocId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var invCancel = new FreightInvoice
            {
                CompanyId = CompanyOne,
                Serie = "CF",
                Folio = "INT-CAN-201",
                CustomerId = 2101,
                CustomerName = "Cliente Cancelar Int 201",
                CustomerRfc = "CCI201101AA1",
                Subtotal = 1000m,
                VatAmount = 160m,
                TotalAmount = 1160m,
                Status = FreightInvoiceStatus.Stamped,
                FiscalUuid = "UUID-INT-CAN-201",
                CreatedAtUtc = nowUtc
            };
            var invOp = new FreightInvoice
            {
                CompanyId = CompanyOne,
                Serie = "FO",
                Folio = "INT-OP-201",
                CustomerId = 2102,
                CustomerName = "Cliente Operacion Int 201",
                CustomerRfc = "COI201101AA1",
                Subtotal = 2500m,
                VatAmount = 400m,
                RetentionVatAmount = 100m,
                TotalAmount = 2800m,
                Status = FreightInvoiceStatus.Stamped,
                FiscalUuid = "UUID-INT-OP-201",
                CreatedAtUtc = nowUtc
            };
            db.FreightInvoices.AddRange(invCancel, invOp);

            var cfdiDoc = new CfdiBillingDocument
            {
                CompanyId = CompanyOne,
                Serie = "AI",
                Folio = "INT-ACT-201",
                TipoComprobante = "I",
                RfcReceptor = "ACT201101AA1",
                RazonSocialReceptor = "Activo Int 201",
                Moneda = "MXN",
                TipoCambio = 1.0m,
                Subtotal = 5000m,
                Total = 5800m,
                EstadoTimbrado = "Cancelado",
                FechaEmision = nowUtc
            };
            db.CfdiBillingDocuments.Add(cfdiDoc);
            await db.SaveChangesAsync();

            invCancelId = invCancel.Id;
            invOpId = invOp.Id;
            cfdiDocId = cfdiDoc.Id;
        }

        // L1088
        (await _client.PostAsJsonAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report/cancel?companyId={CompanyOne}", new SendInvoiceCancellationLegacyRequest(CompanyOne, invCancelId, "02"))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report?companyId={CompanyOne}&folio=INT-CAN-201")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-billing/legacy/canceled-invoices-report/refresh-status?companyId={CompanyOne}", new RefreshCanceledInvoiceSatStatusLegacyRequest(CompanyOne, invCancelId, "CANCELADO"))).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1089
        (await _client.PostAsJsonAsync($"/api/v1/freight-billing/legacy/billing-operations-report/control-metadata?companyId={CompanyOne}", new UpdateBillingInvoiceControlMetadataLegacyRequest(CompanyOne, new List<int> { invOpId }, "SET_REVISION_DATE", nowUtc))).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/freight-billing/legacy/billing-operations-report?companyId={CompanyOne}&folio=INT-OP-201")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync($"/api/v1/freight-billing/legacy/billing-operations-report/batch-contra-receipt?companyId={CompanyOne}", new GenerateBatchContraReceiptFromBillingLegacyRequest(CompanyOne, 2102, "Cliente Operacion Int 201", new List<int> { invOpId }, RequireRevisionDate: true))).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1090
        (await _client.GetAsync($"/api/v1/billing-cfdi/legacy/assets-billing-report?companyId={CompanyOne}&folio=INT-ACT-201")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/billing-cfdi/legacy/assets-billing-report/{cfdiDocId}/recover?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1091 - L1093
        (await _client.GetAsync($"/api/v1/treasury/accounts/legacy/billing-balances-report/series?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var balResp = await _client.GetAsync($"/api/v1/treasury/accounts/legacy/billing-balances-report?companyId={CompanyOne}&serie=FO&balanceFilterMode=1");
        balResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var balDto = await balResp.Content.ReadFromJsonAsync<BillingBalancesReportResultLegacyDto>(JsonOptions);
        balDto!.TotalOutstandingBalance.Should().BeGreaterOrEqualTo(2800m);
    }
}
