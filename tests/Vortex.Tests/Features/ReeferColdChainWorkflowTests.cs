using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Vortex.Tests.Features;

public class ReeferColdChainWorkflowTests
{
    private static (VortexDbContext Context, IReeferColdChainService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultReeferColdChainPolicy>();
        services.AddTransient<StrictProfileReeferColdChainPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IReeferColdChainService, ReeferColdChainService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IReeferColdChainService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task CreateReeferUnitAsset_SavesSuccessfully()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var dto = new CreateReeferUnitAssetDto(
            EquipmentCode: "TH-901",
            SerialNumber: "TK-SN-9999",
            Brand: "THERMO_KING",
            Model: "Precedent S-600",
            ModelYear: 2024,
            RefrigerantType: "R-404A",
            SupportedZonesCount: 2,
            EngineHoursAccumulated: 1200.5m,
            AssignedTrailerEconomicNumber: "R-405",
            AuxiliaryTankCapacityLiters: 200.0m,
            TelematicsModemImei: "867543029182736",
            Notes: "Unidad reefer nueva certificada"
        );

        var result = await service.CreateReeferUnitAssetAsync(dto, 1, "admin", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.EquipmentCode.Should().Be("TH-901");

        var dbEntity = await context.ReeferUnitAssets.FirstOrDefaultAsync(u => u.EquipmentCode == "TH-901");
        dbEntity.Should().NotBeNull();
        dbEntity!.Brand.Should().Be("THERMO_KING");
        dbEntity.CompanyId.Should().Be(1);
    }

    [Fact]
    public async Task CreateColdChainTripOrder_TransitionsReeferToEnRuta()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var reefer = new ReeferUnitAsset
        {
            CompanyId = 1,
            EquipmentCode = "TH-777",
            SerialNumber = "SN-777",
            Brand = "THERMO_KING",
            Model = "Precedent C-600",
            ModelYear = 2023,
            OperationalStatus = "DISPONIBLE",
            CreatedBy = "admin"
        };
        context.ReeferUnitAssets.Add(reefer);
        await context.SaveChangesAsync();

        var tripDto = new CreateColdChainTripOrderDto(
            AssignmentOrderId: 501,
            AssignmentOrderFolio: "ORD-2026-501",
            ReeferUnitAssetId: reefer.Id,
            UnitEconomicNumber: "T-102",
            TrailerEconomicNumber: "R-202",
            OperatorName: "Carlos Méndez",
            CargoType: "CARNE_CONGELADA",
            TemperatureZone: "CONGELADO",
            TargetSetPointCelsius: -18.0m,
            MinAllowedTemperatureCelsius: -22.0m,
            MaxAllowedTemperatureCelsius: -15.0m,
            RequiredReeferMode: "CONTINUO",
            CargoLoadingTemperatureCelsius: -18.5m,
            QualityObservationNotes: "Sello fiscal intacto"
        );

        var result = await service.CreateColdChainTripOrderAsync(tripDto, 1, "dispatcher", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ColdChainStatus.Should().Be("OPTIMA");

        var updatedReefer = await context.ReeferUnitAssets.FindAsync(reefer.Id);
        updatedReefer!.OperationalStatus.Should().Be("EN_RUTA");
        updatedReefer.AssignedTrailerEconomicNumber.Should().Be("R-202");
    }

    [Fact]
    public async Task IngestTelemetry_WhenTemperatureNormal_MaintainsOptimaStatus()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var trip = new ColdChainTripOrder
        {
            CompanyId = 1,
            AssignmentOrderId = 888,
            AssignmentOrderFolio = "ORD-888",
            ReeferEquipmentCode = "TH-888",
            UnitEconomicNumber = "T-88",
            TrailerEconomicNumber = "R-88",
            CargoType = "CARNE_CONGELADA",
            TemperatureZone = "CONGELADO",
            TargetSetPointCelsius = -18.0m,
            MinAllowedTemperatureCelsius = -22.0m,
            MaxAllowedTemperatureCelsius = -15.0m,
            TemperatureToleranceMarginCelsius = 2.5m,
            ColdChainStatus = "OPTIMA",
            CreatedBy = "system"
        };
        context.ColdChainTripOrders.Add(trip);
        await context.SaveChangesAsync();

        var telemetryDto = new IngestReeferTelemetryDto(
            ColdChainTripOrderId: trip.Id,
            ReeferUnitAssetId: 1,
            TelemetryTimestampUtc: DateTime.UtcNow,
            Latitude: 25.6866m,
            Longitude: -100.3161m,
            SetPointCelsius: -18.0m,
            ReturnAirTempCelsius: -17.5m,
            DischargeAirTempCelsius: -19.0m,
            Zone2TempCelsius: null,
            AmbientTempCelsius: 32.0m,
            OperatingMode: "COOL",
            EngineSpeedMode: "HIGH_SPEED",
            FuelLevelPercent: 85.0m,
            BatteryVoltage: 12.8m,
            TotalEngineHours: 3500.0m,
            IsDoorOpen: false,
            IsAlarmActive: false,
            ActiveAlarmCodes: null
        );

        var result = await service.IngestReeferTelemetryAsync(telemetryDto, 1, "iot_gateway", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsDeviationDetected.Should().BeFalse();

        var updatedTrip = await context.ColdChainTripOrders.FindAsync(trip.Id);
        updatedTrip!.ColdChainStatus.Should().Be("OPTIMA");
        updatedTrip.HasActiveThermalExcursion.Should().BeFalse();
    }

    [Fact]
    public async Task IngestTelemetry_WhenTemperatureExceedsMax_TriggersThermalExcursionAlert()
    {
        var (context, service, _) = CreateTestEnvironment(2);

        var trip = new ColdChainTripOrder
        {
            CompanyId = 2,
            AssignmentOrderId = 999,
            AssignmentOrderFolio = "ORD-999-PHARMA",
            ReeferEquipmentCode = "TH-999",
            UnitEconomicNumber = "T-99",
            TrailerEconomicNumber = "R-99",
            CargoType = "FARMACEUTICO_VACUNAS",
            TemperatureZone = "REFRIGERADO",
            TargetSetPointCelsius = 4.0m,
            MinAllowedTemperatureCelsius = 2.0m,
            MaxAllowedTemperatureCelsius = 6.0m,
            TemperatureToleranceMarginCelsius = 0.5m,
            ColdChainStatus = "OPTIMA",
            CreatedBy = "system"
        };
        context.ColdChainTripOrders.Add(trip);
        await context.SaveChangesAsync();

        var telemetryDto = new IngestReeferTelemetryDto(
            ColdChainTripOrderId: trip.Id,
            ReeferUnitAssetId: 2,
            TelemetryTimestampUtc: DateTime.UtcNow,
            Latitude: 26.0m,
            Longitude: -100.0m,
            SetPointCelsius: 4.0m,
            ReturnAirTempCelsius: 12.5m,
            DischargeAirTempCelsius: 10.0m,
            Zone2TempCelsius: null,
            AmbientTempCelsius: 38.0m,
            OperatingMode: "COOL",
            EngineSpeedMode: "HIGH_SPEED",
            FuelLevelPercent: 50.0m,
            BatteryVoltage: 12.5m,
            TotalEngineHours: 4200.0m,
            IsDoorOpen: true,
            IsAlarmActive: true,
            ActiveAlarmCodes: "ALM-20-TEMP_HIGH"
        );

        var result = await service.IngestReeferTelemetryAsync(telemetryDto, 2, "iot_gateway", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsDeviationDetected.Should().BeTrue();

        var updatedTrip = await context.ColdChainTripOrders.FindAsync(trip.Id);
        updatedTrip!.HasActiveThermalExcursion.Should().BeTrue();
        updatedTrip.ColdChainStatus.Should().Be("EXCURSION_TERMICA_CRITICA");
    }

    [Fact]
    public async Task RegisterPreCoolingInspectionCertificate_ApprovesAndUpdatesTrip()
    {
        var (context, service, _) = CreateTestEnvironment(1);

        var trip = new ColdChainTripOrder
        {
            CompanyId = 1,
            AssignmentOrderId = 1234,
            AssignmentOrderFolio = "ORD-1234",
            TrailerEconomicNumber = "R-700",
            ReeferEquipmentCode = "TH-700",
            IsPreCoolingCertified = false,
            CreatedBy = "system"
        };
        context.ColdChainTripOrders.Add(trip);
        await context.SaveChangesAsync();

        var certDto = new CreatePreCoolingInspectionCertificateDto(
            TrailerEconomicNumber: "R-700",
            ReeferEquipmentCode: "TH-700",
            InspectionYardLocation: "PATIO_CENTRAL_MTY",
            AmbientTemperatureCelsius: 28.0m,
            InitialBoxTemperatureCelsius: 26.5m,
            TargetPreCoolTemperatureCelsius: -18.0m,
            FinalPreCoolTemperatureCelsius: -18.2m,
            PreCoolingDurationMinutes: 75,
            AreDoorSealsIntact: true,
            AreAirChutesInstalledAndFunctional: true,
            IsDrainCleanAndUnobstructed: true,
            IsFloorGroovedForAirflow: true,
            IsInspectionApproved: true,
            InspectorFullName: "Ing. Roberto Garza",
            Observations: "Inspección de pre-enfriado satisfactoria. Unidad apta."
        );

        var result = await service.CreatePreCoolingCertificateAsync(certDto, 1, "rgarza", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.IsInspectionApproved.Should().BeTrue();
        result.Value.CertificateFolio.Should().StartWith("PREC-");

        var updatedTrip = await context.ColdChainTripOrders.FindAsync(trip.Id);
        updatedTrip!.IsPreCoolingCertified.Should().BeTrue();
        updatedTrip.PreCoolingCertifiedBy.Should().Be("Ing. Roberto Garza");
    }

    [Fact]
    public async Task RegisterReeferFuelVoucher_ExcessiveConsumption_CalculatesPenalty()
    {
        var (context, service, _) = CreateTestEnvironment(2);

        var trip = new ColdChainTripOrder
        {
            CompanyId = 2,
            AssignmentOrderId = 5555,
            AssignmentOrderFolio = "ORD-5555",
            ReeferEquipmentCode = "TH-555",
            TrailerEconomicNumber = "R-555",
            CreatedBy = "system"
        };
        context.ColdChainTripOrders.Add(trip);
        await context.SaveChangesAsync();

        var voucherDto = new RegisterReeferFuelVoucherDto(
            ColdChainTripOrderId: trip.Id,
            ReeferEquipmentCode: "TH-555",
            TrailerEconomicNumber: "R-555",
            OperatorName: "Pedro Páramo",
            InitialEngineHours: 1000.0m,
            FinalEngineHours: 1010.0m,
            LoadedLiters: 45.0m,
            FuelUnitPrice: 25.00m,
            ValidatedBy: "fuel_auditor",
            SettlementResolutionNotes: "Sobreconsumo detectado en ruta directa"
        );

        var result = await service.CreateReeferFuelVoucherAsync(voucherDto, 2, "fuel_auditor", CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        var voucher = result.Value!;
        voucher.TotalOperatingHours.Should().Be(10.0m);
        voucher.ExpectedConsumptionLiters.Should().Be(25.0m);
        voucher.DifferenceLiters.Should().Be(20.0m);
        voucher.ActualRateLitersPerHour.Should().Be(4.5m);
        voucher.EfficiencyStatus.Should().Be("DESCUENTO_NOMINA_OPERADOR");
        voucher.ExcessiveConsumptionPenaltyAmount.Should().Be(20.0m * 25.00m);
    }

    [Fact]
    public async Task MultiTenantQueryFilter_IsolatesDataBetweenCompanies()
    {
        var (context1, service1, _) = CreateTestEnvironment(1);
        var (_, service2, _) = CreateTestEnvironment(2);

        var reefer1 = new ReeferUnitAsset
        {
            CompanyId = 1,
            EquipmentCode = "TH-EMP-1",
            SerialNumber = "SN-EMP1",
            Brand = "THERMO_KING",
            Model = "S-600",
            OperationalStatus = "DISPONIBLE",
            CreatedBy = "admin"
        };
        context1.ReeferUnitAssets.Add(reefer1);
        await context1.SaveChangesAsync();

        var list1 = await service1.GetReeferUnitAssetsAsync(1, 1, 20, null, CancellationToken.None);
        list1.Items.Should().Contain(r => r.EquipmentCode == "TH-EMP-1");

        var list2 = await service2.GetReeferUnitAssetsAsync(2, 1, 20, null, CancellationToken.None);
        list2.Items.Should().NotContain(r => r.EquipmentCode == "TH-EMP-1");
    }
}
