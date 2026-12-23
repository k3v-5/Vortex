using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public class TrailerMaintenanceTests
{
    private class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "OPERADOR_TRAILER";
        public string CurrentCompanyRfc { get; set; } = "TRA800101AA1";
        public string CurrentCompanyName { get; set; } = "Vortex Transportes E1";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    private static (VortexDbContext Context, ITrailerMaintenanceService Service, TestTenantContext Tenant) CreateTestEnvironment(int companyId = 1)
    {
        var tenant = new TestTenantContext { CurrentCompanyId = companyId };
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TrailerMttoDb_{Guid.NewGuid()}")
            .Options;

        var context = new VortexDbContext(options, tenant);

        var services = new ServiceCollection();
        services.AddTransient<DefaultTrailerMaintenancePolicy>();
        services.AddTransient<StrictProfileTrailerMaintenancePolicy>();
        var sp = services.BuildServiceProvider();
        var policyProvider = new TenantPolicyProvider(sp, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));

        var logger = new LoggerFactory().CreateLogger<TrailerMaintenanceService>();
        var service = new TrailerMaintenanceService(context, tenant, policyProvider, logger);

        return (context, service, tenant);
    }

    [Fact]
    public void DefaultPolicy_Company1_ShouldEnforceStandardTolerances()
    {

        var policy = new DefaultTrailerMaintenancePolicy();

        policy.CompanyId.Should().Be(1);
        policy.PreventiveMaintenanceIntervalKm.Should().Be(30000);
        policy.ReeferServiceIntervalHours.Should().Be(1000);
        policy.MaxAllowedTemperatureDeviationCelsius.Should().Be(3.0m);
        policy.MinimumTireTreadDepthMm.Should().Be(3.0m);
        policy.MandatoryCtpat17PointInspection.Should().BeFalse();

        policy.ValidateTemperatureReading(-18.0m, -18.0m, out _).Should().BeTrue();
        policy.ValidateTemperatureReading(-15.5m, -18.0m, out _).Should().BeTrue(); 
        policy.ValidateTemperatureReading(-14.0m, -18.0m, out var err).Should().BeFalse(); 
        err.Should().Contain("excede la tolerancia estándar");

        var eq = new TowingEquipment { CompanyId = 1, EquipmentCode = "REM-5301" };
        var order = new EquipmentMaintenanceOrder { Folio = "MTO-REM-202610-0001", OrderType = MaintenanceOrderType.PreventiveScheduled, TotalActualCostMxn = 12500m };
        var seal = policy.GenerateMaintenanceCertificationSeal(eq, order, "ING_MTTO");
        seal.Should().StartWith("STD-MTTO-");
    }

    [Fact]
    public void StrictProfilePolicy_Company2_ShouldEnforceStrictColdChainAndCtpat()
    {

        var policy = new StrictProfileTrailerMaintenancePolicy();

        policy.CompanyId.Should().Be(2);
        policy.PreventiveMaintenanceIntervalKm.Should().Be(15000);
        policy.ReeferServiceIntervalHours.Should().Be(500);
        policy.MaxAllowedTemperatureDeviationCelsius.Should().Be(0.8m);
        policy.MinimumTireTreadDepthMm.Should().Be(4.5m);
        policy.MandatoryCtpat17PointInspection.Should().BeTrue();

        policy.ValidateTemperatureReading(-18.0m, -18.0m, out _).Should().BeTrue();
        policy.ValidateTemperatureReading(-17.5m, -18.0m, out _).Should().BeTrue(); 
        policy.ValidateTemperatureReading(-16.9m, -18.0m, out var alert).Should().BeFalse(); 
        alert.Should().Contain("ALERTA CRÍTICA Seguridad / CADENA DE FRÍO");

        var eq = new TowingEquipment { CompanyId = 2, EquipmentCode = "REF-5302", ReeferEngineHours = 320 };
        var order = new EquipmentMaintenanceOrder { Folio = "MTO-REF-202610-0002", OrderType = MaintenanceOrderType.ReeferCalibration, TotalActualCostMxn = 28000m };
        var seal = policy.GenerateMaintenanceCertificationSeal(eq, order, "AUDITOR_VTXSEC");
        seal.Should().StartWith("VTXSEC-MTTO-");
    }

    [Fact]
    public async Task CreateEquipment_ShouldCreateWithHashedSeal_AndPreventDuplicateCode()
    {

        var (_, service, _) = CreateTestEnvironment(companyId: 1);
        var request = new CreateTowingEquipmentRequest(
            EquipmentCode: "REM-TEST-01",
            EquipmentType: TowingEquipmentType.DryVan53,
            Brand: "Utility",
            ModelYear: "2024",
            SerialNumber: "1UYVS2537RA998811",
            LicensePlate: "55-UA-9Z",
            SctPermitNumber: "SCT-2024-9988",
            AxleCount: 2,
            TireCount: 8,
            SuspensionType: "Neumática",
            MinimumTireTreadDepthMm: 6.0m,
            HasReeferUnit: false,
            ReeferBrand: ReeferBrandType.None,
            ReeferModel: string.Empty,
            ReeferSerialNumber: string.Empty,
            ReeferEngineHours: 0,
            TargetSetPointTemperatureCelsius: 0m,
            CurrentKilometers: 5000,
            CurrentLocationYard: "Patio Monterrey",
            OwnershipType: "Flota Propia",
            OwnerPartnerId: null,
            OwnerPartnerName: null
        );

        var created = await service.CreateEquipmentAsync(request);

        created.Should().NotBeNull();
        created.EquipmentCode.Should().Be("REM-TEST-01");
        created.NextScheduledMaintenanceKm.Should().Be(35000); 
        created.SecurityDigitalSealSha256.Should().StartWith("STD-MTTO-");

        var actDuplicate = async () => await service.CreateEquipmentAsync(request);
        await actDuplicate.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ya existe*");
    }

    [Fact]
    public async Task DollyCoupling_ShouldCoupleAndDecoupleProperly()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var dolly = new TowingEquipment { CompanyId = 1, EquipmentCode = "DOL-01", EquipmentType = TowingEquipmentType.DollyTandemAxle };
        var lead = new TowingEquipment { CompanyId = 1, EquipmentCode = "REM-01", EquipmentType = TowingEquipmentType.DryVan53 };
        var trailing = new TowingEquipment { CompanyId = 1, EquipmentCode = "REM-02", EquipmentType = TowingEquipmentType.DryVan53 };
        context.TowingEquipments.AddRange(dolly, lead, trailing);
        await context.SaveChangesAsync();

        var coupleReq = new CreateDollyCouplingRequest(
            DollyId: dolly.Id,
            LeadTrailerId: lead.Id,
            TrailingTrailerId: trailing.Id,
            AssignedTractorId: 10,
            AssignedTractorCode: "TR-10",
            AssignedOperatorId: 5,
            AssignedOperatorName: "Roberto Carlos González",
            YardLocation: "Patio Maniobras Monterrey",
            FifthWheelPinLockVerified: true,
            SafetyChainsInspectionPassed: true,
            AirBrakeHoseInspectionPassed: true,
            ElectricalConnector7PinOk: true,
            Notes: "Configuración Full autorizada para ruta Monterrey - Laredo"
        );

        var coupled = await service.CoupleDollyAsync(coupleReq);

        coupled.Should().NotBeNull();
        coupled.IsActiveCoupling.Should().BeTrue();
        coupled.DollyCode.Should().Be("DOL-01");
        coupled.LeadTrailerCode.Should().Be("REM-01");
        coupled.TrailingTrailerCode.Should().Be("REM-02");

        var decoupled = await service.DecoupleDollyAsync(new DecoupleDollyRequest(coupled.Id, "Patio Nuevo Laredo", "Desacople por fin de viaje"));
        decoupled.IsActiveCoupling.Should().BeFalse();
        decoupled.DecouplingDateUtc.Should().NotBeNull();
        decoupled.YardLocation.Should().Be("Patio Nuevo Laredo");
    }

    [Fact]
    public async Task MaintenanceOrder_CompleteLifecycle_ShouldCertifyAndResetNextServiceKm()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 1);
        var equipment = new TowingEquipment
        {
            CompanyId = 1,
            EquipmentCode = "REM-MTTO-01",
            EquipmentType = TowingEquipmentType.DryVan53,
            CurrentKilometers = 60000,
            NextScheduledMaintenanceKm = 60000,
            Status = TowingEquipmentStatus.ActiveAvailable
        };
        context.TowingEquipments.Add(equipment);
        await context.SaveChangesAsync();

        var orderReq = new CreateEquipmentMaintenanceOrderRequest(
            EquipmentId: equipment.Id,
            OrderType: MaintenanceOrderType.PreventiveScheduled,
            Priority: "Alta",
            WorkshopType: "Interno",
            WorkshopLocation: "Taller Central",
            ExternalVendorId: null,
            ExternalVendorName: null,
            OdometerKmAtService: 60000,
            ReeferEngineHoursAtService: 0,
            ScheduledDateUtc: DateTime.UtcNow,
            PromisedDeliveryDateUtc: DateTime.UtcNow.AddDays(2),
            EstimatedCostMxn: 15000m,
            ReportedDefectDescription: "Servicio preventivo mayor de bujes, balatas y suspensión",
            AssignedTechnicianName: "Juan Pérez Mecánico",
            SupervisorApprovedBy: "Ing. Jorge Supervisor"
        );

        var order = await service.CreateMaintenanceOrderAsync(orderReq);
        order.Folio.Should().StartWith("MTO-REM-");
        order.Status.Should().Be(MaintenanceOrderStatus.InProgressWorkshop);

        var eqInWorkshop = await service.GetEquipmentByIdAsync(equipment.Id);
        eqInWorkshop!.Status.Should().Be(TowingEquipmentStatus.InMaintenanceWorkshop);
        eqInWorkshop.IsAvailableForDispatch.Should().BeFalse();

        var task = await service.AddTaskItemAsync(new CreateMaintenanceTaskItemRequest(
            MaintenanceOrderId: order.Id,
            TaskCode: "TSK-SUSP-01",
            TaskName: "Reemplazo de bujes de suspensión neumática",
            TaskCategory: "Suspensión",
            IsPreventive: true,
            StandardLaborMinutes: 120,
            ActualLaborMinutes: 110,
            CostLaborMxn: 3500m,
            CostPartsMxn: 7800m,
            TechnicianNotes: "Bujes originales Hendrickson instalados y torqueados a especificación"
        ));
        task.IsCompleted.Should().BeFalse();

        var completed = await service.CompleteTaskItemAsync(task.Id, "Prueba de rebote y alineación superada");
        completed.Should().BeTrue();

        var updatedOrder = await service.UpdateOrderStatusAsync(new UpdateEquipmentMaintenanceOrderStatusRequest(
            OrderId: order.Id,
            NewStatus: MaintenanceOrderStatus.CompletedQualityCheck,
            WorkPerformedSummary: "Servicio mayor completado al 100%. Prueba en dinamómetro aprobada.",
            ActualLaborCostMxn: 3500m,
            ActualSparePartsCostMxn: 7800m,
            ActualTiresCostMxn: 0m,
            ExternalInvoiceNumber: null
        ));
        updatedOrder.TotalActualCostMxn.Should().Be(11300m);

        var certified = await service.CertifyAndCloseOrderAsync(order.Id, "SUPERVISOR_CALIDAD_CERT");
        certified.Status.Should().Be(MaintenanceOrderStatus.ClosedBilled);
        certified.CertificationDigitalSealSha256.Should().StartWith("STD-MTTO-");

        var eqReady = await service.GetEquipmentByIdAsync(equipment.Id);
        eqReady!.Status.Should().Be(TowingEquipmentStatus.ActiveAvailable);
        eqReady.IsAvailableForDispatch.Should().BeTrue();
        eqReady.NextScheduledMaintenanceKm.Should().Be(90000); 
    }

    [Fact]
    public async Task ReeferTelemetry_ShouldDetectTemperatureExceeded_OnSpecializedCompany()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 2);
        var reefer = new TowingEquipment
        {
            CompanyId = 2,
            EquipmentCode = "REF-COLD-01",
            EquipmentType = TowingEquipmentType.ReeferVan53,
            HasReeferUnit = true,
            ReeferBrand = ReeferBrandType.Carrier,
            ReeferModel = "Vector 8500",
            TargetSetPointTemperatureCelsius = -20.0m
        };
        context.TowingEquipments.Add(reefer);
        await context.SaveChangesAsync();

        var logOk = await service.RecordTelemetryAsync(new RecordReeferTelemetryRequest(
            EquipmentId: reefer.Id,
            CurrentTemperatureCelsius: -19.5m,
            SetPointTemperatureCelsius: -20.0m,
            SupplyAirTemperatureCelsius: -21.0m,
            ReturnAirTemperatureCelsius: -19.5m,
            AmbientTemperatureCelsius: 32.0m,
            OperatingMode: "Cooling",
            EngineHoursTotal: 450,
            FuelLevelPercent: 92.5m,
            AlarmCode: null,
            GpsLatitude: 25.6866m,
            GpsLongitude: -100.3161m
        ));
        logOk.IsTemperatureDeviationExceeded.Should().BeFalse();

        var logAlert = await service.RecordTelemetryAsync(new RecordReeferTelemetryRequest(
            EquipmentId: reefer.Id,
            CurrentTemperatureCelsius: -18.5m,
            SetPointTemperatureCelsius: -20.0m,
            SupplyAirTemperatureCelsius: -19.0m,
            ReturnAirTemperatureCelsius: -18.5m,
            AmbientTemperatureCelsius: 34.0m,
            OperatingMode: "Defrost",
            EngineHoursTotal: 452,
            FuelLevelPercent: 90.0m,
            AlarmCode: "ALM-TEMP-DEV",
            GpsLatitude: 26.5000m,
            GpsLongitude: -99.8000m
        ));
        logAlert.IsTemperatureDeviationExceeded.Should().BeTrue();
    }

    [Fact]
    public async Task Inspection_Company2_ShouldBlockDispatchIfCtpatFailed()
    {

        var (context, service, _) = CreateTestEnvironment(companyId: 2);
        var trailer = new TowingEquipment
        {
            CompanyId = 2,
            EquipmentCode = "REM-VTXSEC-01",
            EquipmentType = TowingEquipmentType.DryVan53
        };
        context.TowingEquipments.Add(trailer);
        await context.SaveChangesAsync();

        var reqFail = new CreateEquipmentInspectionRequest(
            EquipmentId: trailer.Id,
            InspectionType: InspectionTypeCategory.CtpatSecurity17Point,
            InspectorName: "Oficial Seguridad Juan",
            YardLocation: "Patio Exportación Nuevo Laredo",
            TiresConditionOk: true,
            MinTreadDepthMeasuredMm: 5.5m,
            BrakesConditionOk: true,
            LightsElectricalOk: true,
            FloorAndRoofIntegrityOk: true,
            DoorsAndHingesOk: true,
            ReeferOperationOk: true,
            FifthWheelAndKingpinOk: true,
            Ctpat17PointSecurityPassed: false, 
            DefectsIdentifiedCount: 1,
            Remarks: "Remache en piso con sospecha de compartimento no original"
        );

        var act = async () => await service.CreateInspectionAsync(reqFail);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*política Seguridad estricta*");

        var reqPass = reqFail with { Ctpat17PointSecurityPassed = true, DefectsIdentifiedCount = 0, Remarks = "Inspección 17 puntos 100% aprobada" };
        var inspection = await service.CreateInspectionAsync(reqPass);
        inspection.CanDispatch.Should().BeTrue();
        inspection.DigitalSignatureSha256.Should().StartWith("VTXSEC-INSP-");
    }

    [Fact]
    public async Task MultiTenancy_GlobalQueryFilter_ShouldIsolateEquipmentsBetweenCompanies()
    {

        var tenant = new TestTenantContext { CurrentCompanyId = 1 };
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TrailerMultiTenant_{Guid.NewGuid()}")
            .Options;

        using (var seedContext = new VortexDbContext(options, new TestTenantContext { CurrentCompanyId = 0 }))
        {
            seedContext.TowingEquipments.AddRange(
                new TowingEquipment { CompanyId = 1, EquipmentCode = "REM-E1-001" },
                new TowingEquipment { CompanyId = 1, EquipmentCode = "REM-E1-002" },
                new TowingEquipment { CompanyId = 2, EquipmentCode = "REM-E2-001" }
            );
            await seedContext.SaveChangesAsync();
        }

        using (var c1Context = new VortexDbContext(options, new TestTenantContext { CurrentCompanyId = 1 }))
        {
            var c1Items = await c1Context.TowingEquipments.ToListAsync();
            c1Items.Should().HaveCount(2);
            c1Items.Should().AllSatisfy(e => e.CompanyId.Should().Be(1));
        }

        using (var c2Context = new VortexDbContext(options, new TestTenantContext { CurrentCompanyId = 2 }))
        {
            var c2Items = await c2Context.TowingEquipments.ToListAsync();
            c2Items.Should().HaveCount(1);
            c2Items[0].EquipmentCode.Should().Be("REM-E2-001");
        }
    }
}
