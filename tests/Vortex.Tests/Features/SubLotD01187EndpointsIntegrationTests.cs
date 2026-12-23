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
public class SubLotD01187EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01187EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync("/api/v1/fleet-maintenance/legacy/task-scheduling?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/fleet-maintenance/legacy/preventive-calendar?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/collections/legacy/dynamic-forecast?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/collections/legacy/scheduled-projection?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/accounts-payable/legacy/payment-forecast?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync("/api/v1/third-party-carriers/legacy/fleet-owners?companyId=1")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01187Screens()
    {
        var today = DateTime.UtcNow.Date;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var plan = new PreventiveMaintenancePlan { CompanyId = CompanyOne, PlanCode = "PM-187", PlanTitle = "Servicio 187", IsActive = true, CreatedBy = "seed" };
            db.PreventiveMaintenancePlans.Add(plan);
            await db.SaveChangesAsync();

            db.PreventivePlanTasks.Add(new PreventivePlanTask { CompanyId = CompanyOne, PlanId = plan.Id, SystemId = 1, TaskCode = "T-187", TaskName = "Revisar Frenos", DisplaySequence = 1, CreatedBy = "seed" });
            db.PreventiveWorkshopAppointments.Add(new PreventiveWorkshopAppointment { CompanyId = CompanyOne, AppointmentFolio = "C-187", VehicleId = 90, EconomicNumber = "E-187", PlanId = plan.Id, ScheduledStartUtc = today.AddHours(8), ScheduledEndUtc = today.AddHours(10), AppointmentStatus = "CONFIRMED" });
            db.AccountsReceivableInvoices.Add(new AccountsReceivableInvoice { CompanyId = CompanyOne, CustomerId = 90, CustomerName = "Cliente 187", InvoiceFolio = "AR-187", IssuedAtUtc = today.AddDays(-5), DueDateUtc = today.AddDays(4), TotalAmount = 3000m, OutstandingBalance = 3000m, CreatedBy = "seed" });
            db.VendorInvoices.Add(new VendorInvoice { CompanyId = CompanyOne, VendorId = 910, VendorRfc = "P187010101AAA", VendorLegalName = "Proveedor 187", Series = "P", Folio = "187", Uuid = Guid.NewGuid().ToString(), IssueDateUtc = today, DueDateUtc = today.AddDays(10), Currency = "MXN", TotalAmount = 4200m, CurrentBalance = 4200m });
            await db.SaveChangesAsync();
        }

        // L1004 & L1006
        var tasks = await _client.GetFromJsonAsync<PreventiveTaskScheduleItemLegacyDto[]>(
            "/api/v1/fleet-maintenance/legacy/task-scheduling?companyId=1", JsonOptions);
        tasks!.Should().Contain(t => t.TaskCode == "T-187");

        var cal = await _client.GetFromJsonAsync<PreventiveCalendarMonthResultLegacyDto>(
            $"/api/v1/fleet-maintenance/legacy/preventive-calendar?companyId=1&year={today.Year}&month={today.Month}", JsonOptions);
        cal!.MonthMarkers.Should().Contain(m => m.AppointmentFolio == "C-187" && m.RowColorHex == "#FFF68F");

        // L1005 & L1007
        var dyn = await _client.GetFromJsonAsync<DynamicCollectionForecastResultLegacyDto>(
            "/api/v1/collections/legacy/dynamic-forecast?companyId=1&intervalDays=7&showDetail=true", JsonOptions);
        dyn!.GrandTotal.Should().BeGreaterOrEqualTo(3000m);

        var proj = await _client.GetFromJsonAsync<ScheduledCollectionProjectionResultLegacyDto>(
            "/api/v1/collections/legacy/scheduled-projection?companyId=1&timeInterval=MES", JsonOptions);
        proj!.Rows.Should().Contain(r => r.CustomerName == "Cliente 187");

        // L1008
        var payFc = await _client.GetFromJsonAsync<VendorPaymentForecastResultLegacyDto>(
            "/api/v1/accounts-payable/legacy/payment-forecast?companyId=1&includeDetail=true", JsonOptions);
        payFc!.Rows.Should().Contain(r => r.VendorLegalName == "Proveedor 187");

        // L1009 (existing route)
        (await _client.GetAsync("/api/v1/third-party-carriers/legacy/fleet-owners?companyId=1")).StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
