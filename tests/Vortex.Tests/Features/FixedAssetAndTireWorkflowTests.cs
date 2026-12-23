using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Contracts;
using Vortex.Application.Features.FixedAssetsAndTires.DTOs;
using Vortex.Application.Features.FixedAssetsAndTires.Services;
using Vortex.Application.Features.Lookups.Services;
using Vortex.Application.Features.Browsers.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class FixedAssetAndTireWorkflowTests
{
    private static (VortexDbContext Context, IFixedAssetAndTireService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultFixedAssetAndTirePolicy>();
        services.AddTransient<StrictProfileFixedAssetAndTirePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();
        services.AddScoped<IFixedAssetAndTireService, FixedAssetAndTireService>();

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IFixedAssetAndTireService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }

    [Fact]
    public async Task Service_Creates_And_Depreciates_FixedAsset_Updating_Balances()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var createReq = new CreateFixedAssetRequest(
            CompanyId: 1,
            AssetCode: "ACT-TEST-001",
            Description: "Tractocamión Kenworth T680 Prueba",
            AssetType: "TRACTOCAMION",
            AcquisitionDateUtc: DateTime.UtcNow.AddMonths(-6),
            OriginalAcquisitionCost: 3000000.0m,
            ResidualValue: 300000.0m,
            SerialOrVin: "3BCHTEST123456",
            AssociatedUnitId: 1,
            AssociatedUnitNumber: "T-101",
            CostCenter: "FLOTA_FORANEA",
            PhysicalLocation: "Monterrey",
            Notes: "Prueba unitaria"
        );

        var createResult = await service.CreateAssetAsync(createReq);
        createResult.IsSuccess.Should().BeTrue();
        createResult.Value.AnnualDepreciationRate.Should().Be(25.0m);
        createResult.Value.CurrentBookValue.Should().Be(3000000.0m);

        var depReq = new GenerateDepreciationRequest(
            FixedAssetId: createResult.Value.Id,
            FiscalYear: 2026,
            FiscalPeriodMonth: 10,
            Notes: "Cierre mensual"
        );

        var depResult = await service.GenerateMonthlyDepreciationAsync(depReq);
        depResult.IsSuccess.Should().BeTrue();
        depResult.Value.DepreciatedAmount.Should().Be(56250.0m);
        depResult.Value.NewBookValue.Should().Be(2943750.0m);

        var updated = await context.FixedAssets.FindAsync(createResult.Value.Id);
        updated!.AccumulatedDepreciation.Should().Be(56250.0m);
        updated.CurrentBookValue.Should().Be(2943750.0m);
        updated.DepreciatedMonths.Should().Be(1);
    }

    [Fact]
    public async Task Service_Inspects_Tire_And_Updates_ConditionStatus()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var tireReq = new CreateTireAssetRequest(
            CompanyId: 1,
            TireCode: "LL-TEST-01",
            SerialNumber: "DOT-TEST-001",
            Brand: "MICHELIN",
            Model: "X-LINE",
            Size: "295/75R22.5",
            TireType: "NUEVA",
            PurchaseDateUtc: DateTime.UtcNow.AddMonths(-2),
            PurchaseCost: 11000.0m,
            OriginalTreadDepthMm: 18.0m,
            Notes: "Prueba"
        );

        var createRes = await service.CreateTireAsync(tireReq);
        createRes.IsSuccess.Should().BeTrue();

        var inspReq = new InspectTireRequest(
            TireAssetId: createRes.Value.Id,
            InspectionDateUtc: DateTime.UtcNow,
            InspectorName: "Inspector Prueba",
            MeasuredTreadDepthMm: 3.5m,
            MeasuredPressurePsi: 105.0m,
            WearPattern: "UNIFORME",
            HasDamage: false,
            DamageDescription: string.Empty,
            ActionRecommended: "ROTAR_POSICION",
            TechnicalDiagnosis: "Alerta desgaste"
        );

        var inspRes = await service.InspectTireAsync(inspReq);
        inspRes.IsSuccess.Should().BeTrue();
        inspRes.Value.MeasuredTreadDepthMm.Should().Be(3.5m);

        var updatedTire = await context.TireAssets.FindAsync(createRes.Value.Id);
        updatedTire!.ConditionStatus.Should().Be("ALERTA_ROTACION_PREVENTIVA");
        updatedTire.CurrentTreadDepthMm.Should().Be(3.5m);
    }

    [Fact]
    public async Task Service_Mounts_Tire_Respecting_Policy_Restrictions()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var tire = new TireAsset
        {
            CompanyId = 1,
            TireCode = "LL-RENOV-01",
            SerialNumber = "DOT-REN-01",
            Brand = "BANDAG",
            Model = "BDR",
            Size = "295/75R22.5",
            TireType = "RENOVADA",
            PurchaseCost = 4500.0m,
            OriginalTreadDepthMm = 16.0m,
            CurrentTreadDepthMm = 16.0m,
            RetreadCount = 1,
            AxlePosition = "DESMONTADA_ALMACEN",
            ConditionStatus = "BUENA"
        };
        context.TireAssets.Add(tire);
        await context.SaveChangesAsync();

        var mountSteerReq = new MountTireRequest(
            TireAssetId: tire.Id,
            UnitId: 1,
            UnitNumber: "T-101",
            AxlePosition: "DIRECCIONAL_IZQ",
            IsSteerAxle: true,
            InstallationOdometerKm: 50000.0m
        );

        var steerResult = await service.MountTireAsync(mountSteerReq);
        steerResult.IsSuccess.Should().BeFalse();
        steerResult.Error.Should().Contain("direccional");

        var mountDriveReq = new MountTireRequest(
            TireAssetId: tire.Id,
            UnitId: 1,
            UnitNumber: "T-101",
            AxlePosition: "TRACCION_1_IZQ_EXT",
            IsSteerAxle: false,
            InstallationOdometerKm: 50000.0m
        );

        var driveResult = await service.MountTireAsync(mountDriveReq);
        driveResult.IsSuccess.Should().BeTrue();
        driveResult.Value.AxlePosition.Should().Be("TRACCION_1_IZQ_EXT");
    }

    [Fact]
    public async Task Service_Retreads_Tire_Incrementing_Cycles_And_Resetting_Tread()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var tire = new TireAsset
        {
            CompanyId = 1,
            TireCode = "LL-CASCO-01",
            SerialNumber = "DOT-CAS-01",
            Brand = "BRIDGESTONE",
            Model = "R283A",
            Size = "295/75R22.5",
            TireType = "NUEVA",
            PurchaseCost = 10000.0m,
            OriginalTreadDepthMm = 18.0m,
            CurrentTreadDepthMm = 2.8m,
            RetreadCount = 0,
            MaxAllowedRetreads = 2,
            AxlePosition = "DESMONTADA_ALMACEN",
            ConditionStatus = "RETIRO_OBLIGATORIO_DESGASTE"
        };
        context.TireAssets.Add(tire);
        await context.SaveChangesAsync();

        var retreadReq = new RetreadTireRequest(
            TireAssetId: tire.Id,
            RetreadDateUtc: DateTime.UtcNow,
            RetreadProviderId: 10,
            RetreadProviderName: "Bandag Renovados Monterrey",
            TreadBandModel: "BDR-AS 16mm",
            InitialTreadDepthMm: 16.0m,
            RetreadCost: 4200.0m,
            CascoInspectionPassed: true,
            WarrantyMonths: 12,
            Notes: "Primer renovado aprobado"
        );

        var retreadRes = await service.RetreadTireAsync(retreadReq);
        retreadRes.IsSuccess.Should().BeTrue();
        retreadRes.Value.RetreadCycleNumber.Should().Be(1);
        retreadRes.Value.InitialTreadDepthMm.Should().Be(16.0m);

        var updatedTire = await context.TireAssets.FindAsync(tire.Id);
        updatedTire!.RetreadCount.Should().Be(1);
        updatedTire.TireType.Should().Be("RENOVADA");
        updatedTire.CurrentTreadDepthMm.Should().Be(16.0m);
        updatedTire.ConditionStatus.Should().Be("BUENA");
    }

    [Fact]
    public async Task Service_Creates_And_Retrieves_VehicleInsurancePolicy()
    {
        var (context, service, _) = CreateTestEnvironment(companyId: 1);

        var polReq = new CreateVehicleInsurancePolicyRequest(
            CompanyId: 1,
            InsuranceCompanyName: "CHUBB SEGUROS MEXICO",
            PolicyNumber: "POL-CHUBB-9988",
            EndorsementNumber: "000",
            UnitId: 1,
            UnitNumber: "T-101",
            CoverageType: "AMPLIA",
            EffectiveStartDateUtc: DateTime.UtcNow.AddMonths(-1),
            EffectiveEndDateUtc: DateTime.UtcNow.AddMonths(11),
            InsuredAmount: 2900000.0m,
            NetPremium: 72000.0m,
            MaterialDamageDeductiblePercentage: 5.0m,
            TotalTheftDeductiblePercentage: 10.0m,
            IncludesTowingAndRoadsideAssistance: true,
            BrokerContact: "Agente Certificado",
            EmergencyPhone: "800-111-2222",
            Notes: "Cobertura integral"
        );

        var createRes = await service.CreateInsurancePolicyAsync(polReq);
        createRes.IsSuccess.Should().BeTrue();
        createRes.Value.PolicyStatus.Should().Be("VIGENTE");

        var listRes = await service.GetInsurancePoliciesAsync(1);
        listRes.IsSuccess.Should().BeTrue();
        listRes.Value.Should().Contain(x => x.PolicyNumber == "POL-CHUBB-9988");
    }

    [Fact]
    public void Lookups_And_Browsers_Are_Registered_For_Phase16()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();

        var lookupService = new DynamicLookupService(mockSql.Object);
        var lookupKeys = lookupService.GetAvailableLookupKeys();

        lookupKeys.Should().Contain("activos-fijos-activos");
        lookupKeys.Should().Contain("llantas-inventario-disponibles");
        lookupKeys.Should().Contain("polizas-seguro-vigentes");

        var browserService = new DynamicBrowserService(mockSql.Object);
        var browserKeys = browserService.GetAvailableBrowserKeys();

        browserKeys.Should().Contain("monitor-activos-depreciacion");
        browserKeys.Should().Contain("control-llantas-milimetraje");
        browserKeys.Should().Contain("monitor-seguros-vehiculares");
    }

    [Fact]
    public async Task MultiTenant_Isolation_Ensures_Zero_Data_Leakage()
    {
        var (context1, service1, _) = CreateTestEnvironment(companyId: 1);

        var asset1 = new FixedAsset
        {
            CompanyId = 1,
            AssetCode = "ACT-EMP1",
            Description = "Activo Empresa 1",
            AssetType = "TRACTOCAMION",
            OriginalAcquisitionCost = 1000000.0m,
            CurrentBookValue = 1000000.0m,
            Status = "ACTIVO"
        };
        context1.FixedAssets.Add(asset1);

        var asset2 = new FixedAsset
        {
            CompanyId = 2,
            AssetCode = "ACT-EMP2",
            Description = "Activo Empresa 2",
            AssetType = "TRACTOCAMION",
            OriginalAcquisitionCost = 2000000.0m,
            CurrentBookValue = 2000000.0m,
            Status = "ACTIVO"
        };
        context1.FixedAssets.Add(asset2);
        await context1.SaveChangesAsync();

        var assetsEmp1 = await service1.GetAssetsAsync(companyId: 1);
        assetsEmp1.IsSuccess.Should().BeTrue();
        assetsEmp1.Value.Should().Contain(x => x.AssetCode == "ACT-EMP1");
        assetsEmp1.Value.Should().NotContain(x => x.AssetCode == "ACT-EMP2");
    }
}
