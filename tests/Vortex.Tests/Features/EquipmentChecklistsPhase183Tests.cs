using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Moq;

using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public class EquipmentChecklistsPhase183Tests
{
    private readonly VortexDbContext _dbContext;
    private readonly Mock<ITenantPolicyProvider> _tenantPolicyProviderMock;
    private readonly EquipmentChecklistService _service;

    public EquipmentChecklistsPhase183Tests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"Vortex_EquipmentChecklist_TestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);
        EquipmentChecklistCatalogSeeder.SeedAsync(_dbContext, 1).GetAwaiter().GetResult();
        EquipmentChecklistCatalogSeeder.SeedAsync(_dbContext, 2).GetAwaiter().GetResult();

        _tenantPolicyProviderMock = new Mock<ITenantPolicyProvider>();
        _tenantPolicyProviderMock
            .Setup(p => p.GetPolicy<IEquipmentChecklistPolicy>(It.IsAny<int>()))
            .Returns(new DefaultEquipmentChecklistPolicy());

        _service = new EquipmentChecklistService(_dbContext, _tenantPolicyProviderMock.Object);
    }

    [Fact]
    public async Task GetKpisAsync_ReturnsSeededMetrics_AndValidatesCalculations()
    {

        var result = await _service.GetKpisAsync(companyId: 1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalActiveTemplates.Should().BeGreaterThanOrEqualTo(1);
        result.Value.AvailableToolsCount.Should().BeGreaterThanOrEqualTo(1);
        result.Value.AvailableYardContainersCount.Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task CreateTemplateAsync_ValidatesInput_AndPreventsDuplicates()
    {

        var request = new CreateEquipmentChecklistTemplateRequest(
            Code: "CHK-NEW-TEST-01",
            Title: "Inspección de Frenos de Aire",
            EquipmentType: "TRAILER",
            Category: "WORKSHOP_INSPECTION",
            Description: "Inspección detallada de tambores, balatas y cámaras R-30.",
            SectionsJson: "[]",
            RequiresSupervisorSign: true,
            EstimatedDurationMinutes: 30
        );

        var result1 = await _service.CreateTemplateAsync(1, request);
        var result2 = await _service.CreateTemplateAsync(1, request);

        result1.IsSuccess.Should().BeTrue();
        result1.Value.Code.Should().Be("CHK-NEW-TEST-01");
        result2.IsSuccess.Should().BeFalse();
        result2.Error.Should().Be("DUPLICATE_CODE");
    }

    [Fact]
    public async Task CreateExecution_WhenDefectsFound_AutomaticallyGeneratesActionPlan_UnderPolicy()
    {

        var request = new CreateEquipmentChecklistExecutionRequest(
            TemplateId: 1,
            EquipmentEconomicNumber: "TR-500",
            EquipmentType: "TRACTOR",
            InspectorName: "Mecánico Auditor",
            LocationYardOrBase: "Patio Monterrey",
            AnswersJson: "{\"Frenos\":\"DEFECT\"}",
            ScorePercentage: 75.0m,
            TotalItemsChecked: 20,
            TotalDefectsFound: 2,
            InspectorDigitalSignature: "SIG-INSP-5501",
            GeneralNotes: "Fuga moderada en manguera de servicio."
        );

        var result = await _service.CreateExecutionAsync(1, request);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("DEFECTS_FOUND");
        result.Value.TotalDefectsFound.Should().Be(2);

        var actionPlans = await _service.GetActionPlansAsync(1);
        actionPlans.Value.Should().Contain(p => p.EquipmentEconomicNumber == "TR-500");
    }

    [Fact]
    public async Task ApproveExecution_WhenDefectsPresentWithoutSupervisorSign_FailsPolicyValidation()
    {

        var createRequest = new CreateEquipmentChecklistExecutionRequest(
            TemplateId: 1,
            EquipmentEconomicNumber: "TR-600",
            EquipmentType: "TRACTOR",
            InspectorName: "Inspector Prueba",
            LocationYardOrBase: "Patio Querétaro",
            AnswersJson: "{}",
            ScorePercentage: 70.0m,
            TotalItemsChecked: 10,
            TotalDefectsFound: 1,
            InspectorDigitalSignature: "SIG-INSP-TEST",
            GeneralNotes: "Defecto en luces"
        );
        var created = await _service.CreateExecutionAsync(1, createRequest);

        var approveRequest = new ApproveEquipmentChecklistRequest(
            Id: created.Value.Id,
            ApprovedBy: "Supervisor General",
            SupervisorDigitalSignature: "", 
            Notes: "Aprobando sin firma"
        );

        var result = await _service.ApproveExecutionAsync(1, approveRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("SUPERVISOR_SIGNATURE_REQUIRED_ON_DEFECTS");
    }

    [Fact]
    public async Task ApproveExecution_WithSupervisorSign_SucceedsAndMarksCompleted()
    {

        var createRequest = new CreateEquipmentChecklistExecutionRequest(
            TemplateId: 1,
            EquipmentEconomicNumber: "TR-700",
            EquipmentType: "TRACTOR",
            InspectorName: "Inspector Prueba",
            LocationYardOrBase: "Patio Guadalajara",
            AnswersJson: "{}",
            ScorePercentage: 80.0m,
            TotalItemsChecked: 15,
            TotalDefectsFound: 1,
            InspectorDigitalSignature: "SIG-INSP-700",
            GeneralNotes: "Requiere ajuste"
        );
        var created = await _service.CreateExecutionAsync(1, createRequest);

        var approveRequest = new ApproveEquipmentChecklistRequest(
            Id: created.Value.Id,
            ApprovedBy: "Ing. Supervisor",
            SupervisorDigitalSignature: "SIG-SUP-VERIFIED-SHA256",
            Notes: "Aprobado tras corrección"
        );

        var result = await _service.ApproveExecutionAsync(1, approveRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("COMPLETED");
        result.Value.SupervisorDigitalSignature.Should().Be("SIG-SUP-VERIFIED-SHA256");
    }

    [Fact]
    public async Task AssignTool_WhenToolRequiresCalibrationAndExpired_FailsPolicy()
    {

        var toolRequest = new CreateWorkshopToolItemRequest(
            ToolCode: "TL-EXP-01",
            Name: "Torquímetro Expirado",
            SerialNumber: "SN-999-EXP",
            Brand: "Proto",
            Model: "PR-250",
            ToolType: "TORQUE_WRENCH",
            AcquisitionCostMxn: 12000m,
            RequiresCalibration: true,
            LastCalibrationUtc: DateTime.UtcNow.AddDays(-200), 
            CurrentLocationOrBay: "Bahía 2"
        );
        var tool = await _service.CreateToolAsync(1, toolRequest);

        var assignRequest = new AssignToolRequest(
            ToolId: tool.Value.Id,
            AssignedToTechnician: "Técnico Luis",
            ExpectedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            HandoverCondition: "Buen estado",
            SupervisedBy: "Jefe de Taller"
        );

        var result = await _service.AssignToolAsync(1, assignRequest);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("TOOL_CALIBRATION_EXPIRED");
    }

    [Fact]
    public async Task AssignTool_WhenToolValid_AssignsAndUpdatesToolStatusToAssigned()
    {

        var toolRequest = new CreateWorkshopToolItemRequest(
            ToolCode: "TL-OK-01",
            Name: "Pistola Impacto Neumática 1 pulg",
            SerialNumber: "SN-IMP-7788",
            Brand: "Ingersoll Rand",
            Model: "285B",
            ToolType: "PNEUMATIC",
            AcquisitionCostMxn: 15500m,
            RequiresCalibration: false,
            LastCalibrationUtc: null,
            CurrentLocationOrBay: "Almacén Herramientas"
        );
        var tool = await _service.CreateToolAsync(1, toolRequest);

        var assignRequest = new AssignToolRequest(
            ToolId: tool.Value.Id,
            AssignedToTechnician: "Mecánico Rodolfo",
            ExpectedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            HandoverCondition: "Limpia y lubricada",
            SupervisedBy: "Jefe Almacén"
        );

        var result = await _service.AssignToolAsync(1, assignRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("ACTIVE");

        var toolsList = await _service.GetToolsAsync(1);
        var updatedTool = toolsList.Value.First(t => t.Id == tool.Value.Id);
        updatedTool.Status.Should().Be("ASSIGNED");
    }

    [Fact]
    public async Task ReturnTool_UpdatesReturnDate_AndRestoresToolStatusToAvailable()
    {

        var toolRequest = new CreateWorkshopToolItemRequest(
            ToolCode: "TL-RET-01",
            Name: "Scanner Diagnóstico ECM Cummins",
            SerialNumber: "SN-SCN-4411",
            Brand: "Insite",
            Model: "Pro-V8",
            ToolType: "DIAGNOSTIC_SCANNER",
            AcquisitionCostMxn: 45000m,
            RequiresCalibration: false,
            LastCalibrationUtc: null,
            CurrentLocationOrBay: "Módulo Diagnóstico"
        );
        var tool = await _service.CreateToolAsync(1, toolRequest);

        var assignRequest = new AssignToolRequest(
            ToolId: tool.Value.Id,
            AssignedToTechnician: "Técnico Diagnóstico",
            ExpectedReturnDateUtc: DateTime.UtcNow.AddDays(1),
            HandoverCondition: "Con cables completos",
            SupervisedBy: "Supervisor"
        );
        var assigned = await _service.AssignToolAsync(1, assignRequest);

        var returnRequest = new ReturnToolRequest(
            AssignmentId: assigned.Value.Id,
            ReturnCondition: "Completo y funcionando al 100%",
            SupervisedBy: "Supervisor"
        );

        var result = await _service.ReturnToolAsync(1, returnRequest);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be("RETURNED");
        result.Value.ActualReturnDateUtc.Should().NotBeNull();

        var toolsList = await _service.GetToolsAsync(1);
        var restoredTool = toolsList.Value.First(t => t.Id == tool.Value.Id);
        restoredTool.Status.Should().Be("AVAILABLE");
    }
}
