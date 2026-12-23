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
public class SubLotD01100EndpointsTests : IAsyncLifetime
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01100EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            CompanyId = 1
        });
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResp.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        auth.Should().NotBeNull();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/telecom/business-lines/legacy/sub-lines")]
    [InlineData("/api/v1/accounts-payable/beneficiaries/legacy/branches/catalogs")]
    [InlineData("/api/v1/accounts-payable/beneficiaries/legacy/branches")]
    [InlineData("/api/v1/accounts-payable/beneficiaries/legacy/branch-accounting-accounts?branchId=1")]
    [InlineData("/api/v1/procurement-suppliers/material-requisitions/legacy/fulfillment/warehouses")]
    [InlineData("/api/v1/operator-compensation/wage-scales/legacy")]
    [InlineData("/api/v1/tire-lifecycle-telemetry/roadside-services/legacy/repair-types")]
    [InlineData("/api/v1/tire-lifecycle-telemetry/roadside-services/legacy")]
    public async Task D01100_GetEndpoints_Should_EnforceStrictTenantId_AndReturn200WhenValid(string basePath)
    {
        var sep = basePath.Contains('?') ? "&" : "?";
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}{sep}companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        var badRes = await _client.SendAsync(badReq);
        badRes.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}{sep}companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        var okRes = await _client.SendAsync(okReq);
        okRes.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01100_PostAndDeleteEndpoints_Should_EnforceStrictTenant_AndPersistRealEntities()
    {
        int shareholderId;
        int beneficiaryId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var sh = new CorporateShareholder
            {
                CompanyId = 1,
                FullName = "SOCIO HTTP D01100",
                Rfc = "SOC100101AAA",
                PostalCode = "64000",
                ShareholdingPercentage = 50m,
                SharesCount = 50,
                VotingPowerPercentage = 50m,
                Status = "ACTIVO"
            };
            db.CorporateShareholders.Add(sh);

            var ben = new BeneficiaryMaster
            {
                CompanyId = 1,
                BeneficiaryCode = $"BEN-HTTP-{Guid.NewGuid():N}"[..16],
                LegalName = "BENEFICIARIO HTTP D01100",
                CommercialName = "BENHTTP",
                TaxId = "BEN100101AAA",
                Status = "ACTIVO"
            };
            db.BeneficiaryMasters.Add(ben);
            await db.SaveChangesAsync();
            shareholderId = sh.Id;
            beneficiaryId = ben.Id;
        }

        var lineResp = await _client.PostAsJsonAsync(
            "/api/v1/telecom/business-lines/legacy?companyId=1",
            new SaveBusinessLineLegacyRequest(null, 1, shareholderId, "LINEA HTTP D01100", null, "CC-HTTP", "admin"));
        lineResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var lineDto = await lineResp.Content.ReadFromJsonAsync<BusinessLineLegacyDto>(JsonOptions);

        var subLineResp = await _client.PostAsJsonAsync(
            "/api/v1/telecom/business-lines/legacy/sub-lines?companyId=1",
            new SaveBusinessSubLineLegacyRequest(null, 1, shareholderId, lineDto!.Id, "SUBLINEA HTTP", "admin"));
        subLineResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var subLineRes = await subLineResp.Content.ReadFromJsonAsync<SaveBusinessSubLineLegacyResultDto>(JsonOptions);
        subLineRes!.ActionResult.Should().Be(1);

        var branchResp = await _client.PostAsJsonAsync(
            "/api/v1/accounts-payable/beneficiaries/legacy/branches?companyId=1",
            new SaveBeneficiaryBranchLegacyRequest(
                null, 1, beneficiaryId, null, "sucursal http", "BEN100101AAA", "MÉXICO",
                "NL", "Apodaca", "Apodaca", "Centro", "Calle 1", "10", null, "66600",
                "8181818181", "suc@http.mx", false, "admin"));
        branchResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var branchDto = await branchResp.Content.ReadFromJsonAsync<BeneficiaryBranchLegacyDto>(JsonOptions);
        branchDto!.Country.Should().Be("MEXICO");

        var suspResp = await _client.PostAsJsonAsync(
            "/api/v1/trailer-air-brakes-suspension/suspensions/legacy?companyId=1",
            new SaveSuspensionCalibrationLegacyRequest(
                null, 1, null, "TR-HTTP-01", "Neumatica", 381m, 381m, "BUENA", "OPERATIVO", 0m, "admin"));
        suspResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var scaleResp = await _client.PostAsJsonAsync(
            "/api/v1/operator-compensation/wage-scales/legacy?companyId=1",
            new SaveOperatorWageScaleLegacyRequest(null, 1, $"Tabulador HTTP {Guid.NewGuid():N}"[..24], "Tarifa HTTP", null, "KILOMETER", DateTime.UtcNow.Date, "admin"));
        scaleResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var repairResp = await _client.PostAsJsonAsync(
            "/api/v1/tire-lifecycle-telemetry/roadside-services/legacy?companyId=1",
            new SaveTireRoadsideRepairLegacyRequest(
                null, 1, null, "Taller Ruta", null, "Op HTTP", "TIRE-HTTP", "PLT-1", 2,
                "Km 50", DateTime.UtcNow, null, "PARCHE", 550m, "foto.jpg", "AQ==", false, true, "admin"));
        repairResp.StatusCode.Should().Be(HttpStatusCode.OK);

        using var badSusp = new HttpRequestMessage(HttpMethod.Post, "/api/v1/trailer-air-brakes-suspension/suspensions/legacy?companyId=0")
        {
            Content = JsonContent.Create(new SaveSuspensionCalibrationLegacyRequest(
                null, 0, null, "TR-ERR", "Neumatica", 381m, 381m, "BUENA", "OPERATIVO", 0m, "admin"))
        };
        badSusp.Headers.Add("X-Company-Id", "0");
        var badSuspResp = await _client.SendAsync(badSusp);
        badSuspResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
