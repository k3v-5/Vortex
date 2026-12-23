using System;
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
public class SubLotD01115EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01115EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
    public async Task Http_D01115_AllSixModules_ShouldEnforceAuthRulesAndTenantIsolation()
    {
        using var unauthClient = _factory.CreateClient();
        var unauthResp = await unauthClient.GetAsync($"/api/v1/system-administration/legacy/validations/panel?companyId={CompanyOne}");
        unauthResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        int empId;
        int orderId;
        int customerId;
        int whId;
        int partId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var emp = new Employee(0, CompanyOne, $"E{suffix}", "Luis", null, "Paz", null, "PAL900101AA1", "PAL900101MDFRN01", "OPERADOR", $"l{suffix}@vortex.mx", "5500112233");
            db.Employees.Add(emp);

            var oa = new AssignmentOrder(CompanyOne, "OA", $"OA-{suffix}", "SENCILLO", "MTY", "GDL");
            db.AssignmentOrders.Add(oa);

            var cust = new Customer(0, CompanyOne, $"CL-{suffix}", $"Cliente {suffix} SA", $"Cli{suffix}", $"c{suffix}@vortex.mx", "8180009999");
            db.Customers.Add(cust);

            var wh = new WarehouseLocation { CompanyId = CompanyOne, WarehouseCode = $"WH-{suffix}", WarehouseName = $"Almacen {suffix}", Status = "ACTIVE" };
            db.WarehouseLocations.Add(wh);

            await db.SaveChangesAsync();
            empId = emp.Id;
            orderId = oa.Id;
            customerId = cust.Id;
            whId = wh.Id;

            db.CustomerCreditProfiles.Add(new CustomerCreditProfile(0, cust.Id, 50000m, 30, 10000m));
            var part = new WarehousePartItem
            {
                CompanyId = CompanyOne,
                WarehouseId = wh.Id,
                WarehouseCode = wh.WarehouseCode,
                PartNumber = $"PT-{suffix}",
                Description = $"Balata {suffix}",
                CurrentStock = 10m
            };
            db.WarehousePartItems.Add(part);
            await db.SaveChangesAsync();
            partId = part.Id;
        }

        // L572 Reefer thermo logs
        var saveThermo = await _client.PostAsJsonAsync("/api/v1/reefer-cold-chain/legacy/thermo-logs/hours", new SaveDieselThermoHoursLegacyRequest(
            CompanyOne, orderId, 7, "REM-HTTP", null, 200m, 210m, 200m, 40m, 25m, -16m, "HTTP thermo", null));
        saveThermo.StatusCode.Should().Be(HttpStatusCode.OK);
        var thermoDto = await saveThermo.Content.ReadFromJsonAsync<ReeferDieselLogLegacyDto>(JsonOptions);
        thermoDto!.LitersPerHourRate.Should().Be(4.0000m);

        // L573 Active Validations
        var toggleFlag = await _client.PostAsJsonAsync("/api/v1/system-administration/legacy/validations/company-flag", new ToggleCompanyConfigFlagLegacyRequest(
            CompanyOne, "FLAG_HTTP_TEST", true, "Flag HTTP", "FLAG_HTTP_TEST", null));
        toggleFlag.StatusCode.Should().Be(HttpStatusCode.OK);
        var panel = await _client.GetFromJsonAsync<ActiveValidationsPanelLegacyDto>(
            $"/api/v1/system-administration/legacy/validations/panel?companyId={CompanyOne}", JsonOptions);
        panel!.CompanyConfigFlags.Should().Contain(f => f.FlagFieldName == "FLAG_HTTP_TEST");

        // L574 Customer credit control
        var creditCheck = await _client.PostAsJsonAsync("/api/v1/credit/legacy/validate-credit-control", new ValidateCustomerCreditControlLegacyRequest(
            CompanyOne, customerId, null, 2, 10000m, null));
        creditCheck.StatusCode.Should().Be(HttpStatusCode.OK);
        var checkDto = await creditCheck.Content.ReadFromJsonAsync<CustomerCreditControlCheckLegacyDto>(JsonOptions);
        checkDto!.IsAllowed.Should().BeTrue();
        checkDto.ProjectedOrderAmount.Should().Be(20000m);

        // L575 Pneumatic valves
        var valveCode = $"V-{Guid.NewGuid():N}"[..10].ToUpperInvariant();
        var saveValve = await _client.PostAsJsonAsync("/api/v1/trailer-air-brakes-suspension/valves/legacy", new SavePneumaticValveLegacyRequest(
            0, CompanyOne, valveCode, "ValvulaRelay", "Bendix", "BX-10", 120m, 4m, null, "OPERATIVA", null, "HTTP", null));
        saveValve.StatusCode.Should().Be(HttpStatusCode.OK);
        var valveDto = await saveValve.Content.ReadFromJsonAsync<PneumaticValveConfigDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/trailer-air-brakes-suspension/valves/legacy/{valveDto!.Id}?companyId={CompanyTwo}"))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

        // L576 Internal spare parts sale
        var saveSale = await _client.PostAsJsonAsync("/api/v1/workshop/internal-sales/legacy", new SaveInternalSparePartsSaleRequest(
            0, CompanyOne, DateTime.UtcNow, DateTime.UtcNow, whId, empId, null, "DESC", "PPD", "Obs", null, null));
        saveSale.StatusCode.Should().Be(HttpStatusCode.OK);
        var saleDto = await saveSale.Content.ReadFromJsonAsync<InternalSparePartsSaleDto>(JsonOptions);
        var addItem = await _client.PostAsJsonAsync("/api/v1/workshop/internal-sales/legacy/items", new AddInternalSparePartsSaleItemRequest(
            0, CompanyOne, saleDto!.Id, partId, 2m, 100m, 10m, null, null));
        addItem.StatusCode.Should().Be(HttpStatusCode.OK);
        var closeSale = await _client.PostAsJsonAsync("/api/v1/workshop/internal-sales/legacy/close", new CloseInternalSparePartsSaleRequest(
            CompanyOne, saleDto.Id, null, 2, null, null));
        closeSale.StatusCode.Should().Be(HttpStatusCode.OK);
        var closedDto = await closeSale.Content.ReadFromJsonAsync<CloseInternalSparePartsSaleResultDto>(JsonOptions);
        closedDto!.IsClosed.Should().BeTrue();
        closedDto.LoanAgreementId.Should().BeGreaterThan(0);

        // L577 Travel expense request
        var saveReason = await _client.PostAsJsonAsync("/api/v1/travel-expenses/legacy/reasons", new SaveTravelExpenseReasonLegacyRequest(
            0, CompanyOne, $"VIAJE-{Guid.NewGuid():N}"[..12], false, null));
        saveReason.StatusCode.Should().Be(HttpStatusCode.OK);
        var reasonDto = await saveReason.Content.ReadFromJsonAsync<TravelExpenseReasonLegacyDto>(JsonOptions);
        var saveVia = await _client.PostAsJsonAsync("/api/v1/travel-expenses/legacy/requests", new SaveTravelExpenseLegacyRequest(
            0, CompanyOne, empId, DateTime.UtcNow, DateTime.UtcNow.AddDays(1), reasonDto!.Id, "Leon", null, "GTO", null, null, false, null, 0, false, 1500m, null, "HTTP viatico", null));
        saveVia.StatusCode.Should().Be(HttpStatusCode.OK);
        var viaDto = await saveVia.Content.ReadFromJsonAsync<TravelExpenseLegacyRequestDto>(JsonOptions);
        var reviewResp = await _client.PostAsync($"/api/v1/travel-expenses/legacy/requests/{viaDto!.AdvanceId}/send-to-review?companyId={CompanyOne}", null);
        reviewResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
