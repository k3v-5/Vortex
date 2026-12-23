using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.TerminalYardControl.DTOs;
using Vortex.Application.Features.TerminalYardControl.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TerminalYardPhase162Tests
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly TerminalYardControlService _service;

    public TerminalYardPhase162Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TerminalYardDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 1);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTerminalYardControlPolicy>();
        services.AddTransient<StrictProfileTerminalYardControlPolicy>();
        var sp = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new TerminalYardControlService(_context, _policyProvider, NullLogger<TerminalYardControlService>.Instance);
    }

    [Fact]
    public void DefaultPolicy_ValuesAndRules_ShouldReturnExpectedDefaults()
    {
        var policy = new DefaultTerminalYardControlPolicy();

        policy.GetDefaultSpottingFee().Should().Be(350.00m);
        policy.GetMaxDwellHoursBeforeDemurrage().Should().Be(72);
        policy.RequiresHighSecuritySealOnGateOut().Should().BeFalse();

        var hazardCheck = policy.ValidateGateInspection(TerminalGateEventType.GateIn, hasCriticalHazard: true, hasSealIssue: false, sealNumber: null);
        hazardCheck.IsValid.Should().BeFalse();
        hazardCheck.ErrorMessage.Should().Contain("YARD_CRITICAL_HAZARD_REJECTED");

        var normalCheck = policy.ValidateGateInspection(TerminalGateEventType.GateIn, hasCriticalHazard: false, hasSealIssue: false, sealNumber: null);
        normalCheck.IsValid.Should().BeTrue();
        normalCheck.ErrorMessage.Should().BeNull();

        var sealIssueCheck = policy.ValidateGateInspection(TerminalGateEventType.GateOut, hasCriticalHazard: false, hasSealIssue: true, sealNumber: "S-123");
        sealIssueCheck.IsValid.Should().BeFalse();
        sealIssueCheck.ErrorMessage.Should().Contain("YARD_SEAL_DISCREPANCY");

        var blockCheck = policy.ValidateSpotReallocation(TerminalSpotType.TrailerOnly, TerminalSpotOccupancyStatus.BlockedMaintenance);
        blockCheck.IsAllowed.Should().BeFalse();
        blockCheck.ErrorMessage.Should().Contain("SPOT_BLOCKED_FOR_MAINTENANCE");

        var occupiedCheck = policy.ValidateSpotReallocation(TerminalSpotType.TrailerOnly, TerminalSpotOccupancyStatus.Occupied);
        occupiedCheck.IsAllowed.Should().BeFalse();
        occupiedCheck.ErrorMessage.Should().Contain("SPOT_ALREADY_OCCUPIED");

        var freeCheck = policy.ValidateSpotReallocation(TerminalSpotType.TrailerOnly, TerminalSpotOccupancyStatus.Available);
        freeCheck.IsAllowed.Should().BeTrue();
    }

    [Fact]
    public void StrictProfilePolicy_ValuesAndRules_ShouldEnforceCtpat()
    {
        var policy = new StrictProfileTerminalYardControlPolicy();

        policy.GetDefaultSpottingFee().Should().Be(550.00m);
        policy.GetMaxDwellHoursBeforeDemurrage().Should().Be(24);
        policy.RequiresHighSecuritySealOnGateOut().Should().BeTrue();

        var hazardCheck = policy.ValidateGateInspection(TerminalGateEventType.GateIn, hasCriticalHazard: true, hasSealIssue: false, sealNumber: null);
        hazardCheck.IsValid.Should().BeFalse();
        hazardCheck.ErrorMessage.Should().Contain("VTXSEC_GATE_REJECTED");

        var missingSealCheck = policy.ValidateGateInspection(TerminalGateEventType.GateOut, hasCriticalHazard: false, hasSealIssue: false, sealNumber: null);
        missingSealCheck.IsValid.Should().BeFalse();
        missingSealCheck.ErrorMessage.Should().Contain("VTXSEC_SEAL_MANDATORY");

        var compromisedCheck = policy.ValidateGateInspection(TerminalGateEventType.GateOut, hasCriticalHazard: false, hasSealIssue: true, sealNumber: "SEAL-001");
        compromisedCheck.IsValid.Should().BeFalse();
        compromisedCheck.ErrorMessage.Should().Contain("VTXSEC_SEAL_COMPROMISED");

        var validCtpatOut = policy.ValidateGateInspection(TerminalGateEventType.GateOut, hasCriticalHazard: false, hasSealIssue: false, sealNumber: "SEAL-ISO17712-9988");
        validCtpatOut.IsValid.Should().BeTrue();

        var reservedCheck = policy.ValidateSpotReallocation(TerminalSpotType.StagingDock, TerminalSpotOccupancyStatus.Reserved);
        reservedCheck.IsAllowed.Should().BeFalse();
        reservedCheck.ErrorMessage.Should().Contain("VTXSEC_SPOT_NOT_AVAILABLE");
    }

    [Fact]
    public async Task CreateFacilityAsync_ShouldPersist_AndAutoCreateInitialSpots()
    {
        var req = new CreateTerminalYardFacilityRequest(
            Code: "PAT-MTY-CENTRAL",
            Name: "Patio y Terminal Central Monterrey",
            LocationAddress: "Carretera a Laredo Km 21.5, Escobedo, NL",
            Latitude: 25.8234m,
            Longitude: -100.3123m,
            TotalSpotsCapacity: 20,
            IsGroupingYard: true,
            ShowInDriverApp: true,
            OperatingHours: "24/7",
            ManagerContact: "Ing. Roberto Alarcón - Tel 81-8000-4400"
        );

        var result = await _service.CreateFacilityAsync(req, 1, "Admin");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Code.Should().Be("PAT-MTY-CENTRAL");
        result.Value.TotalSpotsCapacity.Should().Be(20);
        result.Value.OccupiedSpotsCount.Should().Be(0);

        var spots = await _service.GetParkingSpotsAsync(result.Value.Id, 1);
        spots.IsSuccess.Should().BeTrue();
        spots.Value.Should().HaveCount(20);
        spots.Value.All(s => s.OccupancyStatus == TerminalSpotOccupancyStatus.Available).Should().BeTrue();
    }

    [Fact]
    public async Task CreateFacilityAsync_DuplicateCode_ShouldFail()
    {
        var req1 = new CreateTerminalYardFacilityRequest(
            Code: "PAT-CDMX-NORTE",
            Name: "Terminal Norte Vallejo",
            LocationAddress: "Vallejo 1000",
            Latitude: 19.48m,
            Longitude: -99.15m,
            TotalSpotsCapacity: 10,
            IsGroupingYard: false,
            ShowInDriverApp: true,
            OperatingHours: "06:00 - 22:00",
            ManagerContact: "Gerente Vallejo"
        );

        var r1 = await _service.CreateFacilityAsync(req1, 1, "Admin");
        r1.IsSuccess.Should().BeTrue();

        var req2 = req1 with { Name = "Terminal Vallejo Clon" };
        var r2 = await _service.CreateFacilityAsync(req2, 1, "Admin");
        r2.IsSuccess.Should().BeFalse();
        r2.Error.Should().Contain("Ya existe un patio");
    }

    [Fact]
    public async Task GetFacilities_And_GetById_ShouldReturnCorrectData()
    {
        var req = new CreateTerminalYardFacilityRequest(
            Code: "PAT-GDL-01",
            Name: "Terminal Occidente El Salto",
            LocationAddress: "Corredor Industrial El Salto, Jal.",
            Latitude: 20.52m,
            Longitude: -103.22m,
            TotalSpotsCapacity: 15,
            IsGroupingYard: false,
            ShowInDriverApp: true,
            OperatingHours: "24/7",
            ManagerContact: "Jefe de Patio GDL"
        );

        var created = await _service.CreateFacilityAsync(req, 1, "Admin");
        created.IsSuccess.Should().BeTrue();

        var list = await _service.GetFacilitiesAsync(1);
        list.IsSuccess.Should().BeTrue();
        list.Value.Should().Contain(f => f.Code == "PAT-GDL-01");

        var single = await _service.GetFacilityByIdAsync(created.Value.Id, 1);
        single.IsSuccess.Should().BeTrue();
        single.Value.Name.Should().Be("Terminal Occidente El Salto");
    }

    [Fact]
    public async Task CreateParkingSpotAsync_ShouldAddSpot_AndRejectDuplicate()
    {
        var facReq = new CreateTerminalYardFacilityRequest(
            Code: "PAT-QRO-01",
            Name: "Terminal Querétaro",
            LocationAddress: "Parque Industrial Benito Juárez",
            Latitude: 20.6m,
            Longitude: -100.4m,
            TotalSpotsCapacity: 5,
            IsGroupingYard: false,
            ShowInDriverApp: true,
            OperatingHours: "24/7",
            ManagerContact: "Jefe QRO"
        );
        var fac = await _service.CreateFacilityAsync(facReq, 1, "Admin");

        var spotReq = new CreateTerminalYardParkingSpotRequest(
            YardFacilityId: fac.Value.Id,
            SpotNumber: 50,
            SpotName: "Cajón Especial 50",
            BlockZone: "ZONA-ALFA",
            SpotType: TerminalSpotType.Bobtail
        );

        var spotResult = await _service.CreateParkingSpotAsync(spotReq, 1, "Admin");
        spotResult.IsSuccess.Should().BeTrue();
        spotResult.Value.SpotNumber.Should().Be(50);
        spotResult.Value.SpotName.Should().Be("Cajón Especial 50");

        var dupResult = await _service.CreateParkingSpotAsync(spotReq, 1, "Admin");
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("ya existe");
    }

    [Fact]
    public async Task UpdateParkingSpotStatusAsync_ShouldUpdateOccupancy()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-SLP-01", "Terminal SLP", "Zona Industrial", 22.1m, -100.9m, 5, false, true, "24/7", "Jefe SLP"), 1, "Admin");

        var spots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        var targetSpot = spots.Value.First();

        var updateReq = new UpdateTerminalParkingSpotStatusRequest(
            SpotId: targetSpot.Id,
            Status: TerminalSpotOccupancyStatus.Occupied,
            OccupyingUnitNumber: "ECO-1050",
            OccupyingVinOrSerial: "3H2TRACTORVIN9988",
            OccupyingTrailerNumber: "REM-3344",
            MovementFolio: "MOV-INIT-01"
        );

        var updateRes = await _service.UpdateParkingSpotStatusAsync(updateReq, 1, "Admin");
        updateRes.IsSuccess.Should().BeTrue();
        updateRes.Value.OccupancyStatus.Should().Be(TerminalSpotOccupancyStatus.Occupied);
        updateRes.Value.OccupyingUnitNumber.Should().Be("ECO-1050");
        updateRes.Value.OccupyingTrailerNumber.Should().Be("REM-3344");
    }

    [Fact]
    public async Task GetSummaryKpisAsync_ShouldComputeAccurateMetrics()
    {
        var fac = await _service.CreateFacilityAsync(new CreateTerminalYardFacilityRequest(
            "PAT-KPI-01", "Terminal KPIs", "Periférico Sur", 19.3m, -99.2m, 10, false, true, "24/7", "Jefe KPI"), 1, "Admin");

        var spots = await _service.GetParkingSpotsAsync(fac.Value.Id, 1);
        await _service.UpdateParkingSpotStatusAsync(new UpdateTerminalParkingSpotStatusRequest(
            spots.Value[0].Id, TerminalSpotOccupancyStatus.Occupied, "TR-01", null, null, "M1"), 1, "Admin");
        await _service.UpdateParkingSpotStatusAsync(new UpdateTerminalParkingSpotStatusRequest(
            spots.Value[1].Id, TerminalSpotOccupancyStatus.Occupied, "TR-02", null, null, "M2"), 1, "Admin");

        var kpiRes = await _service.GetSummaryKpisAsync(1, fac.Value.Id);

        kpiRes.IsSuccess.Should().BeTrue();
        kpiRes.Value.Should().NotBeNull();
        kpiRes.Value.TotalCapacitySpots.Should().Be(10);
        kpiRes.Value.OccupiedSpotsCount.Should().Be(2);
        kpiRes.Value.OccupancyRatePercentage.Should().Be(20.0m);
    }

    [Fact]
    public async Task GetYardLookupItemsAsync_ShouldReturnCategories()
    {
        var typesRes = await _service.GetYardLookupItemsAsync("movement-types", 1);
        typesRes.IsSuccess.Should().BeTrue();
        typesRes.Value.Should().NotBeEmpty();
        typesRes.Value.Should().Contain(x => x.Code == "Relocation");

        var spotsRes = await _service.GetYardLookupItemsAsync("spot-types", 1);
        spotsRes.IsSuccess.Should().BeTrue();
        spotsRes.Value.Should().NotBeEmpty();
    }

    private class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
