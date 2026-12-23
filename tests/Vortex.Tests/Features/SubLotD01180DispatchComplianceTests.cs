using System;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.FleetMaster.Validators;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD01180DispatchComplianceTests
{
    private static VortexDbContext CreateDbContext() => new(
        new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"SubLotD01180A_{Guid.NewGuid():N}")
            .Options);

    private static FleetMasterService CreateFleetService(VortexDbContext ctx) => new(
        ctx,
        Mock.Of<ITenantPolicyProvider>(),
        Mock.Of<ITenantContext>(),
        NullLogger<FleetMasterService>.Instance,
        new CreateUnitValidator(),
        new UpdateUnitValidator(),
        new CreateCompanyValidator(),
        new UpdateCompanyValidator());

    [Fact]
    public async Task L962_To_L965_L967_DispatchCompliance_ShouldEnforceAllGuardsWarningsConsolidationAndReembarque()
    {
        await using var ctx = CreateDbContext();
        var fleet = CreateFleetService(ctx);

        var moroso = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-M1", 10, "Op1", IsDelinquentClient: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, moroso.Value!.Id))).ErrorCode.Should().Be("CLIENT_DELINQUENT_MOROSO");

        var usaB1 = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-B1", 10, "Op1", RequiresUsaInvoiceBeforeDispatch: true, HasUsaInvoice: false));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, usaB1.Value!.Id))).ErrorCode.Should().Be("MISSING_USA_INVOICE_B1");

        var expiredOp = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-EXP", 10, "Op1", WorkerDocsStatus: "VENCIDO"));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, expiredOp.Value!.Id))).ErrorCode.Should().Be("WORKER_DOCS_EXPIRED");

        var noInciso = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-INC", 10, "Op1", UnitMissingInciso: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, noInciso.Value!.Id))).ErrorCode.Should().Be("MISSING_INCISO_ON_UNIT");

        var noBooking = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-BKG", 10, "Op1", MissingBookingRef: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, noBooking.Value!.Id))).ErrorCode.Should().Be("MISSING_BOOKING_REF");

        var prevOverdue = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-MTTO", 10, "Op1", UnitPreventiveOverdue: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, prevOverdue.Value!.Id))).ErrorCode.Should().Be("PREVENTIVE_MAINTENANCE_OVERDUE");

        var noBase = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-BASE", 10, "Op1", OperatorMissingBaseLink: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, noBase.Value!.Id))).ErrorCode.Should().Be("OPERATOR_MISSING_BASE_LINK");

        var unitExp = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-UEXP", 10, "Op1", UnitDocsExpired: true));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, unitExp.Value!.Id))).ErrorCode.Should().Be("UNIT_OR_TRAILER_DOCS_EXPIRED");

        var priorPending = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(1, "OC-PRIOR", 10, "Op1", PriorTripMissingDocsCount: 2));
        (await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, priorPending.Value!.Id))).ErrorCode.Should().Be("PRIOR_TRIP_DOCS_PENDING");

        var warnOrder = await fleet.SaveDispatchComplianceOrderLegacyAsync(new(
            1, "OC-WARN", 10, "Op1", "Op2", "CAJA-1", WorkerDocsStatus: "ADVERTENCIA_1", SkipTimbradoOnDispatch: true));
        var clearedSec = await fleet.ClearDispatchResourceLegacyAsync(1, warnOrder.Value!.Id, "OPERADOR_2", "despachador");
        clearedSec.Value!.Operator2Name.Should().BeEmpty();

        var reemb = await fleet.ExecuteCompliantDispatchLegacyAsync(new(1, warnOrder.Value!.Id, IsReembarque: true, User: "despachador"));
        reemb.IsSuccess.Should().BeTrue();
        reemb.Value!.Warnings.Should().ContainSingle();
        reemb.Value.StampedCartaPorte.Should().BeFalse();
        reemb.Value.InheritedReembarqueFields.Should().BeTrue();
        reemb.Value.DispatchStatus.Should().Be("REEMBARQUE");

        var emptyConsol = await fleet.GenerateConsolidatedMultiOrderTripLegacyAsync(new(1, new(), "desp"));
        emptyConsol.ErrorCode.Should().Be("EMPTY_CONSOLIDATION_SELECTION");

        var consol = await fleet.GenerateConsolidatedMultiOrderTripLegacyAsync(new(1, new() { noInciso.Value!.Id, noBooking.Value!.Id }, "desp"));
        consol.IsSuccess.Should().BeTrue();
        consol.Value!.OrdersLinkedCount.Should().Be(2);
        consol.Value.ConsolidatedTripId.Should().BeGreaterThan(8000);
    }

    [Fact]
    public async Task L966_CarrierPermitDispatch_ShouldValidateSuatDuplicateLetterDatesRoutesAndXmlDelete()
    {
        await using var ctx = CreateDbContext();
        var fleet = CreateFleetService(ctx);
        var d1 = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var d2 = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc);

        var p1 = await fleet.SaveCarrierPermitDispatchLegacyAsync(new(
            1, "PERM-1", 55, "Autotransportes Permisionario SA", HasRoutes: false, AllowUndefinedDates: false, PickupDateUtc: d2, UnloadDateUtc: d1, PurchaseOrderRef: "SUAT-55", CarrierXmlAttached: true, User: "log"));
        var p2 = await fleet.SaveCarrierPermitDispatchLegacyAsync(new(
            1, "PERM-2", 55, "Autotransportes Permisionario SA", HasRoutes: true, AllowUndefinedDates: false, PickupDateUtc: d1, UnloadDateUtc: d1, PurchaseOrderRef: "SUAT-99", InstructionLetterFolio: "CI-900", User: "log"));

        var suatClash = await fleet.AssignInstructionLetterLegacyAsync(new(1, p1.Value!.Id, "SUAT-55", "log"));
        suatClash.ErrorCode.Should().Be("SUAT_CONFLICT");

        var dupLetter = await fleet.AssignInstructionLetterLegacyAsync(new(1, p1.Value!.Id, "CI-900", "log"));
        dupLetter.ErrorCode.Should().Be("DUPLICATE_INSTRUCTION_LETTER");

        var noRoutes = await fleet.GenerateCarrierInstructionDispatchLegacyAsync(1, p1.Value!.Id, validateRoutesRule: true, "log");
        noRoutes.ErrorCode.Should().Be("MISSING_ROUTES");

        var fixedRoutes = await fleet.SaveCarrierPermitDispatchLegacyAsync(new(
            1, "PERM-1", 55, "Autotransportes Permisionario SA", HasRoutes: true, AllowUndefinedDates: false, PickupDateUtc: d2, UnloadDateUtc: d1, PurchaseOrderRef: "SUAT-55", CarrierXmlAttached: true, User: "log"));
        (await fleet.GenerateCarrierInstructionDispatchLegacyAsync(1, fixedRoutes.Value!.Id)).ErrorCode.Should().Be("LOAD_DATE_AFTER_UNLOAD");
        (await fleet.GenerateCarrierInstructionDispatchLegacyAsync(1, p2.Value!.Id)).ErrorCode.Should().Be("LOAD_DATE_EQUALS_UNLOAD");

        var delXml = await fleet.DeleteCarrierXmlLegacyAsync(1, fixedRoutes.Value!.Id, "log");
        delXml.Value!.CarrierXmlAttached.Should().BeFalse();

        var p3 = await fleet.SaveCarrierPermitDispatchLegacyAsync(new(
            1, "PERM-3", 55, "Autotransportes Permisionario SA", HasRoutes: true, AllowUndefinedDates: false, PickupDateUtc: d1, UnloadDateUtc: d2, PurchaseOrderRef: "SUAT-77", User: "log"));
        var okGen = await fleet.GenerateCarrierInstructionDispatchLegacyAsync(1, p3.Value!.Id, validateRoutesRule: true, "log");
        okGen.IsSuccess.Should().BeTrue();
        okGen.Value!.InstructionStatus.Should().Be("GENERADA");
        okGen.Value.AssignmentId.Should().BeGreaterThan(9000);
    }
}
