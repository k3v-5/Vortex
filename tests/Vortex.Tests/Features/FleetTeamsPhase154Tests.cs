using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.FleetTeams.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public class FleetTeamsPhase154Tests
{
    private VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        return new VortexDbContext(options, tenantContextMock.Object);
    }

    private (FleetTeamAndCrewService Service, VortexDbContext DbContext) CreateService(int companyId = 1)
    {
        var db = CreateInMemoryDbContext();

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IFleetTeamAndCrewPolicy>(1))
            .Returns(new DefaultFleetTeamAndCrewPolicy());
        policyProviderMock.Setup(p => p.GetPolicy<IFleetTeamAndCrewPolicy>(2))
            .Returns(new StrictProfileFleetTeamAndCrewPolicy());

        var service = new FleetTeamAndCrewService(
            db,
            policyProviderMock.Object,
            tenantContextMock.Object,
            NullLogger<FleetTeamAndCrewService>.Instance,
            new CreateOrUpdateFleetTeamCrewRequestValidator(),
            new CreateOrUpdateUnitStatusRequestValidator(),
            new RecordUnitStatusTransitionRequestValidator(),
            new CreateOrUpdateUnitGroupRequestValidator(),
            new CreateOrUpdateUnitCategoryRequestValidator(),
            new CreateOrUpdateForeignUnitRequestValidator(),
            new RegisterShiftLogRequestValidator(),
            new ModifyAssignedUnitOrOperatorRequestValidator()
        );

        return (service, db);
    }

    [Fact]
    public void DefaultPolicy_ValidateTeamComposition_SucceedsWithValidData()
    {
        var policy = new DefaultFleetTeamAndCrewPolicy();
        var team = new FleetTeamCrew
        {
            TractorUnitId = 1,
            TractorUnitEconomicNumber = "TR-101",
            PrimaryOperatorId = 10,
            PrimaryOperatorName = "Juan Pérez",
            SecondaryOperatorId = 11,
            SecondaryOperatorName = "Carlos López"
        };

        var valid = policy.ValidateTeamComposition(team, out var error);

        valid.Should().BeTrue();
        error.Should().BeEmpty();
    }

    [Fact]
    public void DefaultPolicy_ValidateTeamComposition_FailsWhenOperatorsAreSame()
    {
        var policy = new DefaultFleetTeamAndCrewPolicy();
        var team = new FleetTeamCrew
        {
            TractorUnitId = 1,
            TractorUnitEconomicNumber = "TR-101",
            PrimaryOperatorId = 10,
            PrimaryOperatorName = "Juan Pérez",
            SecondaryOperatorId = 10,
            SecondaryOperatorName = "Juan Pérez"
        };

        var valid = policy.ValidateTeamComposition(team, out var error);

        valid.Should().BeFalse();
        error.Should().Contain("no puede ser el mismo");
    }

    [Fact]
    public void SpecializedPolicy_ValidateTeamComposition_RequiresSecondaryOperator()
    {
        var policy = new StrictProfileFleetTeamAndCrewPolicy();
        var team = new FleetTeamCrew
        {
            TractorUnitId = 1,
            TractorUnitEconomicNumber = "TR-202",
            PrimaryOperatorId = 20,
            PrimaryOperatorName = "Roberto Garza",
            SecondaryOperatorId = null
        };

        var valid = policy.ValidateTeamComposition(team, out var error);

        valid.Should().BeFalse();
        error.Should().Contain("requiere obligatoriamente un segundo operador");
    }

    [Fact]
    public void DefaultPolicy_ValidateShiftHours_EnforcesNom087MaxHours()
    {
        var policy = new DefaultFleetTeamAndCrewPolicy();

        var validBelow = policy.ValidateShiftHours(4.5m, out var errBelow);
        var validAbove = policy.ValidateShiftHours(6.0m, out var errAbove);

        validBelow.Should().BeTrue();
        validAbove.Should().BeFalse();
        errAbove.Should().Contain("Horas de Servicio");
    }

    [Fact]
    public void SpecializedPolicy_ValidateShiftHours_EnforcesCtpatMaxHours()
    {
        var policy = new StrictProfileFleetTeamAndCrewPolicy();

        var valid4 = policy.ValidateShiftHours(4.0m, out var err4);
        var valid5 = policy.ValidateShiftHours(5.0m, out var err5);

        valid4.Should().BeTrue();
        valid5.Should().BeFalse();
        err5.Should().Contain("Seguridad");
    }

    [Fact]
    public void SpecializedPolicy_ValidateStatusTransition_RequiresReason()
    {
        var policy = new StrictProfileFleetTeamAndCrewPolicy();

        var validWithoutReason = policy.ValidateStatusTransition("Disponible", "Taller", "", out var err1);
        var validWithReason = policy.ValidateStatusTransition("Disponible", "Taller", "Falla en frenos ABS", out var err2);

        validWithoutReason.Should().BeFalse();
        err1.Should().Contain("requiere una justificación");
        validWithReason.Should().BeTrue();
    }

    [Fact]
    public async Task CreateOrUpdateTeam_PersistsAndReturnsDto()
    {
        var (service, db) = CreateService(1);

        var request = new CreateOrUpdateFleetTeamCrewRequest(
            Id: null,
            TeamCode: "TEAM-NL-01",
            Name: "Cuadrilla Express Monterrey-Laredo",
            TractorUnitId: 5,
            TractorUnitEconomicNumber: "ECO-505",
            PrimaryOperatorId: 12,
            PrimaryOperatorName: "Guillermo Treviño",
            SecondaryOperatorId: 14,
            SecondaryOperatorName: "Esteban Quiroga",
            Trailer1Id: 101,
            Trailer1EconomicNumber: "REM-101",
            Trailer2Id: null,
            Trailer2EconomicNumber: null,
            DollyId: null,
            DollyEconomicNumber: null,
            OperatingBaseId: 1,
            OperatingBaseName: "Base Apodaca",
            ProjectId: 2,
            ProjectName: "Circuito Automotriz",
            IsMultipleTripsAllowed: true,
            IsSpecializedHazmat: false,
            IsRefrigeratedCertified: true,
            Status: "Activo",
            Comments: "Tripulación certificada"
        );

        var result = await service.CreateOrUpdateTeamAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TeamCode.Should().Be("TEAM-NL-01");
        result.Value.TractorUnitEconomicNumber.Should().Be("ECO-505");

        var inDb = await db.FleetTeamCrews.FirstOrDefaultAsync(t => t.TeamCode == "TEAM-NL-01");
        inDb.Should().NotBeNull();
        inDb!.PrimaryOperatorName.Should().Be("Guillermo Treviño");
    }

    [Fact]
    public async Task DeactivateTeam_UpdatesStatusToInactive()
    {
        var (service, db) = CreateService(1);

        var createResult = await service.CreateOrUpdateTeamAsync(new CreateOrUpdateFleetTeamCrewRequest(
            null, "TEAM-TEMP", "Tripulación Temporal", 8, "ECO-808", 25, "Carlos Ramos", null, null,
            null, null, null, null, null, null, null, null, null, null, true, false, false, "Activo", null));

        createResult.IsSuccess.Should().BeTrue();

        var deactivateResult = await service.DeactivateTeamAsync(createResult.Value.Id, "Fin de contrato");

        deactivateResult.IsSuccess.Should().BeTrue();

        var updated = await db.FleetTeamCrews.FindAsync(createResult.Value.Id);
        updated!.Status.Should().Be("Inactivo");
        updated.Comments.Should().Contain("Fin de contrato");
    }

    [Fact]
    public async Task RecordStatusTransition_PersistsAuditHistory()
    {
        var (service, db) = CreateService(1);

        var request = new RecordUnitStatusTransitionRequest(
            UnitId: 50,
            UnitEconomicNumber: "ECO-50",
            NewStatus: "Taller",
            Reason: "Mantenimiento preventivo 50,000 km",
            Location: "Patio Central Ciénega de Flores",
            Notes: "Cambio de filtros y aceite"
        );

        var result = await service.CreateStatusTransitionAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value.PreviousStatus.Should().Be("Disponible");
        result.Value.NewStatus.Should().Be("Taller");

        var count = await db.FleetUnitStatusTransitions.CountAsync();
        count.Should().Be(1);
    }

    [Fact]
    public async Task RegisterShiftLog_EnforcesMaxHoursAndSaves()
    {
        var (service, db) = CreateService(1);

        var validShift = new RegisterShiftLogRequest(
            TeamId: 1,
            TripId: 100,
            ActiveOperatorId: 12,
            ActiveOperatorName: "Guillermo Treviño",
            ShiftStartUtc: DateTime.UtcNow.AddHours(-4),
            ShiftEndUtc: DateTime.UtcNow,
            DrivingHours: 4.0m,
            OdometerStart: 120500m,
            OdometerEnd: 120850m,
            StartLocation: "Laredo, TX",
            EndLocation: "San Antonio, TX",
            Notes: "Cruce sin novedades"
        );

        var result = await service.CreateShiftLogAsync(validShift);

        result.IsSuccess.Should().BeTrue();
        result.Value.DrivingHours.Should().Be(4.0m);

        var excessiveShift = validShift with { DrivingHours = 7.5m };
        var failResult = await service.CreateShiftLogAsync(excessiveShift);

        failResult.IsSuccess.Should().BeFalse();
        failResult.Error.Should().Contain("Horas de Servicio");
    }

    [Fact]
    public async Task ModifyAssignedUnitOrOperator_UpdatesTeamAndRecordsTransition()
    {
        var (service, db) = CreateService(1);

        var team = new FleetTeamCrew
        {
            CompanyId = 1,
            TeamCode = "TEAM-MOD",
            Name = "Equipo Original",
            TractorUnitId = 10,
            TractorUnitEconomicNumber = "ECO-10",
            PrimaryOperatorId = 1,
            PrimaryOperatorName = "Operador Uno",
            Status = "Activo"
        };
        db.FleetTeamCrews.Add(team);
        await db.SaveChangesAsync();

        var reassignRequest = new ModifyAssignedUnitOrOperatorRequest(
            TripId: 999,
            OrderId: 888,
            TeamId: team.Id,
            NewUnitId: 20,
            NewUnitEconomicNumber: "ECO-20",
            NewPrimaryOperatorId: 2,
            NewPrimaryOperatorName: "Operador Dos",
            NewSecondaryOperatorId: null,
            NewSecondaryOperatorName: null,
            NewTrailer1Id: null,
            NewTrailer1EconomicNumber: null,
            NewTrailer2Id: null,
            NewTrailer2EconomicNumber: null,
            Reason: "Falla mecánica en tractor original",
            Notes: "Reemplazo express en caseta"
        );

        var result = await service.ModifyAssignedUnitOrOperatorAsync(reassignRequest);

        result.IsSuccess.Should().BeTrue();

        var updatedTeam = await db.FleetTeamCrews.FindAsync(team.Id);
        updatedTeam!.TractorUnitEconomicNumber.Should().Be("ECO-20");
        updatedTeam.PrimaryOperatorName.Should().Be("Operador Dos");
        updatedTeam.Comments.Should().Contain("Falla mecánica");

        var transition = await db.FleetUnitStatusTransitions.FirstOrDefaultAsync(t => t.UnitId == 20);
        transition.Should().NotBeNull();
        transition!.NewStatus.Should().Be("Asignada");
    }

    [Fact]
    public async Task GetSummary_ReturnsAggregatedMetrics()
    {
        var (service, db) = CreateService(1);

        db.FleetTeamCrews.AddRange(
            new FleetTeamCrew { CompanyId = 1, TeamCode = "T1", Name = "Team 1", TractorUnitEconomicNumber = "U1", PrimaryOperatorName = "Op1", Status = "Activo" },
            new FleetTeamCrew { CompanyId = 1, TeamCode = "T2", Name = "Team 2", TractorUnitEconomicNumber = "U2", PrimaryOperatorName = "Op2", Status = "EnRuta" },
            new FleetTeamCrew { CompanyId = 1, TeamCode = "T3", Name = "Team 3", TractorUnitEconomicNumber = "U3", PrimaryOperatorName = "Op3", Status = "Inactivo" }
        );

        db.FleetForeignUnitTransfers.Add(new FleetForeignUnitTransfer
        {
            CompanyId = 1,
            UnitEconomicNumber = "ECO-USA-01",
            Vin = "1FUJGLDR5DP123456",
            UsDotNumber = "1234567",
            CarrierOwner = "Vortex US Logistics"
        });

        db.FleetUnitOperationalStatuses.Add(new FleetUnitOperationalStatus
        {
            CompanyId = 1,
            StatusCode = "DISP",
            Name = "Disponible",
            IsActive = true
        });

        await db.SaveChangesAsync();

        var result = await service.GetSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalTeams.Should().Be(3);
        result.Value.ActiveTeams.Should().Be(1);
        result.Value.InRouteTeams.Should().Be(1);
        result.Value.TotalForeignUnits.Should().Be(1);
        result.Value.ActiveOperationalStatuses.Should().Be(1);
    }
}
