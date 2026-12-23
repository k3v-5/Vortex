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
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class SubLotD01125EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01125EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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
                db.Companies.Add(new Company(CompanyTwo, "Vortex Logistics Dos SA", "Vortex Dos", "VLD020202BBB", "VL2"));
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

    public Task DisposeAsync()
    {
        _client.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task UnauthenticatedRequests_ShouldReturnUnauthorized()
    {
        using var anonClient = _factory.CreateClient();

        var r1 = await anonClient.GetAsync("/api/v1/fleet/units/cargo-lashing");
        r1.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var r2 = await anonClient.GetAsync("/api/v1/assignment-orders/1/readonly-detail");
        r2.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var r3 = await anonClient.GetAsync("/api/v1/treasury/accounts/lowes-cards/assignments");
        r3.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var r4 = await anonClient.GetAsync("/api/v1/fleet-teams/unit-groups/catalogs");
        r4.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var r5 = await anonClient.GetAsync("/api/v1/settlement/fuel/audits");
        r5.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task SubLotD01125Endpoints_ShouldRespectAuthValidationAndParity()
    {
        int orderId;
        int workerId;
        int unitId;
        int cardId;
        int groupId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var employee = await db.Employees.FirstOrDefaultAsync(w => w.CompanyId == CompanyOne);
            if (employee == null)
            {
                employee = new Employee(0, "EMP-D125", "Operador Pruebas", "OPR900101XYZ", "OPR900101HDFRXX01", "OPERADOR", null, CompanyOne);
                db.Employees.Add(employee);
                await db.SaveChangesAsync();
            }
            workerId = employee.Id;

            var unit = await db.Units.FirstOrDefaultAsync(v => v.CompanyId == CompanyOne);
            if (unit == null)
            {
                unit = new Unit(0, "TRK-D125", "VIN125", "PLT-125", "Kenworth", 2023, "TRACTOCAMION", CompanyOne);
                db.Units.Add(unit);
                await db.SaveChangesAsync();
            }
            unitId = unit.Id;

            var order = await db.AssignmentOrders.FirstOrDefaultAsync(o => o.CompanyId == CompanyOne);
            if (order == null)
            {
                order = new AssignmentOrder(0, CompanyOne, "OA", "INT-125", "SENCILLO", "Origen", "Destino");
                db.AssignmentOrders.Add(order);
                await db.SaveChangesAsync();
            }
            orderId = order.Id;

            var card = await db.LowesCorporateCards.FirstOrDefaultAsync(c => c.CompanyId == CompanyOne);
            if (card == null)
            {
                card = new LowesCorporateCard
                {
                    CompanyId = CompanyOne,
                    CardNumber = "LOWES-INT-9988",
                    RegistrationDateUtc = DateTime.UtcNow,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "TEST"
                };
                db.LowesCorporateCards.Add(card);
                await db.SaveChangesAsync();
            }
            cardId = card.Id;

            var group = await db.FleetUnitGroups.FirstOrDefaultAsync(g => g.CompanyId == CompanyOne);
            if (group == null)
            {
                group = new FleetUnitGroup
                {
                    CompanyId = CompanyOne,
                    Name = "Grupo Foraneo Integracion",
                    Description = "Grupo para pruebas de integracion",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "TEST"
                };
                db.FleetUnitGroups.Add(group);
                await db.SaveChangesAsync();
            }
            groupId = group.Id;
        }

        // 1. Cargo Lashing: POST and GET
        var lashingReq = new SaveCargoLashingAssignmentRequest(
            CompanyId: CompanyOne,
            AssignmentOrderId: orderId,
            WorkerId: workerId,
            Tipo: "Diurno",
            Diurno: 1.0m,
            Nocturno: 0m,
            Cena: true,
            Foraneo: false,
            Festivo: false,
            FechaAmarre: DateTime.UtcNow.Date
        );

        var lashingPost = await _client.PostAsJsonAsync("/api/v1/fleet/units/cargo-lashing", lashingReq);
        lashingPost.StatusCode.Should().Be(HttpStatusCode.OK);

        var lashingGet = await _client.GetAsync($"/api/v1/fleet/units/cargo-lashing?companyId={CompanyOne}&idTrabajador={workerId}");
        lashingGet.StatusCode.Should().Be(HttpStatusCode.OK);
        var lashingItems = await lashingGet.Content.ReadFromJsonAsync<List<CargoLashingAssignmentItemDto>>(JsonOptions);
        lashingItems.Should().NotBeNull();
        lashingItems.Should().NotBeEmpty();

        // 2. Trip ReadOnly Detail: GET
        var detailGet = await _client.GetAsync($"/api/v1/assignment-orders/{orderId}/readonly-detail");
        detailGet.StatusCode.Should().Be(HttpStatusCode.OK);
        var detail = await detailGet.Content.ReadFromJsonAsync<AssignmentOrderTripDetailResponse>(JsonOptions);
        detail.Should().NotBeNull();
        detail!.AssignmentOrderId.Should().Be(orderId);

        // Trip ReadOnly Detail B1 (miles): GET
        var detailB1Get = await _client.GetAsync($"/api/v1/assignment-orders/{orderId}/readonly-detail-b1");
        detailB1Get.StatusCode.Should().Be(HttpStatusCode.OK);

        // 3. Lowes Corporate Cards: POST and GET
        var lowesReq = new SaveLowesCardAssignmentRequest(
            CompanyId: CompanyOne,
            CardId: cardId,
            EmployeeId: workerId,
            AssignmentStartUtc: DateTime.UtcNow
        );
        var lowesPost = await _client.PostAsJsonAsync("/api/v1/treasury/accounts/lowes-cards/assignments", lowesReq);
        lowesPost.StatusCode.Should().Be(HttpStatusCode.OK);

        var lowesGet = await _client.GetAsync($"/api/v1/treasury/accounts/lowes-cards/assignments?companyId={CompanyOne}&cardId={cardId}");
        lowesGet.StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Unit Groups: POST and GET
        var unitGroupPost = await _client.PostAsJsonAsync("/api/v1/fleet-teams/unit-groups/relations", new AssignUnitToGroupRequest(CompanyOne, groupId, unitId));
        unitGroupPost.StatusCode.Should().Be(HttpStatusCode.OK);

        var groupAssignedGet = await _client.GetAsync($"/api/v1/fleet-teams/unit-groups/{groupId}/assigned-units?companyId={CompanyOne}");
        groupAssignedGet.StatusCode.Should().Be(HttpStatusCode.OK);

        // 5. Fuel Trip Audit: POST and GET
        var fuelAuditReq = new RegisterFuelTripAuditRequest(
            CompanyId: CompanyOne,
            SettlementId: 901,
            SettlementFolio: "LIQ-INT-901",
            UnitId: unitId,
            UnitEconomicNumber: "TRK-D125",
            OperatorId: workerId,
            OperatorName: "Operador Pruebas",
            TotalKmTraveled: 800m,
            TotalLitersLoaded: 400m,
            TargetEfficiencyKmPerLiter: 2.2m
        );
        var fuelPost = await _client.PostAsJsonAsync("/api/v1/settlement/fuel/audits", fuelAuditReq);
        fuelPost.StatusCode.Should().Be(HttpStatusCode.OK);

        var fuelGet = await _client.GetAsync($"/api/v1/settlement/fuel/audits?companyId={CompanyOne}");
        fuelGet.StatusCode.Should().Be(HttpStatusCode.OK);

        var fuelSummaryGet = await _client.GetAsync($"/api/v1/settlement/fuel/audits/summary?companyId={CompanyOne}");
        fuelSummaryGet.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
