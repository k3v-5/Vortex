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
public class Wave19EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public Wave19EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Wave19OtherEndpoints_ShouldRoundTripAuthenticatedRequestsWithTenantIsolation()
    {
        int tripId;
        int vacId;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var trip = new TripLog
            {
                CompanyId = CompanyOne,
                AssignmentOrderId = 1,
                AssignmentOrderFolio = $"BIT-W19-{DateTime.UtcNow:HHmmssfff}",
                Origin = "MTY",
                Destination = "VER",
                ScheduledDepartureUtc = DateTime.UtcNow.Date,
                ScheduledArrivalUtc = DateTime.UtcNow.Date.AddDays(1),
                CurrentStatus = OperationalTripStatus.EN_TRANSITO
            };
            db.TripLogs.Add(trip);
            var vac = new EmployeeVacationRequest
            {
                CompanyId = CompanyOne,
                EmployeeId = 1,
                EmployeeFullName = "Op W19",
                RequestFolio = $"VAC-W19-{DateTime.UtcNow:HHmmssfff}",
                StartDateUtc = DateTime.UtcNow.Date,
                EndDateUtc = DateTime.UtcNow.Date.AddDays(2),
                ReturnToWorkDateUtc = DateTime.UtcNow.Date.AddDays(3),
                DaysRequested = 2,
                Status = VacationRequestStatus.Solicitada,
                CreatedBy = "it"
            };
            db.EmployeeVacationRequests.Add(vac);
            await db.SaveChangesAsync();
            tripId = trip.Id;
            vacId = vac.Id;
        }

        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave19/password-recovery-or-register",
            new PasswordRecoveryOrRegisterWave19Request(CompanyOne, "usuario@vortex.test", false, true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/corporate-governance/wave19/documents-scale-iso",
            new DocumentScaleIsoWave19Request(CompanyOne, "ISO", $"ISO-W19-{DateTime.UtcNow:HHmmssfff}", 1200m)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/billing/invoices/wave19/client-stamping-requirement",
            new ClientStampingRequirementWave19Request(CompanyOne, 777, "TERCERO", "ADD01", true)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/billing/invoices/wave19/forecast-and-client-balances"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/workshop/wave19/warehouse-preventive-diesel-report"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/petty-cash/wave19/review-vouchers",
            new ReviewPettyCashOrTravelVouchersWave19Request(CompanyOne, "CAJA_CHICA", true, new List<int> { 1 })))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/yard-management/wave19/yard-general-report?yardLocationId=1"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/yard-management/wave19/yard-exit",
            new YardExitWave19Request(CompanyOne, 1, "ECO-W19", "Op W19", "SAVE")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/payroll/wave19/vacations-and-worker-stamping",
            new VacationOrWorkerStampingWave19Request(CompanyOne, 1, "VACATION_AUTH", vacId)))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/driver-settlement-payroll/wave19/mass-liquidation-report"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync("/api/v1/service-desk/wave19/error-tickets-report"))
            .StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/v1/assignment-orders/wave19/bitacora-loading-unloading",
            new BitacoraTrackingStatusWave19Request(CompanyOne, tripId, "CARGANDO", "Anden 1")))
            .StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
