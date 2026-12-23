using System;
using System.Linq;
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
public class SubLotD01117EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private const int CompanyTwo = 2;

    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01117EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task Http_D01117_AllSixScreens_ShouldEnforceAuthRulesAndTenantIsolation()
    {
        using var unauthClient = _factory.CreateClient();
        (await unauthClient.GetAsync($"/api/v1/specialized-operations-payroll/legacy/death-benefit-supports?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/traffic-control/legacy/company-alert-banner?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/warehouse-inventory/legacy/cyclic-audits?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.PostAsJsonAsync("/api/v1/employee-loans/legacy/alta-prestamo/simulate", new SimulateAltaPrestamoLegacyRequest(
            CompanyOne, 1000m, 2, "QUINCENAL", DateTime.UtcNow, 0m)))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await unauthClient.GetAsync($"/api/v1/trip-advances/legacy/traffic-expenses-authorization?companyId={CompanyOne}"))
            .StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        long auditId;
        int expenseId;
        var suffix = Guid.NewGuid().ToString("N")[..6];

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            db.EmployeeMasters.Add(new EmployeeMaster
            {
                CompanyId = CompanyOne,
                EmployeeNumber = $"OP-{suffix}",
                FirstName = "Operador",
                LastName = suffix,
                FullName = $"Operador {suffix}",
                WorkerType = "OPERADOR",
                EmploymentStatus = "ACTIVE"
            });

            db.TripOperationalAlerts.Add(new TripOperationalAlert
            {
                CompanyId = CompanyOne,
                AlertCode = "BLOQUEADO",
                TripFolio = $"TRIP-{suffix}",
                UnitCode = $"U-{suffix}",
                AlertCategory = "BLOQUEADO",
                AlertSeverity = "CRITICA",
                Description = $"Bloqueo operativo {suffix}",
                IsResolved = false
            });

            var store = new WarehouseStore
            {
                CompanyId = CompanyOne,
                Code = $"ALM-{suffix}",
                Name = $"Almacen {suffix}"
            };
            db.WarehouseStores.Add(store);
            await db.SaveChangesAsync();

            db.WarehouseStockItems.Add(new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = store.Id,
                ProductId = 7001,
                ProductCode = $"SKU-{suffix}",
                Description = "Bujia Diesel",
                ProductCategory = "REFACCIONES",
                BinLocation = "R-01",
                CurrentPhysicalStock = 12m,
                ReservedStock = 2m,
                AvailableStock = 10m,
                AverageUnitCost = 150m,
                TotalInventoryValue = 1800m
            });

            var audit = new WarehouseCyclicAudit
            {
                CompanyId = CompanyOne,
                AuditFolio = $"CIC-{suffix}",
                WarehouseId = store.Id,
                WarehouseCode = store.Code,
                AuditorEmployeeId = 1,
                AuditorEmployeeName = "Auditor HTTP",
                Status = WarehouseCyclicAuditStatus.DraftScheduled
            };
            db.WarehouseCyclicAudits.Add(audit);

            var trafficExp = new TrafficExpenseAuthorizationRecord
            {
                CompanyId = CompanyOne,
                OriginCode = "GC",
                ItemNumber = 1,
                OperatorId = 10,
                OperatorName = "Operador Uno",
                Amount = 950m,
                VoucherCode = $"V-{suffix}",
                ConceptName = "ESTADIA",
                TripBitacoraFolio = $"BIT-{suffix}",
                UnitCode = $"U-{suffix}",
                CoordinatorName = "COORD",
                Status = "PENDIENTE"
            };
            db.TrafficExpenseAuthorizationRecords.Add(trafficExp);
            await db.SaveChangesAsync();

            auditId = audit.Id;
            expenseId = trafficExp.Id;
        }

        // L584 AgregaApoyo
        var opCountResp = await _client.GetAsync($"/api/v1/specialized-operations-payroll/legacy/death-benefit-supports/active-operators-count?companyId={CompanyOne}");
        opCountResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var createSupportResp = await _client.PostAsJsonAsync(
            "/api/v1/specialized-operations-payroll/legacy/death-benefit-supports",
            new GenerateDeathBenefitSupportLegacyRequest(CompanyOne, 5000m, 4, DateTime.UtcNow, 1, "Op", "Benef", "admin"));
        createSupportResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var supportDto = await createSupportResp.Content.ReadFromJsonAsync<DeathBenefitSupportLegacyRowDto>(JsonOptions);
        supportDto!.AmountPerOperator.Should().Be(1250m);

        var cancelCrossTenant = await _client.PostAsJsonAsync(
            "/api/v1/specialized-operations-payroll/legacy/death-benefit-supports/cancel",
            new CancelDeathBenefitSupportLegacyRequest(CompanyTwo, supportDto.Id, 0, "admin"));
        cancelCrossTenant.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await cancelCrossTenant.Content.ReadAsStringAsync()).Should().Contain("TENANT_MISMATCH");

        using var cancelCompanyTwoScopedReq = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/specialized-operations-payroll/legacy/death-benefit-supports/cancel")
        {
            Content = JsonContent.Create(new CancelDeathBenefitSupportLegacyRequest(CompanyTwo, supportDto.Id, 0, "admin"))
        };
        cancelCompanyTwoScopedReq.Headers.Add("X-Company-Id", CompanyTwo.ToString());
        var cancelCompanyTwoScoped = await _client.SendAsync(cancelCompanyTwoScopedReq);
        cancelCompanyTwoScoped.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var cancelOk = await _client.PostAsJsonAsync(
            "/api/v1/specialized-operations-payroll/legacy/death-benefit-supports/cancel",
            new CancelDeathBenefitSupportLegacyRequest(CompanyOne, supportDto.Id, 0, "admin"));
        cancelOk.StatusCode.Should().Be(HttpStatusCode.OK);

        // L585 alertaempresa
        var bannerDto = await _client.GetFromJsonAsync<CompanyOperationalAlertBannerLegacyDto>(
            $"/api/v1/traffic-control/legacy/company-alert-banner?companyId={CompanyOne}", JsonOptions);
        bannerDto!.IsCompanyBlocked.Should().BeTrue();
        bannerDto.ForceSessionSignOut.Should().BeTrue();

        var evalDto = await _client.PostAsJsonAsync(
            "/api/v1/traffic-control/legacy/company-alert-banner/evaluate",
            new EvaluateCompanyAlertBannerLegacyRequest(CompanyOne, "AVISO", "Operacion OK"));
        evalDto.StatusCode.Should().Be(HttpStatusCode.OK);
        var nonBlocked = await evalDto.Content.ReadFromJsonAsync<CompanyOperationalAlertBannerLegacyDto>(JsonOptions);
        nonBlocked!.IsCompanyBlocked.Should().BeFalse();
        nonBlocked.ShowContinueAction.Should().BeTrue();

        // L586 & L587 AlmacenesCiclicos & Detalle
        (await _client.PostAsJsonAsync("/api/v1/warehouse-inventory/legacy/cyclic-audits/start-count",
            new StartCyclicAuditCountLegacyRequest(CompanyOne, auditId, "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        var detailDto = await _client.GetFromJsonAsync<CyclicAuditDetailHeaderLegacyDto>(
            $"/api/v1/warehouse-inventory/legacy/cyclic-audits/{auditId}/detail?companyId={CompanyOne}", JsonOptions);
        detailDto!.Lines.Should().NotBeEmpty();
        var firstLine = detailDto.Lines[0];

        var lineUpdateResp = await _client.PutAsJsonAsync(
            $"/api/v1/warehouse-inventory/legacy/cyclic-audits/{auditId}/lines/{firstLine.Id}?companyId={CompanyOne}",
            new UpdateCyclicAuditSingleLineLegacyRequest(CompanyOne, auditId, firstLine.Id, 10m, "admin"));
        lineUpdateResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedLine = await lineUpdateResp.Content.ReadFromJsonAsync<CyclicAuditDetailLineLegacyDto>(JsonOptions);
        updatedLine!.DifferenceColorIndicator.Should().Be("TOMATO");

        (await _client.PostAsJsonAsync(
            $"/api/v1/warehouse-inventory/legacy/cyclic-audits/{auditId}/product-cards-pdf?companyId={CompanyOne}",
            new[] { firstLine.Id }))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        (await _client.PostAsJsonAsync(
            $"/api/v1/warehouse-inventory/legacy/cyclic-audits/{auditId}/close?companyId={CompanyOne}",
            new CloseCyclicAuditLegacyRequest(CompanyOne, auditId, "Cierre HTTP", "admin")))
            .StatusCode.Should().Be(HttpStatusCode.OK);

        // L588 AltaPrestamo
        var simResp = await _client.PostAsJsonAsync("/api/v1/employee-loans/legacy/alta-prestamo/simulate",
            new SimulateAltaPrestamoLegacyRequest(CompanyOne, 4000m, 4, "QUINCENAL", new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc), 2.5m));
        simResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var saveLoanResp = await _client.PostAsJsonAsync("/api/v1/employee-loans/legacy/alta-prestamo",
            new SaveAltaPrestamoLegacyRequest(0, CompanyOne, 10, "Juan Perez", "PEPJ800101AA1", new DateTime(2026, 11, 10, 0, 0, 0, DateTimeKind.Utc), 4000m, 4, "QUINCENAL", 2.5m, "admin"));
        saveLoanResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L589 AnticiposComplementosAutoriza
        var listTraffic = await _client.GetFromJsonAsync<TrafficExpenseAuthorizationRowLegacyDto[]>(
            $"/api/v1/trip-advances/legacy/traffic-expenses-authorization?companyId={CompanyOne}&tripBitacoraFolio=BIT-{suffix}", JsonOptions);
        listTraffic.Should().ContainSingle(x => x.Id == expenseId && x.CanEditCritical);

        var authTrafficResp = await _client.PostAsJsonAsync("/api/v1/trip-advances/legacy/traffic-expenses-authorization/authorize",
            new AuthorizeOrCancelTrafficExpensesLegacyRequest(CompanyOne, new[] { new TrafficExpenseAuthorizationSelectionItemDto(expenseId, "GC", true) }, "admin"));
        authTrafficResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var cancelTrafficResp = await _client.PostAsJsonAsync("/api/v1/trip-advances/legacy/traffic-expenses-authorization/cancel",
            new AuthorizeOrCancelTrafficExpensesLegacyRequest(CompanyOne, new[] { new TrafficExpenseAuthorizationSelectionItemDto(expenseId, "GC", false) }, "admin"));
        cancelTrafficResp.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
