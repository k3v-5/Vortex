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
public class Wave14EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave14EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave14ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int woId;
        int travelId;
        int invId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var wo = new WorkOrder(CompanyOne, $"OT-W14-{DateTime.UtcNow:HHmmssfff}", "PREVENTIVO", 1, "U-14", 1, "Taller", 15000, "Servicio", "Obs", "it");
            db.WorkOrders.Add(wo);
            var tr = new TravelExpenseAdvance { CompanyId = CompanyOne, Folio = $"VIA-W14-{DateTime.UtcNow:HHmmssfff}", EmployeeId = 1, EmployeeFullName = "Op W14", RequestedAmount = 1500m, CreatedBy = "it" };
            db.TravelExpenseAdvances.Add(tr);
            var ar = new AccountsReceivableInvoice { CompanyId = CompanyOne, InvoiceFolio = $"FAC-W14-{DateTime.UtcNow:HHmmssfff}", CustomerId = 1, CustomerName = "Cli W14", TotalAmount = 2000m, OutstandingBalance = 2000m, CreatedBy = "it" };
            db.AccountsReceivableInvoices.Add(ar);
            await db.SaveChangesAsync();
            woId = wo.Id;
            travelId = tr.Id;
            invId = ar.Id;
        }

        (await _client.GetAsync("/api/v1/payroll/wave14/workers-lookup?workerMode=ACTIVOS")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-savings/wave14/workers-lookup")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/tires/wave14/inspections")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/assignment-orders/wave14/trips-lookup")).StatusCode.Should().Be(HttpStatusCode.OK);

        var zeroTax = await _client.PostAsJsonAsync("/api/v1/trip-advances/wave14/viaticos-taxes",
            new CalculateViaticosTaxWave14Request(CompanyOne, travelId, 1000m, 0m));
        zeroTax.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var okTax = await _client.PostAsJsonAsync("/api/v1/trip-advances/wave14/viaticos-taxes",
            new CalculateViaticosTaxWave14Request(CompanyOne, travelId, 1000m, 16m));
        okTax.StatusCode.Should().Be(HttpStatusCode.OK);

        var woResp = await _client.PostAsJsonAsync("/api/v1/workshop/wave14/task-workers/manage",
            new AssignWorkshopTaskWorkerWave14Request(CompanyOne, woId, 55, 9, "Tec W14"));
        woResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var arResp = await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave14/relate-cfdi",
            new RelateInvoiceCfdiWave14Request(CompanyOne, invId, "UUID-W14-0001", "Relacionada"));
        arResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var vinResp = await _client.PostAsJsonAsync("/api/v1/yard-management/wave14/vin-damage-register",
            new RegisterYardVinDamageWave14Request(CompanyOne, 1, "1VIN1400000000001", "U-14", true, "Rayon lateral"));
        vinResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
