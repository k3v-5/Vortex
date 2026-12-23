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
public class SubLotD01188EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01188EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/profit-sharing/legacy/stamped-report?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet/units/asset-tracking?companyId=1&assetName=TR-188")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/cost-accounting/financial-ratios?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fuel-management/refills")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/workshop/receipt-confirmations?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/cargo-insurance/claims?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01188Screens()
    {
        int receiptId;
        var baseTime = new DateTime(2026, 7, 1, 10, 0, 0, DateTimeKind.Utc);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var receipt = new ProfitSharingReceipt
            {
                CompanyId = CompanyOne,
                FiscalYear = 2025,
                Series = "PTU",
                Folio = 188,
                EmployeeId = 188,
                EmployeeNumber = "EMP-188",
                EmployeeFullName = "JUAN PTU PRUEBA",
                NetPtuToPay = 3200m,
                Status = "TIMBRADO",
                SubStatus = "TIMBRADO",
                FiscalUuid = Guid.NewGuid().ToString(),
                SatStatus = "VIGENTE"
            };
            db.ProfitSharingReceipts.Add(receipt);
            db.VehiclePositionFixes.AddRange(
                new VehiclePositionFix
                {
                    CompanyId = CompanyOne,
                    UnitId = 188,
                    UnitEconomicNumber = "TR-188",
                    DeviceId = "DEV-188",
                    FixTimestampUtc = baseTime,
                    Latitude = 19.4326,
                    Longitude = -99.1332,
                    SpeedKmH = 75d,
                    IsIgnitionOn = true,
                    IsMoving = true,
                    LocationDescription = "CDMX"
                },
                new VehiclePositionFix
                {
                    CompanyId = CompanyOne,
                    UnitId = 188,
                    UnitEconomicNumber = "TR-188",
                    DeviceId = "DEV-188",
                    FixTimestampUtc = baseTime.AddHours(1),
                    Latitude = 20.5888,
                    Longitude = -100.3899,
                    SpeedKmH = 80d,
                    IsIgnitionOn = true,
                    IsMoving = true,
                    PanicButtonPressed = true,
                    LocationDescription = "Queretaro"
                });
            await db.SaveChangesAsync();
            receiptId = receipt.Id;
        }

        // L1010: brwPTUReporteTimbrado.aspx
        var ptuReport = await _client.GetFromJsonAsync<PtuStampedReportResultLegacyDto>(
            "/api/v1/profit-sharing/legacy/stamped-report?companyId=1&stampType=TIMBRADA", JsonOptions);
        ptuReport!.Items.Should().Contain(i => i.ReceiptId == receiptId);

        var errResp = await _client.PostAsJsonAsync(
            "/api/v1/profit-sharing/legacy/stamped-report/error?companyId=1",
            new RecordPtuStampErrorLegacyRequest(CompanyOne, receiptId, "Certificado caducado", "qa"));
        errResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var batchResp = await _client.PostAsJsonAsync(
            "/api/v1/profit-sharing/legacy/stamped-report/batch-action?companyId=1",
            new BatchPtuReceiptActionLegacyRequest(CompanyOne, "CANCELAR", new[] { receiptId }, "QA", "qa"));
        batchResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var batchBody = await batchResp.Content.ReadFromJsonAsync<BatchPtuReceiptActionResultLegacyDto>(JsonOptions);
        batchBody!.ProcessedCount.Should().Be(1);

        // L1011: BrwRastreoActivos.aspx
        var startIso = Uri.EscapeDataString(baseTime.AddMinutes(-5).ToString("O"));
        var endIso = Uri.EscapeDataString(baseTime.AddHours(2).ToString("O"));
        var trackReport = await _client.GetFromJsonAsync<AssetTrackingReportResultLegacyDto>(
            $"/api/v1/fleet/units/asset-tracking?companyId=1&assetName=TR-188&startDateUtc={startIso}&endDateUtc={endIso}", JsonOptions);
        trackReport!.TotalPositions.Should().Be(2);
        trackReport.PanicCount.Should().Be(1);
        trackReport.TotalDistanceKm.Should().BeGreaterThan(150d);

        // L1012-L1015
        (await _client.GetAsync("/api/v1/cost-accounting/financial-ratios?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/fuel-management/refills")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/workshop/receipt-confirmations?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/cargo-insurance/claims?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
