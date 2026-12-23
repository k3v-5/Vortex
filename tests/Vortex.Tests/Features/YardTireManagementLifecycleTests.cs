using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public class YardTireManagementLifecycleTests
{
    private static (VortexDbContext context, YardTireManagementService service) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultYardTireManagementPolicy>();
        services.AddTransient<StrictProfileYardTireManagementPolicy>();
        var sp = services.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);
        var service = new YardTireManagementService(context, policyProvider);

        return (context, service);
    }

    [Fact]
    public async Task RecordInspection_ShouldEvaluateNom068Semaphore()
    {
        var (context, service) = CreateTestContext(1);

        var tire = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-INSP-TEST",
            DotSerialNumber = "1DOT INSP 1024",
            Brand = "Continental",
            Model = "HDR2",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "RACK-1",
            TreadDepthMm = 10.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 8800.00m,
            Status = "MONTADA",
            CurrentUnitEconomicNumber = "TRACTO-105"
        };
        context.YardTireInventories.Add(tire);
        await context.SaveChangesAsync();

        var inspGreen = new RecordMillimeterInspectionDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            UnitEconomicNumber: "TRACTO-105",
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            OdometerKm: 110000,
            InspectorTechnicianName: "Mario Delgado",
            InspectionYardCode: "PATIO_CENTRAL_MTY",
            OuterShoulderDepthMm: 12.0m,
            CenterTreadDepthMm: 12.0m,
            InnerShoulderDepthMm: 11.5m,
            TpmsMeasuredPressurePsi: 105.0m,
            TemperatureCelsius: 29.0m,
            IrregularWearType: "NINGUNO",
            ActionTaken: "CONTINUAR",
            Notes: null
        );

        var resGreen = await service.CreateInspectionAsync(inspGreen);
        resGreen.IsSuccess.Should().BeTrue();
        resGreen.Value.WearStatusLamp.Should().Be("VERDE");
        resGreen.Value.RequiresImmediateDismount.Should().BeFalse();

        var inspYellow = new RecordMillimeterInspectionDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            UnitEconomicNumber: "TRACTO-105",
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            OdometerKm: 140000,
            InspectorTechnicianName: "Mario Delgado",
            InspectionYardCode: "PATIO_CENTRAL_MTY",
            OuterShoulderDepthMm: 4.2m,
            CenterTreadDepthMm: 4.5m,
            InnerShoulderDepthMm: 4.0m,
            TpmsMeasuredPressurePsi: 104.0m,
            TemperatureCelsius: 30.0m,
            IrregularWearType: "NINGUNO",
            ActionTaken: "PROGRAMAR_ROTACION",
            Notes: null
        );

        var resYellow = await service.CreateInspectionAsync(inspYellow);
        resYellow.IsSuccess.Should().BeTrue();
        resYellow.Value.WearStatusLamp.Should().Be("AMARILLO_ALERTA");
        resYellow.Value.RequiresImmediateDismount.Should().BeFalse();

        var inspRed = new RecordMillimeterInspectionDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            UnitEconomicNumber: "TRACTO-105",
            PositionCode: "E2-TRAC-EXT-IZQ",
            AxleType: "TRACCION",
            OdometerKm: 165000,
            InspectorTechnicianName: "Mario Delgado",
            InspectionYardCode: "PATIO_CENTRAL_MTY",
            OuterShoulderDepthMm: 2.8m,
            CenterTreadDepthMm: 3.1m,
            InnerShoulderDepthMm: 2.9m,
            TpmsMeasuredPressurePsi: 98.0m,
            TemperatureCelsius: 32.0m,
            IrregularWearType: "DESGASTE_HOMBRO_EXTERIOR",
            ActionTaken: null,
            Notes: "Límite superado"
        );

        var resRed = await service.CreateInspectionAsync(inspRed);
        resRed.IsSuccess.Should().BeTrue();
        resRed.Value.WearStatusLamp.Should().Be("ROJO_DESMONTAJE");
        resRed.Value.RequiresImmediateDismount.Should().BeTrue();
        resRed.Value.ActionTaken.Should().Be("PROGRAMAR_DESMONTE_INMEDIATO");
    }

    [Fact]
    public async Task ExecuteRotation_ShouldReaplyTorqueAndMovePositions()
    {
        var (context, service) = CreateTestContext(1);

        var tire1 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-ROT-1",
            DotSerialNumber = "1DOT 01",
            Brand = "Michelin",
            Model = "X Multi",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "R1",
            TreadDepthMm = 15.0m,
            PressurePsi = 105.0m,
            PurchaseCost = 9000.00m,
            Status = "MONTADA",
            CurrentUnitEconomicNumber = "TRACTO-101",
            CurrentAxlePositionCode = "E2-TRAC-EXT-IZQ"
        };
        var tire2 = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-ROT-2",
            DotSerialNumber = "1DOT 02",
            Brand = "Michelin",
            Model = "X Multi",
            SizeSpecification = "295/75R22.5",
            TireCondition = "NUEVA",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "R1",
            TreadDepthMm = 15.2m,
            PressurePsi = 105.0m,
            PurchaseCost = 9000.00m,
            Status = "MONTADA",
            CurrentUnitEconomicNumber = "TRACTO-101",
            CurrentAxlePositionCode = "E3-TRAC-EXT-DER"
        };

        context.YardTireInventories.AddRange(tire1, tire2);
        await context.SaveChangesAsync();

        var rotationDto = new ExecuteYardTireRotationDto(
            CompanyId: 1,
            UnitEconomicNumber: "TRACTO-101",
            OdometerKm: 120000,
            RotationTechnicianName: "Juan Pérez",
            YardLocationCode: "PATIO_CENTRAL_MTY",
            RotationPattern: "CRUZADA_X",
            RequiresWheelBalancing: true,
            WheelBalancingCompleted: true,
            AppliedTorqueFootPounds: 475.0m,
            TorqueWrenchSerial: "TORQ-01",
            Movements: new List<RotationMovementDetailDto>
            {
                new("LL-ROT-1", "E2-TRAC-EXT-IZQ", "E3-TRAC-EXT-DER", 15.0m, 105.0m),
                new("LL-ROT-2", "E3-TRAC-EXT-DER", "E2-TRAC-EXT-IZQ", 15.2m, 105.0m)
            },
            Notes: "Rotación cruzada eje 2 y 3"
        );

        var result = await service.ProcessRotationAsync(rotationDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalTiresRotated.Should().Be(2);
        result.Value.Status.Should().Be("COMPLETADA");

        var updatedTire1 = await context.YardTireInventories.FindAsync(tire1.Id);
        updatedTire1!.CurrentAxlePositionCode.Should().Be("E3-TRAC-EXT-DER");

        var updatedTire2 = await context.YardTireInventories.FindAsync(tire2.Id);
        updatedTire2!.CurrentAxlePositionCode.Should().Be("E2-TRAC-EXT-IZQ");
    }

    [Fact]
    public async Task RetreadOrder_Lifecycle_ShipmentAndReception()
    {
        var (context, service) = CreateTestContext(1);

        var casco = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-CASCO-01",
            DotSerialNumber = "1DOT CASCO 2024",
            Brand = "Bridgestone",
            Model = "M726",
            SizeSpecification = "295/75R22.5",
            TireCondition = "CASCO_USADO",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "ZONA-CASCOS",
            TreadDepthMm = 3.0m,
            PressurePsi = 0.0m,
            PurchaseCost = 9000.00m,
            AccumulatedCost = 9000.00m,
            Status = "EN_PATIO_STOCK",
            RetreadCycleCount = 0
        };
        context.YardTireInventories.Add(casco);
        await context.SaveChangesAsync();

        var shipmentDto = new CreateRetreadShipmentDto(
            CompanyId: 1,
            TireInventoryId: casco.Id,
            RetreadPlantName: "Bandag Planta Norte",
            ShipmentGuideNumber: "GUIA-BANDAG-12345",
            PreRetreadCasingInspectionApproved: true,
            ApprovedRetreadTreadPattern: "Bandag BDR-AS",
            RetreadCycleIndex: "R1",
            Notes: "Envío para primer renovado"
        );

        var shipResult = await service.CreateRetreadShipmentAsync(shipmentDto);
        shipResult.IsSuccess.Should().BeTrue();
        shipResult.Value.Status.Should().Be("EN_PLANTA_RENOVADO");

        var sentTire = await context.YardTireInventories.FindAsync(casco.Id);
        sentTire!.Status.Should().Be("EN_PROCESO_RENOVADO");

        var receptionDto = new ReceiveRetreadOrderDto(
            OrderId: shipResult.Value.Id,
            ReceptionQualityInspector: "Mario Delgado",
            PostRetreadTreadDepthMm: 20.0m,
            RetreadCost: 3200.00m,
            WarrantyPeriodMonths: 12,
            IsApproved: true,
            RejectionReason: null,
            Notes: "Recepción conforme con dibujo BDR-AS"
        );

        var recResult = await service.ReceiveRetreadOrderAsync(receptionDto);
        recResult.IsSuccess.Should().BeTrue();
        recResult.Value.Status.Should().Be("RECIBIDA_APROBADA");

        var readyTire = await context.YardTireInventories.FindAsync(casco.Id);
        readyTire!.Status.Should().Be("EN_PATIO_STOCK");
        readyTire.TireCondition.Should().Be("RENOVADA_R1");
        readyTire.RetreadCycleCount.Should().Be(1);
        readyTire.TreadDepthMm.Should().Be(20.0m);
        readyTire.AccumulatedCost.Should().Be(12200.00m);
    }

    [Fact]
    public async Task ScrapDisposal_ShouldSetFinalBajaStatus()
    {
        var (context, service) = CreateTestContext(1);

        var tire = new YardTireInventory
        {
            CompanyId = 1,
            TireCode = "LL-SCRAP-01",
            DotSerialNumber = "1DOT SCRAP 2020",
            Brand = "Continental",
            Model = "HDL2",
            SizeSpecification = "295/75R22.5",
            TireCondition = "RENOVADA_R2",
            YardLocationCode = "PATIO_CENTRAL_MTY",
            CurrentRackPosition = "ZONA-SCRAP",
            TreadDepthMm = 2.0m,
            PressurePsi = 0.0m,
            PurchaseCost = 8500.00m,
            AccumulatedCost = 14900.00m,
            Status = "EN_PATIO_STOCK",
            RetreadCycleCount = 2,
            AccumulatedKm = 280000
        };
        context.YardTireInventories.Add(tire);
        await context.SaveChangesAsync();

        var scrapDto = new RecordScrapDisposalDto(
            CompanyId: 1,
            TireInventoryId: tire.Id,
            CertifiedTechnicianName: "Mario Delgado",
            AuthorizingManagerName: "Ing. Roberto Garza",
            DamageClassification: "ROTURA_CEJA_TALON",
            FinalOdometerKm: 280000,
            AccumulatedTotalKm: 280000,
            FinalTreadDepthMm: 2.0m,
            EcologicalDisposalCertificateNumber: "CERT-SEMARNAT-2026-001",
            ScrapRecyclingFacilityName: "Recicladora Ecológica del Norte",
            SalvageRecoveryAmount: 400.00m,
            RootCauseDiagnosis: "Fatiga estructural no reparable",
            Notes: "Dictamen de baja ecológica definitiva"
        );

        var result = await service.CreateScrapDisposalAsync(scrapDto);
        result.IsSuccess.Should().BeTrue();
        result.Value.DamageClassification.Should().Be("ROTURA_CEJA_TALON");

        var scrappedTire = await context.YardTireInventories.FindAsync(tire.Id);
        scrappedTire!.Status.Should().Be("BAJA_DESECHO");
        scrappedTire.TireCondition.Should().Be("DESECHO");
    }

    [Fact]
    public async Task DashboardSummary_ShouldReflectAggregates()
    {
        var (context, service) = CreateTestContext(1);

        context.YardTireInventories.AddRange(
            new YardTireInventory { CompanyId = 1, TireCode = "T1", Brand = "M", Model = "M", Status = "EN_PATIO_STOCK", TreadDepthMm = 20.0m },
            new YardTireInventory { CompanyId = 1, TireCode = "T2", Brand = "B", Model = "B", Status = "MONTADA", TreadDepthMm = 18.0m },
            new YardTireInventory { CompanyId = 1, TireCode = "T3", Brand = "G", Model = "G", Status = "EN_PROCESO_RENOVADO", TreadDepthMm = 3.0m }
        );

        context.YardTireMountings.Add(
            new YardTireMounting
            {
                CompanyId = 1,
                MountingFolio = "MNT-1",
                TireInventoryId = 2,
                TireCode = "T2",
                UnitEconomicNumber = "T-1",
                PositionCode = "E1-DIR-IZQ",
                CalibratedTorqueFootPounds = 475.0m,
                IsActive = true
            }
        );

        context.YardTireMillimeterInspections.Add(
            new YardTireMillimeterInspection
            {
                CompanyId = 1,
                InspectionFolio = "INSP-1",
                TireInventoryId = 2,
                TireCode = "T2",
                UnitEconomicNumber = "T-1",
                PositionCode = "E1-DIR-IZQ",
                AverageTreadDepthMm = 2.5m,
                WearStatusLamp = "ROJO_DESMONTAJE",
                RequiresImmediateDismount = true
            }
        );

        await context.SaveChangesAsync();

        var summaryResult = await service.GetDashboardSummaryAsync(1);
        summaryResult.IsSuccess.Should().BeTrue();
        var summary = summaryResult.Value;

        summary.TotalTiresInYard.Should().Be(1);
        summary.TotalActiveMountedTires.Should().Be(1);
        summary.TiresInRetreadProcessCount.Should().Be(1);
        summary.TiresPendingDismountWarningCount.Should().Be(1);
        summary.TorqueCompliancePercentage.Should().Be(100.0m);
    }
}
