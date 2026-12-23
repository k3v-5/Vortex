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
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01140EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01140EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Endpoints_UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anonClient = _factory.CreateClient();

        (await anonClient.GetAsync("/api/v1/workshop/calendar-appointments/month?year=2026&month=11&companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/workshop/interactive-checklist/1?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/fleet/units/order-cloning/cloned?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/commercial-agreements-pricing/collection-vs-payable-comparison?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/treasury/accounts/payment-complements-browser?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anonClient.GetAsync("/api/v1/billing/invoices/payment-complements-monitor?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task L722ToL727_HttpEndpoints_ShouldValidateAndPersistEndToEnd()
    {
        // L722: Citas Taller Calendario (400 en mes inválido -> 200 al crear y consultar)
        (await _client.GetAsync($"/api/v1/workshop/calendar-appointments/month?year=2026&month=99&companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var apptResp = await _client.PostAsJsonAsync("/api/v1/workshop/calendar-appointments",
            new SaveWorkshopCalendarAppointmentLegacyRequest(
                0, CompanyOne, 50, "TR-HTTP-140", 3, "Taller HTTP", DateTime.UtcNow.AddDays(2), 45000m, "Mantenimiento HTTP", "admin"));
        apptResp.StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/workshop/calendar-appointments?companyId={CompanyOne}&unitFilter=TR-HTTP-140")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L727: Completar Checklist Interactivo
        var tplResp = await _client.PostAsJsonAsync("/api/v1/workshop/checklist-designer/templates",
            new SaveDynamicChecklistTemplateLegacyRequest(0, CompanyOne, "Plantilla D01140", "HTTP", "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Luces OK\"}]", "admin"));
        tplResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var tpl = await tplResp.Content.ReadFromJsonAsync<DynamicChecklistTemplateItemLegacyDto>(JsonOptions);

        var draftResp = await _client.PostAsJsonAsync("/api/v1/workshop/interactive-checklist/draft",
            new SaveChecklistDraftProgressLegacyRequest(CompanyOne, tpl!.Id, "[{\"id\":\"1\",\"checked\":true}]", "admin"));
        draftResp.StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.GetAsync($"/api/v1/workshop/interactive-checklist/{tpl.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);

        var completeResp = await _client.PostAsJsonAsync("/api/v1/workshop/interactive-checklist/complete",
            new CompleteChecklistInteractiveLegacyRequest(
                CompanyOne, tpl.Id, "Checklist Completo HTTP", "[{\"id\":\"1\",\"type\":\"checkbox\",\"text\":\"Luces OK\",\"checked\":true}]", null, "admin"));
        completeResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L723: Clonación Pedido (seed rápido vía DbContext)
        int orderId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var order = new CustomerFreightOrder
            {
                CompanyId = CompanyOne,
                Folio = $"PED-HTTP-{Random.Shared.Next(1000, 9999)}",
                BookingReference = "BK-SEED",
                CustomerId = 1,
                CustomerName = "CLIENTE HTTP",
                ScheduledLoadingDateUtc = DateTime.UtcNow.AddDays(1),
                EstimatedDeliveryDateUtc = DateTime.UtcNow.AddDays(3),
                ContainerNumber = "CONT-SEED",
                FreightRateAmount = 9500m,
                TotalAmount = 10640m,
                CreatedBy = "seed",
                Products = new List<FreightOrderItemProduct>()
            };
            db.CustomerFreightOrders.Add(order);
            await db.SaveChangesAsync();
            orderId = order.Id;
        }

        (await _client.GetAsync($"/api/v1/fleet/units/order-cloning/{orderId}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var batchResp = await _client.PostAsJsonAsync("/api/v1/fleet/units/order-cloning/batch",
            new BatchCloneFreightOrderLegacyRequest(CompanyOne, orderId, 1, "BK-CLONE-HTTP", "CNT", null, "admin"));
        batchResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var clones = await batchResp.Content.ReadFromJsonAsync<List<ClonedFreightOrderRowLegacyDto>>(JsonOptions);

        var badUpdate = await _client.PutAsJsonAsync("/api/v1/fleet/units/order-cloning/cloned",
            new UpdateClonedOrderBookingContainerLegacyRequest(CompanyOne, clones![0].Id, "", "CNT-1", "admin"));
        badUpdate.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L724, L725, L726: Consultas autenticadas y validaciones 400
        (await _client.GetAsync($"/api/v1/commercial-agreements-pricing/collection-vs-payable-comparison?companyId={CompanyOne}&intervalDays=0")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.GetAsync($"/api/v1/commercial-agreements-pricing/collection-vs-payable-comparison?companyId={CompanyOne}&intervalDays=10")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/treasury/accounts/payment-complements-browser?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/billing/invoices/payment-complements-monitor?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/billing/invoices/payment-complements-monitor/pending-sat-checks?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
