using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class ReeferColdChainTests
{
    private readonly DefaultReeferColdChainPolicy _defaultPolicy = new();
    private readonly StrictProfileReeferColdChainPolicy _specializedPolicy = new();

    [Fact]
    public void ColdChainPolicy_DefaultVsSpecialized_EnforcesAppropriateTolerances()
    {
        _defaultPolicy.GetAllowedTemperatureToleranceMargin("CARNE_CONGELADA").Should().Be(2.5m);
        _defaultPolicy.GetAllowedTemperatureToleranceMargin("FARMACEUTICO_VACUNAS").Should().Be(1.5m);
        _defaultPolicy.IsCycleSentryStartStopAllowed("CARNE_CONGELADA").Should().BeFalse();
        _defaultPolicy.RequiresInviolablePreCoolingCertificate().Should().BeFalse();
        _defaultPolicy.GetFuelOverconsumptionToleranceBufferPercent().Should().Be(10.0m);
        _defaultPolicy.GetStandardReeferFuelConsumptionRatePerHour().Should().Be(2.5m);

        _specializedPolicy.GetAllowedTemperatureToleranceMargin("FARMACEUTICO_VACUNAS").Should().Be(0.5m);
        _specializedPolicy.RequiresInviolablePreCoolingCertificate().Should().BeTrue();
        _specializedPolicy.GetFuelOverconsumptionToleranceBufferPercent().Should().Be(0.0m);
        _specializedPolicy.GetMaxToleratedExcursionMinutesBeforeAlarm("FARMACEUTICO_VACUNAS").Should().Be(5);
        _specializedPolicy.IsCycleSentryStartStopAllowed("FRUTAS_VERDURAS").Should().BeFalse();
    }

    [Fact]
    public void ReeferUnitAssetValidator_RejectsEmptyCodeAndNegativeTank()
    {
        var validator = new CreateReeferUnitAssetValidator();
        var invalidDto = new CreateReeferUnitAssetDto(
            EquipmentCode: "",
            SerialNumber: "",
            Brand: "",
            Model: "Model-X",
            ModelYear: 1980,
            RefrigerantType: "R-UNKNOWN",
            SupportedZonesCount: 0,
            EngineHoursAccumulated: -5m,
            AssignedTrailerEconomicNumber: "R-10",
            AuxiliaryTankCapacityLiters: -50m,
            TelematicsModemImei: "",
            Notes: ""
        );

        var result = validator.Validate(invalidDto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EquipmentCode");
        result.Errors.Should().Contain(e => e.PropertyName == "Brand");
        result.Errors.Should().Contain(e => e.PropertyName == "AuxiliaryTankCapacityLiters");
    }

    [Fact]
    public void ColdChainTripOrderValidator_RejectsInvalidTemperatureRange()
    {
        var validator = new CreateColdChainTripOrderValidator();
        var invalidDto = new CreateColdChainTripOrderDto(
            AssignmentOrderId: 100,
            AssignmentOrderFolio: "ORD-100",
            ReeferUnitAssetId: 1,
            UnitEconomicNumber: "T-10",
            TrailerEconomicNumber: "R-20",
            OperatorName: "Juan Perez",
            CargoType: "CARNE_CONGELADA",
            TemperatureZone: "CONGELADO",
            TargetSetPointCelsius: -18.0m,
            MinAllowedTemperatureCelsius: -10.0m,
            MaxAllowedTemperatureCelsius: -20.0m,
            RequiredReeferMode: "CONTINUO",
            CargoLoadingTemperatureCelsius: -18.0m,
            QualityObservationNotes: ""
        );

        var result = validator.Validate(invalidDto);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "MinAllowedTemperatureCelsius");
        result.Errors.Should().Contain(e => e.PropertyName == "MaxAllowedTemperatureCelsius");
    }
}
