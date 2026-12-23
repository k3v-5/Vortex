using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public partial class TripInTransitAuditTests
{
    [Fact]
    public async Task AuthorizeTripModification_ShouldApplyResourceChanges_AndSyncAssignmentOrder()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var assignment = new AssignmentOrder(701, 1, "OA", "FOL-701", "SENCILLO", "Mty", "Qro");
        assignment.AssignResources(10, 40, "REM-10", null);
        context.AssignmentOrders.Add(assignment);

        var modification = new TripInTransitModification
        {
            CompanyId = 1,
            TripAssignmentId = 701,
            WaybillNumber = "FOL-701",
            PreviousTractorId = 10,
            PreviousTractorCode = "TR-10",
            NewTractorId = 12,
            NewTractorCode = "TR-12",
            PreviousOperatorId = 40,
            NewOperatorId = 45,
            NewOperatorName = "Luis Mendoza",
            ModificationType = "OPERATOR_REASSIGNMENT",
            Reason = "Enfermedad súbita del chofer",
            AuditDigestSha256 = "VTX-TRANSIT-STD-12345",
            CreatedBy = "Trafico"
        };
        context.TripInTransitModifications.Add(modification);
        await context.SaveChangesAsync();

        var authRequest = new AuthorizeTripModificationRequest(
            ModificationId: modification.Id,
            Approve: true,
            PerformedBy: "JefeTrafico",
            RejectionReason: null
        );

        var result = await service.AuthorizeTripModificationAsync(authRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsAuthorized.Should().BeTrue();
        result.Value.OperationalStatus.Should().Be("MODIFICACION_APLICADA");

        var updatedAssignment = await context.AssignmentOrders.Include(a => a.Resources).FirstAsync(a => a.Id == 701);
        updatedAssignment.Resources.Should().NotBeNull();
        updatedAssignment.Resources!.UnitId.Should().Be(12);
        updatedAssignment.Resources!.PrimaryDriverId.Should().Be(45);
    }

    [Fact]
    public async Task ReopenTrip_ShouldSucceedForRecentTrip_AndFailIfAlreadySettled()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var reopenReq = new ReopenTripRequest(
            TripAssignmentId: 801,
            WaybillNumber: "CP-801",
            DaysSinceCompletion: 3,
            IsSettledOrInvoiced: false,
            Reason: "Ajuste de tiempos de descarga por demora no registrada",
            PerformedBy: "GerenteOperativo"
        );

        var result = await service.ReopenTripAsync(reopenReq, companyId: 1);
        result.IsSuccess.Should().BeTrue();

        var settledReq = new ReopenTripRequest(
            TripAssignmentId: 802,
            WaybillNumber: "CP-802",
            DaysSinceCompletion: 2,
            IsSettledOrInvoiced: true, 
            Reason: "Ajuste posterior a factura",
            PerformedBy: "GerenteOperativo"
        );

        var failResult = await service.ReopenTripAsync(settledReq, companyId: 1);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("liquidado o facturado");
    }

    [Fact]
    public async Task AdjustTripSchedule_ShouldRecordDeviation_AndGenerateAuditIntegrityHash()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var now = DateTime.UtcNow;
        var request = new CreateTripScheduleAdjustmentRequest(
            CompanyId: 1,
            TripAssignmentId: 901,
            TripLogId: 101,
            SegmentId: 1,
            WaybillNumber: "CP-901",
            ScheduleEventType: "DESTINATION_ARRIVAL",
            OriginalDateTimeUtc: now,
            AdjustedDateTimeUtc: now.AddHours(5.5),
            AdjustmentLocationType: "IN_TRANSIT",
            Justification: "Retén militar y congestionamiento en caseta Palmillas",
            DelayReasonCode: "TRAFFIC",
            ClientNotified: true,
            ClientNotificationMethod: "EMAIL"
        );

        var result = await service.AdjustTripScheduleAsync(request, "SupervisorRuta");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.DeviationHours.Should().BeApproximately(5.5m, 0.1m);
        result.Value.AuditDigestSha256.Should().StartWith("VTX-TRANSIT-STD-");

        var storedAdj = await context.TripScheduleAdjustments.FirstOrDefaultAsync(a => a.TripAssignmentId == 901);
        storedAdj.Should().NotBeNull();
        storedAdj!.ClientNotified.Should().BeTrue();
    }

    [Fact]
    public async Task CancelRealArrival_ShouldCreateCancellationAuditRecord()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var cancelReq = new CancelRealArrivalRequest(
            TripAssignmentId: 902,
            TripLogId: 102,
            WaybillNumber: "CP-902",
            Reason: "Operador marcó llegada por error antes de ingresar a báscula de cliente",
            PerformedBy: "MonitoreoGPS"
        );

        var result = await service.CancelRealArrivalAsync(cancelReq, companyId: 1);

        result.IsSuccess.Should().BeTrue();

        var stored = await context.TripScheduleAdjustments.FirstOrDefaultAsync(a => a.TripAssignmentId == 902 && a.IsCancelledArrival);
        stored.Should().NotBeNull();
        stored!.CancellationReason.Should().Contain("báscula");
    }

    [Fact]
    public async Task DisperseSupplyToTrip_ShouldEnforceIso17712Seals_ForCompany2()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var nonIsoReq = new DisperseSupplyToTripRequest(
            CompanyId: 2,
            TripAssignmentId: 1001,
            WaybillNumber: "EXP-1001",
            RequiredSupplyId: 1,
            SupplyName: "SELLO DE BARRIL ESTANDAR",
            DispersedQuantity: 2,
            UnitOfMeasure: "PZA",
            SerialNumbersOrTags: "SELLO-STD-9912", 
            DispersedToOperatorId: 44,
            DispersedToOperatorName: "Mateo Cruz",
            DispersedToSubcontractorVendorId: null,
            SubcontractorVendorName: null,
            DispersedBy: "Almacenista",
            AuditNotes: "Dispersión a rampa"
        );

        var failResult = await service.DisperseSupplyToTripAsync(nonIsoReq);
        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("Seguridad Regla");

        var validIsoReq = nonIsoReq with
        {
            SerialNumbersOrTags = "ISO17712-BOLT-MX2026-8812, ISO17712-BOLT-MX2026-8813"
        };

        var passResult = await service.DisperseSupplyToTripAsync(validIsoReq);
        passResult.IsSuccess.Should().BeTrue();
        passResult.Value!.SerialNumbersOrTags.Should().Contain("ISO17712");
    }

    [Fact]
    public async Task ReleaseResource_ShouldLogImmutableAuditTrail()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var releaseReq = new ReleaseTripResourceRequest(
            CompanyId: 1,
            TripAssignmentId: 1101,
            WaybillNumber: "FOL-1101",
            ResourceType: "TRACTOR",
            ResourceId: 88,
            ResourceCode: "TR-88",
            Reason: "Unidad finalizó descarga anticipadamente y pasa a disponible",
            PerformedBy: "JefePatio"
        );

        var result = await service.ReleaseResourceAsync(releaseReq);

        result.IsSuccess.Should().BeTrue();

        var log = await context.TripInTransitAuditLogs.FirstOrDefaultAsync(l => l.TripAssignmentId == 1101 && l.ActionType == "RESOURCE_RELEASE");
        log.Should().NotBeNull();
        log!.PreviousValue.Should().Be("TR-88");
        log.NewValue.Should().Be("LIBERADO_SIN_VIAJE_ACTIVO");
    }

    [Fact]
    public async Task Catalogs_ShouldEnforceUniqueCodes()
    {
        using var context = CreateInMemoryDbContext();
        var service = CreateService(context);

        var supplyReq = new CreateTripRequiredSupplyRequest(
            CompanyId: 1,
            ProductId: 200,
            ItemCode: "SELLO-BOTON",
            ItemName: "Sello de Botón Fiscal",
            DefaultRequiredQuantity: 2,
            UnitOfMeasure: "PZA",
            ItemCategory: "SECURITY_SEAL",
            RequiresSerialNumberAudit: true,
            Remarks: "Uso general"
        );

        var firstSupply = await service.CreateRequiredSupplyAsync(supplyReq, "Admin");
        firstSupply.IsSuccess.Should().BeTrue();

        var dupSupply = await service.CreateRequiredSupplyAsync(supplyReq, "Admin");
        dupSupply.IsSuccess.Should().BeFalse();
        dupSupply.Error.Should().Contain("Ya existe");

        var moveReq = new CreateTripMovementTypeRequest(
            CompanyId: 1,
            MovementCode: "RESCATE",
            Description: "Movimiento de auxilio y rescate mecánico de viaje",
            OperatorRateAmount: 1500.0m,
            IsLoaded: false,
            RequiresCustomerOrder: false
        );

        var firstMove = await service.CreateMovementTypeAsync(moveReq, "Admin");
        firstMove.IsSuccess.Should().BeTrue();

        var dupMove = await service.CreateMovementTypeAsync(moveReq, "Admin");
        dupMove.IsSuccess.Should().BeFalse();
        dupMove.Error.Should().Contain("Ya existe");
    }
}
