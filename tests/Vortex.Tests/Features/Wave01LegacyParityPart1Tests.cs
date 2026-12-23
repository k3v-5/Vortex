using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave01LegacyParityPart1Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave01Part1_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1106_L1109_GeneralLedgerPoliciesAndJournalBook_ShouldFilterBalanceAndValidatePrint()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var entry = new AccountingJournalEntry
        {
            CompanyId = CompanyOne,
            Folio = "POL-W01-1",
            Series = "D",
            EntryType = JournalEntryType.Diario,
            EntryDateUtc = nowUtc,
            FiscalYear = nowUtc.Year,
            FiscalMonth = nowUtc.Month,
            Concept = "Poliza en proceso Wave01",
            TotalDebits = 1500m,
            TotalCredits = 1500m,
            Status = JournalEntryStatus.Draft,
            OriginSource = "LIQ",
            SourceModule = "LIQUIDACIONES",
            BeneficiaryName = "Operador Uno",
            FiscalBalanceEnabled = true,
            CryptographicHash = new string('A', 64),
            CreatedAtUtc = nowUtc,
            CreatedBy = "seed"
        };
        ctx.AccountingJournalEntries.Add(entry);
        await ctx.SaveChangesAsync();

        ctx.AccountingJournalEntryItems.AddRange(
            new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 1, AccountCode = "5101", AccountName = "Gastos Viaje", Debit = 1500m, Credit = 0m, Reference = "REF-W01", LineConcept = "Cargo", CreatedAtUtc = nowUtc, CreatedBy = "seed" },
            new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 2, AccountCode = "1102", AccountName = "Bancos", Debit = 0m, Credit = 1500m, Reference = "REF-W01", LineConcept = "Abono", CreatedAtUtc = nowUtc, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var svc = new GeneralLedgerService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(), Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(), Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());

        var report = await svc.QueryInProcessPoliciesReportLegacyAsync(CompanyOne, fiscalAccountingMode: true, originSource: "LIQ");
        report.IsSuccess.Should().BeTrue();
        report.Value!.RowCount.Should().Be(1);
        report.Value.AvailableOrigins.Should().Contain("LIQ");

        var emptyPrint = await svc.BatchPrintInProcessPoliciesLegacyAsync(new BatchPrintPoliciesLegacyRequest(CompanyOne, Array.Empty<int>()));
        emptyPrint.IsSuccess.Should().BeFalse();
        emptyPrint.Error.Should().Be("Debe seleccionar por lo menos una póliza");

        var print = await svc.BatchPrintInProcessPoliciesLegacyAsync(new BatchPrintPoliciesLegacyRequest(CompanyOne, new[] { entry.Id }));
        print.IsSuccess.Should().BeTrue();
        print.Value!.PrintedCount.Should().Be(1);

        var daily = await svc.QueryDailyJournalBookReportLegacyAsync(CompanyOne, originSource: "LIQ", reference: "REF-W01");
        daily.IsSuccess.Should().BeTrue();
        daily.Value!.RowCount.Should().Be(2);
        daily.Value.IsBalanced.Should().BeTrue();
        daily.Value.TotalDebits.Should().Be(1500m);
    }

    [Fact]
    public async Task L1107_L1108_L1113_VacationsIncidentsAndTireReports_ShouldAggregateAndFlagCritical()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        ctx.VacationLeaveRequests.Add(new VacationLeaveRequest
        {
            CompanyId = CompanyOne,
            Folio = "VAC-W01",
            EmployeeId = 401,
            EmployeeNumber = "E-401",
            EmployeeFullName = "Pedro Perez",
            StartDate = nowUtc,
            EndDate = nowUtc.AddDays(3),
            ReturnToWorkDate = nowUtc.AddDays(4),
            RequestedDays = 3,
            Status = VacationLeaveStatus.AprobadoRH
        });
        var incType = new WorkIncidentType { CompanyId = CompanyOne, Code = "RET", Name = "Retardo", CreatedBy = "seed" };
        ctx.WorkIncidentTypes.Add(incType);
        await ctx.SaveChangesAsync();

        ctx.EmployeeWorkIncidents.Add(new EmployeeWorkIncident
        {
            CompanyId = CompanyOne,
            Folio = "INC-W01",
            EmployeeId = 401,
            EmployeeNumber = "E-401",
            EmployeeFullName = "Pedro Perez",
            IncidentTypeId = incType.Id,
            IncidentTypeCode = "RET",
            IncidentTypeName = "Retardo",
            IncidentDate = nowUtc,
            DaysCount = 1
        });

        var tire = new TireMaster { CompanyId = CompanyOne, Folio = "TIR-W01", EconomicNumber = "LL-W01", SerialNumber = "SN-W01", WarehouseName = "Almacen Norte", CurrentTreadDepthMm = 2.5m, TotalCost = 7500m, Status = "MONTADA", CreatedAtUtc = nowUtc, CreatedBy = "seed" };
        ctx.TireMasters.Add(tire);
        await ctx.SaveChangesAsync();

        ctx.TireLifecycleInspections.Add(new TireLifecycleInspection { CompanyId = CompanyOne, TireId = tire.Id, TireEconomicNumber = "LL-W01", UnitId = 50, UnitEconomicNumber = "TR-50", PositionCode = "DI", AverageDepthMm = 2.5m, HasDamage = true, DamageNotes = "Corte lateral", InspectorName = "Insp A", InspectionDateUtc = nowUtc, CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var vacSvc = new EmployeeVacationIncidentService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<EmployeeVacationIncidentService>.Instance, Mock.Of<IValidator<CreateOrUpdateVacationLeaveBalanceRequest>>(), Mock.Of<IValidator<CreateVacationLeaveRequestDto>>(), Mock.Of<IValidator<ApproveVacationLeaveRequestDto>>(), Mock.Of<IValidator<RejectVacationLeaveRequestDto>>(), Mock.Of<IValidator<CreateVacationNonTakenSettlementRequest>>(), Mock.Of<IValidator<CreateWorkIncidentTypeRequest>>(), Mock.Of<IValidator<CreateEmployeeWorkIncidentRequest>>(), Mock.Of<IValidator<CreateOfficialHolidayRequest>>());
        var vacRes = await vacSvc.QueryVacationIncidentsReportLegacyAsync(CompanyOne, employeeName: "Pedro");
        vacRes.IsSuccess.Should().BeTrue();
        vacRes.Value!.VacationCount.Should().Be(1);
        vacRes.Value.IncidentCount.Should().Be(1);
        vacRes.Value.TotalDaysCount.Should().Be(4);

        var tireSvc = new TireLifecycleService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), NullLogger<TireLifecycleService>.Instance, Mock.Of<IValidator<CreateTireMasterRequest>>(), Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.MountTireRequest>>(), Mock.Of<IValidator<UnmountTireRequest>>(), Mock.Of<IValidator<RecordTireLifecycleInspectionRequest>>(), Mock.Of<IValidator<CreateRetreadOrderRequest>>(), Mock.Of<IValidator<Vortex.Application.Features.TireLifecycle.Dtos.ReceiveRetreadOrderRequest>>(), Mock.Of<IValidator<ScrapTireRequest>>());
        var inspRes = await tireSvc.QueryTireInspectionsReportLegacyAsync(CompanyOne, unitCode: "TR-50");
        inspRes.Value!.DamagedCount.Should().Be(1);
        inspRes.Value.CriticalWearCount.Should().Be(1);

        var masterRes = await tireSvc.QueryTiresMasterReportLegacyAsync(CompanyOne, warehouseName: "Almacen Norte");
        masterRes.Value!.RowCount.Should().Be(1);
        masterRes.Value.TotalCostMxn.Should().Be(7500m);
    }

    [Fact]
    public async Task L1110_L1111_L1112_SettlementsStampingAutoPolicyAndLasherRaya_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var liq = new DriverPayrollSettlement { CompanyId = CompanyOne, SettlementFolio = "LIQ-W01", PeriodNumber = 10, PeriodStartDateUtc = nowUtc.AddDays(-7), PeriodEndDateUtc = nowUtc, DriverEmployeeId = 501, DriverFullName = "Operador Raya", TractorUnitCode = "TR-501", SettlementDateUtc = nowUtc, TotalPerceptions = 6000m, TotalDeductions = 500m, NetPayableAmount = 5500m, Status = DriverPayrollSettlementStatus.Authorized };
        var ge = new ExtraordinaryPayrollReceiptRecord { CompanyId = CompanyOne, ReceiptFolio = "GE-W01", EmployeeId = 501, EmployeeName = "Operador Raya", EmployeeNumber = "E-501", IssueDate = nowUtc, NetAmount = -350m, ReasonDescription = "Descuento", Status = "PENDING_AUTHORIZATION", CreatedBy = "seed" };
        var period = new PayrollPeriod { CompanyId = CompanyOne, Code = "SEM-10", PeriodType = "AMARRADO", FiscalYear = nowUtc.Year, PeriodNumber = 10, StartDate = nowUtc.AddDays(-7), EndDate = nowUtc, PaymentDate = nowUtc, Status = "ABIERTO", CreatedBy = "seed" };
        ctx.DriverPayrollSettlements.Add(liq);
        ctx.ExtraordinaryPayrollReceiptRecords.Add(ge);
        ctx.PayrollPeriods.Add(period);
        await ctx.SaveChangesAsync();

        ctx.PayrollReceipts.Add(new PayrollReceipt { CompanyId = CompanyOne, PayrollPeriodId = period.Id, EmployeeId = 501, EmployeeNumber = "E-501", EmployeeName = "Operador Raya", JobTitle = "Amarrador", Department = "Amarre", Folio = "RAY-1", ReceiptDate = nowUtc, DaysWorked = 7m, TotalPerceptions = 4200m, TotalDeductions = 200m, NetPay = 4000m, Status = "TIMBRADO", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var liqSvc = new DriverSettlementPayrollService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateDriverPayrollSettlementDto>>(), Mock.Of<IValidator<AuthorizeDriverPayrollSettlementDto>>(), Mock.Of<IValidator<RevokeDriverPayrollSettlementDto>>(), Mock.Of<IValidator<CancelDriverPayrollSettlementDto>>(), Mock.Of<IValidator<AddSettlementBonusDto>>(), Mock.Of<IValidator<AddSettlementExpenseDto>>(), Mock.Of<IValidator<AuditSettlementDocumentDto>>(), Mock.Of<IValidator<GenerateBankBatchDto>>());

        var emptyCancel = await liqSvc.ExecuteBatchSettlementOperationLegacyAsync(new BatchSettlementOperationLegacyRequest(CompanyOne, Array.Empty<int>(), "CANCEL"));
        emptyCancel.IsSuccess.Should().BeFalse();
        emptyCancel.Error.Should().Be("Seleccione al menos una liquidación para cancelar");

        var pending = await liqSvc.QueryStampedOrNegativeSettlementsReportLegacyAsync(CompanyOne, mode: "pendientes");
        pending.Value!.PendingCount.Should().Be(2);

        var stampBoth = await liqSvc.BatchStampPositiveNegativeSettlementsLegacyAsync(new BatchStampPositiveNegativeLegacyRequest(
            CompanyOne,
            new[] { new BatchStampOriginItemLegacyDto(liq.Id, "LI"), new BatchStampOriginItemLegacyDto(ge.Id, "GE") },
            GenerateMissingAccountingPolicy: true,
            PerformedBy: "admin"));
        stampBoth.IsSuccess.Should().BeTrue();
        stampBoth.Value!.StampedCount.Should().Be(2);
        stampBoth.Value.AccountingPoliciesCreatedCount.Should().Be(2);

        var empSvc = new EmployeeService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<ITenantContext>(), Mock.Of<IValidator<CreateEmployeeRequest>>(), Mock.Of<IValidator<UpdateEmployeeRequest>>(), Mock.Of<IValidator<AddEmployeeIncidentRequest>>(), Mock.Of<IValidator<CalculatePayrollRequest>>());
        var raya = await empSvc.QueryLasherRayaReportLegacyAsync(CompanyOne, department: "Amarre");
        raya.Value!.RowCount.Should().Be(1);
        raya.Value.TotalNetPayMxn.Should().Be(4000m);
    }

    [Fact]
    public async Task L1114_L1115_L1116_L1117_L1118_OrdersYardAndMaintenanceReports_ShouldRecalculateAndAggregate()
    {
        await using var ctx = CreateDbContext();
        var nowUtc = DateTime.UtcNow;

        var order = new CustomerFreightOrder { CompanyId = CompanyOne, Folio = "PED-W01", BookingReference = "BK-W01", CustomerId = 601, CustomerName = "Cliente Pedido W01", OriginLocationName = "MTY", DestinationLocationName = "Laredo", OrderDateUtc = nowUtc, FreightRateAmount = 10000m, VatPercentage = 16m, VatRetentionPercentage = 4m, TotalAmount = 11200m, CreatedBy = "seed" };
        ctx.CustomerFreightOrders.Add(order);

        var yard = new YardBayTerminal { CompanyId = CompanyOne, YardCode = "Y-W01", YardName = "Patio W01" };
        ctx.YardBayTerminals.Add(yard);
        await ctx.SaveChangesAsync();

        ctx.YardMovementOrders.Add(new YardMovementOrder { CompanyId = CompanyOne, YardLocationId = yard.Id, MovementFolio = "MOV-W01", UnitOrTrailerIdentifier = "CAJ-W01", MovementReason = "Acomodo", YardOperatorFullName = "Mula 1", Status = "COMPLETADO", CycleDurationMinutes = 18, CostAmount = 250m, ScheduledAtUtc = nowUtc, CreatedBy = "seed" });

        var wo = new WorkOrder(CompanyOne, "OT-W01", "PREVENTIVO", 701, "TR-701", 701, "Taller Central", 120000, null, null, "seed");
        wo.SetCosts(1200m, 3400m, 4600m);
        ctx.WorkOrders.Add(wo);
        await ctx.SaveChangesAsync();

        var orderSvc = new FreightOrderService(ctx, Mock.Of<ITenantPolicyProvider>());
        var mod = await orderSvc.ModifyOrderBillingAmountLegacyAsync(new ModifyOrderBillingAmountLegacyRequest(CompanyOne, order.Id, 20000m, 16m, 4m, "admin"));
        mod.IsSuccess.Should().BeTrue();
        mod.Value!.VatAmount.Should().Be(3200m);
        mod.Value.VatRetentionAmount.Should().Be(800m);
        mod.Value.TotalAmount.Should().Be(22400m);

        var yardSvc = new YardOperationsService(ctx, Mock.Of<ITenantPolicyProvider>(), Mock.Of<IValidator<CreateYardBayTerminalDto>>(), Mock.Of<IValidator<UpdateYardBayTerminalDto>>(), Mock.Of<IValidator<CreateYardBaySlotDto>>(), Mock.Of<IValidator<UpdateYardBaySlotDto>>(), Mock.Of<IValidator<AssignSlotOccupantDto>>(), Mock.Of<IValidator<CreateYardGateAccessDto>>(), Mock.Of<IValidator<CreateYardMovementOrderDto>>(), Mock.Of<IValidator<StartMovementOrderDto>>(), Mock.Of<IValidator<CompleteMovementOrderDto>>(), Mock.Of<IValidator<CreateYardManeuverRateDto>>());
        var yardRes = await yardSvc.QueryYardMovementsReportLegacyAsync(CompanyOne);
        yardRes.Value!.TotalCostMxn.Should().Be(250m);
        yardRes.Value.TotalCycleMinutes.Should().Be(18);

        var woSvc = new WorkOrderService(ctx, Mock.Of<ITenantPolicyProvider>(), NullLogger<WorkOrderService>.Instance);
        (await woSvc.QueryWeeklyMaintenanceDetailReportLegacyAsync(CompanyOne, unitCode: "TR-701")).Value!.TotalEstimatedCostMxn.Should().Be(4600m);
        (await woSvc.QueryMaintenanceByDayReportLegacyAsync(CompanyOne)).Value!.GrandTotalCostMxn.Should().Be(4600m);
        (await woSvc.QueryMaintenanceByUnitReportLegacyAsync(CompanyOne, unitCode: "TR-701")).Value!.RowCount.Should().Be(1);
    }
}
