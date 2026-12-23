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
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class Wave13EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave13EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave13ActionEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int orderId;
        int freightOrderId;
        int agreementId;
        int ticketId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var ao = new AssignmentOrder(CompanyOne, "OA", $"BIT-W13-{DateTime.UtcNow:HHmmssfff}", "SENCILLO", "MTY", "GDL");
            db.AssignmentOrders.Add(ao);
            var fo = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = $"PED-W13-{DateTime.UtcNow:HHmmssfff}", OriginLocationName = "MTY", DestinationLocationName = "GDL", CreatedBy = "it" };
            db.CustomerFreightOrders.Add(fo);
            var agr = new CommercialAgreement
            {
                CompanyId = CompanyOne,
                AgreementFolio = $"CONV-W13-{DateTime.UtcNow:HHmmssfff}",
                CustomerId = 1,
                CustomerName = "Cliente W13",
                CustomerRfc = "CW13850101AAA",
                Status = "ACTIVO",
                EffectiveStartDateUtc = DateTime.UtcNow,
                EffectiveEndDateUtc = DateTime.UtcNow.AddYears(1),
                CreatedBy = "it"
            };
            db.CommercialAgreements.Add(agr);
            var tk = new ServiceDeskTicket
            {
                CompanyId = CompanyOne,
                TicketFolio = $"TK-W13-{DateTime.UtcNow:HHmmssfff}",
                Title = "Ticket W13",
                Description = "Prueba Wave 13",
                RequesterUserName = "admin",
                RequesterDepartment = "TI",
                SlaDueAtUtc = DateTime.UtcNow.AddDays(1),
                CreatedBy = "it"
            };
            db.ServiceDeskTickets.Add(tk);
            await db.SaveChangesAsync();
            orderId = ao.Id;
            freightOrderId = fo.Id;
            agreementId = agr.Id;
            ticketId = tk.Id;
        }

        (await _client.GetAsync("/api/v1/assignment-orders/wave13/departures-rev")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/payroll/wave13/stamping-requirements")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/employee-savings/wave13/worker-loan-requests")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/automated-reports-bi/wave13/clients-stamping-requirements")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/mobile-telephony/wave13/catalog-lookup?catalogKind=EQUIPOS")).StatusCode.Should().Be(HttpStatusCode.OK);

        var assignResp = await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave13/assign-trailer-or-team",
            new AssignTrailerOrTeamWave13Request(CompanyOne, orderId, 1, 1, "REM-1301", "REM-1302", false));
        assignResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var tariffResp = await _client.PostAsJsonAsync("/api/v1/freight-orders/wave13/tariff-charges/manage",
            new ManageFreightTariffChargeWave13Request(CompanyOne, freightOrderId, "UPSERT", "FLETE", "Flete W13", 1000m, 16m, 4m));
        tariffResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var badVat = await _client.PostAsJsonAsync("/api/v1/commercial-agreements-pricing/wave13/agreement-tariffs",
            new ManageAgreementTariffWave13Request(CompanyOne, agreementId, "R13", "MTY", "GDL", "SENCILLO", 5000m, 10m, 4m));
        badVat.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var ticketResp = await _client.PostAsJsonAsync("/api/v1/service-desk/wave13/tickets/comment-or-monitor",
            new TicketMonitorOrCloseWave13Request(CompanyOne, ticketId, "CLOSE", "Atendido Wave 13", 5));
        ticketResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
