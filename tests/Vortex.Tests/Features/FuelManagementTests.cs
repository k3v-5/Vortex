using System;
using FluentAssertions;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class FuelManagementTests
{
    private readonly DefaultFuelManagementPolicy _defaultPolicy = new();
    private readonly StrictProfileFuelManagementPolicy _specializedPolicy = new();

    #region 1. Pruebas Unitarias de Políticas de Dominio (Default vs Specialized)

    [Fact]
    public void DefaultPolicy_EvaluatesRefillWithinTolerance_ReturnsConfirmedInventory()
    {
        var (status, reason, percent) = _defaultPolicy.EvaluateRefillDiscrepancy(20000m, 19940m);

        status.Should().Be("CONFIRMADO_INVENTARIO");
        percent.Should().Be(-0.3m);
        reason.Should().Contain("dentro de la tolerancia de merma permitida");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesRefillExceedingTolerance_ReturnsObservadoFaltante()
    {
        var (status, reason, percent) = _defaultPolicy.EvaluateRefillDiscrepancy(20000m, 19800m);

        status.Should().Be("OBSERVADO_FALTANTE");
        percent.Should().Be(-1.0m);
        reason.Should().Contain("Requiere nota de crédito");
    }

    [Fact]
    public void SpecializedPolicy_EvaluatesRefillStrictTolerance_RejectsSmallDiscrepancies()
    {
        var (status, reason, percent) = _specializedPolicy.EvaluateRefillDiscrepancy(20000m, 19950m);

        status.Should().Be("OBSERVADO_FALTANTE");
        percent.Should().Be(-0.25m);
        reason.Should().Contain("Bloqueo de pago de factura");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesWaterContamination_WarnsAndLocksAtThresholds()
    {
        var (optBlocked, optAlert) = _defaultPolicy.EvaluateWaterContamination(10.0m);
        optBlocked.Should().BeFalse();
        optAlert.Should().Contain("conforme");

        var (warnBlocked, warnAlert) = _defaultPolicy.EvaluateWaterContamination(18.5m);
        warnBlocked.Should().BeFalse();
        warnAlert.Should().Contain("Alerta preventiva de condensación");

        var (critBlocked, critAlert) = _defaultPolicy.EvaluateWaterContamination(26.0m);
        critBlocked.Should().BeTrue();
        critAlert.Should().Contain("Nivel crítico de agua en fondo");
    }

    [Fact]
    public void SpecializedPolicy_EvaluatesWaterContamination_LocksImmediatelyAt3mm()
    {
        var (critBlocked, critAlert) = _specializedPolicy.EvaluateWaterContamination(3.5m);
        critBlocked.Should().BeTrue();
        critAlert.Should().Contain("Bloqueo INMEDIATO");
        critAlert.Should().Contain("Euro VI");

        var (optBlocked, optAlert) = _specializedPolicy.EvaluateWaterContamination(0.5m);
        optBlocked.Should().BeFalse();
        optAlert.Should().Contain("libre de agua");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesFuelEfficiency_IdentifiesNormalAndAlert()
    {
        var (status, notes) = _defaultPolicy.EvaluateFuelEfficiency(2.50m, 2.50m, 10m);
        status.Should().Be("NORMAL");
        notes.Should().Contain("dentro de parámetros");

        var (statusLow, notesLow) = _defaultPolicy.EvaluateFuelEfficiency(1.85m, 2.50m, 10m);
        statusLow.Should().Be("BAJO_RENDIMIENTO_ALERTA");
        notesLow.Should().Contain("inferior al mínimo tolerado");
    }

    [Fact]
    public void SpecializedPolicy_DetectsTelemetryEcmDiscrepancy_Over25Km()
    {
        var (status, notes) = _specializedPolicy.EvaluateFuelEfficiency(2.90m, 2.80m, 30.0m);
        status.Should().Be("BAJO_RENDIMIENTO_ALERTA");
        notes.Should().Contain("Discrepancia telemática");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesVoucherTolerance_AllowsUpTo3Percent()
    {
        var (status, notes) = _defaultPolicy.EvaluateRouteVoucherConfirmation(500m, 510m, 12500m, 12750m);
        status.Should().Be("DESPACHADO_CONFIRMADO");
        notes.Should().Contain("dentro de la tolerancia de ±3.0%");
    }

    [Fact]
    public void SpecializedPolicy_EvaluatesVoucherTolerance_RejectsExcess()
    {
        var (status, notes) = _specializedPolicy.EvaluateRouteVoucherConfirmation(500m, 505m, 12500m, 12625m);
        status.Should().Be("DESPACHADO_CONFIRMADO");
        notes.Should().Contain("Despacho excedió los litros autorizados");
    }

    [Fact]
    public void DefaultPolicy_EvaluatesInvoiceReconciliation_Allows50CentsDifference()
    {
        var (status, notes) = _defaultPolicy.EvaluateInvoiceReconciliation(10000m, 10000.35m);
        status.Should().Be("CONCILIADO_EXACTO");
        notes.Should().Contain("dentro de tolerancia ($0.50 MXN)");
    }

    [Fact]
    public void SpecializedPolicy_EvaluatesInvoiceReconciliation_RequiresExactCentMatch()
    {
        var (status, notes) = _specializedPolicy.EvaluateInvoiceReconciliation(10000m, 10000.10m);
        status.Should().Be("EN_DISPUTA_PROVEEDOR");
        notes.Should().Contain("Cero Tolerancia");
    }

    #endregion
}
