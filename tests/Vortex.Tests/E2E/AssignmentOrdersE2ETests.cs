using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Vortex.Application.Features.AssignmentOrders.DTOs;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Identity.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.E2E;

[Collection("ApiIntegrationTests")]
public class AssignmentOrdersE2ETests : IAsyncLifetime
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AssignmentOrdersE2ETests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        var loginRequest = new LoginRequestDto
        {
            Username = "admin",
            Password = "VortexDev2026!",
            CompanyId = 1
        };

        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authResult = await response.Content.ReadFromJsonAsync<AuthTokenResponseDto>(JsonOptions);
        authResult.Should().NotBeNull();
        authResult!.AccessToken.Should().NotBeNullOrWhiteSpace();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResult.AccessToken);
        _client.DefaultRequestHeaders.Add("X-Company-Id", "1");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task HealthCheck_Returns200_Healthy()
    {

        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Healthy");
    }

    [Fact]
    public async Task ModularLookups_ReturnsAvailableLookups_IncludingFleetLookups()
    {

        var response = await _client.GetAsync("/api/v1/lookups");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var keys = await response.Content.ReadFromJsonAsync<List<string>>(JsonOptions);
        keys.Should().NotBeNull();
        keys.Should().Contain("unidades-tracto");
        keys.Should().Contain("operadores");
        keys.Should().Contain("sublineas-negocio");
    }

    [Fact]
    public async Task ModularBrowsers_ReturnsAvailableBrowsers_AndMetadata()
    {

        var listResponse = await _client.GetAsync("/api/v1/browsers");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var keys = await listResponse.Content.ReadFromJsonAsync<List<string>>(JsonOptions);
        keys.Should().NotBeNull();
        keys.Should().Contain("ordenes-asignacion");

        var metaResponse = await _client.GetAsync("/api/v1/browsers/ordenes-asignacion/metadata");
        metaResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var metadata = await metaResponse.Content.ReadFromJsonAsync<BrowserMetadataDto>(JsonOptions);
        metadata.Should().NotBeNull();
        metadata!.Title.Should().Be("Órdenes de Asignación y Despacho");
        metadata.Columns.Should().Contain(c => c.Field == "Folio");
        metadata.Columns.Should().Contain(c => c.Field == "TractorEconomic");
        metadata.Columns.Should().Contain(c => c.Field == "DriverName");
    }

    [Fact]
    public async Task AssignmentOrders_FullLifecycleE2E()
    {

        var initialListResponse = await _client.GetAsync("/api/v1/assignment-orders?companyId=1");
        initialListResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var initialOrders = await initialListResponse.Content.ReadFromJsonAsync<List<AssignmentOrderSummaryDto>>(JsonOptions);
        initialOrders.Should().NotBeNull();
        initialOrders!.Count.Should().BeGreaterThan(0, "DataSeederService debe haber sembrado datos dummy al iniciar.");
        initialOrders.Should().Contain(o => o.Folio == "OA-2026-0001");

        var newOrderRequest = new CreateAssignmentOrderRequest
        {
            CompanyId = 1,
            Serie = "OA",
            Folio = $"OA-E2E-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            TripType = "SENCILLO",
            Origin = "Monterrey, N.L.",
            Destination = "Nuevo Laredo, Tamps.",
            UnitId = 1, 
            DriverId = 1, 
            Trailer1Number = "R-501",
            ScheduledDepartureUtc = DateTime.UtcNow.AddHours(2),
            ScheduledArrivalUtc = DateTime.UtcNow.AddHours(10),
            CartaPorteFolio = "CP-E2E-8822"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/assignment-orders", newOrderRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdId = await createResponse.Content.ReadFromJsonAsync<int>(JsonOptions);
        createdId.Should().BeGreaterThan(0);

        var getResponse = await _client.GetAsync($"/api/v1/assignment-orders/{createdId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var orderDetails = await getResponse.Content.ReadFromJsonAsync<AssignmentOrderDetailsDto>(JsonOptions);
        orderDetails.Should().NotBeNull();
        orderDetails!.Id.Should().Be(createdId);
        orderDetails.Folio.Should().Be(newOrderRequest.Folio);
        orderDetails.UnitEconomicNumber.Should().Be("T-101");
        orderDetails.DriverFullName.Should().Be("Juan Carlos Pérez Morales");
        orderDetails.Trailer1Number.Should().Be("R-501");
        orderDetails.CartaPorteFolio.Should().Be("CP-E2E-8822");
        orderDetails.Status.Should().Be("PROGRAMADO");

        var updateStatusRequest = new UpdateAssignmentOrderStatusRequest
        {
            NewStatus = "EN_RUTA",
            Reason = "Salida autorizada desde patio de maniobras"
        };
        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/assignment-orders/{createdId}/status", updateStatusRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var verifyResponse = await _client.GetAsync($"/api/v1/assignment-orders/{createdId}");
        var updatedDetails = await verifyResponse.Content.ReadFromJsonAsync<AssignmentOrderDetailsDto>(JsonOptions);
        updatedDetails.Should().NotBeNull();
        updatedDetails!.Status.Should().Be("EN_RUTA");
        updatedDetails.UpdatedBy.Should().Be("admin");

        var invalidRequest = new CreateAssignmentOrderRequest
        {
            CompanyId = 0, 
            Folio = "",    
            TripType = "BARCO" 
        };
        var badResponse = await _client.PostAsJsonAsync("/api/v1/assignment-orders", invalidRequest);
        badResponse.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Navigation_WithoutToken_Returns401Unauthorized()
    {
        var unauthenticatedClient = _factory.CreateClient();
        var response = await unauthenticatedClient.GetAsync("/api/v1/navigation/user-menu");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Navigation_WithToken_Returns200AndValidMenu()
    {
        var response = await _client.GetAsync("/api/v1/navigation/user-menu");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task AuthMe_WithToken_Returns200AndCurrentContext()
    {
        var response = await _client.GetAsync("/api/v1/auth/me");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var context = await response.Content.ReadFromJsonAsync<CurrentUserContextDto>(JsonOptions);
        context.Should().NotBeNull();
        context!.User.Username.Should().Be("admin");
        context.User.IsSuperAdmin.Should().BeTrue();
    }
}
