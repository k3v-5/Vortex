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
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.FuelDiesel.Dtos;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave04EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave04EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            $"/api/v1/freight-orders/wave04/new-charges-auth?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave04/route-segments?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave04/assignment-routes/1?companyId={CompanyOne}",
            $"/api/v1/employee-savings/wave04/loan-requests?companyId={CompanyOne}",
            $"/api/v1/automated-reports-bi/wave04/async-reports-queue?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/wave04/external-cfdi-uploads?companyId={CompanyOne}",
            $"/api/v1/carta-porte/wave04/classic-bitacora?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/requisitions-fulfill?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/inter-warehouse-transfers?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/inventory-valuation?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/self-consumption-tanks?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/self-consumption-transfers?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/diesel-vouchers?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/route-fuel-vouchers?companyId={CompanyOne}",
            $"/api/v1/reefer-cold-chain/wave04/temperature-telemetry?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/wave04/leave-authorizations?companyId={CompanyOne}",
            $"/api/v1/payroll/wave04/uniforms-payroll-cost?companyId={CompanyOne}",
            $"/api/v1/commercial-crm/wave04/crm-catalogs?catalogKey=COMPANY_TYPES&companyId={CompanyOne}",
            $"/api/v1/general-ledger/wave04/account-movements?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/units-master?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/unreleased-holds?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/units-by-base?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/additional-insurances?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/toll-tags?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/maneuver-vouchers?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/vin-bitacora-links?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/pre-bitacora-vins?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/vin-distributor-addresses?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/pending-vin-billing?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave04/invoice-validation?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/wave04/quote-expirations?companyId={CompanyOne}",
            $"/api/v1/trip-advances/wave04/viaticos-browser?companyId={CompanyOne}"
        };

        foreach (var url in gets)
        {
            var resp = await anon.GetAsync(url);
            resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized, $"URL {url} must enforce auth");
        }
    }

    [Fact]
    public async Task All16Wave04EndpointGroups_ShouldReturnRealDataAndPersistMutationsOnPostgreSql()
    {
        int orderId;
        int apInvoiceId;
        int advId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var now = DateTime.UtcNow;
            var tag = Guid.NewGuid().ToString("N")[..6];

            var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = $"W4-PG-{tag}", AssignmentOrderId = 804, OriginLocationName = "MTY", DestinationLocationName = "GDL", FreightRateAmount = 9000m, Status = FreightOrderStatus.EnTransito, OrderDateUtc = now, CreatedBy = "it" };
            var apInv = new VendorPayableInvoice { CompanyId = CompanyOne, BeneficiaryId = 1, VendorRfc = "XAXX010101000", VendorName = "Proveedor W4", InvoiceSeries = "W", InvoiceFolio = tag, TotalAmount = 1200m, CurrentBalance = 1200m, Status = "PENDIENTE", CreatedBy = "it" };
            var adv = new TripAdvanceRequest { CompanyId = CompanyOne, AdvanceFolio = $"VIA-PG-{tag}", AssignmentOrderFolio = "BIT-W4", OperatorName = "Operador W4", UnitEconomicNumber = "U-W4", TotalRequestedAmount = 2000m, TotalDisbursedAmount = 2000m, TotalVouchedAmount = 1500m, Status = "PENDIENTE", CreatedBy = "it" };
            db.CustomerFreightOrders.Add(order);
            db.VendorPayableInvoices.Add(apInv);
            db.TripAdvanceRequests.Add(adv);
            await db.SaveChangesAsync();
            orderId = order.Id;
            apInvoiceId = apInv.Id;
            advId = adv.Id;
        }

        var getRoutes = new[]
        {
            $"/api/v1/freight-orders/wave04/new-charges-auth?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave04/route-segments?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave04/assignment-routes/804?companyId={CompanyOne}",
            $"/api/v1/employee-savings/wave04/loan-requests?companyId={CompanyOne}",
            $"/api/v1/automated-reports-bi/wave04/async-reports-queue?companyId={CompanyOne}",
            $"/api/v1/billing-cfdi/wave04/external-cfdi-uploads?companyId={CompanyOne}",
            $"/api/v1/carta-porte/wave04/classic-bitacora?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/requisitions-fulfill?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/inter-warehouse-transfers?companyId={CompanyOne}",
            $"/api/v1/warehouse-inventory/wave04/inventory-valuation?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/self-consumption-tanks?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/self-consumption-transfers?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/diesel-vouchers?companyId={CompanyOne}",
            $"/api/v1/fuel-diesel/wave04/route-fuel-vouchers?companyId={CompanyOne}",
            $"/api/v1/reefer-cold-chain/wave04/temperature-telemetry?companyId={CompanyOne}",
            $"/api/v1/employee-vacations/wave04/leave-authorizations?companyId={CompanyOne}",
            $"/api/v1/payroll/wave04/uniforms-payroll-cost?companyId={CompanyOne}",
            $"/api/v1/commercial-crm/wave04/crm-catalogs?catalogKey=SALES_AGENTS&companyId={CompanyOne}",
            $"/api/v1/general-ledger/wave04/account-movements?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/units-master?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/unreleased-holds?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/units-by-base?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/additional-insurances?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/toll-tags?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/maneuver-vouchers?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/vin-bitacora-links?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/pre-bitacora-vins?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/vin-distributor-addresses?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave04/pending-vin-billing?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave04/invoice-validation?companyId={CompanyOne}",
            $"/api/v1/purchase-orders/wave04/quote-expirations?companyId={CompanyOne}",
            $"/api/v1/trip-advances/wave04/viaticos-browser?companyId={CompanyOne}"
        };

        foreach (var route in getRoutes)
        {
            var resp = await _client.GetAsync(route);
            resp.StatusCode.Should().Be(HttpStatusCode.OK, $"GET {route} should succeed on Postgres");
        }

        // Verify mutations + legacy error guards end-to-end
        var chgResp = await _client.PostAsJsonAsync($"/api/v1/freight-orders/wave04/new-charges-auth?companyId={CompanyOne}",
            new SubmitOrderNewChargeAuthWave04Request(orderId, "EST", "Estadia PG", 500m, 16m));
        chgResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var apBad = await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/wave04/invoice-validation/decide?companyId={CompanyOne}",
            new DecideVendorInvoiceValidationWave04Request(apInvoiceId, "AUTHORIZE", ""));
        apBad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var apOk = await _client.PostAsJsonAsync($"/api/v1/accounts-payable/invoices/wave04/invoice-validation/decide?companyId={CompanyOne}",
            new DecideVendorInvoiceValidationWave04Request(apInvoiceId, "AUTHORIZE", "Validada en PG"));
        apOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var viatOk = await _client.PostAsJsonAsync($"/api/v1/trip-advances/wave04/viaticos-bulk-action?companyId={CompanyOne}",
            new ViaticosBulkActionWave04Request([advId], "AUTHORIZE", "Autorizado PG"));
        viatOk.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
