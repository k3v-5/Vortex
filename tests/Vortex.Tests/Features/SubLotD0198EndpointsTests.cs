using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD0198EndpointsTests : IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private readonly WebApplicationFactory<Program> _factory;
    private HttpClient _client = null!;

    public SubLotD0198EndpointsTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    public async Task InitializeAsync()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
            await seeder.SeedAsync();
        }

        _client = _factory.CreateClient();
        var login = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = 1
        });
        login.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await login.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        auth.Should().NotBeNull();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Theory]
    [InlineData("/api/v1/billing-cfdi/document-series/legacy")]
    [InlineData("/api/v1/workshop-external-services/legacy/service-types")]
    [InlineData("/api/v1/security/legacy/siniestro-detalle")]
    [InlineData("/api/v1/cargo-insurance/legacy/reclamaciones")]
    [InlineData("/api/v1/inventory/warehouse-parts/legacy/solicitud-almacen")]
    [InlineData("/api/v1/severance-settlements/legacy/solicitud-baja")]
    public async Task SubLotD0198_Endpoints_Return400WhenCompanyIdMissingOrZero_And200WhenValidTenant(string route)
    {
        using var badRequest = new HttpRequestMessage(HttpMethod.Get, $"{route}?companyId=0");
        badRequest.Headers.Add("X-Company-Id", "0");
        var badResponse = await _client.SendAsync(badRequest);
        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var okRequest = new HttpRequestMessage(HttpMethod.Get, $"{route}?companyId=1");
        okRequest.Headers.Add("X-Company-Id", "1");
        var okResponse = await _client.SendAsync(okRequest);
        okResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
