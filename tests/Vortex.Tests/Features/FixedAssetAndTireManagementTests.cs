using System;
using Vortex.Infrastructure.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class FixedAssetAndTireManagementTests
{
    private readonly DefaultFixedAssetAndTirePolicy _defaultPolicy = new();
    private readonly StrictProfileFixedAssetAndTirePolicy _specializedPolicy = new();

    [Theory]
    [InlineData("TRACTOCAMION", 25.0)]
    [InlineData("REMOLQUE", 10.0)]
    [InlineData("DOLLY", 10.0)]
    [InlineData("VEHICULO_UTILITARIO", 20.0)]
    [InlineData("EQUIPO_COMPUTO", 30.0)]
    [InlineData("MAQUINARIA_TALLER", 10.0)]
    [InlineData("MOBILIARIO", 10.0)]
    public void DefaultPolicy_Calculates_LISR_Art34_Rates_Correctly(string assetType, decimal expectedRate)
    {
        var rate = _defaultPolicy.GetAnnualDepreciationRate(assetType);
        rate.Should().Be(expectedRate);
    }

    [Fact]
    public void DefaultPolicy_Calculates_Monthly_Depreciation_And_Book_Value()
    {
        var moi = 2400000.0m;
        var residual = 240000.0m;
        var accumulated = 0.0m;

        var result = _defaultPolicy.CalculateMonthlyDepreciation(moi, residual, accumulated, "TRACTOCAMION");

        result.AnnualRatePercentage.Should().Be(25.0m);
        result.MonthlyDepreciationAmount.Should().Be(45000.0m);
        result.NewAccumulatedDepreciation.Should().Be(45000.0m);
        result.NewCurrentBookValue.Should().Be(2355000.0m);
        result.IsFullyDepreciated.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_Vortex_Applies_Accelerated_Depreciation_For_CTPAT_Equipment()
    {
        var ctpatRate = _specializedPolicy.GetAnnualDepreciationRate("EQUIPO_SEGURIDAD_VTXSEC");
        ctpatRate.Should().Be(33.33m);

        var utilitarioRate = _specializedPolicy.GetAnnualDepreciationRate("VEHICULO_UTILITARIO");
        utilitarioRate.Should().Be(25.00m);
    }

    [Fact]
    public void TireSafety_DefaultPolicy_Evaluates_Normal_Alert_And_Critical_Thresholds()
    {
        var normalEval = _defaultPolicy.EvaluateTireSafety(14.0m, "TRACCION_1_IZQ_EXT", 0, false);
        normalEval.IsOperable.Should().BeTrue();
        normalEval.SafetyStatus.Should().Be("APTO_CIRCULACION");

        var alertEval = _defaultPolicy.EvaluateTireSafety(3.8m, "TRACCION_1_IZQ_EXT", 0, false);
        alertEval.IsOperable.Should().BeTrue();
        alertEval.RequiresImmediateAction.Should().BeFalse();
        alertEval.SafetyStatus.Should().Be("ALERTA_ROTACION_PREVENTIVA");

        var criticalEval = _defaultPolicy.EvaluateTireSafety(2.6m, "TRACCION_1_IZQ_EXT", 0, false);
        criticalEval.IsOperable.Should().BeFalse();
        criticalEval.RequiresImmediateAction.Should().BeTrue();
        criticalEval.SafetyStatus.Should().Be("RETIRO_OBLIGATORIO_DESGASTE");
    }

    [Fact]
    public void TireSafety_SpecializedPolicy_Enforces_Strict_4mm_CTPAT_Minimum()
    {
        var eval = _specializedPolicy.EvaluateTireSafety(3.8m, "TRACCION_1_IZQ_EXT", 0, false);
        eval.IsOperable.Should().BeFalse();
        eval.RequiresImmediateAction.Should().BeTrue();
        eval.SafetyStatus.Should().Be("RETIRO_OBLIGATORIO_DESGASTE");

        var alertEval = _specializedPolicy.EvaluateTireSafety(5.0m, "TRACCION_1_IZQ_EXT", 0, false);
        alertEval.IsOperable.Should().BeTrue();
        alertEval.SafetyStatus.Should().Be("ALERTA_ROTACION_PREVENTIVA");
    }

    [Fact]
    public void TireMounting_Prohibits_Retread_On_Steer_Axle_In_Both_Policies()
    {
        var defaultRes = _defaultPolicy.ValidateTireMounting("DIRECCIONAL_IZQ", true, 1, "RENOVADA");
        defaultRes.IsAllowed.Should().BeFalse();
        defaultRes.AuthorizedAxleType.Should().Be("NO_AUTORIZADO");

        var specializedRes = _specializedPolicy.ValidateTireMounting("DIRECCIONAL_DER", true, 0, "RENOVADA");
        specializedRes.IsAllowed.Should().BeFalse();
        specializedRes.AuthorizedAxleType.Should().Be("NO_AUTORIZADO");
    }

    [Fact]
    public void TireMounting_SpecializedPolicy_Prohibits_Retread_On_Drive_Axles()
    {
        var driveRes = _specializedPolicy.ValidateTireMounting("TRACCION_1_IZQ_EXT", false, 1, "RENOVADA");
        driveRes.IsAllowed.Should().BeFalse();
        driveRes.Reason.Should().Contain("tracción");

        var defaultDriveRes = _defaultPolicy.ValidateTireMounting("TRACCION_1_IZQ_EXT", false, 1, "RENOVADA");
        defaultDriveRes.IsAllowed.Should().BeTrue();
    }

    [Fact]
    public void InsurancePolicy_Evaluates_Validity_Alert_And_Expiration()
    {
        var now = DateTime.UtcNow;

        var normal = _defaultPolicy.EvaluateInsurancePolicyValidity(now.AddDays(120), now);
        normal.IsValid.Should().BeTrue();
        normal.NeedsRenewalAlert.Should().BeFalse();
        normal.AlertLevel.Should().Be("VIGENTE_OPTIMO");

        var alert = _defaultPolicy.EvaluateInsurancePolicyValidity(now.AddDays(20), now);
        alert.IsValid.Should().BeTrue();
        alert.NeedsRenewalAlert.Should().BeTrue();
        alert.AlertLevel.Should().Be("ALERTA_POR_VENCER");

        var expired = _defaultPolicy.EvaluateInsurancePolicyValidity(now.AddDays(-2), now);
        expired.IsValid.Should().BeFalse();
        expired.NeedsRenewalAlert.Should().BeTrue();
        expired.AlertLevel.Should().Be("VENCIDO_CRITICO");
    }

    [Fact]
    public void SpecializedInsurancePolicy_Enforces_45Day_Alert_And_Blocks_Under_15Days()
    {
        var now = DateTime.UtcNow;

        var alert = _specializedPolicy.EvaluateInsurancePolicyValidity(now.AddDays(35), now);
        alert.NeedsRenewalAlert.Should().BeTrue();
        alert.AlertLevel.Should().Be("ALERTA_POR_VENCER");

        var critical = _specializedPolicy.EvaluateInsurancePolicyValidity(now.AddDays(10), now);
        critical.IsValid.Should().BeFalse();
        critical.AlertLevel.Should().Be("VENCIDO_CRITICO");
    }
}
