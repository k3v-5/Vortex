using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class FleetPreventiveMaintenancePhase133Tests
{
    private static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var mockTenantContext = new Mock<ITenantContext>();
        mockTenantContext.Setup(m => m.CurrentCompanyId).Returns(1);

        var db = new VortexDbContext(options, mockTenantContext.Object);
        SeedMaintenanceTestContext(db);
        return db;
    }

    private static void SeedMaintenanceTestContext(VortexDbContext db)
    {
        if (!db.MechanicalSystemCatalogs.Any())
        {
            db.MechanicalSystemCatalogs.AddRange(
                new MechanicalSystemCatalog { Id = 1, CompanyId = 1, SystemCode = "SYS-ENG", Name = "Motor Diésel Cummins", SubsystemCategory = "MECANICO", DisplayOrder = 1, IsActive = true, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow },
                new MechanicalSystemCatalog { Id = 2, CompanyId = 1, SystemCode = "SYS-BRK", Name = "Frenos de Aire", SubsystemCategory = "NEUMATICO", DisplayOrder = 2, IsActive = true, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow }
            );
            db.SaveChanges();
        }

        if (!db.PreventiveServiceClassifications.Any())
        {
            db.PreventiveServiceClassifications.AddRange(
                new PreventiveServiceClassification { Id = 1, CompanyId = 1, ClassificationCode = "PREV-A", Name = "Servicio A - Menor", Description = "Cambio de aceite", EstimatedDurationHours = 3.5m, StandardLaborCost = 1600m, RequiresDockPit = true, IsActive = true, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow },
                new PreventiveServiceClassification { Id = 2, CompanyId = 1, ClassificationCode = "PREV-B", Name = "Servicio B - Preventivo 50k", Description = "Servicio preventivo", EstimatedDurationHours = 6.0m, StandardLaborCost = 3200m, RequiresDockPit = true, IsActive = true, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow }
            );
            db.SaveChanges();
        }

        if (!db.PreventiveMaintenancePlans.Any())
        {
            db.PreventiveMaintenancePlans.Add(
                new PreventiveMaintenancePlan { Id = 1, CompanyId = 1, ClassificationId = 1, PlanCode = "PLAN-TRACTO-CUMMINS-25K", PlanTitle = "Plan Preventivo Tractocamiones", TargetVehicleType = "TRACTOCAMION", IntervalKilometers = 25000, IntervalDays = 90, ToleranceKilometers = 2500, ToleranceDays = 10, EstimatedTotalCost = 6800m, IsActive = true, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow }
            );
            db.SaveChanges();
        }

        if (!db.PreventiveServiceForecasts.Any())
        {
            db.PreventiveServiceForecasts.Add(
                new PreventiveServiceForecast { Id = 1, CompanyId = 1, VehicleId = 101, EconomicNumber = "TR-101", PlanId = 1, LastServiceOdometerKms = 120000, LastServiceDateUtc = DateTime.UtcNow.AddDays(-75), CurrentOdometerKms = 143800, CurrentOdometerDateUtc = DateTime.UtcNow, NextServiceTargetKms = 145000, NextServiceTargetDateUtc = DateTime.UtcNow.AddDays(15), RemainingKilometers = 1200, RemainingDays = 15, AlertStatus = "PROXIMO", UrgencyLevel = "ATENCION", IsServiceScheduled = false, CreatedBy = "TEST", CreatedAtUtc = DateTime.UtcNow }
            );
            db.SaveChanges();
        }

        if (!db.MaintenanceBillableOrders.Any())
        {
            db.MaintenanceBillableOrders.Add(
                new MaintenanceBillableOrder { Id = 1, CompanyId = 1, WorkOrderFolio = "OT-2026-0891", VehicleId = 991, EconomicNumber = "EXT-881", IsExternalClientVehicle = true, ClientName = "Logística Internacional", QuotedLaborHours = 6.5m, LaborHourlyRate = 650m, LaborSubtotal = 4225m, PartsSubtotal = 5450m, SubtotalAmount = 9675m, TaxIvaAmount = 1548m, TotalAmount = 11223m, BillingStatus = "PENDIENTE", CreatedAtUtc = DateTime.UtcNow.AddDays(-2), CreatedBy = "TEST" }
            );
            db.SaveChanges();
        }
    }

    [Fact]
    public void DefaultPolicy_CalculatesForecastAlert_Correctly()
    {
        var policy = new DefaultFleetPreventiveMaintenancePolicy();

        policy.CalculateForecastAlert(5000, 30).Should().Be("OK");

        policy.CalculateForecastAlert(1500, 5).Should().Be("PROXIMO");

        policy.CalculateForecastAlert(-500, -2).Should().Be("VENCIDO");

        policy.CalculateForecastAlert(-3000, -15).Should().Be("URGENTE");
    }

    [Fact]
    public void SpecializedPolicy_HasStrictTolerancesAndRules()
    {
        var policy = new StrictProfileFleetPreventiveMaintenancePolicy();
        policy.CompanyId.Should().Be(2);
        policy.GetStandardIntervalKilometers().Should().Be(20000);
        policy.GetStandardIntervalDays().Should().Be(60);
        policy.GetToleranceKilometers().Should().Be(1000);
        policy.GetToleranceDays().Should().Be(5);
        policy.DoesOverdueServiceBlockDispatch().Should().BeTrue();
        policy.RequireGpsAndDtcOnFaultNotice().Should().BeTrue();
        policy.RequireHmacTokenForBilling().Should().BeTrue();
        policy.GetThirdPartyBillingMarkupPercentage().Should().Be(25.0m);
    }

    [Fact]
    public async Task Service_GetKpiSummary_ReturnsValidMetrics()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var result = await service.GetKpiSummaryAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.TotalActiveVehicles.Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task Service_MechanicalSystems_CanCreateAndRetrieve()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var createDto = new CreateMechanicalSystemDto(
            SystemCode: "SYS-TEST-01",
            Name: "Sistema Neumático de Prueba",
            Description: "Sistema de frenos por aire y suspensión neumática",
            SubsystemCategory: "Neumático",
            DisplayOrder: 10
        );

        var createResult = await service.CreateMechanicalSystemAsync(1, createDto);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.SystemCode.Should().Be("SYS-TEST-01");

        var allResult = await service.GetMechanicalSystemsAsync(1);
        allResult.IsSuccess.Should().BeTrue();
        allResult.Value.Should().Contain(s => s.SystemCode == "SYS-TEST-01");
    }

    [Fact]
    public async Task Service_PreventivePlan_CanCreateWithTasks()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var createPlanDto = new CreatePreventivePlanDto(
            ClassificationId: 1,
            PlanCode: "PM-TEST-C",
            PlanTitle: "Mantenimiento Mayor C - Tractos",
            TargetVehicleType: "Tractocamión",
            IntervalKilometers: 60000,
            IntervalDays: 180,
            ToleranceKilometers: 1500,
            ToleranceDays: 15,
            EstimatedTotalCost: 16500.00m
        );

        var planResult = await service.CreatePreventivePlanAsync(1, createPlanDto);
        planResult.IsSuccess.Should().BeTrue();

        var taskDto = new CreatePlanTaskDto(
            PlanId: planResult.Value.Id,
            SystemId: 1,
            TaskCode: "TSK-C-01",
            TaskName: "Calibración de válvulas e inyectores",
            ActionType: "Calibración",
            StandardHours: 4.5m,
            IsCriticalSafetyItem: true,
            DisplaySequence: 1
        );

        var taskResult = await service.CreateTaskToPlanAsync(1, taskDto);
        taskResult.IsSuccess.Should().BeTrue();
        taskResult.Value.TaskCode.Should().Be("TSK-C-01");
    }

    [Fact]
    public async Task Service_VehicleAssignment_CanAssignToPlan()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var assignDto = new CreateVehicleAssignmentDto(
            PlanId: 1,
            VehicleId: 999,
            EconomicNumber: "ECO-999",
            VehicleModel: "Kenworth T680 2024",
            StartingOdometerKms: 125000
        );

        var assignResult = await service.AssignPlanToVehicleAsync(1, assignDto);
        assignResult.IsSuccess.Should().BeTrue();
        assignResult.Value.EconomicNumber.Should().Be("ECO-999");
        assignResult.Value.IsActive.Should().BeTrue();

        var listResult = await service.GetVehicleAssignmentsAsync(1);
        listResult.IsSuccess.Should().BeTrue();
        listResult.Value.Should().Contain(a => a.EconomicNumber == "ECO-999");
    }

    [Fact]
    public async Task Service_ServiceForecasts_CanRetrieveAndRecalculate()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var forecasts = await service.GetServiceForecastsAsync(1);
        forecasts.IsSuccess.Should().BeTrue();
        forecasts.Value.Should().NotBeEmpty();

        var firstVehicle = forecasts.Value.First();
        var updateResult = await service.UpdateVehicleOdometerAndForecastAsync(1, firstVehicle.VehicleId, firstVehicle.CurrentOdometerKms + 5000);
        updateResult.IsSuccess.Should().BeTrue();
        updateResult.Value.CurrentOdometerKms.Should().Be(firstVehicle.CurrentOdometerKms + 5000);
    }

    [Fact]
    public async Task Service_NoticeOfFault_RegistersWithGpsAndDtc()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var noticeDto = new CreateWorkshopNoticeOfFaultDto(
            VehicleId: 101,
            EconomicNumber: "ECO-101",
            OperatorWorkerId: 42,
            OperatorName: "Juan Pérez García",
            SystemId: 2,
            Severity: "Alta",
            ReportedLocationDesc: "Carretera 57 km 142 rumbo a San Luis Potosí",
            Latitude: 19.432608m,
            Longitude: -99.133209m,
            DiagnosticTroubleCodes: "SPN 520202 FMI 3",
            OperatorComments: "Alarma sonora en cabina por baja presión en calderín secundario",
            RequiresRoadRescue: false
        );

        var result = await service.ReportNoticeOfFaultAsync(1, noticeDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.NoticeFolio.Should().NotBeNullOrWhiteSpace();
        result.Value.DiagnosticTroubleCodes.Should().Be("SPN 520202 FMI 3");
    }

    [Fact]
    public async Task Service_BillableOrders_CanAddPartAndAuthorize()
    {
        using var db = CreateInMemoryDbContext(Guid.NewGuid().ToString());
        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider.Setup(p => p.GetPolicy<IFleetPreventiveMaintenancePolicy>(It.IsAny<int>()))
            .Returns(new DefaultFleetPreventiveMaintenancePolicy());

        var service = new FleetPreventiveMaintenanceService(db, mockPolicyProvider.Object);

        var orders = await service.GetBillableOrdersAsync(1);
        orders.IsSuccess.Should().BeTrue();
        var pendingOrder = orders.Value.First();

        var partDto = new AddAssociatedPartDto(
            BillableOrderId: pendingOrder.Id,
            PartNumber: "FIL-OIL-KWT680",
            PartDescription: "Filtro de Aceite Sintético de Alto Rendimiento",
            Brand: "Donaldson",
            Quantity: 2,
            UnitOfMeasure: "PZA",
            UnitCost: 650.00m,
            UnitPriceCharged: 980.00m,
            WarehouseLocationCode: "ALM-A-12-04",
            IsOemCertified: true
        );

        var partResult = await service.CreateAssociatedPartAsync(1, partDto);
        partResult.IsSuccess.Should().BeTrue();
        partResult.Value.PartNumber.Should().Be("FIL-OIL-KWT680");

        var billedResult = await service.AuthorizeAndBillOrderAsync(pendingOrder.Id, 1, "SAT-UUID-2026-FMTTO-9999");
        billedResult.IsSuccess.Should().BeTrue();
        billedResult.Value.BillingStatus.Should().Be("FACTURADO");
        billedResult.Value.AuthorizationTokenHmac.Should().NotBeNullOrWhiteSpace();
    }
}
