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
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01103EndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01103EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    [InlineData("/api/v1/reefer-cold-chain/legacy/subtype-classes")]
    [InlineData("/api/v1/reefer-cold-chain/legacy/subtypes")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/petty-cash-layout/templates")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/petty-cash-layout/bank-accounts")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/petty-cash-layout/items")]
    [InlineData("/api/v1/direct-deposit-reimbursements/legacy/petty-cash-layout/history")]
    [InlineData("/api/v1/treasury-reconciliation/legacy/treasury-layout/selection")]
    [InlineData("/api/v1/treasury-reconciliation/legacy/treasury-layout/bank-accounts")]
    [InlineData("/api/v1/treasury-reconciliation/legacy/treasury-layout/business-units")]
    [InlineData("/api/v1/treasury-reconciliation/legacy/treasury-layout/export")]
    public async Task D01103_GetEndpoints_Should_EnforceStrictTenantId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01103_HttpRoundtrip_Should_PersistTelephonyAndReeferCatalogs_AndValidatePayloads()
    {
        // Reject future purchase date on mobile telephony device
        var badDeviceResp = await _client.PostAsJsonAsync(
            "/api/v1/mobile-telephony/legacy/devices?companyId=1",
            new SaveMobileTelephonyDeviceLegacyRequest(
                0, 1, "HONOR", "X8B", "861122334455667", "SN-10", "128GB", false,
                "SNAPDRAGON", "50MP", "108MP", 6500m, DateTime.UtcNow.AddDays(5), "PROV",
                "DISPONIBLE", "SMARTPHONE", "Android 14", 100, "", false, null, "admin"));
        badDeviceResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // Save corporate account & plan via HTTP
        var accResp = await _client.PostAsJsonAsync(
            "/api/v1/mobile-telephony/legacy/corporate-accounts?companyId=1",
            new SaveMobileTelephonyCorporateAccountLegacyRequest(
                0, 1, $"CTA-HTTP-{Guid.NewGuid():N}".Substring(0, 14), "cuenta corporativa http",
                true, "telcel", 40000m, "activo", null, "admin"));
        accResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var accountDto = await accResp.Content.ReadFromJsonAsync<MobileTelephonyCorporateAccountDto>(JsonOptions);
        accountDto.Should().NotBeNull();

        var getAccResp = await _client.GetAsync($"/api/v1/mobile-telephony/legacy/corporate-accounts/{accountDto!.Id}?companyId=1");
        getAccResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // Save unit subtype class & refrigerated subtype via HTTP
        var clsResp = await _client.PostAsJsonAsync(
            "/api/v1/reefer-cold-chain/legacy/subtype-classes?companyId=1",
            new SaveFleetUnitSubTypeClassLegacyRequest(0, 1, $"CLASE-HTTP-{Guid.NewGuid():N}".Substring(0, 15), "activo", "admin"));
        clsResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var clsDto = await clsResp.Content.ReadFromJsonAsync<FleetUnitSubTypeClassLegacyDto>(JsonOptions);

        var subResp = await _client.PostAsJsonAsync(
            "/api/v1/reefer-cold-chain/legacy/subtypes?companyId=1",
            new SaveReeferUnitSubTypeLegacyRequest(0, 1, $"REEFER-HTTP-{Guid.NewGuid():N}".Substring(0, 16), 28000, clsDto!.Id, true, true, "activo", "admin"));
        subResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // Validate cheque method requires check number at API validator level
        var badCheckResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury-reconciliation/legacy/treasury-layout/save-references?companyId=1",
            new SaveTreasuryDepositReferencesLegacyRequest(
                1, 1, new List<SaveTreasuryDepositReferenceItemRequest>
                {
                    new(1, "REF-CHK", "02", null, null, DateTime.UtcNow, DateTime.UtcNow)
                }, false, "admin"));
        badCheckResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
