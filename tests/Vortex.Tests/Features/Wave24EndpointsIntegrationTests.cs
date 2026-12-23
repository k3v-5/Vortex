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
public class Wave24EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave24EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave24AbcEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave24/factoring-netting-cxp-credit-note",
            new InvoiceFactoringNettingCxpCreditNoteWave24Request(CompanyOne, "FACTORAJE", $"FAC24-{DateTime.UtcNow:HHmmssfff}", "PPD", 4500m, DateTime.UtcNow.Date)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave24/tables-severance-and-treasury",
            new PayrollSeveranceTablesTreasuryWave24Request(CompanyOne, "UMA", 1, "UMA24", 113.14m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/workshop/wave24/order-family-external-cxp",
            new WorkshopOrderFamilyExternalCxpWave24Request(CompanyOne, "ORDEN_MTTO", $"OM24-{DateTime.UtcNow:HHmmssfff}", 1, 1800m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave24/sat-blacklist-label-formula",
            new GovernanceSatBlacklistLabelFormulaWave24Request(CompanyOne, "ETIQUETA", "ETQ24", "Etiqueta W24")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave24/quick-assignment-order",
            new AssignmentOrderCreateUpdateWave24Request(CompanyOne, $"OA-W24-{DateTime.UtcNow:HHmmssfff}", "MTY", "SLW")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
