using System;
using Vortex.Infrastructure.Policies;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Features;

public class AccountsPayablePolicyTests
{
    private readonly DefaultAccountsPayablePolicy _defaultPolicy = new();
    private readonly StrictProfileAccountsPayablePolicy _specializedPolicy = new();

    [Fact]
    public void CalculateTaxWithholdings_FreightService_Applies4PercentVatRetention()
    {
        var subtotal = 100_000.0m;

        var result = _defaultPolicy.CalculateTaxWithholdings(subtotal, isFreightService: true, isResicoVendor: false);

        result.Subtotal.Should().Be(100_000.0m);
        result.VatAmount.Should().Be(16_000.0m);
        result.VatRetentionRate.Should().Be(0.04m);
        result.VatRetentionAmount.Should().Be(4_000.0m);
        result.IncomeTaxRetentionRate.Should().Be(0.0m);
        result.IncomeTaxRetentionAmount.Should().Be(0.0m);
        result.TotalAmount.Should().Be(112_000.0m);
        result.LegalBasis.Should().Contain("Art. 1-A Fracc. II Inciso c LIVA");
    }

    [Fact]
    public void CalculateTaxWithholdings_ResicoVendor_Applies1Point25PercentIsrRetention()
    {
        var subtotal = 50_000.0m;

        var result = _defaultPolicy.CalculateTaxWithholdings(subtotal, isFreightService: false, isResicoVendor: true);

        result.Subtotal.Should().Be(50_000.0m);
        result.VatAmount.Should().Be(8_000.0m);
        result.VatRetentionAmount.Should().Be(0.0m);
        result.IncomeTaxRetentionRate.Should().Be(0.0125m);
        result.IncomeTaxRetentionAmount.Should().Be(625.0m);
        result.TotalAmount.Should().Be(57_375.0m);
        result.LegalBasis.Should().Contain("Art. 113-J LISR");
    }

    [Fact]
    public void CalculateTaxWithholdings_FreightAndResicoCombined_AppliesBothWithholdings()
    {
        var subtotal = 20_000.0m;

        var result = _defaultPolicy.CalculateTaxWithholdings(subtotal, isFreightService: true, isResicoVendor: true);

        result.VatAmount.Should().Be(3_200.0m);
        result.VatRetentionAmount.Should().Be(800.0m);
        result.IncomeTaxRetentionAmount.Should().Be(250.0m);
        result.TotalAmount.Should().Be(22_150.0m);
    }

    [Fact]
    public void CalculateTaxWithholdings_StandardExpense_NoWithholdings()
    {
        var subtotal = 10_000.0m;

        var result = _defaultPolicy.CalculateTaxWithholdings(subtotal, isFreightService: false, isResicoVendor: false);

        result.VatAmount.Should().Be(1_600.0m);
        result.VatRetentionAmount.Should().Be(0.0m);
        result.IncomeTaxRetentionAmount.Should().Be(0.0m);
        result.TotalAmount.Should().Be(11_600.0m);
    }

    [Fact]
    public void ValidateThreeWayMatching_DefaultPolicy_ExactMatch_IsConforme()
    {
        var result = _defaultPolicy.ValidateThreeWayMatching(
            invoiceTotal: 10_000.0m,
            purchaseOrderTotal: 10_000.0m,
            receivedQuantity: 50.0m,
            billedQuantity: 50.0m);

        result.IsMatched.Should().BeTrue();
        result.Status.Should().Be("CONFORME");
        result.VariancePercent.Should().Be(0m);
    }

    [Fact]
    public void ValidateThreeWayMatching_DefaultPolicy_Within3Percent_IsAcceptable()
    {
        var result = _defaultPolicy.ValidateThreeWayMatching(
            invoiceTotal: 10_250.0m,
            purchaseOrderTotal: 10_000.0m,
            receivedQuantity: 10.0m,
            billedQuantity: 10.0m);

        result.IsMatched.Should().BeTrue();
        result.Status.Should().Be("VARIACION_ACEPTABLE");
        result.VariancePercent.Should().Be(2.5m);
    }

