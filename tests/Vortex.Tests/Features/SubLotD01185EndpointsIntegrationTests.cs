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
public class SubLotD01185EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01185EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-permission-ro?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-parameter-values?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-tariff-km?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-type-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/vendor-invoicing/legacy/process-vendor-invoices?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01185Screens()
    {
        // L992, L994, L996 (existing endpoints)
        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-permission-ro?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-series-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-type-catalog?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L993: Parameter values + history
        var sysParams = await _client.GetFromJsonAsync<PricingSystemParameterExtendedLegacyDto[]>(
            "/api/v1/commercial-agreements-pricing/legacy/pricing-parameters-system?companyId=1", JsonOptions);
        var saveVal = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-parameter-values",
            new SavePricingSystemParameterValueLegacyRequest(0, 1, sysParams![0].Id, DateTime.UtcNow.Date, 19.50m, "HTTP Test", "admin"));
        saveVal.StatusCode.Should().Be(HttpStatusCode.OK);
        var valDto = await saveVal.Content.ReadFromJsonAsync<PricingSystemParameterValueLegacyDto>(JsonOptions);
        valDto!.Value.Should().Be(19.50m);

        // L995: Tarifa X KM
        var saveTariff = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/legacy/pricing-tariff-km",
            new SavePricingTariffPerKmLegacyRequest(0, 1, 1, "Local", 1, "General", 1, "Sencillo", 28.5m, 3.8m, 500m, 10m, "admin"));
        saveTariff.StatusCode.Should().Be(HttpStatusCode.OK);

        // L997: Procesar facturas proveedor
        int vendorInvId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var vInv = new VendorTaxInvoice
            {
                CompanyId = CompanyOne,
                VendorId = 31,
                VendorRfc = "VPI850101AAA",
                VendorLegalName = "Refacciones HTTP",
                InternalFolio = "VPI-185",
                Series = "FP",
                InvoiceFolio = "185",
                FiscalUuid = Guid.NewGuid().ToString(),
                IssuedAtUtc = DateTime.UtcNow.Date,
                SubtotalAmount = 5000m,
                IvaAmount = 800m,
                TotalAmount = 5800m,
                ApprovalStatus = VendorInvoiceApprovalStatus.Aprobada,
                CreatedBy = "seed"
            };
            db.VendorTaxInvoices.Add(vInv);
            await db.SaveChangesAsync();
            vendorInvId = vInv.Id;
        }

        var procResp = await _client.PostAsJsonAsync("/api/v1/vendor-invoicing/legacy/process-vendor-invoices/batch",
            new ProcessVendorInvoicesBatchLegacyRequest(1, [vendorInvId], AccountingEnabled: true, "admin"));
        procResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var procDto = await procResp.Content.ReadFromJsonAsync<ProcessVendorInvoicesBatchResultLegacyDto>(JsonOptions);
        procDto!.SucceededCount.Should().Be(1);
    }
}
