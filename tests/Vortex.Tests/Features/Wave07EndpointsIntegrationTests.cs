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
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave07EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave07EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave07Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anon = _factory.CreateClient();
        var gets = new[]
        {
            $"/api/v1/general-ledger/wave07/financial-statement-accounts?companyId={CompanyOne}",
            $"/api/v1/general-ledger/wave07/accounting-auxiliary?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave07/maintenance-suppliers?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave07/cxp-applications?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/wave07/deposit-attachments?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/wave07/edi-errors?companyId={CompanyOne}",
            $"/api/v1/yard-management/wave07/inspection-damages?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave07/attachments/1?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave07/toll-disputes?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave07/unit-documents/1?companyId={CompanyOne}",
            $"/api/v1/trip-advances/wave07/movements-bitacora?companyId={CompanyOne}",
            $"/api/v1/employee-training/wave07/course-attendees/1?companyId={CompanyOne}",
            $"/api/v1/commercial-agreements-pricing/wave07/pending-agreements-auth?companyId={CompanyOne}"
        };

        foreach (var url in gets)
        {
            var resp = await anon.GetAsync(url);
            resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized, $"URL {url} must enforce auth");
        }
    }

    [Fact]
    public async Task Wave07Endpoints_AuthenticatedBrowsersAndMutations_ShouldExecuteCleanly()
    {
        int orderId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var tag = Guid.NewGuid().ToString("N")[..6];
            var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = $"W7-{tag}", OriginLocationName = "MTY", DestinationLocationName = "CDMX", CreatedBy = "it" };
            db.CustomerFreightOrders.Add(order);
            await db.SaveChangesAsync();
            orderId = order.Id;
        }

        var gets = new[]
        {
            $"/api/v1/general-ledger/wave07/financial-statement-accounts?companyId={CompanyOne}",
            $"/api/v1/general-ledger/wave07/accounting-auxiliary?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave07/maintenance-suppliers?companyId={CompanyOne}",
            $"/api/v1/accounts-payable/invoices/wave07/cxp-applications?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/wave07/deposit-attachments?companyId={CompanyOne}",
            $"/api/v1/treasury/accounts/wave07/edi-errors?companyId={CompanyOne}",
            $"/api/v1/yard-management/wave07/inspection-damages?companyId={CompanyOne}",
            $"/api/v1/freight-orders/wave07/attachments/{orderId}?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave07/toll-disputes?companyId={CompanyOne}",
            $"/api/v1/fleet/units/wave07/unit-documents/1?companyId={CompanyOne}",
            $"/api/v1/trip-advances/wave07/movements-bitacora?companyId={CompanyOne}",
            $"/api/v1/employee-training/wave07/course-attendees/1?companyId={CompanyOne}",
            $"/api/v1/commercial-agreements-pricing/wave07/pending-agreements-auth?companyId={CompanyOne}"
        };

        foreach (var url in gets)
        {
            var resp = await _client.GetAsync(url);
            resp.StatusCode.Should().Be(HttpStatusCode.OK, $"GET {url} should succeed");
        }

        var trailerResp = await _client.PostAsJsonAsync($"/api/v1/freight-orders/wave07/assign-trailer?companyId={CompanyOne}",
            new AssignTrailerToOrderWave07Request(orderId, "TR-W7-99"));
        trailerResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var disputeResp = await _client.PostAsJsonAsync($"/api/v1/fleet/units/wave07/toll-disputes?companyId={CompanyOne}",
            new UpsertTollDisputeWave07Request(null, "IAVE-W7", "Diferencia tarifa", 150m));
        disputeResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
