using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0199ServiceRequestsAndViaticosTests
{
    private static VortexDbContext CreateDb(string name) =>
        new(new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"{name}_{Guid.NewGuid()}")
            .Options);

    private static WorkshopService CreateWorkshopService(VortexDbContext db, int companyId, int replicationLimit = 3)
    {
        var tenantMock = new Mock<ITenantContext>();
        tenantMock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        tenantMock.Setup(t => t.CurrentUser).Returns("OPS_D0199");

        var policyMock = new Mock<ITenantPolicyProvider>();
        policyMock.Setup(p => p.GetRuleValueAsync(companyId, "LIMITE_REPLICAS_SOLICITUD_SERVICIO", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(replicationLimit);

        return new WorkshopService(
            db,
            policyMock.Object,
            tenantMock.Object,
            Mock.Of<IValidator<CreateMaintenanceRoutinePlanRequest>>(),
            Mock.Of<IValidator<CreateWorkshopStandardTaskRequest>>(),
            Mock.Of<IValidator<CreateWorkshopAppointmentRequest>>(),
            Mock.Of<IValidator<CreateExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<AuthorizeExternalWorkshopOrderRequest>>(),
            Mock.Of<IValidator<StartWorkshopTaskTimeLogRequest>>(),
            Mock.Of<IValidator<UpdateWorkshopStandardTaskRequest>>());
    }

    [Fact]
    public async Task L479_AbcSolicitudesServicio_Should_ManageSubTypesBoxLinesTrailersPlacementLock_AndBoundedReplication()
    {
        using var db = CreateDb("D0199_ServicePlacement");
        var service = CreateWorkshopService(db, 50, replicationLimit: 3);

        var shownSub = await service.SaveUnitSubTypeForServiceRequestLegacyAsync(50, new SaveFleetUnitSubTypeRequest(
            0, 50, "Caja Seca 53'", 28, 1, "REMOLQUE", false, true, "OPS"), "OPS");
        var hiddenSub = await service.SaveUnitSubTypeForServiceRequestLegacyAsync(50, new SaveFleetUnitSubTypeRequest(
            0, 50, "Patin Yard", 10, 2, "PATIO", false, false, "OPS"), "OPS");

        shownSub.IsSuccess.Should().BeTrue();
        hiddenSub.IsSuccess.Should().BeTrue();
        var subList = await service.ListUnitSubTypesForServiceRequestLegacyAsync(50);
        subList.Value!.Select(s => s.Name).Should().BeEquivalentTo(["Caja Seca 53'"]);

        (await service.SaveTrailerBoxLineLegacyAsync(50, new SaveTrailerBoxLineRequest(0, 50, "DRY53", "Linea Seca 53 Pies", "OPS"), "OPS"))
            .IsSuccess.Should().BeTrue();
        (await service.ListTrailerBoxLinesLegacyAsync(50)).Value!.Should().ContainSingle(l => l.Code == "DRY53");

        var activeTrailer = new Unit { CompanyId = 50, EconomicNumber = "REM-5301", UnitType = "CAJA 53", Brand = "WABASH", Status = "DISPONIBLE" };
        var retiredTrailer = new Unit { CompanyId = 50, EconomicNumber = "REM-9999", UnitType = "CAJA 53", Brand = "UTILITY", Status = "BAJA" };
        db.Units.AddRange(activeTrailer, retiredTrailer);
        await db.SaveChangesAsync();

        var foundTrailers = await service.FindAvailableTrailersForServiceLegacyAsync(50, "REM", null);
        foundTrailers.Value!.Should().ContainSingle(t => t.EconomicNumber == "REM-5301");

        var created = await service.SaveServicePlacementRequestLegacyAsync(50, new SaveServicePlacementRequestLegacy(
            0, 50, DateTime.UtcNow.AddDays(1), "Caja Seca 53'", "Ejecutivo Exportacion", "DRY53", "Colocar en rampa 4",
            10, "Planta Monterrey", null, null, 200, 300, null, null, null, "OPS"), "OPS");
        created.IsSuccess.Should().BeTrue();
        created.Value!.Status.Should().Be("REGISTRADO");

        var overLimit = await service.ReplicateServicePlacementRequestLegacyAsync(50, created.Value.Id,
            new ReplicateServicePlacementRequestPayload(4, DateTime.UtcNow.AddDays(2), "OPS"), "OPS");
        overLimit.IsSuccess.Should().BeFalse();
        overLimit.Error.Should().Contain("límite");

        var replicated = await service.ReplicateServicePlacementRequestLegacyAsync(50, created.Value.Id,
            new ReplicateServicePlacementRequestPayload(3, DateTime.UtcNow.AddDays(2), "OPS"), "OPS");
        replicated.IsSuccess.Should().BeTrue();
        replicated.Value!.Should().HaveCount(3);
        replicated.Value!.Should().OnlyContain(r => r.ReplicatedFromRequestId == created.Value.Id && r.Status == "REGISTRADO");

        var placed = await service.PlaceServiceRequestLegacyAsync(50, created.Value.Id,
            new PlaceServiceRequestPayload(activeTrailer.Id, "REM-5301", 1, 2, "Colocada OK", "PATIO"), "PATIO");
        placed.IsSuccess.Should().BeTrue();
        placed.Value!.Status.Should().Be("COLOCADO");
        placed.Value.PlacedAtUtc.Should().NotBeNull();

        (await service.SaveServicePlacementRequestLegacyAsync(50, new SaveServicePlacementRequestLegacy(
            created.Value.Id, 50, DateTime.UtcNow, "Caja Seca 53'", "Otro", "DRY53", "Edit", 10, null, null, null, null, null, null, null, null, "OPS"), "OPS"))
            .IsSuccess.Should().BeFalse();

        var delPlaced = await service.DeleteServicePlacementRequestLegacyAsync(50, created.Value.Id, "OPS");
        delPlaced.IsSuccess.Should().BeFalse();
        delPlaced.Error.Should().Contain("colocada");

        (await service.DeleteServicePlacementRequestLegacyAsync(50, replicated.Value![0].Id, "OPS")).IsSuccess.Should().BeTrue();
        (await service.PickServicePlacementRequestsLegacyAsync(50, "REM-5301")).Value!.Should().ContainSingle();
    }

    [Fact]
    public async Task L480_AbcSolicitudViaticos_Should_RecalculateUsingExactSpFormulasForConRutaAndSinRuta()
    {
        using var db = CreateDb("D0199_ViaticoRecalc");
        var service = new DriverTravelExpenseService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<DriverTravelExpenseService>.Instance);

        var start = new DateTime(2026, 11, 1, 8, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 11, 5, 18, 0, 0, DateTimeKind.Utc);
        var futureEff = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc);

        await service.SaveTravelAllowanceRateScheduleLegacyAsync(60, new SaveTravelAllowanceRateScheduleRequest(
            0, 60, "EFECTIVO", "EFECTIVO", "DIARIO", "A", 250m, futureEff, true, "ADMIN"), "ADMIN");
        await service.SaveTravelAllowanceRateScheduleLegacyAsync(60, new SaveTravelAllowanceRateScheduleRequest(
            0, 60, "ALIM", "ALIMENTOS", "DIARIO", "A", 150m, futureEff, true, "ADMIN"), "ADMIN");
        await service.SaveTravelAllowanceRateScheduleLegacyAsync(60, new SaveTravelAllowanceRateScheduleRequest(
            0, 60, "CASETA", "CASETAS SALIDA/REGRESO", "SALIDA_REGRESO", "A", 100m, futureEff, true, "ADMIN"), "ADMIN");
        await service.SaveTravelAllowanceRateScheduleLegacyAsync(60, new SaveTravelAllowanceRateScheduleRequest(
            0, 60, "HOTEL", "HOSPEDAJE", "HOSPEDAJE", "A", 600m, futureEff, true, "ADMIN"), "ADMIN");
        await service.SaveTravelAllowanceRateScheduleLegacyAsync(60, new SaveTravelAllowanceRateScheduleRequest(
            0, 60, "OLD", "TARIFA B IGNORADA", "DIARIO", "B", 999m, futureEff, true, "ADMIN"), "ADMIN");

        var adv = new DriverTravelAdvance
        {
            CompanyId = 60, Folio = "VIA-60-1", OperatorEmployeeId = 500, OperatorName = "Operador Prueba",
            DepartureDateUtc = start, EstimatedReturnDateUtc = end, Status = DriverAdvanceStatus.SOLICITADO
        };
        db.DriverTravelAdvances.Add(adv);
        await db.SaveChangesAsync();

        var fourDayConRuta = await service.RecalculateViaticoRequestedBalanceLegacyAsync(60,
            new RecalculateViaticoBalanceRequest(adv.Id, "CON_RUTA", start, end, "DISP"), "DISP");
        fourDayConRuta.IsSuccess.Should().BeTrue();
        fourDayConRuta.Value!.NumDays.Should().Be(4);
        fourDayConRuta.Value.Lines.Should().HaveCount(4);
        fourDayConRuta.Value.TotalRequestedAmount.Should().Be(4 * 250m + 4 * 150m + 2 * 100m + 3 * 600m);

        var zeroDayConRuta = await service.RecalculateViaticoRequestedBalanceLegacyAsync(60,
            new RecalculateViaticoBalanceRequest(adv.Id, "CON_RUTA", end, end, "DISP"), "DISP");
        zeroDayConRuta.IsSuccess.Should().BeTrue();
        zeroDayConRuta.Value!.NumDays.Should().Be(0);
        zeroDayConRuta.Value.TotalRequestedAmount.Should().Be(1 * 250m + 1 * 150m + 2 * 100m + 0 * 600m);

        var sinRuta = await service.RecalculateViaticoRequestedBalanceLegacyAsync(60,
            new RecalculateViaticoBalanceRequest(adv.Id, "SIN_RUTA", start, end, "DISP"), "DISP");
        sinRuta.IsSuccess.Should().BeTrue();
        sinRuta.Value!.Lines.Should().ContainSingle(l => l.ConceptName == "EFECTIVO");
        sinRuta.Value.TotalRequestedAmount.Should().Be(1000m);

        var persistedAdv = await db.DriverTravelAdvances.FindAsync(adv.Id);
        persistedAdv!.RequestedAmount.Should().Be(1000m);
        db.DriverTravelAdvanceAllowanceLines.Count(l => l.DriverTravelAdvanceId == adv.Id && !l.IsDeleted).Should().Be(1);
    }

    [Fact]
    public async Task L481_AbcSolicitudViaticosUnir_Should_GenerateV3_AndConsolidatePendingRequests()
    {
        using var db = CreateDb("D0199_ViaticoUnion");
        var service = new DriverTravelExpenseService(db, Mock.Of<ITenantPolicyProvider>(), NullLogger<DriverTravelExpenseService>.Instance);

        var eff = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        await service.SaveTravelAllowanceRateScheduleLegacyAsync(61, new SaveTravelAllowanceRateScheduleRequest(
            0, 61, "EFECTIVO", "EFECTIVO", "DIARIO", "A", 300m, eff, true, "ADM"), "ADM");

        var start = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2026, 11, 3, 0, 0, 0, DateTimeKind.Utc);

        var v3Viatico = await service.GenerateReimbursementOrViaticoRequestV3LegacyAsync(61, new GenerateReimbursementOrViaticoRequestV3(
            0, 61, 801, "Pedro Navajas", 12, "TR-12", start, end, end, "Viaje Laredo", null, 61, "VIATICOS", "Flete", null, 2, true, "ADM"),
            "ADM");
        v3Viatico.IsSuccess.Should().BeTrue();
        v3Viatico.Value!.RequestedAmount.Should().Be(600m);
        v3Viatico.Value.AllowanceLinesCreated.Should().Be(1);

        var masterAdv = new DriverTravelAdvance
        {
            CompanyId = 61, Folio = "VIA-M", OperatorEmployeeId = 801, OperatorName = "Pedro Navajas",
            RequestedAmount = 1000m, AuthorizedAmount = 1000m, DisbursedAmount = 1000m, VerifiedAmount = 400m, BalanceAmount = 600m,
            Status = DriverAdvanceStatus.EN_COMPROBACION
        };
        var childA = new DriverTravelAdvance
        {
            CompanyId = 61, Folio = "VIA-C1", OperatorEmployeeId = 801, OperatorName = "Pedro Navajas",
            RequestedAmount = 500m, AuthorizedAmount = 500m, DisbursedAmount = 500m, VerifiedAmount = 200m, BalanceAmount = 300m,
            Status = DriverAdvanceStatus.DISPERSADO
        };
        var liquidated = new DriverTravelAdvance
        {
            CompanyId = 61, Folio = "VIA-LIQ", OperatorEmployeeId = 801, OperatorName = "Pedro Navajas",
            Status = DriverAdvanceStatus.LIQUIDADO
        };
        db.DriverTravelAdvances.AddRange(masterAdv, childA, liquidated);
        await db.SaveChangesAsync();

        db.TravelExpenseProofs.AddRange(
            new TravelExpenseProof { CompanyId = 61, DriverTravelAdvanceId = masterAdv.Id, DocumentFolio = "F-1", DocumentDateUtc = end, TotalAmount = 220m, Status = ExpenseProofStatus.AUTORIZADO_CONTABILIDAD },
            new TravelExpenseProof { CompanyId = 61, DriverTravelAdvanceId = masterAdv.Id, DocumentFolio = "F-2", DocumentDateUtc = end, TotalAmount = 999m, Status = ExpenseProofStatus.RECHAZADO });
        await db.SaveChangesAsync();

        var reimbV3 = await service.GenerateReimbursementOrViaticoRequestV3LegacyAsync(61, new GenerateReimbursementOrViaticoRequestV3(
            masterAdv.Id, 61, 801, "Pedro Navajas", null, null, start, end, end, "Reembolso", null, 61, "REEMBOLSOS", null, null, 1, false, "ADM"),
            "ADM");
        reimbV3.IsSuccess.Should().BeTrue();
        reimbV3.Value!.RequestedAmount.Should().Be(220m);

        var pendingList = await service.ListPendingViaticosForUnionLegacyAsync(61, 801, null);
        pendingList.Value!.Select(p => p.Folio).Should().Contain("VIA-C1").And.NotContain("VIA-LIQ");

        (await service.SaveViaticosUnionLegacyAsync(61, new SaveViaticosUnionRequest(masterAdv.Id, [masterAdv.Id], null, "ADM"), "ADM"))
            .IsSuccess.Should().BeFalse();
        (await service.SaveViaticosUnionLegacyAsync(61, new SaveViaticosUnionRequest(masterAdv.Id, [liquidated.Id], null, "ADM"), "ADM"))
            .IsSuccess.Should().BeFalse();

        var joined = await service.SaveViaticosUnionLegacyAsync(61, new SaveViaticosUnionRequest(
            masterAdv.Id, [childA.Id], "Consolidación semana 45", "TESORERIA"), "TESORERIA");
        joined.IsSuccess.Should().BeTrue();
        joined.Value!.LinkedCount.Should().Be(1);
        joined.Value.ConsolidatedDisbursedAmount.Should().Be(1500m);
        joined.Value.ConsolidatedVerifiedAmount.Should().Be(600m);
        joined.Value.ConsolidatedBalanceAmount.Should().Be(900m);

        var updatedChild = await db.DriverTravelAdvances.FindAsync(childA.Id);
        updatedChild!.Status.Should().Be(DriverAdvanceStatus.CANCELADO);
        updatedChild.IsConsolidated.Should().BeTrue();
        updatedChild.ParentAdvanceId.Should().Be(masterAdv.Id);

        (await service.SaveViaticosUnionLegacyAsync(61, new SaveViaticosUnionRequest(masterAdv.Id, [childA.Id], "Duplicado", "ADM"), "ADM"))
            .IsSuccess.Should().BeFalse();

        (await service.ListJoinedViaticoUnionLinksLegacyAsync(61, masterAdv.Id)).Value!.Should().ContainSingle(l => l.JoinedFolio == "VIA-C1");
    }
}
