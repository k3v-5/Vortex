using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.FleetTeams.Validators;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Features;

public class SubLotD0113ParityTests
{
    private VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    private List<IPayrollIncidentsPolicy> CreatePayrollPolicies() => new()
    {
        new PayrollIncidentsDefaultPolicy(),
        new PayrollIncidentsSpecializedPolicy()
    };

    private FleetTeamAndCrewService CreateFleetTeamService(VortexDbContext context, ITenantContext tenantContext)
    {
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        policyProviderMock.Setup(p => p.GetPolicy<IFleetTeamAndCrewPolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetTeamAndCrewPolicy());

        return new FleetTeamAndCrewService(
            context,
            policyProviderMock.Object,
            tenantContext,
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
    }

    [Fact]
    public async Task AjusteBonosDescuentos_RejectsNegativeOrZeroAdjustment()
    {
        using var context = CreateInMemoryDbContext(nameof(AjusteBonosDescuentos_RejectsNegativeOrZeroAdjustment));
        var service = new PayrollIncidentsService(context, CreatePayrollPolicies());

        var scheduled = new IndividualScheduledBonusDeduction
        {
            CompanyId = 1,
            EmployeeId = 10,
            EmployeeCode = "EMP-010",
            EmployeeFullName = "Juan Perez",
            ConceptId = 1,
            ConceptName = "Prestamo Personal",
            TotalOriginalAmount = 1000m,
            CurrentBalance = 1000m,
            InstallmentAmount = 100m,
            Status = "Active"
        };
        context.IndividualScheduledBonusDeductions.Add(scheduled);
        await context.SaveChangesAsync();

        var request = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: 0m,
            PayrollPeriodId: 1,
            PeriodCode: "SEM-01",
            Reason: "Abono extraordinario",
            AuthorizedBy: "OperadorNomina",
            HmacToken: null
        );

        var result = await service.ApplyIndividualAdjustmentAsync(1, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Debe ingresar un abono mayor a 0 para poder continuar.");
    }

    [Fact]
    public async Task AjusteBonosDescuentos_RejectsAdjustmentExceedingBalance()
    {
        using var context = CreateInMemoryDbContext(nameof(AjusteBonosDescuentos_RejectsAdjustmentExceedingBalance));
        var service = new PayrollIncidentsService(context, CreatePayrollPolicies());

        var scheduled = new IndividualScheduledBonusDeduction
        {
            CompanyId = 1,
            EmployeeId = 20,
            EmployeeCode = "EMP-020",
            EmployeeFullName = "Carlos Lopez",
            ConceptId = 1,
            ConceptName = "FONACOT",
            TotalOriginalAmount = 500m,
            CurrentBalance = 300m,
            InstallmentAmount = 100m,
            Status = "Active"
        };
        context.IndividualScheduledBonusDeductions.Add(scheduled);
        await context.SaveChangesAsync();

        var request = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: 350m,
            PayrollPeriodId: 1,
            PeriodCode: "SEM-01",
            Reason: "Abono mayor a saldo",
            AuthorizedBy: "OperadorNomina",
            HmacToken: null
        );

        var result = await service.ApplyIndividualAdjustmentAsync(1, request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("El abono no puede ser mayor al saldo pendiente por aplicar");
    }

    [Fact]
    public async Task AjusteBonosDescuentos_AppliesAndDeletesWithBalanceReversion()
    {
        using var context = CreateInMemoryDbContext(nameof(AjusteBonosDescuentos_AppliesAndDeletesWithBalanceReversion));
        var service = new PayrollIncidentsService(context, CreatePayrollPolicies());

        var scheduled = new IndividualScheduledBonusDeduction
        {
            CompanyId = 1,
            EmployeeId = 30,
            EmployeeCode = "EMP-030",
            EmployeeFullName = "Ana Morales",
            ConceptId = 1,
            ConceptName = "Prestamo Empresa",
            TotalOriginalAmount = 500m,
            CurrentBalance = 500m,
            InstallmentAmount = 100m,
            Status = "Active"
        };
        context.IndividualScheduledBonusDeductions.Add(scheduled);
        await context.SaveChangesAsync();

        var applyReq = new ApplyIndividualAdjustmentRequest(
            ScheduledBonusDeductionId: scheduled.Id,
            AdjustmentType: "Credit",
            AdjustmentAmount: 500m,
            PayrollPeriodId: 1,
            PeriodCode: "SEM-01",
            Reason: "Liquidacion total de saldo",
            AuthorizedBy: "SupervisorRH",
            HmacToken: null
        );

        var applyResult = await service.ApplyIndividualAdjustmentAsync(1, applyReq);
        applyResult.IsSuccess.Should().BeTrue();
        scheduled.CurrentBalance.Should().Be(0m);
        scheduled.Status.Should().Be("Completed");

        var getResult = await service.GetAdjustmentByIdAsync(applyResult.Value.Id, 1);
        getResult.IsSuccess.Should().BeTrue();
        getResult.Value.AdjustmentAmount.Should().Be(500m);
        getResult.Value.PreviousBalance.Should().Be(500m);
        getResult.Value.NewBalance.Should().Be(0m);

        var deleteResult = await service.DeleteAdjustmentAsync(applyResult.Value.Id, 1, "AuditorFiscal");
        deleteResult.IsSuccess.Should().BeTrue();

        var reloadedScheduled = await context.IndividualScheduledBonusDeductions.FindAsync(scheduled.Id);
        reloadedScheduled!.CurrentBalance.Should().Be(500m);
        reloadedScheduled.Status.Should().Be("Active");
        reloadedScheduled.UpdatedBy.Should().Be("AuditorFiscal");
    }

    [Fact]
    public async Task Almacenes_RejectsDuplicateCodeOrDescriptionPerCompany()
    {
        using var context = CreateInMemoryDbContext(nameof(Almacenes_RejectsDuplicateCodeOrDescriptionPerCompany));
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new WarehouseInventoryService(
            context,
            policyProviderMock.Object,
            createWarehouseValidator: new CreateWarehouseRequestValidator()
        );

        var existing = new WarehouseMaster
        {
            CompanyId = 1,
            WarehouseCode = "ALM-CENTRAL",
            Name = "Almacen General de Refacciones",
            PhysicalAddress = "Parque Industrial Norte",
            IsActive = true
        };
        context.WarehouseMasters.Add(existing);
        await context.SaveChangesAsync();

        var dupCodeReq = new CreateWarehouseRequest(
            CompanyId: 1,
            WarehouseCode: "ALM-CENTRAL",
            Name: "Bodega Secundaria",
            WarehouseType: WarehouseType.Central,
            PhysicalAddress: "Av. Central 123",
            AllowsNegativeStock: false,
            RequiresDualSignOffForTransfers: true,
            ManagerEmployeeId: null,
            ManagerEmployeeName: "Juan Almacenista"
        );

        var dupCodeRes = await service.CreateWarehouseAsync(dupCodeReq);
        dupCodeRes.IsSuccess.Should().BeFalse();
        dupCodeRes.Error.Should().Be("El almacen que quiere guardar ya existe, si requiere actualizarlo busque por ID y seleccione para editar.");

        var dupNameReq = new CreateWarehouseRequest(
            CompanyId: 1,
            WarehouseCode: "ALM-BOD2",
            Name: "Almacen General de Refacciones",
            WarehouseType: WarehouseType.Central,
            PhysicalAddress: "Av. Central 123",
            AllowsNegativeStock: false,
            RequiresDualSignOffForTransfers: true,
            ManagerEmployeeId: null,
            ManagerEmployeeName: "Juan Almacenista"
        );

        var dupNameRes = await service.CreateWarehouseAsync(dupNameReq);
        dupNameRes.IsSuccess.Should().BeFalse();
        dupNameRes.Error.Should().Be("El almacen que quiere guardar ya existe, si requiere actualizarlo busque por ID y seleccione para editar.");
    }

    [Fact]
    public async Task Almacenes_BlocksDeletionWhenHasRelatedProductsAndAllowsOtherwise()
    {
        using var context = CreateInMemoryDbContext(nameof(Almacenes_BlocksDeletionWhenHasRelatedProductsAndAllowsOtherwise));
        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        var service = new WarehouseInventoryService(context, policyProviderMock.Object);

        var warehouse = new WarehouseMaster
        {
            CompanyId = 1,
            WarehouseCode = "ALM-DIESEL",
            Name = "Tanque Combustible Patio 1",
            PhysicalAddress = "Patio 1",
            IsActive = true
        };
        context.WarehouseMasters.Add(warehouse);
        await context.SaveChangesAsync();

        var stockItem = new WarehouseStockItem
        {
            CompanyId = 1,
            WarehouseStoreId = warehouse.Id,
            ProductCode = "DSL-001",
            Description = "Diesel Automotriz UBA",
            CurrentPhysicalStock = 1500m,
            IsActive = true
        };
        context.WarehouseStockItems.Add(stockItem);
        await context.SaveChangesAsync();

        var blockedDeleteRes = await service.DeleteWarehouseAsync(warehouse.Id, 1, "JefeAlmacen");
        blockedDeleteRes.IsSuccess.Should().BeFalse();
        blockedDeleteRes.Error.Should().Be("No se puede eliminar el almacen porque tiene productos relacionados.");

        stockItem.IsDeleted = true;
        await context.SaveChangesAsync();

        var okDeleteRes = await service.DeleteWarehouseAsync(warehouse.Id, 1, "AuditorPatio");
        okDeleteRes.IsSuccess.Should().BeTrue();

        var reloaded = await context.WarehouseMasters.FindAsync(warehouse.Id);
        reloaded!.IsDeleted.Should().BeTrue();
        reloaded.DeletedBy.Should().Be("AuditorPatio");
    }

    [Fact]
    public async Task AltaEstatusUnidades_NormalizesAndRetrievesOperationalStatus()
    {
        using var context = CreateInMemoryDbContext(nameof(AltaEstatusUnidades_NormalizesAndRetrievesOperationalStatus));
        var tenantContext = new FakeTenantContext(1, "ControlFlota");
        var service = CreateFleetTeamService(context, tenantContext);

        var req = new CreateOrUpdateUnitStatusRequest(
            Id: null,
            StatusCode: "disp_patio",
            Name: "Disponible en patio",
            Description: "unidad lista para carga en patio general",
            ColorHex: "#10B981",
            RequiresReason: false,
            AllowsDispatch: true,
            IsActive: true
        );

        var createRes = await service.CreateOrUpdateStatusAsync(req, 1);
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.StatusCode.Should().Be("DISP_PATIO");
        createRes.Value.Description.Should().Be("UNIDAD LISTA PARA CARGA EN PATIO GENERAL");

        var getRes = await service.GetOperationalStatusByIdAsync(createRes.Value.Id, 1);
        getRes.IsSuccess.Should().BeTrue();
        getRes.Value.Name.Should().Be("Disponible en patio");
        getRes.Value.StatusCode.Should().Be("DISP_PATIO");
    }

    [Fact]
    public async Task AltaEstatusUnidades_BlocksDeletionWhenAssignedToActiveUnits()
    {
        using var context = CreateInMemoryDbContext(nameof(AltaEstatusUnidades_BlocksDeletionWhenAssignedToActiveUnits));
        var tenantContext = new FakeTenantContext(1, "ControlFlota");
        var service = CreateFleetTeamService(context, tenantContext);

        var status = new FleetUnitOperationalStatus
        {
            CompanyId = 1,
            StatusCode = "TALLER_CORRECTIVO",
            Name = "En Taller Correctivo",
            Description = "EN TALLER CORRECTIVO",
            IsActive = true
        };
        context.FleetUnitOperationalStatuses.Add(status);

        var unit = new Unit
        {
            CompanyId = 1,
            EconomicNumber = "TR-101",
            Vin = "VIN1234567890ABCD",
            Plate = "88-AA-1B",
            Brand = "KENWORTH",
            ModelYear = 2024,
            UnitType = "TRACTO",
            Status = "TALLER_CORRECTIVO"
        };
        context.Units.Add(unit);
        await context.SaveChangesAsync();

        var blockedDelete = await service.DeleteOperationalStatusAsync(status.Id, 1, "ControlFlota");
        blockedDelete.IsSuccess.Should().BeFalse();
        blockedDelete.Error.Should().Be("No es posible eliminar el estatus de unidad porque se encuentra asignado a unidades activas.");

        unit.IsDeleted = true;
        await context.SaveChangesAsync();

        var okDelete = await service.DeleteOperationalStatusAsync(status.Id, 1, "AdminFlota");
        okDelete.IsSuccess.Should().BeTrue();

        var reloaded = await context.FleetUnitOperationalStatuses.FindAsync(status.Id);
        reloaded!.IsDeleted.Should().BeTrue();
        reloaded.DeletedBy.Should().Be("AdminFlota");
    }

    private sealed class FakeTenantContext : ITenantContext
    {
        public FakeTenantContext(int companyId, string user = "test-user")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; }

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
