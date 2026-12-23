using System;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class BankReconciliationPolicyTests
{
    private readonly DefaultBankReconciliationPolicy _defaultPolicy = new();
    private readonly StrictProfileBankReconciliationPolicy _specializedPolicy = new();

    [Fact]
    public void DefaultPolicy_ExactReferenceMatch_ReturnsHighConfidenceAutoMatch()
    {
        var eval = _defaultPolicy.EvaluateMovementMatch(
            statementAmount: 50000.0m,
            bookAmount: 50000.0m,
            statementValueDate: DateTime.UtcNow,
            bookDate: DateTime.UtcNow,
            statementReference: "SPEI-BBVA-12345",
            bookReference: "SPEI-BBVA-12345",
            speiTrackingKey: "SPEI-BBVA-12345"
        );

        eval.IsMatch.Should().BeTrue();
        eval.ConfidenceScore.Should().Be(1.0);
        eval.MatchType.Should().Be("AUTOMATICO_EXACTO_REFERENCIA");
        eval.VarianceAmount.Should().Be(0.0m);
    }

    [Fact]
    public void DefaultPolicy_WindowAndCentTolerance_AllowsAutoMatch()
    {
        var baseDate = DateTime.UtcNow;
        var eval = _defaultPolicy.EvaluateMovementMatch(
            statementAmount: 25000.03m,
            bookAmount: 25000.00m,
            statementValueDate: baseDate.AddDays(2),
            bookDate: baseDate,
            statementReference: "REF-9988",
            bookReference: "OTRA-REF",
            speiTrackingKey: ""
        );

        eval.IsMatch.Should().BeTrue();
        eval.ConfidenceScore.Should().Be(0.85);
        eval.MatchType.Should().Be("AUTOMATICO_MONTO_VENTANA_DIAS");
        eval.VarianceAmount.Should().Be(0.03m);
    }

    [Fact]
    public void DefaultPolicy_ExceedingTolerance_RejectsAutoMatch()
    {
        var baseDate = DateTime.UtcNow;
        var eval = _defaultPolicy.EvaluateMovementMatch(
            statementAmount: 25000.20m,
            bookAmount: 25000.00m,
            statementValueDate: baseDate,
            bookDate: baseDate,
            statementReference: "REF-9988",
            bookReference: "REF-OTRA",
            speiTrackingKey: ""
        );

        eval.IsMatch.Should().BeFalse();
        eval.ConfidenceScore.Should().Be(0.0);
        eval.MatchType.Should().Be("SIN_COINCIDENCIA");
    }

    [Fact]
    public void DefaultPolicy_ClosingWithSmallDifference_AllowsClosingWithAdjustmentEntry()
    {
        var readiness = _defaultPolicy.EvaluateReconciliationCloseReadiness(
            differenceAmount: 45.0m,
            pendingItemsCount: 0
        );

        readiness.CanClose.Should().BeTrue();
        readiness.NeedsAdjustmentEntry.Should().BeTrue();
        readiness.Status.Should().Be("APROBADO_CIERRE");
    }

    [Fact]
    public void DefaultPolicy_ClosingWithExcessiveDifference_BlocksClosing()
    {
        var readiness = _defaultPolicy.EvaluateReconciliationCloseReadiness(
            differenceAmount: 500.0m,
            pendingItemsCount: 0
        );

        readiness.CanClose.Should().BeFalse();
        readiness.NeedsAdjustmentEntry.Should().BeFalse();
        readiness.Status.Should().Be("RECHAZADO_DIFERENCIA_EXCESIVA");
        readiness.Message.Should().Contain("excede el umbral máximo");
    }

    [Fact]
    public void DefaultPolicy_CashFlowLiquidityStatus_CalculatesCorrectly()
    {
        var opt = _defaultPolicy.EvaluateCashFlowLiquidityStatus(500000m, 350000m, 100000m);
        opt.LiquidityStatus.Should().Be("OPTIMO");
        opt.IsSufficient.Should().BeTrue();

        var alr = _defaultPolicy.EvaluateCashFlowLiquidityStatus(200000m, 200000m, 100000m);
        alr.LiquidityStatus.Should().Be("ALERTA_RESERVA_MINIMA");
        alr.IsSufficient.Should().BeFalse();

        var def = _defaultPolicy.EvaluateCashFlowLiquidityStatus(50000m, 50000m, 150000m);
        def.LiquidityStatus.Should().Be("DEFICIT_CRITICO");
        def.IsSufficient.Should().BeFalse();
    }

    [Fact]
    public void SpecializedPolicy_ExactSpeiAndZeroTolerance_AllowsAutoMatch()
    {
        var baseDate = DateTime.UtcNow;
        var eval = _specializedPolicy.EvaluateMovementMatch(
            statementAmount: 180000.0m,
            bookAmount: 180000.0m,
            statementValueDate: baseDate,
            bookDate: baseDate,
            statementReference: "SPEI-BANORTE-882200",
            bookReference: "SPEI-BANORTE-882200",
            speiTrackingKey: "SPEI-BANORTE-882200"
        );

        eval.IsMatch.Should().BeTrue();
        eval.ConfidenceScore.Should().Be(1.0);
        eval.VarianceAmount.Should().Be(0.0m);
        eval.MatchType.Should().Be("AUTOMATICO_EXACTO_REFERENCIA");
    }

    [Fact]
    public void SpecializedPolicy_EvenSmallestCentDifference_RejectsAutoMatch()
    {
        var baseDate = DateTime.UtcNow;
        var eval = _specializedPolicy.EvaluateMovementMatch(
            statementAmount: 180000.01m,
            bookAmount: 180000.00m,
            statementValueDate: baseDate,
            bookDate: baseDate,
            statementReference: "SPEI-BANORTE-882201",
            bookReference: "SPEI-BANORTE-882201",
            speiTrackingKey: "SPEI-BANORTE-882201"
        );

        eval.IsMatch.Should().BeFalse();
        eval.ConfidenceScore.Should().Be(0.0);
        eval.Reason.Should().Contain("Se prohíbe auto-conciliación con varianza");
    }

    [Fact]
    public void SpecializedPolicy_DateDiscrepancyExceedingOneDay_RejectsAutoMatch()
    {
        var baseDate = DateTime.UtcNow;
        var eval = _specializedPolicy.EvaluateMovementMatch(
            statementAmount: 180000.0m,
            bookAmount: 180000.0m,
            statementValueDate: baseDate.AddDays(3),
            bookDate: baseDate,
            statementReference: "SPEI-BANORTE-882200",
            bookReference: "SPEI-BANORTE-882200",
            speiTrackingKey: "SPEI-BANORTE-882200"
        );

        eval.IsMatch.Should().BeFalse();
        eval.ConfidenceScore.Should().Be(0.0);
        eval.Reason.Should().Contain("Desfase de fechas");
    }

    [Fact]
    public void SpecializedPolicy_ClosingWithZeroDifference_AllowsClosing()
    {
        var readiness = _specializedPolicy.EvaluateReconciliationCloseReadiness(
            differenceAmount: 0.0m,
            pendingItemsCount: 0
        );

        readiness.CanClose.Should().BeTrue();
        readiness.NeedsAdjustmentEntry.Should().BeFalse();
        readiness.Status.Should().Be("APROBADO_CIERRE");
    }

    [Fact]
    public void SpecializedPolicy_ClosingWithCentDifference_BlocksClosingStrictly()
    {
        var readiness = _specializedPolicy.EvaluateReconciliationCloseReadiness(
            differenceAmount: 0.05m,
            pendingItemsCount: 0
        );

        readiness.CanClose.Should().BeFalse();
        readiness.Status.Should().Be("RECHAZADO_DIFERENCIA_EXCESIVA");
        readiness.Message.Should().Contain("Tolerancia 0%");
    }

    [Fact]
    public void SpecializedPolicy_CashFlowLiquidityStatus_CalculatesStrategicBuffers()
    {
        var opt = _specializedPolicy.EvaluateCashFlowLiquidityStatus(1500000m, 800000m, 300000m);
        opt.LiquidityStatus.Should().Be("OPTIMO");
        opt.IsSufficient.Should().BeTrue();

        var alr = _specializedPolicy.EvaluateCashFlowLiquidityStatus(800000m, 600000m, 200000m);
        alr.LiquidityStatus.Should().Be("ALERTA_RESERVA_MINIMA");
        alr.IsSufficient.Should().BeFalse();

        var def = _specializedPolicy.EvaluateCashFlowLiquidityStatus(200000m, 100000m, 350000m);
        def.LiquidityStatus.Should().Be("DEFICIT_CRITICO");
        def.IsSufficient.Should().BeFalse();
    }
}
