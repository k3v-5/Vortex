using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Vortex.Tests.Features;

public class TireManagementTests
{
    private VortexDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TireManagementDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    private (TireManagementService Service, VortexDbContext Context) CreateService(int companyId = 1, ITireManagementPolicy? customPolicy = null)
    {
        var context = CreateInMemoryContext();

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(companyId);

        var policyProviderMock = new Mock<ITenantPolicyProvider>();
        ITireManagementPolicy policy = customPolicy ?? new DefaultTireManagementPolicy();

        policyProviderMock
            .Setup(p => p.GetPolicy<ITireManagementPolicy>(It.IsAny<int>()))
            .Returns(policy);

        var service = new TireManagementService(context, tenantContextMock.Object, policyProviderMock.Object);
        return (service, context);
    }

    #region Pruebas de Políticas Multi-Tenant (Strategy Pattern)

    [Fact]
    public void DefaultPolicy_SteerAxle_ShouldProhibitRetreadedTire()
    {
        var policy = new DefaultTireManagementPolicy();
        var retreadedTire = new VehicleTireAsset
        {
            TireCode = "LL-100",
            RetreadCycleCount = 1,
            CurrentTreadDepthMm = 15.0m
        };

        var (isAllowed, reason) = policy.ValidateMountingEligibility(retreadedTire, "EJE_DIRECCIONAL");

        isAllowed.Should().BeFalse();
        reason.Should().Contain("Queda estrictamente prohibido montar neumáticos renovados en eje direccional");
    }

    [Fact]
    public void DefaultPolicy_DriveAxle_ShouldAllowUpToTwoRetreads()
    {
        var policy = new DefaultTireManagementPolicy();
        var tireWithTwoRetreads = new VehicleTireAsset
        {
            TireCode = "LL-101",
            RetreadCycleCount = 2,
            CurrentTreadDepthMm = 12.0m
        };
        var tireWithThreeRetreads = new VehicleTireAsset
        {
            TireCode = "LL-102",
            RetreadCycleCount = 3,
            CurrentTreadDepthMm = 12.0m
        };

        var allowedResult = policy.ValidateMountingEligibility(tireWithTwoRetreads, "EJE_TRACCION");
        var rejectedResult = policy.ValidateMountingEligibility(tireWithThreeRetreads, "EJE_TRACCION");

        allowedResult.IsAllowed.Should().BeTrue();
        rejectedResult.IsAllowed.Should().BeFalse();
        rejectedResult.Reason.Should().Contain("superando el límite máximo permitido de 2 para ejes de tracción");
    }

    [Fact]
    public void DefaultPolicy_TreadDepth_ShouldRejectUnderThreeMm()
    {
        var policy = new DefaultTireManagementPolicy();
        var wornTire = new VehicleTireAsset
        {
            TireCode = "LL-103",
            RetreadCycleCount = 0,
            CurrentTreadDepthMm = 2.8m
        };

        var (isAllowed, reason) = policy.ValidateMountingEligibility(wornTire, "EJE_REMOLQUE");

        isAllowed.Should().BeFalse();
        reason.Should().Contain("mínimo reglamentario (3.0 mm)");
    }

    [Fact]
    public void SpecializedPolicy_Ctpat_ShouldProhibitAllRetreadsOnDriveAxle()
    {
        var policy = new StrictProfileTireManagementPolicy();
        var tireWithOneRetread = new VehicleTireAsset
        {
            TireCode = "LL-201",
            RetreadCycleCount = 1,
            CurrentTreadDepthMm = 14.0m
        };

        var (isAllowed, reason) = policy.ValidateMountingEligibility(tireWithOneRetread, "EJE_TRACCION");

        isAllowed.Should().BeFalse();
        reason.Should().Contain("Para garantizar torque y frenado seguro en autopistas de exportación, se prohíbe el uso de neumáticos renovados en ejes de tracción");
    }

    [Fact]
    public void SpecializedPolicy_Ctpat_ShouldEnforceFourMmRetirementThreshold()
    {
        var policy = new StrictProfileTireManagementPolicy();
        var tire = new VehicleTireAsset
        {
            TireCode = "LL-202",
            RetreadCycleCount = 0,
            CurrentTreadDepthMm = 3.8m
        };

        var (isAllowed, reason) = policy.ValidateMountingEligibility(tire, "EJE_REMOLQUE");

        isAllowed.Should().BeFalse();
        reason.Should().Contain("inferior al límite de seguridad binacional (4.0 mm)");
    }

