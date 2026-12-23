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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01113EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01113EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            if (!await db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == CompanyTwo))
            {
                db.Companies.Add(new Company(CompanyTwo, "Empresa 2 SA de CV", "Empresa 2", "EMP020202BBB", "EMP2"));
                await db.SaveChangesAsync();
            }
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
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Http_UsoCfdiAndExpenseAndUserGovernance_ShouldRoundTripAndEnforceConflicts()
    {
        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var cfdiResp = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/legacy/uso-cfdi", new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, $"U{tag}", "Uso CFDI HTTP Test", true, true, new DateTime(2024, 1, 1), null));
        cfdiResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var cfdi = await cfdiResp.Content.ReadFromJsonAsync<SatCfdiUseLegacyDto>(JsonOptions);

        var dupCfdi = await _client.PostAsJsonAsync("/api/v1/billing-cfdi/legacy/uso-cfdi", new SaveSatCfdiUseLegacyRequest(
            0, CompanyOne, $"U{tag}", "Dup", true, false, null, null));
        dupCfdi.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var crossGet = await _client.GetAsync($"/api/v1/billing-cfdi/legacy/uso-cfdi/{cfdi!.Id}?companyId={CompanyTwo}");
        crossGet.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var userPayload = new SaveUserLegacyV2Request(
            0, CompanyOne, $"u{tag}", "StrongPass1!", "Usuario D01113", $"u{tag}@vortex.mx", null, "OPERADOR", "", 1, null,
            100m, 2000m, 100m, 5000m, false, false, true, false, "", null, null, null, "555000", "10", "555111", 1, 0, false, "obs", false,
            new UserOperationalFlagsPayload(false, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false),
            new UserFinanceFlagsPayload(true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, true, false, false),
            new UserBillingAutoReportPayload(false, false, false, false, false, false, false, true, false, true, false, false, false, "r@vortex.mx", "", ""));

        var userResp = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/users/v2", userPayload);
        userResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var createdUser = await userResp.Content.ReadFromJsonAsync<UserLegacyV2DetailDto>(JsonOptions);
        createdUser!.Username.Should().Be($"u{tag}");

        var expResp = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/user-expenses/link", new SaveUserExpenseComplementRequest(
            0, CompanyOne, createdUser.UserId, 99, "Peajes", true, "admin", 50m, 1500m));
        expResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var alertOk = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/users/alerts", new SaveUserAlertSettingRequest(
            CompanyOne, createdUser.UserId, 7, "ALT7", "Alerta Vigencia", true, 5));
        alertOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var notifOk = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/users/notifications", new SaveUserNotificationChannelRequest(
            CompanyOne, createdUser.UserId, 2, "EMAIL", "Aviso Email", true));
        notifOk.StatusCode.Should().Be(HttpStatusCode.OK);

        var autoRep = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/users/auto-reports", new AddUserAutoReportSubscriptionRequest(
            CompanyOne, createdUser.UserId, 3, "Reporte Diario", "r@vortex.mx"));
        autoRep.StatusCode.Should().Be(HttpStatusCode.OK);
        var autoRepList = await _client.GetFromJsonAsync<List<UserAutoReportSubscriptionDto>>($"/api/v1/system-administration/legacy/users/{createdUser.UserId}/auto-reports?companyId={CompanyOne}", JsonOptions);
        autoRepList!.Should().ContainSingle(x => x.AutoReportId == 3);
    }

    [Fact]
    public async Task Http_DistributorUsersAndVacations_ShouldRoundTripAndEnforceConflicts()
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        int dist1Id, dist2Id, empId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var d1 = new DistributionCenter { CompanyId = CompanyOne, Code = $"D1{suffix}", CommercialName = $"Dist Uno {suffix}", LegalName = "D1 SA", TaxId = "XAXX010101000" };
            var d2 = new DistributionCenter { CompanyId = CompanyOne, Code = $"D2{suffix}", CommercialName = $"Dist Dos {suffix}", LegalName = "D2 SA", TaxId = "XAXX010101001" };
            db.DistributionCenters.AddRange(d1, d2);
            var emp = new Employee(0, CompanyOne, $"E{suffix}", "Laura", null, "Mendez", null, "MEL850101AA1", "MEL850101HDFRRL01", "OPERADOR", $"e{suffix}@vortex.mx", "5511223344");
            db.Employees.Add(emp);
            await db.SaveChangesAsync();
            db.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, new DateTime(2020, 1, 1), "OPS", "OPERADOR", "INDETERMINADO", "DIURNA", "SEMANAL", 700m, 21000m, 4900m, 2.5m, "BBVA", "111", "111"));
            await db.SaveChangesAsync();
            dist1Id = d1.Id;
            dist2Id = d2.Id;
            empId = emp.Id;
        }

        var d1Save = await _client.PostAsJsonAsync("/api/v1/distribution-network/legacy/distributor-users", new SaveDistributorPortalCredentialRequest(
            CompanyOne, dist1Id, $"portal_{suffix}", "DistPass123!", true));
        d1Save.StatusCode.Should().Be(HttpStatusCode.OK);

        var d2Dup = await _client.PostAsJsonAsync("/api/v1/distribution-network/legacy/distributor-users", new SaveDistributorPortalCredentialRequest(
            CompanyOne, dist2Id, $"portal_{suffix}", "DistPass123!", true));
        d2Dup.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var startYr = 2040 + Math.Abs(suffix.GetHashCode()) % 40;
        var pSave = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/periods", new SaveVacationPeriodCatalogRequest(0, CompanyOne, startYr, startYr + 1));
        pSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var period = await pSave.Content.ReadFromJsonAsync<VacationPeriodCatalogDto>(JsonOptions);

        var balSave = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/employees/period-balance", new SaveEmployeeVacationPeriodBalanceRequest(
            CompanyOne, empId, period!.Id, 5, 20, 0, 20, 3500m, 10m));
        balSave.StatusCode.Should().Be(HttpStatusCode.OK);

        var vacSave = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/incidents/save", new SaveEmployeeVacationIncidentRequest(
            CompanyOne, empId, period.Id, new DateTime(2027, 3, 1), new DateTime(2027, 3, 2), new DateTime(2027, 3, 3), true, "Viaje familiar"));
        vacSave.StatusCode.Should().Be(HttpStatusCode.OK);
        var report = await vacSave.Content.ReadFromJsonAsync<EmployeeVacationIncidentReportDto>(JsonOptions);
        report!.Days.Should().HaveCount(2);

        var vacOverlap = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/incidents/save", new SaveEmployeeVacationIncidentRequest(
            CompanyOne, empId, period.Id, new DateTime(2027, 3, 2), new DateTime(2027, 3, 4), new DateTime(2027, 3, 5), false, "Traslape"));
        vacOverlap.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var deauth = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/incidents/deauthorize", new DeauthorizeVacationIncidentRequest(
            CompanyOne, report.VacationRequestId, "JEFE", "Ajuste calendario"));
        deauth.StatusCode.Should().Be(HttpStatusCode.OK);
        var deauthReport = await deauth.Content.ReadFromJsonAsync<EmployeeVacationIncidentReportDto>(JsonOptions);
        deauthReport!.Days.Should().OnlyContain(d => d.Status == "DESAUTORIZADA");
    }
}
