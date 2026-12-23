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
public class SubLotD01114EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01114EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Http_D01114_VacationFuelAndManeuvers_ShouldEnforceBusinessRulesAndTenantIsolation()
    {
        int empId;
        int vacPeriodId;
        long warehouseId;
        var payDate = new DateTime(2028, 3, 5);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var emp = new Employee(0, CompanyOne, $"E{Guid.NewGuid():N}"[..10], "Ana", null, "Solis", null, "SOA910101AA1", "SOA910101MDFRN01", "ADMIN", "ana@vortex.mx", "5500001111");
            db.Employees.Add(emp);
            await db.SaveChangesAsync();
            empId = emp.Id;
            db.EmployeeEmployments.Add(new EmployeeEmployment(emp.Id, new DateTime(2021, 1, 1), "RH", "ADMIN", "INDETERMINADO", "DIURNA", "SEMANAL", 900m, 27000m, 6300m, 0m, "BBVA", "11", "11"));

            var vp = new VacationFiscalPeriodCatalog { CompanyId = CompanyOne, StartYear = 2028, EndYear = 2029, PeriodLabel = "2028-2029" };
            db.VacationFiscalPeriodCatalogs.Add(vp);
            await db.SaveChangesAsync();
            vacPeriodId = vp.Id;
            db.EmployeeVacationPeriodBalances.Add(new EmployeeVacationPeriodBalance { CompanyId = CompanyOne, EmployeeId = emp.Id, VacationPeriodId = vp.Id, EntitledDays = 14, RemainingBalanceDays = 8m });

            var pp = new PayrollCompanyPeriodLegacyRecord { CompanyId = CompanyOne, Periodo = "SEM-2028-09", TipoPeriodoNombre = "SEMANAL", FechaInicio = new DateTime(2028, 3, 1), FechaFin = new DateTime(2028, 3, 7), FechaPago = payDate };
            db.PayrollCompanyPeriodLegacyRecords.Add(pp);
            var wh = new WarehouseStore { CompanyId = CompanyOne, Code = $"WH-{Guid.NewGuid():N}"[..10], Name = "Almacen Diesel D01114", IsActive = true };
            db.WarehouseStores.Add(wh);
            await db.SaveChangesAsync();
            warehouseId = wh.Id;
            db.PayrollCompanyPeriodConfigRecords.Add(new PayrollCompanyPeriodConfigRecord { CompanyId = CompanyOne, CompanyPeriodId = pp.Id, PeriodicidadPago = "SEMANAL" });
            await db.SaveChangesAsync();
        }

        var vacOk = await _client.PostAsJsonAsync("/api/v1/employee-vacations/legacy/non-taken/save", new SaveVacationNonTakenPayrollRequest(
            CompanyOne, empId, vacPeriodId, payDate, 3, 0m, "HTTP Non-Taken"));
        vacOk.StatusCode.Should().Be(HttpStatusCode.OK);
        var vacDto = await vacOk.Content.ReadFromJsonAsync<VacationNonTakenPayrollSettlementDto>(JsonOptions);
        vacDto!.BasePayAmount.Should().Be(2700m);

        var delVac = await _client.DeleteAsync($"/api/v1/employee-vacations/legacy/non-taken/{vacDto.Id}?companyId={CompanyOne}");
        delVac.StatusCode.Should().Be(HttpStatusCode.OK);

        var lookups = await _client.GetAsync($"/api/v1/fuel-and-diesel/legacy/lookups?companyId={CompanyOne}");
        lookups.StatusCode.Should().Be(HttpStatusCode.OK);

        var saveDiesel = await _client.PostAsJsonAsync("/api/v1/fuel-and-diesel/legacy/vouchers", new SaveFuelVoucherLegacyRequest(
            0, CompanyOne, null, "COMPLETO", null, null, "OA-HTTP-1", null, "ECO-HTTP", null, empId, "Ana Solis", null, null,
            DateTime.UtcNow, true, false, false, "HTTP diesel", null, warehouseId, 200m, 23m, 16m, 0.50m, 100m, 700m, 0m, 0m, true,
            null, null, 0m, 0m, null, 0m, 0m, false, 0m, 0m, true, false));
        saveDiesel.StatusCode.Should().Be(HttpStatusCode.OK);
        var dieselDto = await saveDiesel.Content.ReadFromJsonAsync<FuelVoucherDetailDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/fuel-and-diesel/legacy/vouchers/{dieselDto!.Id}/retransmit?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/v1/fuel-and-diesel/legacy/vouchers/{dieselDto.Id}?companyId={CompanyTwo}")).StatusCode.Should().Be(HttpStatusCode.NotFound);

        var saveExt = await _client.PostAsJsonAsync("/api/v1/fuel-diesel/legacy/external-vouchers", new SaveExternalFuelVoucherLegacyRequest(
            0, CompanyOne, null, 55, "Permisionario HTTP", null, "EXT-HTTP", "PL-HTTP", "Operador HTTP",
            null, null, null, null, null, DateTime.UtcNow, false, false, 15, null, 120m, 22m, 300m, 0m, 0m, null, null, 0m, 0m, null, "Ext"));
        saveExt.StatusCode.Should().Be(HttpStatusCode.OK);
        var extDto = await saveExt.Content.ReadFromJsonAsync<FuelVoucherDetailDto>(JsonOptions);
        (await _client.PostAsync($"/api/v1/fuel-diesel/legacy/external-vouchers/{extDto!.Id}/authorize?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/fuel-diesel/legacy/external-vouchers/{extDto.Id}/authorize?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Conflict);

        var saveCont = await _client.PostAsJsonAsync("/api/v1/extraordinary-expenses/legacy/container-maneuver-vouchers", new SaveYardContainerManeuverVoucherRequest(
            0, CompanyOne, null, null, empId, "BKG-HTTP", "TGHU1112223", "S01", null, DateTime.UtcNow, 15, "Maniobras HTTP", null, "HTTP test"));
        saveCont.StatusCode.Should().Be(HttpStatusCode.OK);
        var contDto = await saveCont.Content.ReadFromJsonAsync<YardContainerManeuverVoucherDto>(JsonOptions);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            db.YardContainerManeuverInvoiceLinks.Add(new YardContainerManeuverInvoiceLink
            {
                CompanyId = CompanyOne, YardContainerManeuverVoucherId = contDto!.Id, InvoiceFolio = "F-HTTP", MatchedAmount = 500m
            });
            await db.SaveChangesAsync();
        }
        (await _client.DeleteAsync($"/api/v1/extraordinary-expenses/legacy/container-maneuver-vouchers/{contDto!.Id}?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}
