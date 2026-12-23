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
public class SubLotD01102EndpointsTests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01102EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    [InlineData("/api/v1/treasury/accounts/legacy/external-cards/systems")]
    [InlineData("/api/v1/treasury/accounts/legacy/external-cards")]
    [InlineData("/api/v1/treasury/accounts/legacy/lowes-cards")]
    [InlineData("/api/v1/fleet-teams/legacy/abc-team/options")]
    [InlineData("/api/v1/fleet-teams/legacy/abc-team")]
    [InlineData("/api/v1/mobile-telephony/legacy/accessories")]
    [InlineData("/api/v1/mobile-telephony/legacy/carriers")]
    public async Task D01102_GetEndpoints_Should_EnforceStrictTenantId_AndReturn200WhenValid(string basePath)
    {
        using var badReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=0");
        badReq.Headers.Add("X-Company-Id", "0");
        (await _client.SendAsync(badReq)).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okReq = new HttpRequestMessage(HttpMethod.Get, $"{basePath}?companyId=1");
        okReq.Headers.Add("X-Company-Id", "1");
        (await _client.SendAsync(okReq)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task D01102_HttpRoundtrip_Should_PersistExternalCard_LowesCard_AndTelephonyAccessory()
    {
        var sysResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/external-cards/systems?companyId=1",
            new SaveExternalCardSystemLegacyRequest(0, 1, $"SYS{Guid.NewGuid():N}"[..8], "Sistema Peaje", true, "admin"));
        sysResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var sysDto = await sysResp.Content.ReadFromJsonAsync<ExternalCardSystemDto>(JsonOptions);

        var cardNum = $"{DateTime.UtcNow.Ticks % 1000000000L:D9}";
        var cardResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/external-cards?companyId=1",
            new SaveExternalCardLegacyRequest(0, 1, cardNum, DateTime.UtcNow.Date, sysDto!.Id, null, "PEAJE", null, "admin"));
        cardResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cardDto = await cardResp.Content.ReadFromJsonAsync<ExternalSystemCardLegacyDto>(JsonOptions);
        cardDto!.CardNumber.Should().Be(cardNum);

        var dupCardResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/external-cards?companyId=1",
            new SaveExternalCardLegacyRequest(0, 1, cardNum, DateTime.UtcNow.Date, sysDto.Id, null, "PEAJE", null, "admin"));
        dupCardResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var lowesResp = await _client.PostAsJsonAsync(
            "/api/v1/treasury/accounts/legacy/lowes-cards?companyId=1",
            new SaveLowesCardLegacyRequest(0, 1, $"LW-{cardNum}", DateTime.UtcNow.Date, null, "admin"));
        lowesResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var lowesDto = await lowesResp.Content.ReadFromJsonAsync<LowesCorporateCardLegacyDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/treasury/accounts/legacy/lowes-cards/{lowesDto!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);

        var accResp = await _client.PostAsJsonAsync(
            "/api/v1/mobile-telephony/legacy/accessories?companyId=1",
            new SaveMobileTelephonyAccessoryLegacyRequest(0, 1, "FUNDA", "OTTERBOX", $"SN-{cardNum}", "NUEVO", "PROTECTOR", 850m, "PROVEEDOR", DateTime.UtcNow.Date, null, null, null, "admin"));
        accResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var accDto = await accResp.Content.ReadFromJsonAsync<MobileTelephonyAccessoryDto>(JsonOptions);
        (await _client.DeleteAsync($"/api/v1/mobile-telephony/legacy/accessories/{accDto!.Id}?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
