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
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave26EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave26EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave26FinalBrwAndMissing7Endpoints_ShouldEnforceAuthValidationAndRoundTrip()
    {
        var suffix = DateTime.UtcNow.ToString("HHmmssfff");

        using var anonClient = _factory.CreateClient();
        (await anonClient.PostAsJsonAsync("/api/v1/workshop/wave26/pre-trip-inspections-parts-invoices",
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "INSPECCION", $"WK26-{suffix}")))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        (await _client.PostAsJsonAsync("/api/v1/driver-settlement-payroll/wave26/settlements-fuel-bonus-trips",
            new DriverSettlementFuelBonusTripWave26Request(CompanyOne, "LIQUIDACION", $"LIQ-BAD-{suffix}", SelectedTripCount: 0)))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        (await _client.PostAsJsonAsync("/api/v1/workshop/wave26/pre-trip-inspections-parts-invoices",
            new WorkshopPreTripInspectionPartsWave26Request(CompanyOne, "REFACCION_FAC", $"WK26-{suffix}", 1, IsPartInvoiceAssociation: true, RequestedQuantity: 2m, AvailableStock: 10m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var setResp = await _client.PostAsJsonAsync("/api/v1/driver-settlement-payroll/wave26/settlements-fuel-bonus-trips",
            new DriverSettlementFuelBonusTripWave26Request(CompanyOne, "LIQUIDACION", $"LIQ26-{suffix}", SelectedTripCount: 1, IsPaymentPeriodExpired: false, TotalAmount: 3500m));
        setResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await setResp.Content.ReadAsStringAsync()).Should().Contain("Liquidaci");

        var payResp = await _client.PostAsJsonAsync("/api/v1/payroll/wave26/ptu-overtime-homeoffice-amarradores",
            new PayrollPtuOvertimeHomeOfficeWave26Request(CompanyOne, "PTU_TIMBRADO", $"PAY26-{suffix}", IsCancelAction: true, SelectedSettlementCount: 1));
        payResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await payResp.Content.ReadAsStringAsync()).Should().Contain("Cancelaci");

        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave26/cxp-mass-posting-vendor-matching",
            new InvoiceCxpMassPostingMatchingWave26Request(CompanyOne, "CONTABILIZAR_CXP_MASIVO", $"CXP26-{suffix}", 12000m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave26/pricing-quotes-tariffs-catalogs",
            new CommercialPricingQuotesTariffsWave26Request(CompanyOne, "PRICING_QUOTE", $"PRC26-{suffix}", 4500m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave26/vins-routes-fuel-delivery-links",
            new AssignmentVinsRoutesFuelDeliveryWave26Request(CompanyOne, "HYUNDAI_EDI", $"AO26-{suffix}", 1)))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave26/sat-metadata-claims-audit-logs",
            new GovernanceSatMetadataClaimsAuditWave26Request(CompanyOne, "ART_69B", $"GOV26-{suffix}", "Validación Art 69-B")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
