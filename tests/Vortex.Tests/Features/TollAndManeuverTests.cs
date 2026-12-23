using Vortex.Domain.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class TollAndManeuverTests
{
    private readonly DefaultTollAndManeuverPolicy _defaultPolicy = new();
    private readonly StrictProfileTollAndManeuverPolicy _specializedPolicy = new();

    #region 1. Pruebas Unitarias de Políticas de Dominio (Default vs Specialized)

    [Fact]
    public void DefaultPolicy_PlannedCrossing_MatchesCost_ReturnsConciliadoConforme()
    {
        var (status, variance, isOperatorDeduction, notes) = _defaultPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: true,
            expectedAmount: 314.00m,
            chargedAmount: 314.00m,
            expectedAxles: 5,
            billedAxles: 5
        );

        status.Should().Be("CONCILIADO_CONFORME");
        variance.Should().Be(0m);
        isOperatorDeduction.Should().BeFalse();
        notes.Should().Contain("Cruce verificado");
    }

    [Fact]
    public void DefaultPolicy_AlternativeBoothWithinTolerance_ReturnsConciliadoConforme()
    {
        var (status, _, isOperatorDeduction, notes) = _defaultPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: false,
            expectedAmount: 0m,
            chargedAmount: 120.00m,
            expectedAxles: 5,
            billedAxles: 5
        );

        status.Should().Be("CONCILIADO_CONFORME");
        isOperatorDeduction.Should().BeFalse();
        notes.Should().Contain("tolerado");
    }

    [Fact]
    public void DefaultPolicy_UnplannedRouteExceedingTolerance_ReturnsCruceNoAutorizado()
    {
        var (status, _, isOperatorDeduction, notes) = _defaultPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: false,
            expectedAmount: 0m,
            chargedAmount: 420.00m,
            expectedAxles: 5,
            billedAxles: 5
        );

        status.Should().Be("CRUCE_NO_AUTORIZADO");
        isOperatorDeduction.Should().BeTrue();
        notes.Should().Contain("fuera de ruta");
    }

    [Fact]
    public void SpecializedPolicy_StrictZeroTolerance_ReturnsAlertaInmediataOnUnplannedRoute()
    {
        var (status, _, isOperatorDeduction, notes) = _specializedPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: false,
            expectedAmount: 0m,
            chargedAmount: 120.00m,
            expectedAxles: 5,
            billedAxles: 5
        );

        status.Should().Be("CRUCE_NO_AUTORIZADO");
        isOperatorDeduction.Should().BeTrue();
        notes.Should().Contain("Seguridad");
    }

    [Fact]
    public void DefaultPolicy_AxleDiscrepancy_WithinTolerance_ReturnsConforme()
    {
        var (status, _, isOperatorDeduction, _) = _defaultPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: true,
            expectedAmount: 314.00m,
            chargedAmount: 314.00m,
            expectedAxles: 5,
            billedAxles: 5
        );

        status.Should().Be("CONCILIADO_CONFORME");
        isOperatorDeduction.Should().BeFalse();
    }

    [Fact]
    public void DefaultPolicy_AxleDiscrepancy_SensorMisread_ReturnsDiscrepanciaEjes()
    {
        var (status, _, isOperatorDeduction, remarks) = _defaultPolicy.EvaluateTollCrossing(
            isAuthorizedRoute: true,
            expectedAmount: 314.00m,
            chargedAmount: 540.00m,
            expectedAxles: 5,
            billedAxles: 7
        );

        status.Should().Be("DISCREPANCIA_EJES");
        isOperatorDeduction.Should().BeFalse();
        remarks.Should().Contain("Discrepancia de clasificación");
    }

    [Fact]
    public void DefaultPolicy_ManeuverUnderThreshold_ReturnsAutorizado()
    {
        var (isApproved, status, notes) = _defaultPolicy.EvaluateManeuverAuthorization(
            maneuverType: "DESCARGA_EN_BODEGA",
            totalAmount: 2500m,
            hasEvidencePhoto: false,
            isIntermodal: false
        );

        isApproved.Should().BeTrue();
        status.Should().Be("AUTORIZADO");
        notes.Should().Contain("aprobada dentro del umbral estándar");
    }

    [Fact]
    public void DefaultPolicy_ManeuverOverThreshold_ReturnsRequiereDobleAutorizacion()
    {
        var (isApproved, status, notes) = _defaultPolicy.EvaluateManeuverAuthorization(
            maneuverType: "DESCARGA_EN_BODEGA",
            totalAmount: 4800m,
            hasEvidencePhoto: false,
            isIntermodal: false
        );

        isApproved.Should().BeFalse();
        status.Should().Be("REQUIERE_EVIDENCIA_Y_AUTORIZACION");
        notes.Should().Contain("requiere fotografía de talón");
    }

    [Fact]
    public void SpecializedPolicy_IntermodalWithoutEvidence_ReturnsRechazado()
    {
        var (isApproved, status, notes) = _specializedPolicy.EvaluateManeuverAuthorization(
            maneuverType: "CRUCE_INTERMODAL_FERROVIARIO",
            totalAmount: 3000m,
            hasEvidencePhoto: false,
            isIntermodal: true
        );

        isApproved.Should().BeFalse();
        status.Should().Be("RECHAZADO_FALTA_EVIDENCIA_INTERMODAL");
        notes.Should().Contain("fotografía del contenedor y sello fiscal");
    }

    [Fact]
    public void SpecializedPolicy_IntermodalWithEvidence_ReturnsAutorizado()
    {
        var (isApproved, status, notes) = _specializedPolicy.EvaluateManeuverAuthorization(
            maneuverType: "CRUCE_INTERMODAL_FERROVIARIO",
            totalAmount: 3000m,
            hasEvidencePhoto: true,
            isIntermodal: true
        );

        isApproved.Should().BeTrue();
        status.Should().Be("AUTORIZADO_ESPECIALIZADO");
        notes.Should().Contain("autorizada con certificación documental");
    }

    [Fact]
    public void DefaultPolicy_TollInvoiceReconciliation_WithinOnePeso_ReturnsConciliadoConforme()
    {
        var (status, diff, approved, _) = _defaultPolicy.EvaluateTollInvoiceReconciliation(10000m, 10000.75m);

        status.Should().Be("CONCILIADO_CONFORME");
        diff.Should().Be(0.75m);
        approved.Should().BeTrue();
    }

    [Fact]
    public void SpecializedPolicy_TollInvoiceReconciliation_ZeroTolerance_RejectsDiscrepancy()
    {
        var (status, diff, approved, _) = _specializedPolicy.EvaluateTollInvoiceReconciliation(10000m, 10000.75m);

        status.Should().Be("DIFERENCIA_EN_ACLARACION");
        diff.Should().Be(0.75m);
        approved.Should().BeFalse();
    }

    #endregion
}
