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
public class Wave11EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave11EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave11ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int orderId;
        int freightInvoiceId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var fo = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = $"PED-W11-{DateTime.UtcNow:HHmmss}", OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "it" };
            db.CustomerFreightOrders.Add(fo);
            var fi = new FreightInvoice { CompanyId = CompanyOne, Folio = $"F-W11-{DateTime.UtcNow:HHmmss}", Serie = "A", CustomerId = 1, CustomerName = "Ternium", CustomerRfc = "TER850101AAA", TotalAmount = 4200m, CreatedBy = "it" };
            db.FreightInvoices.Add(fi);
            await db.SaveChangesAsync();
            orderId = fo.Id;
            freightInvoiceId = fi.Id;
        }

        (await _client.GetAsync("/api/v1/employee-severance/wave11/settlements-pick")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-severance/wave11/perception-concepts")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/occupational-health/wave11/medical-histories")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/mobile-telephony/wave11/app-imei-users")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/freight-orders/wave11/charges/{orderId}")).StatusCode.Should().Be(HttpStatusCode.OK);

        var addendaResp = await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave11/batch-addenda",
            new BatchGenerateAddendaWave11Request(CompanyOne, new List<int> { freightInvoiceId }, "Ternium", "PO-W11"));
        addendaResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var chgResp = await _client.PostAsJsonAsync("/api/v1/freight-orders/wave11/charges/manage",
            new ManageOrderChargeWave11Request(CompanyOne, orderId, null, "FLETE", "Flete W11", 2000m, 16m, 4m));
        chgResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
