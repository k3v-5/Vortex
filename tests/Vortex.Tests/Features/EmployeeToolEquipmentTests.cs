using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class EmployeeToolEquipmentTests
{
    private readonly VortexDbContext _dbContext;
    private readonly TenantPolicyProvider _policyProvider;
    private readonly EmployeeToolEquipmentService _service;

    public EmployeeToolEquipmentTests()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"ToolEquipmentTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultToolEquipmentPolicy>();
        services.AddTransient<StrictProfileToolEquipmentPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
        var loggerMock = new Mock<ILogger<EmployeeToolEquipmentService>>();

        _service = new EmployeeToolEquipmentService(_dbContext, _policyProvider, loggerMock.Object);
    }

    [Fact]
    public void DefaultToolEquipmentPolicy_ShouldCalculate_50Percent_Deduction_Standard()
    {

        var policy = new DefaultToolEquipmentPolicy();

        var deductionNormal = policy.CalculatePayrollDeduction(1000m, isGrossNegligence: false);
        var deductionNegligent = policy.CalculatePayrollDeduction(1000m, isGrossNegligence: true);

        deductionNormal.Should().Be(500.00m);
        deductionNegligent.Should().Be(750.00m);
        policy.GetAuditFrequencyDays().Should().Be(60);
        policy.GetMaxPayrollInstallments().Should().Be(4);
        policy.RequiresMdmEnrollmentForMobile().Should().BeFalse();
    }

    [Fact]
    public void StrictProfileToolEquipmentPolicy_ShouldCalculate_100Percent_Deduction_Ctpat()
    {

        var policy = new StrictProfileToolEquipmentPolicy();

        var deduction = policy.CalculatePayrollDeduction(12500m, isGrossNegligence: false);

        deduction.Should().Be(12500.00m);
        policy.GetAuditFrequencyDays().Should().Be(15);
        policy.RequiresMdmEnrollmentForMobile().Should().BeTrue();
        policy.RequiresImmediateRemoteLockOnLoss().Should().BeTrue();
    }

    [Fact]
    public void DefaultToolEquipmentPolicy_ShouldReject_Cab_Without_Extinguisher()
    {

        var policy = new DefaultToolEquipmentPolicy();
        var audit = new VehicleAccessoryAuditRecord
        {
            HasExtinguisherValid = false,
            HasReflectiveTriangles = true,
            ReflectiveTrianglesCount = 3,
            HasJumperCables = true,
            HasHydraulicJack = true
        };

        var (isCompliant, reason) = policy.EvaluateCabCompliance(audit);

        isCompliant.Should().BeFalse();
        reason.Should().Contain("extintor");
    }

    [Fact]
    public void SpecializedToolEquipmentPolicy_ShouldReject_Cab_Without_SatLock_Or_Hazmat()
    {

        var policy = new StrictProfileToolEquipmentPolicy();
        var audit = new VehicleAccessoryAuditRecord
        {
            HasExtinguisherValid = true,
            HasReflectiveTriangles = true,
            ReflectiveTrianglesCount = 3,
            HasSatellitePadlockGps = false,
            HasHazmatSpillKit = true
        };

        var (isCompliant, reason) = policy.EvaluateCabCompliance(audit);

        isCompliant.Should().BeFalse();
        reason.Should().Contain("Candado satelital GPS");
    }

    [Fact]
    public async Task CreateCategory_And_CreateItem_ShouldSucceed_And_PreventDuplicates()
    {

        var catReq = new CreateToolEquipmentCategoryRequest(
            CompanyId: 1,
            Code: "CAT-TEST-01",
            Name: "Herramientas de Precisión",
            Description: "Micrómetros y comparadores de carátula",
            CategoryType: ToolEquipmentCategoryType.HerramientasTallerMecanico,
            RequiresSerialNumber: true,
            RequiresNom068Inspection: false,
            InspectionFrequencyDays: 30
        );

        var catResult = await _service.CreateCategoryAsync(catReq, "TEST_USER");

        catResult.IsSuccess.Should().BeTrue();
        catResult.Value.Code.Should().Be("CAT-TEST-01");

        var dupResult = await _service.CreateCategoryAsync(catReq, "TEST_USER");
        dupResult.IsSuccess.Should().BeFalse();
        dupResult.Error.Should().Contain("Ya existe una categoría");

        var itemReq = new CreateToolEquipmentItemRequest(
            CompanyId: 1,
            CategoryId: catResult.Value.Id,
            ItemCode: "MIC-001",
            Name: "Micrómetro Digital Mitutoyo 0-25mm",
            SerialNumber: "MITU-99120",
            Brand: "Mitutoyo",
            Model: "QuantuMike",
            Description: "Micrómetro de exteriores con salida digimatic",
            ImeiNumber: null,
            SimCardNumber: null,
            PhoneNumber: null,
            MacAddress: null,
            CommercialValue: 6200.00m,
            ReplacementCost: 6200.00m,
            Status: ToolItemStatus.Disponible,
            CurrentCondition: ItemCondition.Nuevo,
            WarehouseId: 1,
            WarehouseLocation: "Gaveta A-1",
            PurchaseDate: DateTime.UtcNow,
            WarrantyExpirationDate: DateTime.UtcNow.AddYears(1)
        );

        var itemResult = await _service.CreateItemAsync(itemReq, "TEST_USER");

        itemResult.IsSuccess.Should().BeTrue();
        itemResult.Value.ItemCode.Should().Be("MIC-001");
        itemResult.Value.Status.Should().Be(ToolItemStatus.Disponible);
    }

    [Fact]
    public async Task CreateAssignment_ShouldGenerateFolio_DigitalSignature_And_MarkItemsAsAssigned()
    {

        var cat = new ToolEquipmentCategory { CompanyId = 1, Code = "CAT-01", Name = "Herramientas Generales", CreatedBy = "TEST" };
        _dbContext.ToolEquipmentCategories.Add(cat);
        await _dbContext.SaveChangesAsync();

        var item = new ToolEquipmentItem
        {
            CompanyId = 1,
            CategoryId = cat.Id,
            ItemCode = "PIST-01",
            Name = "Pistola de Impacto Neumática 1/2\"",
            ReplacementCost = 4500.00m,
            Status = ToolItemStatus.Disponible,
            CreatedBy = "TEST"
        };
        _dbContext.ToolEquipmentItems.Add(item);
        await _dbContext.SaveChangesAsync();

        var request = new CreateToolEquipmentAssignmentRequest(
            CompanyId: 1,
            AssignmentType: AssignmentType.Colaborador,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez García",
            EmployeePosition: "Mecánico Diésel A",
            UnitId: null,
            UnitPlateOrEco: null,
            AssignmentDate: DateTime.UtcNow,
            ExpectedReturnDate: DateTime.UtcNow.AddMonths(6),
            Notes: "Dotación inicial de herramienta para estación de trabajo",
            ResponsibleSignerName: "Juan Pérez García",
            Items: new List<CreateAssignmentItemRow>
            {
                new(item.Id, 1m, 4500.00m, ItemCondition.Bueno, "Entrega con maletín de accesorios")
            }
        );

        var result = await _service.CreateAssignmentAsync(request, "SUPERVISOR");

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("RESP-");
        result.Value.DigitalSignatureHash.Should().NotBeNullOrEmpty();
        result.Value.Status.Should().Be(AssignmentStatus.Vigente);
        result.Value.ItemsCount.Should().Be(1);

        var updatedItem = await _dbContext.ToolEquipmentItems.FindAsync(item.Id);
        updatedItem!.Status.Should().Be(ToolItemStatus.Asignado);
    }

    [Fact]
    public async Task TransferCustody_ShouldLogHistory_And_UpdateAssignmentSigner()
    {

        var cat = new ToolEquipmentCategory { CompanyId = 1, Code = "CAT-02", Name = "Telefonía", CreatedBy = "TEST" };
        _dbContext.ToolEquipmentCategories.Add(cat);
        await _dbContext.SaveChangesAsync();

        var item = new ToolEquipmentItem { CompanyId = 1, CategoryId = cat.Id, ItemCode = "CEL-01", Name = "Móvil Despacho", Status = ToolItemStatus.Disponible, CreatedBy = "TEST" };
        _dbContext.ToolEquipmentItems.Add(item);
        await _dbContext.SaveChangesAsync();

        var createResult = await _service.CreateAssignmentAsync(new CreateToolEquipmentAssignmentRequest(
            CompanyId: 1,
            AssignmentType: AssignmentType.Colaborador,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez García",
            EmployeePosition: "Operador",
            UnitId: null,
            UnitPlateOrEco: null,
            AssignmentDate: DateTime.UtcNow,
            ExpectedReturnDate: null,
            Notes: null,
            ResponsibleSignerName: "Juan Pérez García",
            Items: new List<CreateAssignmentItemRow> { new(item.Id, 1m, 8000m, ItemCondition.Bueno, null) }
        ), "TEST");

        createResult.IsSuccess.Should().BeTrue();
        var assignmentId = createResult.Value.Id;

        var transferReq = new TransferCustodyRequest(
            AssignmentId: assignmentId,
            CompanyId: 1,
            NewEmployeeId: 102,
            NewEmployeeName: "Pedro Ramírez Soto",
            NewUnitId: 5,
            NewUnitEco: "T-105",
            Reason: "Cambio de turno y asignación de ruta foránea",
            AuthorizedBy: "Ing. Carlos Mendoza"
        );

        var transferResult = await _service.TransferCustodyAsync(transferReq, "SUPERVISOR");

        transferResult.IsSuccess.Should().BeTrue();
        transferResult.Value.EmployeeId.Should().Be(102);
        transferResult.Value.EmployeeFullName.Should().Be("Pedro Ramírez Soto");
        transferResult.Value.Status.Should().Be(AssignmentStatus.Reasignado);

        var historyResult = await _service.GetTransferHistoryAsync(assignmentId, 1);
        historyResult.IsSuccess.Should().BeTrue();
        historyResult.Value.Should().HaveCount(1);
        historyResult.Value[0].PreviousEmployeeId.Should().Be(101);
        historyResult.Value[0].NewEmployeeId.Should().Be(102);
        historyResult.Value[0].Reason.Should().Contain("Cambio de turno");
    }

    [Fact]
    public async Task ReturnAssignment_WithMissingItems_ShouldCalculatePayrollDeduction_ByPolicy()
    {

        var cat = new ToolEquipmentCategory { CompanyId = 1, Code = "CAT-03", Name = "Herramientas", CreatedBy = "TEST" };
        _dbContext.ToolEquipmentCategories.Add(cat);
        await _dbContext.SaveChangesAsync();

        var item = new ToolEquipmentItem { CompanyId = 1, CategoryId = cat.Id, ItemCode = "LLAV-01", Name = "Juego Llaves Mixtas", ReplacementCost = 2000.00m, Status = ToolItemStatus.Disponible, CreatedBy = "TEST" };
        _dbContext.ToolEquipmentItems.Add(item);
        await _dbContext.SaveChangesAsync();

        var createResult = await _service.CreateAssignmentAsync(new CreateToolEquipmentAssignmentRequest(
            CompanyId: 1,
            AssignmentType: AssignmentType.Colaborador,
            EmployeeId: 101,
            EmployeeFullName: "Juan Pérez",
            EmployeePosition: "Mecánico",
            UnitId: null,
            UnitPlateOrEco: null,
            AssignmentDate: DateTime.UtcNow,
            ExpectedReturnDate: null,
            Notes: null,
            ResponsibleSignerName: "Juan Pérez",
            Items: new List<CreateAssignmentItemRow> { new(item.Id, 1m, 2000.00m, ItemCondition.Nuevo, null) }
        ), "TEST");

        var assignmentId = createResult.Value.Id;
        var detailId = createResult.Value.Details[0].Id;

        var returnReq = new ReturnToolEquipmentAssignmentRequest(
            AssignmentId: assignmentId,
            CompanyId: 1,
            ActualReturnDate: DateTime.UtcNow,
            ReturnedItems: new List<ReturnAssignmentItemRow>
            {
                new(
                    AssignmentItemId: detailId,
                    QuantityReturned: 0m, 
                    ConditionAtReturn: ItemCondition.Danado,
                    IsChargeableToEmployee: true,
                    PenaltyChargeAmount: 0m, 
                    ChargePayrollNotes: "Extravío no reportado en finiquito"
                )
            },
            GeneralNotes: "Auditoría de baja laboral con faltantes"
        );

        var returnResult = await _service.ReturnAssignmentAsync(returnReq, "TEST_USER");

        returnResult.IsSuccess.Should().BeTrue();
        returnResult.Value.Status.Should().Be(AssignmentStatus.ConFaltantes);
        returnResult.Value.Details[0].PenaltyChargeAmount.Should().Be(1000.00m); 

        var updatedItem = await _dbContext.ToolEquipmentItems.FindAsync(item.Id);
        updatedItem!.Status.Should().Be(ToolItemStatus.Extraviado);
    }

    [Fact]
    public async Task CreateCabAudit_ShouldEvaluateNom068_And_StoreRecord()
    {

        var request = new CreateVehicleAccessoryAuditRequest(
            CompanyId: 1,
            UnitId: 10,
            UnitEco: "T-500",
            OperatorEmployeeId: 105,
            OperatorFullName: "Fernando Castro",
            InspectorEmployeeId: 1,
            InspectorFullName: "Supervisor Patio",
            AuditDate: DateTime.UtcNow,
            HasExtinguisherValid: true,
            ExtinguisherExpirationDate: DateTime.UtcNow.AddMonths(6),
            HasReflectiveTriangles: true,
            ReflectiveTrianglesCount: 3,
            HasJumperCables: true,
            HasHydraulicJack: true,
            HasSatellitePadlockGps: false,
            HasHazmatSpillKit: false,
            MissingItemsCount: 0,
            TotalMissingCost: 0m,
            IsGrossNegligence: false,
            CorrectiveActionNotes: "Inspección mensual conforme"
        );

        var result = await _service.CreateCabAuditAsync(request, "INSPECTOR");

        result.IsSuccess.Should().BeTrue();
        result.Value.ResultStatus.Should().Be(AuditResultStatus.Conforme);
        result.Value.UnitEco.Should().Be("T-500");
    }

    [Fact]
    public async Task GetSummaryKpis_ShouldReturn_AggregatedMetrics()
    {

        var cat = new ToolEquipmentCategory { CompanyId = 1, Code = "CAT-KPI", Name = "General", CreatedBy = "TEST" };
        _dbContext.ToolEquipmentCategories.Add(cat);

        var item1 = new ToolEquipmentItem { CompanyId = 1, CategoryId = 1, ItemCode = "IT-1", Name = "Item 1", Status = ToolItemStatus.Disponible, CreatedBy = "TEST" };
        var item2 = new ToolEquipmentItem { CompanyId = 1, CategoryId = 1, ItemCode = "IT-2", Name = "Item 2", Status = ToolItemStatus.Extraviado, CreatedBy = "TEST" };
        _dbContext.ToolEquipmentItems.AddRange(item1, item2);
        await _dbContext.SaveChangesAsync();

        var kpisResult = await _service.GetSummaryKpisAsync(1);

        kpisResult.IsSuccess.Should().BeTrue();
        kpisResult.Value.TotalCategories.Should().BeGreaterThanOrEqualTo(1);
        kpisResult.Value.TotalRegisteredItems.Should().BeGreaterThanOrEqualTo(2);
        kpisResult.Value.TotalAvailableItems.Should().BeGreaterThanOrEqualTo(1);
        kpisResult.Value.TotalMissingItems.Should().BeGreaterThanOrEqualTo(1);
    }
}
