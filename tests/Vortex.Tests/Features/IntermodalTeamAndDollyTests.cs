using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class IntermodalTeamAndDollyTests : IntermodalTestBase
{
    [Fact]
    public async Task CreateOrUpdateTeamCrew_FastPolicyViolation_FailsWhenPolicyRequiresCtpat()
    {
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(2);

        var payload = new CreateOrUpdateTeamCrewPayload(
            TeamCode: "TEAM-FAST-01",
            TeamName: "Cuadrilla Especializada Frontera",
            PrimaryDriverEmployeeId: 101,
            PrimaryDriverName: "Juan Pérez",
            SecondaryDriverEmployeeId: 102,
            SecondaryDriverName: "Pedro Gómez",
            AssignedTractorEconomicNumber: "TR-8001",
            SplitType: "EQUAL_50_50",
            PrimaryDriverSplitPercentage: 50m,
            SecondaryDriverSplitPercentage: 50m,
            BonusPerMileRate: 1.25m,
            IsCertifiedHazmat: true,
            IsCertifiedFastC_TPAT: false, 
            Remarks: "Prueba FAST"
        );

        var result = await _service.CreateOrUpdateTeamCrewAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("FAST");
    }

    [Fact]
    public async Task CreateOrUpdateTeamCrew_ValidTeam_Succeeds()
    {
        var payload = new CreateOrUpdateTeamCrewPayload(
            TeamCode: "TEAM-101",
            TeamName: "Doble Operador Ruta México-Nuevo Laredo",
            PrimaryDriverEmployeeId: 201,
            PrimaryDriverName: "Carlos Santana",
            SecondaryDriverEmployeeId: 202,
            SecondaryDriverName: "Mario Moreno",
            AssignedTractorEconomicNumber: "TR-7050",
            SplitType: "EQUAL_50_50",
            PrimaryDriverSplitPercentage: 50m,
            SecondaryDriverSplitPercentage: 50m,
            BonusPerMileRate: 0.85m,
            IsCertifiedHazmat: false,
            IsCertifiedFastC_TPAT: true,
            Remarks: "Operación continua 24/7"
        );

        var result = await _service.CreateOrUpdateTeamCrewAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.TeamCode.Should().Be("TEAM-101");
    }

    [Fact]
    public async Task CreateOrUpdateDollyLink_ExceedsMaxWeight_FailsPolicy()
    {
        var payload = new CreateOrUpdateDollyLinkPayload(
            ConfigurationCode: "FULL-HEAVY-01",
            DollyEconomicNumber: "DLY-901",
            LeadTrailerEconomicNumber: "REM-1001",
            RearTrailerEconomicNumber: "REM-1002",
            SctFullPermitFolio: "SCT-FULL-2026-0099",
            SctPermitValidityDateUtc: DateTime.UtcNow.AddYears(1),
            TotalCombinationWeightTons: 95.0m, 
            TotalCombinationLengthMeters: 31.0m,
            HasAutomaticBrakingAbs: true,
            HasElectronicStabilityControl: true,
            Notes: "Exceso de peso"
        );

        var result = await _service.CreateOrUpdateDollyLinkAsync(null, payload);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("peso");
    }

    [Fact]
    public async Task CreateOrUpdateDollyLink_ValidCombination_Succeeds()
    {
        var payload = new CreateOrUpdateDollyLinkPayload(
            ConfigurationCode: "FULL-STD-05",
            DollyEconomicNumber: "DLY-105",
            LeadTrailerEconomicNumber: "REM-301",
            RearTrailerEconomicNumber: "REM-302",
            SctFullPermitFolio: "SCT-FULL-2026-0412",
            SctPermitValidityDateUtc: DateTime.UtcNow.AddMonths(18),
            TotalCombinationWeightTons: 68.5m,
            TotalCombinationLengthMeters: 30.5m,
            HasAutomaticBrakingAbs: true,
            HasElectronicStabilityControl: true,
            Notes: "Configuración doble semirremolque autorizada"
        );

        var result = await _service.CreateOrUpdateDollyLinkAsync(null, payload);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ConfigurationCode.Should().Be("FULL-STD-05");
    }

    [Fact]
    public async Task GetSummaryAsync_CalculatesCorrectAggregates()
    {
        _dbContext.IntermodalContainers.Add(new IntermodalContainer
        {
            CompanyId = 1,
            ContainerNumber = "TGHU1122334",
            ShippingLine = "Hapag-Lloyd",
            Status = "IN_YARD",
            TareWeightKg = 3900m
        });

        _dbContext.ForeignUnitInterchanges.Add(new ForeignUnitInterchange
        {
            CompanyId = 1,
            UnitEconomicNumber = "WRNR-8821",
            ForeignCarrierLine = "WERNER ENTERPRISES",
            ForeignPlateNumber = "NE-99120",
            InterchangeStatus = "AUTHORIZED"
        });

        _dbContext.ForeignBoxMovements.Add(new ForeignBoxMovement
        {
            CompanyId = 1,
            MovementFolio = "MOV-001",
            ForeignUnitId = 1,
            BoxEconomicNumber = "WRNR-8821",
            MovementType = ForeignBoxMovementType.CRUCE,
            Status = "ACTIVE",
            PendingCustomsClearance = true,
            MovementCostMxn = 3500m,
            MovementCostUsd = 200m
        });

        _dbContext.TeamDriverCrews.Add(new TeamDriverCrew
        {
            CompanyId = 1,
            TeamCode = "TEAM-01",
            TeamName = "Equipo A",
            IsActive = true
        });

        _dbContext.DollyTrailerLinks.Add(new DollyTrailerLink
        {
            CompanyId = 1,
            ConfigurationCode = "FULL-01",
            IsActive = true,
            SctPermitValidityDateUtc = DateTime.UtcNow.AddYears(1)
        });

        await _dbContext.SaveChangesAsync();

        var summary = await _service.GetSummaryAsync();

        summary.Should().NotBeNull();
        summary.TotalContainersInYard.Should().Be(1);
        summary.TotalForeignUnitsAuthorized.Should().Be(1);
        summary.ActiveForeignBoxMovements.Should().Be(1);
        summary.ActiveTeamDriverCrews.Should().Be(1);
        summary.ActiveFullDollyCombinations.Should().Be(1);
        summary.PendingCustomsCrossingsCount.Should().Be(1);
        summary.TotalMovementCostMxn.Should().Be(3500m);
        summary.TotalMovementCostUsd.Should().Be(200m);
    }
}