    [Fact]
    public void ValidateThreeWayMatching_DefaultPolicy_Above3Percent_IsRejectedOverprice()
    {
        var result = _defaultPolicy.ValidateThreeWayMatching(
            invoiceTotal: 10_400.0m,
            purchaseOrderTotal: 10_000.0m,
            receivedQuantity: 10.0m,
            billedQuantity: 10.0m);

        result.IsMatched.Should().BeFalse();
        result.Status.Should().Be("RECHAZADO_SOBREPRECIO");
    }

    [Fact]
    public void ValidateThreeWayMatching_BilledQuantityExceedsReceived_IsRejected()
    {
        var result = _defaultPolicy.ValidateThreeWayMatching(
            invoiceTotal: 12_000.0m,
            purchaseOrderTotal: 10_000.0m,
            receivedQuantity: 10.0m,
            billedQuantity: 12.0m);

        result.IsMatched.Should().BeFalse();
        result.Status.Should().Be("RECHAZADO_CANTIDAD_EXCEDIDA");
    }

    [Fact]
    public void ValidateThreeWayMatching_SpecializedPolicy_ZeroTolerance_RejectsSmallVariance()
    {
        var result = _specializedPolicy.ValidateThreeWayMatching(
            invoiceTotal: 10_050.0m,
            purchaseOrderTotal: 10_000.0m,
            receivedQuantity: 10.0m,
            billedQuantity: 10.0m);

        result.IsMatched.Should().BeFalse();
        result.Status.Should().Be("RECHAZADO_SOBREPRECIO");
        result.Message.Should().Contain("Seguridad Nivel 4");
    }

    [Fact]
    public void CalculateVendorPaymentDueDate_DefaultPolicy_RoundsToNextFriday()
    {
        var issueDate = new DateTime(2026, 3, 2);

        var dueDate = _defaultPolicy.CalculateVendorPaymentDueDate(issueDate, creditDays: 30);

        dueDate.DayOfWeek.Should().Be(DayOfWeek.Friday);
        dueDate.Should().Be(new DateTime(2026, 4, 3));
    }

    [Fact]
    public void CalculateVendorPaymentDueDate_SpecializedPolicy_SchedulesFortnightly()
    {
        var issueDate = new DateTime(2026, 3, 1);

        var dueDate = _specializedPolicy.CalculateVendorPaymentDueDate(issueDate, creditDays: 45);

        dueDate.Day.Should().Be(15);
    }

    [Fact]
    public void ValidateVendorComplianceStatus_DefaultPolicy_AllowsPaymentWith3Complements()
    {
        var result = _defaultPolicy.ValidateVendorComplianceStatus("TPS850612AB3", hasPositiveSatOpinion32D: true, pendingComplementsCount: 2);

        result.IsApprovedForPayment.Should().BeTrue();
        result.Status.Should().Be("APROBADO_PAGO");
    }

    [Fact]
    public void ValidateVendorComplianceStatus_DefaultPolicy_BlocksIfMoreThan3Complements()
    {
        var result = _defaultPolicy.ValidateVendorComplianceStatus("TPS850612AB3", hasPositiveSatOpinion32D: true, pendingComplementsCount: 4);

        result.IsApprovedForPayment.Should().BeFalse();
        result.Status.Should().Be("BLOQUEO_COMPLEMENTOS_PENDIENTES");
    }

    [Fact]
    public void ValidateVendorComplianceStatus_SpecializedPolicy_ZeroToleranceToPendingComplements()
    {
        var result = _specializedPolicy.ValidateVendorComplianceStatus("SAE120415G77", hasPositiveSatOpinion32D: true, pendingComplementsCount: 1);

        result.IsApprovedForPayment.Should().BeFalse();
        result.Status.Should().Be("BLOQUEO_COMPLEMENTOS_PENDIENTES");
    }

    [Fact]
    public void ValidateVendorComplianceStatus_SpecializedPolicy_BlocksIfNo32D()
    {
        var result = _specializedPolicy.ValidateVendorComplianceStatus("SAE120415G77", hasPositiveSatOpinion32D: false, pendingComplementsCount: 0);

        result.IsApprovedForPayment.Should().BeFalse();
        result.Status.Should().Be("BLOQUEO_OPINION_SAT_32D");
    }
}
