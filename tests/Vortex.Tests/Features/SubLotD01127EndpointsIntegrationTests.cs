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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01127EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01127EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task TollBoothReplenishments_Endpoint_ShouldSupportBrowseAndProcess()
    {
        // 1. Browse
        var browseResp = await _client.GetAsync("/api/v1/fleet/units/toll-booths/replenishments");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Summary
        var summaryResp = await _client.GetAsync("/api/v1/fleet/units/toll-booths/replenishments/summary");
        summaryResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Create
        var createReq = new CreateTollBoothReplenishmentRequest(
            LogbookId: 801, UnitId: 10, OperatorEmployeeId: 5,
            RouteName: "QRO-SLP", BoothName: "Palmillas", Amount: 520.00m,
            TagNumber: "TAG-INT-001", Notes: "Test integración");
        var createResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/toll-booths/replenishments", createReq);
        createResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task VendorCxpAuthorizations_Endpoint_ShouldSupportBrowseAndSummary()
    {
        var browseResp = await _client.GetAsync("/api/v1/treasury/accounts/vendor-cxp/authorizations");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var summaryResp = await _client.GetAsync("/api/v1/treasury/accounts/vendor-cxp/authorizations/summary");
        summaryResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task VendorInvoiceApprovals_Endpoint_ShouldSupportBrowseAndTokens()
    {
        // 1. Invoices Browse
        var browseResp = await _client.GetAsync("/api/v1/corporate-governance/vendor-invoices/approvals");
        browseResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Generic Token Creation
        var tokenReq = new CreateGenericTokenAuthorizationRequest("CXP_ESPECIAL", "ENT-991", 60);
        var tokenResp = await _client.PostAsJsonAsync("/api/v1/corporate-governance/generic-tokens", tokenReq);
        tokenResp.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task DispatchOrdersAndRequisitions_Endpoints_ShouldSupportBrowse()
    {
        // 1. Dispatch Orders
        var dispatchResp = await _client.GetAsync("/api/v1/fleet/units/dispatch-orders/authorizations");
        dispatchResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 2. Requisitions
        var reqResp = await _client.GetAsync("/api/v1/payroll/requisitions/authorizations");
        reqResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Requisitions Summary
        var summaryResp = await _client.GetAsync("/api/v1/payroll/requisitions/authorizations/summary");
        summaryResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
