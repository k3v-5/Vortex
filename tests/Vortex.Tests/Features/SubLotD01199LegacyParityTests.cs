using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.DTOs;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.PacEmulator.Contracts;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01199LegacyParityTests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01199_{Guid.NewGuid():N}")
            .Options);

    private static TreasuryService CreateTreasuryService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IPacTimbradoService>(),
        NullLogger<TreasuryService>.Instance,
        Mock.Of<IValidator<CreateBankAccountRequest>>(),
        Mock.Of<IValidator<CreateBankMovementRequest>>(),
        Mock.Of<IValidator<ReconcileBankMovementRequest>>(),
        Mock.Of<IValidator<CreatePaymentComplementRequest>>());

    private static WorkshopService CreateWorkshopService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
        Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
        Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
        Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
        Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>());

    [Fact]
    public async Task L1076_PettyCashClearanceReport_ShouldFilterByApplicantConceptTypeAndSumBalances()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.PettyCashVoucherClearanceRecords.AddRange(
            new PettyCashVoucherClearanceRecord
            {
                CompanyId = CompanyOne,
                MovementFolio = "CC-199-01",
                PettyCashBoxId = 10,
                PettyCashBoxName = "Caja Matriz",
                ApplicantName = "Carlos Mendez",
                ConceptName = "Diesel Ruta Sur",
                RequestedAmount = 1500m,
                VerifiedAmount = 1200m,
                MovementDateUtc = nowUtc,
                Status = "PARCIAL",
                PayrollAdjustmentType = "DESCUENTO_NOMINA",
                PolicyNumber = "POL-9901",
                ClearanceActionNote = "Liquidado parcial"
            },
            new PettyCashVoucherClearanceRecord
            {
                CompanyId = CompanyOne,
                MovementFolio = "CC-199-02",
                PettyCashBoxId = 10,
                PettyCashBoxName = "Caja Matriz",
                ApplicantName = "Otro Empleado",
                ConceptName = "Papeleria",
                RequestedAmount = 500m,
                VerifiedAmount = 500m,
                MovementDateUtc = nowUtc.AddDays(-20),
                Status = "LIQUIDADO",
                PayrollAdjustmentType = "SIN_AJUSTE",
                PolicyNumber = "POL-9902",
                ClearanceActionNote = "Comprobado"
            });
        await ctx.SaveChangesAsync();

        var svc = CreateTreasuryService(ctx);
        var res = await svc.QueryPettyCashClearanceReportLegacyAsync(
            CompanyOne,
            applicantName: "Mendez",
            conceptName: "Diesel",
            voucherType: "DESCUENTO",
            startDateUtc: nowUtc.AddDays(-1),
            endDateUtc: nowUtc.AddDays(1));

        res.IsSuccess.Should().BeTrue();
        res.Value!.RowCount.Should().Be(1);
        res.Value.TotalRequestedAmount.Should().Be(1500m);
        res.Value.TotalVerifiedAmount.Should().Be(1200m);
        res.Value.TotalPendingBalance.Should().Be(300m);
    }

    [Fact]
    public async Task L1077_And_L1078_DispatchShipmentsAndTravelDeposits_ShouldValidateChangeDateAndFilter()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var adv = new TripAdvanceRequest
        {
            CompanyId = CompanyOne,
            AdvanceFolio = "ENV-199-01",
            AssignmentOrderId = 501,
            AssignmentOrderFolio = "BIT-199",
            OperatorEmployeeId = 310,
            OperatorName = "Luis Ramirez",
            UnitEconomicNumber = "TR-199",
            RouteName = "MTY-CDMX",
            RequestDateUtc = nowUtc,
            TotalRequestedAmount = 3200m,
            TotalAuthorizedAmount = 3200m,
            TotalDisbursedAmount = 3200m,
            Status = "ENVIADO",
            Observations = "Envio urgente"
        };
        ctx.TripAdvanceRequests.Add(adv);

        ctx.DriverTravelAdvances.Add(new DriverTravelAdvance
        {
            CompanyId = CompanyOne,
            Folio = "VIA-199-01",
            OperatorEmployeeId = 310,
            OperatorName = "Luis Ramirez",
            UnitId = 199,
            UnitEconomicNumber = "TR-199",
            RouteName = "MTY-CDMX",
            OriginCity = "Monterrey",
            DestinationCity = "CDMX",
            RequestDateUtc = nowUtc,
            DepartureDateUtc = nowUtc,
            EstimatedReturnDateUtc = nowUtc.AddDays(2),
            RequestedAmount = 4000m,
            AuthorizedAmount = 3800m,
            DisbursedAmount = 3800m,
            BalanceAmount = 3800m,
            Status = DriverAdvanceStatus.DISPERSADO,
            DisbursedAtUtc = nowUtc,
            BankDepositReference = "DEP-BBVA-199"
        });
        await ctx.SaveChangesAsync();

        var svc = new TripAdvanceService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<TripAdvanceService>.Instance);

        var envRes = await svc.QueryDispatchShipmentsReportLegacyAsync(
            CompanyOne,
            nowUtc.AddDays(-5),
            nowUtc,
            unitNumber: "TR-199",
            minAmount: 3000m,
            bitacoraFolio: "BIT-199");
        envRes.IsSuccess.Should().BeTrue();
        envRes.Value!.RowCount.Should().Be(1);
        envRes.Value.TotalAmount.Should().Be(3200m);

        var invalidDateRes = await svc.ChangeDispatchShipmentDateLegacyAsync(
            new ChangeDispatchShipmentDateLegacyRequest(CompanyOne, 0, "", nowUtc.AddDays(1)));
        invalidDateRes.IsSuccess.Should().BeFalse();

        var newDate = nowUtc.Date.AddDays(1);
        var okDateRes = await svc.ChangeDispatchShipmentDateLegacyAsync(
            new ChangeDispatchShipmentDateLegacyRequest(CompanyOne, adv.Id, "ENVIO", newDate, "auditor"));
        okDateRes.IsSuccess.Should().BeTrue();

        var depRes = await svc.QueryTravelExpenseDepositsReportLegacyAsync(
            CompanyOne,
            bankDepositReference: "BBVA-199");
        depRes.IsSuccess.Should().BeTrue();
        depRes.Value!.RowCount.Should().Be(1);
        depRes.Value.TotalAuthorizedAmount.Should().Be(3800m);
        depRes.Value.TotalDisbursedAmount.Should().Be(3800m);
    }

    [Fact]
    public async Task L1079_UnitDepreciationReport_ShouldGeneratePreventDuplicatesAndRespectClosedPeriodCancel()
    {
        await using var ctx = CreateDbContext();
        var svc = new FixedAssetManagementService(ctx, NullLogger<FixedAssetManagementService>.Instance);
        var nowUtc = DateTime.UtcNow;

        var genRes = await svc.GenerateUnitDepreciationPolicyLegacyAsync(
            new GenerateUnitDepreciationPolicyLegacyRequest(
                CompanyOne,
                AssetId: 88,
                AssetIdentifier: "TR-088",
                AssetDescription: "Tractocamion Kenworth",
                AcquisitionCostMoi: 1200000m,
                AnnualRatePercentage: 12m,
                FiscalYear: nowUtc.Year,
                FiscalPeriodMonth: nowUtc.Month,
                PerformedBy: "contador"));
        genRes.IsSuccess.Should().BeTrue();
        genRes.Value!.LedgerRecordId.Should().BeGreaterThan(0);

        var dupRes = await svc.GenerateUnitDepreciationPolicyLegacyAsync(
            new GenerateUnitDepreciationPolicyLegacyRequest(
                CompanyOne,
                AssetId: 88,
                AssetIdentifier: "TR-088",
                AssetDescription: "Tractocamion Kenworth",
                AcquisitionCostMoi: 1200000m,
                AnnualRatePercentage: 12m,
                FiscalYear: nowUtc.Year,
                FiscalPeriodMonth: nowUtc.Month));
        dupRes.IsSuccess.Should().BeFalse();
        dupRes.ErrorCode.Should().Be("ALREADY_EXISTS");

        var listRes = await svc.QueryUnitDepreciationReportLegacyAsync(CompanyOne, nowUtc.Year, nowUtc.Month);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value!.Should().ContainSingle(x => x.AssetIdentifier == "TR-088" && x.MonthlyDepreciationAmount == 12000m && x.CanCancel);

        var cancelRes = await svc.CancelUnitDepreciationPolicyLegacyAsync(CompanyOne, genRes.Value.LedgerRecordId, "contador");
        cancelRes.IsSuccess.Should().BeTrue();
        cancelRes.Value!.PolicyStatus.Should().Be("CANCELADA");

        var closedCancel = await svc.CancelUnitDepreciationPolicyLegacyAsync(CompanyOne, genRes.Value.LedgerRecordId, "contador");
        closedCancel.IsSuccess.Should().BeFalse();
        closedCancel.ErrorCode.Should().Be("CANNOT_CANCEL");
    }

    [Fact]
    public async Task L1080_ReorderPointReport_ShouldEnforceMaxStockGuardAndCreateRequisition()
    {
        await using var ctx = CreateDbContext();

        var itemOk = new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 501,
            ProductCode = "FIL-501",
            Description = "Filtro Aceite HD",
            UnitOfMeasure = "PZA",
            CurrentPhysicalStock = 2m,
            MinimumStock = 4m,
            MaximumStock = 10m,
            ReorderPoint = 5m,
            LastPurchaseCost = 250m,
            IsActive = true
        };
        var itemHealthy = new WarehouseStockItem
        {
            CompanyId = CompanyOne,
            WarehouseStoreId = 1,
            WarehouseCode = "ALM-01",
            ProductId = 502,
            ProductCode = "BAL-502",
            Description = "Balata Delantera",
            UnitOfMeasure = "JGO",
            CurrentPhysicalStock = 12m,
            MinimumStock = 4m,
            MaximumStock = 20m,
            ReorderPoint = 6m,
            LastPurchaseCost = 900m,
            IsActive = true
        };
        ctx.WarehouseStockItems.AddRange(itemOk, itemHealthy);
        await ctx.SaveChangesAsync();

        var svc = new WarehouseInventoryService(ctx, Mock.Of<ITenantPolicyProvider>());

        var reportRes = await svc.QueryReorderPointReportLegacyAsync(CompanyOne);
        reportRes.IsSuccess.Should().BeTrue();
        reportRes.Value!.Should().ContainSingle(x => x.ProductCode == "FIL-501" && x.SuggestedOrderQuantity == 8m);

        var overMaxRes = await svc.GenerateReorderRequisitionLegacyAsync(
            new GenerateReorderRequisitionLegacyRequest(
                CompanyOne,
                RequesterId: 12,
                RequesterName: "Jefe Almacen",
                DestinationType: "Almacen",
                CostCenterOrUnit: "TALLER-1",
                ChargeToOperator: false,
                Lines: new List<ReorderPointRequisitionLineLegacyRequest> { new(itemOk.Id, 15m) }));
        overMaxRes.IsSuccess.Should().BeFalse();
        overMaxRes.ErrorCode.Should().Be("NO_VALID_LINES");

        var okReqRes = await svc.GenerateReorderRequisitionLegacyAsync(
            new GenerateReorderRequisitionLegacyRequest(
                CompanyOne,
                RequesterId: 12,
                RequesterName: "Jefe Almacen",
                DestinationType: "Almacen",
                CostCenterOrUnit: "TALLER-1",
                ChargeToOperator: false,
                Lines: new List<ReorderPointRequisitionLineLegacyRequest> { new(itemOk.Id, 6m) },
                Observations: "Reposicion mensual",
                PerformedBy: "almacen"));
        okReqRes.IsSuccess.Should().BeTrue();
        okReqRes.Value!.IncludedLinesCount.Should().Be(1);
        okReqRes.Value.IncludedProductCodes.Should().Contain("FIL-501");
    }

    [Fact]
    public async Task L1081_TrailerBrakeWearReport_ShouldFlagCriticalLiningWearAndNonCompliance()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.TrailerAirBrakeInspectionLegacyRecords.AddRange(
            new TrailerAirBrakeInspectionLegacyRecord
            {
                CompanyId = CompanyOne,
                Folio = "FR-199-01",
                TrailerNumber = "REM-199A",
                InspectionDateUtc = nowUtc,
                InspectorName = "Inspector Norte",
                StrokeMeasurementMmAxle1 = 38m,
                StrokeMeasurementMmAxle2 = 40m,
                LiningThicknessMmAxle1 = 4.2m,
                LiningThicknessMmAxle2 = 8.0m,
                AirPressureLeakPsiPerMin = 3.5m,
                Nom068Compliant = false,
                Verdict = "RECHAZADO"
            },
            new TrailerAirBrakeInspectionLegacyRecord
            {
                CompanyId = CompanyOne,
                Folio = "FR-199-02",
                TrailerNumber = "REM-199B",
                InspectionDateUtc = nowUtc,
                InspectorName = "Inspector Norte",
                StrokeMeasurementMmAxle1 = 30m,
                StrokeMeasurementMmAxle2 = 31m,
                LiningThicknessMmAxle1 = 10.5m,
                LiningThicknessMmAxle2 = 11.0m,
                AirPressureLeakPsiPerMin = 1.0m,
                Nom068Compliant = true,
                Verdict = "APROBADO"
            });
        await ctx.SaveChangesAsync();

        var svc = CreateWorkshopService(ctx);
        var res = await svc.QueryTrailerBrakeWearReportLegacyAsync(CompanyOne, liningWearThresholdMm: 6.0m);
        res.IsSuccess.Should().BeTrue();
        res.Value!.TotalInspections.Should().Be(2);
        res.Value.CriticalBrakeWearCount.Should().Be(1);
        res.Value.Nom068NonCompliantCount.Should().Be(1);
    }
}