    [Fact]
    public void TpmsTelemetry_ShouldEvaluateRapidLeakAndCriticalPressures()
    {
        var policy = new DefaultTireManagementPolicy();

        var (status1, lock1) = policy.EvaluateTpmsTelemetry(pressurePsi: 95.0m, temperatureCelsius: 40.0m, rapidLeak: true);
        var (status2, lock2) = policy.EvaluateTpmsTelemetry(pressurePsi: 76.0m, temperatureCelsius: 42.0m, rapidLeak: false);
        var (status3, lock3) = policy.EvaluateTpmsTelemetry(pressurePsi: 102.0m, temperatureCelsius: 101.5m, rapidLeak: false);
        var (status4, lock4) = policy.EvaluateTpmsTelemetry(pressurePsi: 86.0m, temperatureCelsius: 45.0m, rapidLeak: false);
        var (status5, lock5) = policy.EvaluateTpmsTelemetry(pressurePsi: 105.0m, temperatureCelsius: 45.0m, rapidLeak: false);

        status1.Should().Be("FUGA_RAPIDA");
        lock1.Should().BeTrue();

        status2.Should().Be("BAJA_PRESION_CRITICA");
        lock2.Should().BeTrue();

        status3.Should().Be("SOBRECALENTAMIENTO");
        lock3.Should().BeTrue();

        status4.Should().Be("BAJA_PRESION_LEVE");
        lock4.Should().BeFalse();

        status5.Should().Be("NORMAL");
        lock5.Should().BeFalse();
    }

    #endregion

    #region Pruebas de FluentValidation

    [Fact]
    public void CreateTireAssetRequestValidator_ShouldFailOnEmptyCodeOrInvalidDepth()
    {
        var validator = new CreateTireAssetRequestValidator();
        var invalidRequest = new CreateTireAssetRequest(
            TireCode: "",
            DotSerialNumber: "",
            Brand: "",
            Model: "",
            SizeSpecification: "",
            RecommendedAxleType: "",
            PurchaseCost: -100m,
            PurchaseDateUtc: null,
            PurchaseInvoiceFolio: null,
            SupplierName: null,
            OriginalTreadDepthMm: 0m
        );

        var result = validator.Validate(invalidRequest);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TireCode");
        result.Errors.Should().Contain(e => e.PropertyName == "PurchaseCost");
        result.Errors.Should().Contain(e => e.PropertyName == "OriginalTreadDepthMm");
    }

    [Fact]
    public void MountTireRequestValidator_ShouldFailOnMissingPositionOrNegativeOdometer()
    {
        var validator = new MountTireRequestValidator();
        var invalidRequest = new MountTireRequest(
            TireAssetId: 0,
            UnitId: 0,
            UnitEconomicNumber: "",
            AxleNumber: 0,
            PositionCode: "",
            AxleType: "",
            MountOdometerKm: -5,
            MountedByTechnician: ""
        );

        var result = validator.Validate(invalidRequest);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TireAssetId");
        result.Errors.Should().Contain(e => e.PropertyName == "UnitId");
        result.Errors.Should().Contain(e => e.PropertyName == "PositionCode");
        result.Errors.Should().Contain(e => e.PropertyName == "MountOdometerKm");
    }

    [Fact]
    public void IngestTpmsTelemetryRequestValidator_ShouldValidateRanges()
    {
        var validator = new IngestTpmsTelemetryRequestValidator();
        var invalidRequest = new IngestTpmsTelemetryRequest(
            SensorMacAddress: "",
            UnitId: 0,
            UnitEconomicNumber: "",
            TireAssetId: null,
            PositionCode: "",
            CurrentPressurePsi: 250m,
            CurrentTemperatureCelsius: 200m,
            BatteryPercentage: 120,
            IsRapidLeakDetected: false
        );

        var result = validator.Validate(invalidRequest);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "SensorMacAddress");
        result.Errors.Should().Contain(e => e.PropertyName == "CurrentPressurePsi");
        result.Errors.Should().Contain(e => e.PropertyName == "CurrentTemperatureCelsius");
    }

    #endregion
}
