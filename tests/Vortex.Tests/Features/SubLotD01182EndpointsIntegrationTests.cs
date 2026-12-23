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
public class SubLotD01182EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01182EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/assignment-orders/load-plan-orders?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/assignment-orders/load-plan-calendar/summary?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/treasury/accounts/accounting-policies-browse?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/avl-positions?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01182Screens()
    {
        var day = DateTime.UtcNow.Date;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.JournalVouchers.Add(new JournalVoucher
            {
                CompanyId = CompanyOne,
                FiscalYear = day.Year,
                PeriodNumber = day.Month,
                VoucherType = "DIARIO",
                Series = "H182",
                Folio = 1820,
                Concept = "Poliza HTTP D01182",
                TotalDebits = 500m,
                TotalCredits = 500m,
                IsBalanced = true,
                Status = "PUBLICADA",
                SourceModule = "BILLING"
            });
            await db.SaveChangesAsync();
        }

        // L974 & L975
        var gen = await _client.PostAsJsonAsync("/api/v1/assignment-orders/load-plan-orders/generate",
            new GenerateLoadPlanOrdersLegacyRequest(1, 25, "C-182", 9, "Cliente Plan HTTP", "MTY", "GDL", "CAJ-182", "TR-182", day, day.AddDays(1), 2, "dias", 1, "DOMINGO", true, PerformedBy: "admin"));
        gen.StatusCode.Should().Be(HttpStatusCode.OK);
        var genRes = await gen.Content.ReadFromJsonAsync<GenerateLoadPlanOrdersResultLegacyDto>(JsonOptions);
        genRes!.GeneratedCount.Should().Be(2);

        var inline = await _client.PutAsJsonAsync("/api/v1/assignment-orders/load-plan-orders/inline",
            new SaveLoadPlanOrderInlineLegacyRequest(1, genRes.Orders[0].Id, day, day.AddDays(1), null, "LC-HTTP-182", "SL", "SH", "SU", "PO-182", "OTM-182", "CAJ-182", "TR-182", ValidateLoadRequired: true, PerformedBy: "admin"));
        inline.StatusCode.Should().Be(HttpStatusCode.OK);
        (await inline.Content.ReadFromJsonAsync<LoadPlanOrderGenerationLegacyDto>(JsonOptions))!.BookingRef.Should().Be("LC-HTTP-182");

        // L976 & L977
        var saveCal = await _client.PostAsJsonAsync("/api/v1/assignment-orders/load-plan-calendar",
            new SaveLoadPlanCalendarEntryLegacyRequest(null, 1, day, "EXPORTACION", "Cliente Cal", "DEDICADO", "SECO", "MTY", "NLD", "CAJ-1", "LC-1", "PU-1", "TR-1", "Op Cal", "ACTIVO", "#D9EDF7", "admin"));
        saveCal.StatusCode.Should().Be(HttpStatusCode.OK);
        var calSummary = await _client.GetFromJsonAsync<LoadPlanCalendarSummaryLegacyDto>(
            $"/api/v1/assignment-orders/load-plan-calendar/summary?companyId=1&monthAnchorDateUtc={day:yyyy-MM-dd}", JsonOptions);
        calSummary!.TripTypes.Should().Contain("EXPORTACION");

        // L978
        var polBrowse = await _client.GetFromJsonAsync<AccountingPolicyBrowseSummaryLegacyDto>(
            $"/api/v1/treasury/accounts/accounting-policies-browse?companyId=1&search=H182", JsonOptions);
        polBrowse!.Policies.Should().ContainSingle(p => p.Folio == 1820 && p.IsBalanced);

        // L979
        await _client.PostAsJsonAsync("/api/v1/fleet/units/avl-positions",
            new SaveAvlAssetLastPositionLegacyRequest(null, 1, 77, "TR-AVL-182", true, "Laredo TX", 27.5m, -99.5m, "Green", 0, 5, 10m, day, "admin"));
        var avl = await _client.GetFromJsonAsync<AvlAssetLastPositionLegacyDto[]>(
            "/api/v1/fleet/units/avl-positions?companyId=1&assetName=TR-AVL-182&ignitionState=1", JsonOptions);
        avl!.Should().ContainSingle(a => a.AlertSeverity == "COLOR_TAGGED");
    }
}
