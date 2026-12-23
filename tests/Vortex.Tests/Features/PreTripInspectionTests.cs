using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

public class PreTripInspectionTests
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly IPreTripInspectionService _service;

    public PreTripInspectionTests()
    {
        var services = new ServiceCollection();

        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(databaseName: $"PreTripTestDb_{Guid.NewGuid()}"));

        services.AddTransient<DefaultPreTripInspectionPolicy>();
        services.AddTransient<StrictProfilePreTripInspectionPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IPreTripInspectionService, PreTripInspectionService>();

        var provider = services.BuildServiceProvider();
        _dbContext = provider.GetRequiredService<VortexDbContext>();
        _tenantPolicyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
        _service = provider.GetRequiredService<IPreTripInspectionService>();
    }

    [Fact]
    public void DefaultPreTripInspectionPolicy_WithAllPointsApproved_ShouldAllowDispatch()
    {

        var policy = new DefaultPreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection { CompanyId = 1 };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "FRENOS", ItemCode = "FR-1", ItemDescription = "Frenos aire", IsApproved = true, Severity = "NINGUNA" },
            new() { SystemCategory = "DIRECCION", ItemCode = "DIR-1", ItemDescription = "Volante", IsApproved = true, Severity = "NINGUNA" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeTrue();
        result.OverallStatusLamp.Should().Be("VERDE_LIBERADO");
        result.BlockReason.Should().BeNull();
        result.RequiresWorkOrder.Should().BeFalse();
        policy.ValidityHours.Should().Be(24);
    }

    [Fact]
    public void DefaultPreTripInspectionPolicy_WithCriticalDefect_ShouldBlockDispatchAndRequireWorkOrder()
    {

        var policy = new DefaultPreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection { CompanyId = 1 };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "FRENOS", ItemCode = "FR-1", ItemDescription = "Fuga audible en línea de freno", IsApproved = false, Severity = "CRITICA" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeFalse();
        result.OverallStatusLamp.Should().Be("ROJO_DESPACHO_BLOQUEADO");
        result.BlockReason.Should().Contain("falla(s) crítica(s)");
        result.RequiresWorkOrder.Should().BeTrue();
        result.CriticalDefectsCount.Should().Be(1);
    }

    [Fact]
    public void DefaultPreTripInspectionPolicy_WithMajorDefect_ShouldSuspendDispatch()
    {

        var policy = new DefaultPreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection { CompanyId = 1 };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "LUCES", ItemCode = "LUC-1", ItemDescription = "Faro principal izquierdo fundido", IsApproved = false, Severity = "MAYOR" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeFalse();
        result.OverallStatusLamp.Should().Be("AMARILLO_OBSERVACIONES");
        result.BlockReason.Should().Contain("anomalía(s) mayor(es)");
        result.RequiresWorkOrder.Should().BeTrue();
    }

    [Fact]
    public void StrictProfilePreTripInspectionPolicy_WithoutDualSignature_ShouldBlockDispatch()
    {

        var policy = new StrictProfilePreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection
        {
            CompanyId = 2,
            InspectorDigitalSignature = "FIRMA_INSPECTOR",
            DriverDigitalSignature = null 
        };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "FRENOS", ItemCode = "FR-1", ItemDescription = "Balatas > 8mm", IsApproved = true, Severity = "NINGUNA" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeFalse();
        result.OverallStatusLamp.Should().Be("ROJO_DESPACHO_BLOQUEADO");
        result.BlockReason.Should().Contain("Doble firma digital");
        policy.ValidityHours.Should().Be(12);
        policy.RequiresCtpat17PointsMandatory.Should().BeTrue();
    }

    [Fact]
    public void StrictProfilePreTripInspectionPolicy_WithDualSignatureAndAllPointsApproved_ShouldAllowDispatch()
    {

        var policy = new StrictProfilePreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection
        {
            CompanyId = 2,
            InspectorDigitalSignature = "SIG-INSP-RAMOS-99182",
            DriverDigitalSignature = "SIG-OPER-MENDOZA-44102"
        };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "FRENOS", ItemCode = "FR-1", ItemDescription = "Balatas 10mm", IsApproved = true, Severity = "NINGUNA" },
            new() { SystemCategory = "Seguridad", ItemCode = "VTXSEC-1", ItemDescription = "Perno rey y traba intactos", IsApproved = true, Severity = "NINGUNA" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeTrue();
        result.OverallStatusLamp.Should().Be("VERDE_LIBERADO");
        result.BlockReason.Should().BeNull();
    }

    [Fact]
    public void StrictProfilePreTripInspectionPolicy_WithAnyCriticalOrMajorDefect_ShouldBlockWithZeroTolerance()
    {

        var policy = new StrictProfilePreTripInspectionPolicy();
        var inspection = new PreTripVehicleInspection
        {
            CompanyId = 2,
            InspectorDigitalSignature = "SIG-INSP",
            DriverDigitalSignature = "SIG-OPER"
        };
        var items = new List<PreTripInspectionItem>
        {
            new() { SystemCategory = "DIRECCION", ItemCode = "DIR-1", ItemDescription = "Holgura excesiva", IsApproved = false, Severity = "MAYOR" }
        };

        var result = policy.EvaluateInspection(inspection, items);

        result.IsDispatchAllowed.Should().BeFalse();
        result.OverallStatusLamp.Should().Be("ROJO_DESPACHO_BLOQUEADO");
        result.BlockReason.Should().Contain("Cero tolerancia Seguridad");
    }

    [Fact]
    public async Task PreTripInspectionService_RegisterInspection_ShouldSaveToDatabaseAndGenerateFolio()
    {

        var dto = new RegisterPreTripInspectionDto(
            CompanyId: 1,
            UnitId: 101,
            UnitEconomicNumber: "TRACTO-101",
            Trailer1Id: 301,
            Trailer1EconomicNumber: "REM-01",
            DollyId: null,
            DollyEconomicNumber: null,
            Trailer2Id: null,
            Trailer2EconomicNumber: null,
            DriverId: 1,
            DriverFullName: "Juan Pérez",
            InspectorId: 10,
            InspectorFullName: "Ing. Alberto Morales",
            InspectionYardCode: "PATIO-CENTRAL",
            OdometerKm: 125000,
            InspectorDigitalSignature: null,
            DriverDigitalSignature: null,
            Items: new List<PreTripInspectionItemDto>
            {
                new("FRENOS", "FR-1", "Frenos de servicio", true, "NINGUNA", null, null, null, 1),
                new("LUCES", "LUC-1", "Faros principales", true, "NINGUNA", null, null, null, 2)
            },
            Notes: "Inspección pre-viaje limpia."
        );

        var result = await _service.CreatePreTripInspectionAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.InspectionFolio.Should().StartWith("INSP-");
        result.Value.OverallStatusLamp.Should().Be("VERDE_LIBERADO");
        result.Value.DispatchReleaseApproved.Should().BeTrue();
        result.Value.Items.Should().HaveCount(2);

        var saved = await _dbContext.PreTripVehicleInspections.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == result.Value.Id);
        saved.Should().NotBeNull();
        saved!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task PreTripInspectionService_ValidatePreTripInspectionValidityForDispatch_ShouldSucceedForActiveInspection()
    {

        var dto = new RegisterPreTripInspectionDto(
            CompanyId: 1,
            UnitId: 102,
            UnitEconomicNumber: "TRACTO-102",
            Trailer1Id: null,
            Trailer1EconomicNumber: null,
            DollyId: null,
            DollyEconomicNumber: null,
            Trailer2Id: null,
            Trailer2EconomicNumber: null,
            DriverId: 2,
            DriverFullName: "Carlos Mendoza",
            InspectorId: 10,
            InspectorFullName: "Ing. Alberto Morales",
            InspectionYardCode: "PATIO-CENTRAL",
            OdometerKm: 98000,
            InspectorDigitalSignature: null,
            DriverDigitalSignature: null,
            Items: new List<PreTripInspectionItemDto>
            {
                new("FRENOS", "FR-1", "Frenos OK", true, "NINGUNA", null, null, null, 1)
            },
            Notes: null
        );

        await _service.CreatePreTripInspectionAsync(dto);

        var validation = await _service.ValidatePreTripInspectionValidityForDispatchAsync(102, 1);

        validation.IsSuccess.Should().BeTrue();
        validation.Value.UnitEconomicNumber.Should().Be("TRACTO-102");
        validation.Value.DispatchReleaseApproved.Should().BeTrue();
    }

    [Fact]
    public async Task PreTripInspectionService_ValidatePreTripInspectionValidityForDispatch_ShouldFailForUninspectedUnit()
    {

        var validation = await _service.ValidatePreTripInspectionValidityForDispatchAsync(999, 1);

        validation.IsSuccess.Should().BeFalse();
        validation.Error.Should().Contain("no cuenta con ninguna inspección");
    }

    [Fact]
    public async Task PreTripInspectionService_RegisterSecurity17PointInspection_ShouldEvaluateIso17712SealAndPoints()
    {

        var dto = new RegisterSecurity17PointInspectionDto(
            CompanyId: 2,
            TrailerEconomicNumber: "REM-CAJA-201",
            InspectorName: "Lic. Mariana Ramos Seguridad",
            SecuritySealNumber: "ISO17712-BOLT-MX99281",
            SecuritySealIntact: true,
            FrontBumperOk: true,
            EngineCompartmentOk: true,
            TiresRimsOk: true,
            FloorUnderbodyOk: true,
            FuelTanksOk: true,
            CabInteriorOk: true,
            DoorsLocksMechanismsOk: true,
            FifthWheelOk: true,
            FrontWallOk: true,
            LeftSideOk: true,
            RightSideOk: true,
            RoofOk: true,
            InsideFloorOk: true,
            InsideCeilingOk: true,
            InsideWallsOk: true,
            KingPinOk: true,
            HiddenCompartmentsDetected: false,
            SealPhotoEvidenceUrl: "https://storage.vortex.com/evidence/seal-mx99281.jpg",
            Notes: "Contenedor aprobado para exportación internacional."
        );

        var result = await _service.CreateSecurity17PointInspectionAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.SecurityInspectionFolio.Should().StartWith("VTXSEC-");
        result.Value.All17PointsPassed.Should().BeTrue();
        result.Value.InspectionVerdict.Should().Be("LIBERADA_EXPORTACION");
    }

    [Fact]
    public async Task PreTripInspectionService_ExecuteOperationalSafetyChecklist_ShouldCalculateComplianceScoreAndStatus()
    {

        var tmplDto = new CreateSafetyChecklistTemplateDto(
            CompanyId: 1,
            TemplateCode: "CHK-TMPL-TEST",
            TemplateName: "Plantilla Prueba",
            VehicleType: "TRACTOCAMION",
            Version: "v1.0",
            TotalCheckpoints: 10,
            MandatoryCheckpoints: 10,
            TemplateSchemaJson: "[]"
        );
        var tmplResult = await _service.CreateSafetyChecklistTemplateAsync(tmplDto);

        var chkDto = new ExecuteOperationalSafetyChecklistDto(
            CompanyId: 1,
            TemplateId: tmplResult.Value.Id,
            UnitEconomicNumber: "TRACTO-101",
            DriverName: "Juan Pérez",
            InspectorName: "Ing. Alberto Morales",
            PassedCheckpoints: 10,
            FailedCheckpoints: 0,
            ComplianceScore: 100.0m,
            InspectorSignature: "SIG_INSP",
            DriverSignature: "SIG_OPER",
            ResponsesJson: "[]",
            Notes: "Checklist 100% aprobado"
        );

        var result = await _service.ProcessOperationalSafetyChecklistAsync(chkDto);

        result.IsSuccess.Should().BeTrue();
        result.Value.ChecklistFolio.Should().StartWith("CHK-");
        result.Value.ResultStatus.Should().Be("APROBADO");
        result.Value.ComplianceScore.Should().Be(100.0m);
    }

    [Fact]
    public async Task PreTripInspectionService_GetDashboardSummary_ShouldReturnCorrectMetrics()
    {

        var summaryResult = await _service.GetDashboardSummaryAsync(1);

        summaryResult.IsSuccess.Should().BeTrue();
        summaryResult.Value.Should().NotBeNull();
        summaryResult.Value.AverageInspectionComplianceRate.Should().BeGreaterThanOrEqualTo(0);
    }
}
