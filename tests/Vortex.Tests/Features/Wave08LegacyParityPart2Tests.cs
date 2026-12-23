using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class Wave08LegacyParityPart2Tests
{
    private const int CompanyOne = 1;

    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"Wave08Part2_{Guid.NewGuid():N}")
            .Options);

    [Fact]
    public async Task L1560_L1583_L1596_L1597_L1617_L1618_L1645_WorkshopGlDispatchVinFuelTrailer_ShouldEnforceLegacyRules()
    {
        await using var ctx = CreateDbContext();
        var now = DateTime.UtcNow;

        var unit = new Unit(0, "TR-801", "1VIN8010000000001", "801-AA-1", "KENWORTH", 2025, "TRACTOCAMION", CompanyOne);
        ctx.Units.Add(unit);
        ctx.CostCenters.Add(new CostCenter { CompanyId = CompanyOne, Code = "CC-NORTE", Name = "Taller Norte", IsActive = true, CreatedBy = "seed" });
        var entry = new AccountingJournalEntry { CompanyId = CompanyOne, Folio = "POL-W8", Series = "DR", EntryDateUtc = now, FiscalYear = 2026, FiscalMonth = 4, Concept = "Centro", Status = JournalEntryStatus.Applied, CreatedBy = "seed" };
        ctx.AccountingJournalEntries.Add(entry);
        var order = new AssignmentOrder(CompanyOne, "OA", "BIT-801", "SENCILLO", "MTY", "GDL");
        ctx.AssignmentOrders.Add(order);
        var vin = new VehicleVinMaster { CompanyId = CompanyOne, Vin = "3N1CN801000000001", VehicleModel = "Versa", CurrentStatus = "EnPatioOrigen", CreatedBy = "seed" };
        ctx.VehicleVinMasters.Add(vin);
        var fuelEv = new FuelLoadingEvent { CompanyId = CompanyOne, LoadingFolio = "C-801", VehicleCode = "TR-801", DriverId = 1, DriverFullName = "Juan", FuelDateUtc = now, LitersLoaded = 100m, CreatedBy = "seed" };
        ctx.FuelLoadingEvents.Add(fuelEv);
        await ctx.SaveChangesAsync();

        var wo = new WorkOrder(CompanyOne, "OT-801", "PREVENTIVO", unit.Id, unit.EconomicNumber, 1, "Taller Norte", 10000, "Falla frenos", "Obs", "seed");
        wo.AddTask(1, "Ajuste Frenos", 5, "Mec 1", 2m);
        ctx.WorkOrders.Add(wo);
        ctx.AccountingJournalEntryItems.Add(new AccountingJournalEntryItem { AccountingJournalEntryId = entry.Id, LineNumber = 1, AccountCode = "5100", AccountName = "Gastos", Debit = 250m, LineConcept = "Diesel", CreatedBy = "seed" });
        ctx.TripLogs.Add(new TripLog { CompanyId = CompanyOne, AssignmentOrderId = order.Id, AssignmentOrderFolio = order.Folio, TractorUnitId = unit.Id, TractorEconomicNumber = unit.EconomicNumber, DriverEmployeeId = 1, DriverFullName = "Juan", CreatedBy = "seed" });
        await ctx.SaveChangesAsync();

        var reqPart = new WorkOrderPartRequisition { CompanyId = CompanyOne, WorkOrderId = wo.Id, ProductPartId = 1, ProductCode = "P-1", PartDescription = "Balata", QuantityRequested = 2m, Status = "Pendiente", CreatedBy = "seed" };
        ctx.WorkOrderPartRequisitions.Add(reqPart);
        await ctx.SaveChangesAsync();

        var policy = Mock.Of<ITenantPolicyProvider>();
        var tenant = Mock.Of<ITenantContext>();

        // 1. Workshop task guards (start date required, pending requisitions blocks close)
        var wkSvc = new WorkshopService(ctx, policy, tenant,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(), Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(), Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(), Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(), null);
        var task = await ctx.WorkOrderTasks.FirstAsync(t => t.WorkOrderId == wo.Id);

        var noStart = await wkSvc.CaptureWorkOrderTaskDatesWave08Async(CompanyOne, new CaptureWorkOrderTaskDatesWave08Request(CompanyOne, wo.Id, task.Id, null, now));
        noStart.IsSuccess.Should().BeFalse();
        noStart.Error.Should().Contain("fecha de inicio");

        var pendingReqErr = await wkSvc.CaptureWorkOrderTaskDatesWave08Async(CompanyOne, new CaptureWorkOrderTaskDatesWave08Request(CompanyOne, wo.Id, task.Id, now.AddHours(-2), now));
        pendingReqErr.IsSuccess.Should().BeFalse();
        pendingReqErr.Error.Should().Contain("requisiciones pendientes");

        reqPart.Status = "Surtida";
        await ctx.SaveChangesAsync();

        var finishOk = await wkSvc.CaptureWorkOrderTaskDatesWave08Async(CompanyOne, new CaptureWorkOrderTaskDatesWave08Request(CompanyOne, wo.Id, task.Id, now.AddHours(-2), now, 2.5m));
        finishOk.IsSuccess.Should().BeTrue();
        finishOk.Value!.TaskStatus.Should().Be("COMPLETADA");

        var closeOk = await wkSvc.CloseWorkOrderWave08Async(CompanyOne, new CloseWorkOrderWave08Request(CompanyOne, wo.Id, "Lista"));
        closeOk.IsSuccess.Should().BeTrue();

        var appt = await wkSvc.UpsertOrCancelWorkshopAppointmentWave08Async(CompanyOne, new UpsertWorkshopAppointmentWave08Request(CompanyOne, null, unit.Id, 1, now.AddDays(1), "Bahia-2", "Preventivo"));
        appt.IsSuccess.Should().BeTrue();

        // 2. General Ledger cost centers + fiscal year close
        var glSvc = new GeneralLedgerService(ctx, policy,
            Mock.Of<IValidator<CreateJournalEntryCommand>>(), Mock.Of<IValidator<ApplyJournalEntryCommand>>(),
            Mock.Of<IValidator<CancelJournalEntryCommand>>(), Mock.Of<IValidator<CreateAccountingAccountCommand>>(),
            Mock.Of<IValidator<UpdatePeriodStatusAndLocksCommand>>(), Mock.Of<IValidator<GenerateDiotLayoutCommand>>());
        var jItem = await ctx.AccountingJournalEntryItems.FirstAsync();
        var ccAssign = await glSvc.AssignCostCenterToJournalItemWave08Async(CompanyOne, new CostCenterAssignmentWave08Request(CompanyOne, jItem.Id, "CC-NORTE"));
        ccAssign.IsSuccess.Should().BeTrue();
        var fiscalClose = await glSvc.UpdateFiscalYearClosePeriodWave08Async(CompanyOne, new FiscalYearCloseWave08Request(CompanyOne, 2026, 12, "Cerrado"));
        fiscalClose.IsSuccess.Should().BeTrue();
        fiscalClose.Value!.PeriodStatus.Should().Be("Cerrado");

        // 3. Dispatch FinalizeTripRoute container guard + TripLog.IsRouteFinished + Observations
        var aoSvc = new AssignmentOrderService(ctx, policy, NullLogger<AssignmentOrderService>.Instance);
        var containerErr = await aoSvc.FinalizeTripRouteWave08Async(CompanyOne, new FinalizeTripRouteWave08Request(CompanyOne, order.Id, now, true, null, "PATIO", "T-1"));
        containerErr.IsSuccess.Should().BeFalse();
        containerErr.Error.Should().Contain("contenedor");

        var finOk = await aoSvc.FinalizeTripRouteWave08Async(CompanyOne, new FinalizeTripRouteWave08Request(CompanyOne, order.Id, now, false));
        finOk.IsSuccess.Should().BeTrue();
        finOk.Value!.IsRouteFinished.Should().BeTrue();
        (await ctx.TripLogs.FirstAsync(t => t.AssignmentOrderId == order.Id)).IsRouteFinished.Should().BeTrue();

        // 4. Car hauler VIN destination update + Fuel bitacora link + Fleet quick trailer duplicate check
        var chSvc = new CarHaulerService(ctx, policy,
            Mock.Of<IValidator<CreateCarHaulerCarrierRequest>>(), Mock.Of<IValidator<CreateVehicleVinMasterRequest>>(),
            Mock.Of<IValidator<UpdateVinDealershipDestinationRequest>>(), Mock.Of<IValidator<BatchUpdateVinDealershipRequest>>(),
            Mock.Of<IValidator<CreateCarHaulerLoadingAssignmentRequest>>(), Mock.Of<IValidator<StowVinInCarrierRequest>>(),
            Mock.Of<IValidator<UnstowVinFromCarrierRequest>>(), Mock.Of<IValidator<CreateAiagDamageClaimRequest>>(),
            Mock.Of<IValidator<ApproveDamageClaimQualityRequest>>(), Mock.Of<IValidator<AssessDriverDamageLiabilityRequest>>(),
            Mock.Of<IValidator<CreateVinDeliveryPreManifestRequest>>(), Mock.Of<IValidator<CompleteVinDeliveryRequest>>());
        var vinRes = await chSvc.UpdateVinDestinationWave08Async(CompanyOne, new UpdateVinDirectionWave08Request(CompanyOne, new List<int> { vin.Id }, "AG-01", "Agencia Norte", "FERRI-VCZ"));
        vinRes.IsSuccess.Should().BeTrue();
        vinRes.Value!.UpdatedCount.Should().Be(1);

        var fuelSvc = new FuelDieselService(ctx, tenant, policy);
        var fuelRes = await fuelSvc.LinkOrUnlinkFuelBitacoraOrderWave08Async(CompanyOne, new LinkFuelBitacoraOrOrderWave08Request(CompanyOne, fuelEv.Id, order.Id, 100m, 350m));
        fuelRes.IsSuccess.Should().BeTrue();
        fuelRes.Value!.CalculatedYieldKmL.Should().Be(3.50m);

        var fleetSvc = new FleetMasterService(ctx, policy, tenant, NullLogger<FleetMasterService>.Instance,
            Mock.Of<IValidator<CreateUnitRequest>>(), Mock.Of<IValidator<UpdateUnitRequest>>(),
            Mock.Of<IValidator<CreateCompanyRequest>>(), Mock.Of<IValidator<UpdateCompanyRequest>>());
        var trOk = await fleetSvc.QuickCreateTrailerUnitWave08Async(CompanyOne, new QuickCreateTrailerUnitWave08Request(CompanyOne, "REM-801", "CAJA53", "PL-801", "3VIN8010000000002"));
        trOk.IsSuccess.Should().BeTrue();
        var trDup = await fleetSvc.QuickCreateTrailerUnitWave08Async(CompanyOne, new QuickCreateTrailerUnitWave08Request(CompanyOne, "REM-801", "CAJA53", "PL-802", "3VIN8010000000003"));
        trDup.IsSuccess.Should().BeFalse();
    }
}
