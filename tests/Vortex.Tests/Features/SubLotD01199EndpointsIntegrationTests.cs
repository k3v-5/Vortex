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
public class SubLotD01199EndpointsIntegrationTests : IAsyncLifetime
{
    private const int CompanyOne = 1;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public SubLotD01199EndpointsIntegrationTests(Vortex.Tests.ApiWebApplicationFactory factory)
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

        (await anon.GetAsync($"/api/v1/treasury/accounts/legacy/petty-cash-clearance-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-advances/legacy/dispatch-shipments-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/trip-advances/legacy/dispatch-shipments-report/change-date?companyId={CompanyOne}", new ChangeDispatchShipmentDateLegacyRequest(CompanyOne, 1, "ENVIO", DateTime.UtcNow))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/trip-advances/legacy/travel-expense-deposits-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report/generate?companyId={CompanyOne}", new GenerateUnitDepreciationPolicyLegacyRequest(CompanyOne, 1, "U1", "Unit", 1000m, 10m))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsync($"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report/1/cancel?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/warehouse-inventory/legacy/reorder-point-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.PostAsJsonAsync($"/api/v1/warehouse-inventory/legacy/reorder-point-report/generate-requisition?companyId={CompanyOne}", new GenerateReorderRequisitionLegacyRequest(CompanyOne, 1, "Req", "Almacen", "T1", false, new List<ReorderPointRequisitionLineLegacyRequest> { new(1, 1m) }))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await anon.GetAsync($"/api/v1/workshop/legacy/trailer-brake-wear-report?companyId={CompanyOne}")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Endpoints_AuthenticatedRoundtrip_ShouldExecuteAllSixD01199Screens()
    {
        int advanceId;
        long stockItemId;
        var nowUtc = DateTime.UtcNow;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            db.PettyCashVoucherClearanceRecords.Add(new PettyCashVoucherClearanceRecord
            {
                CompanyId = CompanyOne,
                MovementFolio = "CC-INT-199",
                PettyCashBoxId = 20,
                PettyCashBoxName = "Caja Sur",
                ApplicantName = "Operador Caja 199",
                ConceptName = "Peajes",
                RequestedAmount = 900m,
                VerifiedAmount = 750m,
                MovementDateUtc = nowUtc,
                Status = "PARCIAL",
                PayrollAdjustmentType = "NINGUNO",
                PolicyNumber = "POL-INT-199",
                ClearanceActionNote = "Comprobacion parcial"
            });

            var adv = new TripAdvanceRequest
            {
                CompanyId = CompanyOne,
                AdvanceFolio = "ENV-INT-199",
                AssignmentOrderId = 991,
                AssignmentOrderFolio = "BIT-INT-199",
                OperatorEmployeeId = 991,
                OperatorName = "Operador Envio 199",
                UnitEconomicNumber = "TR-991",
                RouteName = "GDL-MTY",
                RequestDateUtc = nowUtc,
                TotalRequestedAmount = 2500m,
                TotalAuthorizedAmount = 2500m,
                TotalDisbursedAmount = 2500m,
                Status = "ENVIADO",
                CreatedBy = "admin"
            };
            db.TripAdvanceRequests.Add(adv);

            db.DriverTravelAdvances.Add(new DriverTravelAdvance
            {
                CompanyId = CompanyOne,
                Folio = "DEP-INT-199",
                OperatorEmployeeId = 992,
                OperatorName = "Operador Deposito 199",
                UnitId = 992,
                UnitEconomicNumber = "TR-992",
                RouteName = "QRO-SLW",
                OriginCity = "Queretaro",
                DestinationCity = "Saltillo",
                RequestDateUtc = nowUtc,
                DepartureDateUtc = nowUtc,
                EstimatedReturnDateUtc = nowUtc.AddDays(2),
                RequestedAmount = 1800m,
                AuthorizedAmount = 1800m,
                DisbursedAmount = 1800m,
                BalanceAmount = 1800m,
                Status = DriverAdvanceStatus.DISPERSADO,
                BankDepositReference = "REF-INT-199",
                CreatedBy = "admin"
            });

            var stock = new WarehouseStockItem
            {
                CompanyId = CompanyOne,
                WarehouseStoreId = 99,
                WarehouseCode = "ALM-INT-99",
                ProductId = 9901,
                ProductCode = "VAL-INT-99",
                Description = "Valvula Reorden Int 199",
                UnitOfMeasure = "PZA",
                CurrentPhysicalStock = 1m,
                MinimumStock = 3m,
                MaximumStock = 12m,
                ReorderPoint = 5m,
                LastPurchaseCost = 450m,
                IsActive = true
            };
            db.WarehouseStockItems.Add(stock);

            db.TrailerAirBrakeInspectionLegacyRecords.Add(new TrailerAirBrakeInspectionLegacyRecord
            {
                CompanyId = CompanyOne,
                Folio = "FR-INT-199",
                TrailerNumber = "REM-INT-199",
                InspectionDateUtc = nowUtc,
                InspectorName = "Inspector Int",
                StrokeMeasurementMmAxle1 = 35m,
                StrokeMeasurementMmAxle2 = 36m,
                LiningThicknessMmAxle1 = 4.5m,
                LiningThicknessMmAxle2 = 7.5m,
                AirPressureLeakPsiPerMin = 2.0m,
                Nom068Compliant = false,
                Verdict = "RECHAZADO"
            });

            await db.SaveChangesAsync();
            advanceId = adv.Id;
            stockItemId = stock.Id;
        }

        // L1076
        var ccResp = await _client.GetAsync($"/api/v1/treasury/accounts/legacy/petty-cash-clearance-report?companyId={CompanyOne}&applicantName=Caja%20199");
        ccResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var ccDto = await ccResp.Content.ReadFromJsonAsync<PettyCashClearanceReportResultLegacyDto>(JsonOptions);
        ccDto!.TotalPendingBalance.Should().BeGreaterOrEqualTo(150m);

        // L1077
        (await _client.GetAsync($"/api/v1/trip-advances/legacy/dispatch-shipments-report?companyId={CompanyOne}&unitNumber=TR-991")).StatusCode.Should().Be(HttpStatusCode.OK);
        var chgDateResp = await _client.PostAsJsonAsync(
            $"/api/v1/trip-advances/legacy/dispatch-shipments-report/change-date?companyId={CompanyOne}",
            new ChangeDispatchShipmentDateLegacyRequest(CompanyOne, advanceId, "ENVIO", nowUtc.AddDays(1)));
        chgDateResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1078
        (await _client.GetAsync($"/api/v1/trip-advances/legacy/travel-expense-deposits-report?companyId={CompanyOne}&bankDepositReference=REF-INT-199")).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1079
        var genDepResp = await _client.PostAsJsonAsync(
            $"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report/generate?companyId={CompanyOne}",
            new GenerateUnitDepreciationPolicyLegacyRequest(CompanyOne, 99199, "TR-INT-199", "Unidad Int 199", 600000m, 12m, nowUtc.Year, nowUtc.Month));
        genDepResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var genDep = await genDepResp.Content.ReadFromJsonAsync<UnitDepreciationPolicyActionResultLegacyDto>(JsonOptions);
        (await _client.GetAsync($"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report?companyId={CompanyOne}&fiscalYear={nowUtc.Year}&fiscalPeriodMonth={nowUtc.Month}&assetIdentifier=TR-INT-199")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsync($"/api/v1/fixed-assets-and-depreciation/legacy/unit-depreciation-report/{genDep!.LedgerRecordId}/cancel?companyId={CompanyOne}", null)).StatusCode.Should().Be(HttpStatusCode.OK);

        // L1080
        (await _client.GetAsync($"/api/v1/warehouse-inventory/legacy/reorder-point-report?companyId={CompanyOne}&productFilter=VAL-INT-99")).StatusCode.Should().Be(HttpStatusCode.OK);
        var reqResp = await _client.PostAsJsonAsync(
            $"/api/v1/warehouse-inventory/legacy/reorder-point-report/generate-requisition?companyId={CompanyOne}",
            new GenerateReorderRequisitionLegacyRequest(CompanyOne, 77, "Almacen Int", "Almacen", "TALLER-INT", false, new List<ReorderPointRequisitionLineLegacyRequest> { new(stockItemId, 5m) }));
        reqResp.StatusCode.Should().Be(HttpStatusCode.OK);

        // L1081
        var brkResp = await _client.GetAsync($"/api/v1/workshop/legacy/trailer-brake-wear-report?companyId={CompanyOne}&trailerNumber=REM-INT-199");
        brkResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var brkDto = await brkResp.Content.ReadFromJsonAsync<TrailerBrakeWearReportResultLegacyDto>(JsonOptions);
        brkDto!.CriticalBrakeWearCount.Should().BeGreaterOrEqualTo(1);
    }
}
