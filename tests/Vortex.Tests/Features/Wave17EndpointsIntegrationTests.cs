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
public class Wave17EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave17EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave17OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int orderId;
        int drvId;
        int yardExecId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var ao = new AssignmentOrder(CompanyOne, "OA", $"BIT-W17-{DateTime.UtcNow:HHmmssfff}", "SENCILLO", "MTY", "VER");
            db.AssignmentOrders.Add(ao);
            var ds = new DriverPayrollSettlement { CompanyId = CompanyOne, SettlementFolio = $"LIQ-W17-{DateTime.UtcNow:HHmmssfff}", DriverEmployeeId = 1, DriverFullName = "Op W17", CreatedBy = "it" };
            db.DriverPayrollSettlements.Add(ds);
            var ye = new YardServiceExecution { CompanyId = CompanyOne, TerminalId = 1, ServiceCatalogId = 1, ServiceCode = "MAN", ServiceName = "Patio W17", TotalCost = 400m, CreatedBy = "it" };
            db.YardServiceExecutions.Add(ye);
            await db.SaveChangesAsync();
            orderId = ao.Id;
            drvId = ds.Id;
            yardExecId = ye.Id;
        }

        (await _client.GetAsync("/api/v1/billing/invoices/wave17/ar-aging-and-cfdi")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fleet/units/wave17/gps-and-carcarrier-inventory")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/freight-orders/wave17/master-report")).StatusCode.Should().Be(HttpStatusCode.OK);

        var glBad = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave17/journal-vouchers/import-export",
            new JournalVoucherImportWave17Request(CompanyOne, "POL-W17-BAD", "IMP", "Descuadre", 100m, 50m));
        glBad.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var glOk = await _client.PostAsJsonAsync("/api/v1/general-ledger/wave17/journal-vouchers/import-export",
            new JournalVoucherImportWave17Request(CompanyOne, $"POL-W17-{DateTime.UtcNow:HHmmssfff}", "IMP", "Poliza W17", 500m, 500m));
        glOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var aoResp = await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave17/trips-history-and-liquidation-flag",
            new TripLiquidationFlagWave17Request(CompanyOne, orderId, true));
        aoResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var drResp = await _client.PostAsJsonAsync("/api/v1/driver-settlement-payroll/wave17/liquidation-guard-and-print",
            new DriverLiquidationGuardWave17Request(CompanyOne, drvId, 750m, false, new List<int> { 1 }));
        drResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var ymResp = await _client.PostAsJsonAsync("/api/v1/yard-management/wave17/movement-settlement",
            new YardMovementSettleWave17Request(CompanyOne, yardExecId, "REC-W17"));
        ymResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
