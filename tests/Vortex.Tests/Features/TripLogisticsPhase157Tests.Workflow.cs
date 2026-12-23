using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Services;
using Vortex.Application.Features.TripLogistics.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Vortex.Common.Results;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public partial class TripLogisticsPhase157Tests
{
    [Fact]
    public async Task CreateCargoLashingAssignment_RegistersLashingHoursAndCost()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var request = new CreateCargoLashingAssignmentRequest(
            TripMasterLogId: 1,
            AssignmentOrderId: 501,
            WorkerId: 88,
            WorkerName: "Marcos Villanueva",
            LashingDateUtc: DateTime.UtcNow,
            ShiftType: "NOCTURNO",
            DaytimeHours: 2,
            NighttimeHours: 4,
            MealAllowanceIncluded: true,
            IsForeignLashing: false,
            IsHoliday: false,
            LaborCost: 850m,
            Notes: "Trincado de rollos de acero con cadenas"
        );

        var result = await service.CreateLashingAssignmentAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.WorkerName.Should().Be("Marcos Villanueva");
        result.Value.LaborCost.Should().Be(850m);
        result.Value.Status.Should().Be("APLICADO");
    }

    [Fact]
    public async Task CreateEmptyLeg_AndAuthorize_Lifecycle()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var request = new CreateTripEmptyLegRequest(
            TripMasterLogId: 1,
            AssignmentOrderId: 501,
            ReasonConcept: "REPOSICION_EQUIPO",
            OriginCity: "Saltillo",
            DestinationCity: "Ramos Arizpe",
            AuthorizedKm: 35,
            ActualKm: 32,
            AuthorizedFuelLiters: 15,
            JustificationNotes: "Reposición para cargar en planta automotriz"
        );

        var createResult = await service.CreateEmptyLegAsync(request);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.Status.Should().Be("AUTORIZADO"); 

        var authRequest = new AuthorizeTripEmptyLegRequest(
            AuthorizerUser: "SupervisorTrafico1",
            IsAuthorized: true,
            JustificationNotes: "Validado en sistema de programación"
        );

        var authResult = await service.AuthorizeEmptyLegAsync(createResult.Value.Id, authRequest);
        authResult.IsSuccess.Should().BeTrue();
        authResult.Value.AuthorizerUser.Should().Be("SupervisorTrafico1");
        authResult.Value.IsAuthorized.Should().BeTrue();
    }

    [Fact]
    public async Task CreateTripCancellation_SetsMasterLogToCancelada_AndDictamines()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var masterLog = new TripMasterLog
        {
            CompanyId = 1,
            Folio = "BIT-CANCEL-01",
            Series = "BIT",
            AssignmentOrderId = 999,
            UnitId = 12,
            UnitEconomicNumber = "TR-104",
            PrimaryOperatorId = 32,
            PrimaryOperatorName = "Pedro Méndez",
            OriginTerminal = "Toluca",
            DestinationTerminal = "Puebla",
            Status = "PROGRAMADA"
        };
        dbContext.TripMasterLogs.Add(masterLog);
        await dbContext.SaveChangesAsync();

        var cancelRequest = new CreateTripCancellationRequest(
            TripMasterLogId: masterLog.Id,
            AssignmentOrderId: 999,
            CancellationReason: "CANCELACION_CLIENTE",
            DetailedComments: "Cliente canceló orden de carga por paro de planta",
            CancellationDateUtc: DateTime.UtcNow,
            PenaltyAmount: 2500m,
            IsCustomerPenalized: true
        );

        var result = await service.CreateCancellationAsync(cancelRequest);
        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("PENDIENTE_DICTAMEN");

        var updatedMaster = await dbContext.TripMasterLogs.FindAsync(masterLog.Id);
        updatedMaster!.Status.Should().Be("CANCELADA");

        var dictamenRequest = new DictamineTripCancellationRequest(
            Status: "APROBADA",
            DictamenNotes: "Se emite cargo por cancelación al cliente",
            DictaminedByUser: "GerenteOperaciones"
        );

        var dictamenResult = await service.DictamineCancellationAsync(result.Value.Id, dictamenRequest);
        dictamenResult.IsSuccess.Should().BeTrue();
        dictamenResult.Value.Status.Should().Be("APROBADA");
        dictamenResult.Value.DictaminedByUser.Should().Be("GerenteOperaciones");
    }

    [Fact]
    public async Task CreateFuelConciliation_DiscrepancyGeneratesObservedStatus()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var masterLog = new TripMasterLog
        {
            CompanyId = 1,
            Folio = "BIT-DIESEL-01",
            Series = "BIT",
            AssignmentOrderId = 888,
            UnitId = 15,
            UnitEconomicNumber = "TR-105",
            PrimaryOperatorId = 33,
            PrimaryOperatorName = "Raúl Castro",
            OriginTerminal = "Veracruz",
            DestinationTerminal = "CDMX",
            EstimatedFuelLiters = 200m,
            Status = "EN_TRANSITO"
        };
        dbContext.TripMasterLogs.Add(masterLog);
        await dbContext.SaveChangesAsync();

        var fuelRequest = new CreateTripFuelConciliationRequest(
            TripMasterLogId: masterLog.Id,
            AssignmentOrderId: 888,
            FuelVoucherFolio: "VALE-D-9988",
            GasStationName: "Gasolinera Las Cumbres",
            FuelDateUtc: DateTime.UtcNow,
            Liters: 350m,
            PricePerLiter: 24.50m,
            TotalAmount: 8575m,
            OdometerAtRefuel: 230400m,
            Notes: "Carga adicional en autopista"
        );

        var result = await service.CreateFuelConciliationAsync(fuelRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("OBSERVADO");
        result.Value.IsConciliated.Should().BeFalse();
        result.Value.Notes.Should().Contain("[OBSERVACIÓN DE POLÍTICA]");
    }

    [Fact]
    public async Task CustomerOrderLink_AndObservationRecord_SaveSuccessfully()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        var orderLinkRequest = new CreateTripCustomerOrderLinkRequest(
            TripMasterLogId: 1,
            AssignmentOrderId: 501,
            CustomerOrderId: 7001,
            CustomerName: "Acero y Perfiles S.A.",
            DistributorCode: "DIST-NORTE",
            DeliverySequence: 1,
            PiecesCount: 24,
            GrossWeightKg: 18500m,
            DeliveryStatus: "PROGRAMADO",
            Notes: "Entrega primera parada"
        );

        var linkResult = await service.CreateCustomerOrderLinkAsync(orderLinkRequest);
        linkResult.IsSuccess.Should().BeTrue();
        linkResult.Value.CustomerName.Should().Be("Acero y Perfiles S.A.");

        var obsRequest = new CreateTripEventObservationRequest(
            TripMasterLogId: 1,
            AssignmentOrderId: 501,
            EventType: "CITA_CARGA",
            EventTimestampUtc: DateTime.UtcNow,
            DelayMinutes: 0,
            DelayChargedTo: "NINGUNO",
            Notes: "Unidad arriba en tiempo y forma a cita de carga",
            AttachmentUrl: "https://evidencias.vortex.com/doc-123.pdf",
            CreatedByUser: "MonitoreoTurnoA"
        );

        var obsResult = await service.CreateObservationAsync(obsRequest);
        obsResult.IsSuccess.Should().BeTrue();
        obsResult.Value.EventType.Should().Be("CITA_CARGA");
    }

    [Fact]
    public async Task GetSummary_ReturnsAccurateMetrics()
    {
        var (service, dbContext, _) = CreateTestEnvironment(1);

        dbContext.TripMasterLogs.AddRange(
            new TripMasterLog { CompanyId = 1, Folio = "B1", UnitEconomicNumber = "U1", PrimaryOperatorName = "O1", OriginTerminal = "A", DestinationTerminal = "B", Status = "EN_TRANSITO" },
            new TripMasterLog { CompanyId = 1, Folio = "B2", UnitEconomicNumber = "U2", PrimaryOperatorName = "O2", OriginTerminal = "A", DestinationTerminal = "B", Status = "COMPLETADA" }
        );

        dbContext.CargoLashingAssignments.Add(
            new CargoLashingAssignment { CompanyId = 1, TripMasterLogId = 1, WorkerName = "W1", ShiftType = "DIURNO", LaborCost = 500m }
        );

        dbContext.TripEmptyLegRecords.Add(
            new TripEmptyLegRecord { CompanyId = 1, TripMasterLogId = 1, ReasonConcept = "REPOSICION", OriginCity = "A", DestinationCity = "B", AuthorizedKm = 50 }
        );

        dbContext.TripFuelConciliationRecords.Add(
            new TripFuelConciliationRecord { CompanyId = 1, TripMasterLogId = 1, FuelVoucherFolio = "V1", GasStationName = "G1", Liters = 100m, TotalAmount = 2400m, IsConciliated = true }
        );

        await dbContext.SaveChangesAsync();

        var summaryResult = await service.GetSummaryAsync();

        summaryResult.IsSuccess.Should().BeTrue();
        var s = summaryResult.Value;
        s.TotalMasterLogs.Should().Be(2);
        s.ActiveInTransitLogs.Should().Be(1);
        s.CompletedLogs.Should().Be(1);
        s.TotalCargoLashings.Should().Be(1);
        s.TotalEmptyLegs.Should().Be(1);
        s.TotalConciliatedFuelRecords.Should().Be(1);
        s.TotalConciliatedLiters.Should().Be(100m);
        s.TotalConciliatedAmount.Should().Be(2400m);
    }

}
