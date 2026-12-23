using FluentAssertions;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Xunit;

namespace Vortex.Tests.Features;

public class VendorInvoicingPolicyTests
{
    [Fact]
    public void ValidateTaxBlacklist_DefaultPolicy_AllowsWhenCleanOrPresunto_BlocksWhenDefinitivo()
    {
        var policy = new DefaultVendorInvoicingPolicy();

        var cleanResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Limpio);
        cleanResult.IsAllowed.Should().BeTrue();

        var presuntoResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Presunto);
        presuntoResult.IsAllowed.Should().BeTrue();
        presuntoResult.BlockReason.Should().Contain("Advertencia");

        var definitivoResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Definitivo);
        definitivoResult.IsAllowed.Should().BeFalse();
        definitivoResult.BlockReason.Should().Contain("EFOS Definitivo");
    }

    [Fact]
    public void ValidateTaxBlacklist_SpecializedPolicy_StrictlyBlocksPresuntoAndDefinitivo()
    {
        var policy = new StrictProfileVendorInvoicingPolicy();

        var cleanResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Limpio);
        cleanResult.IsAllowed.Should().BeTrue();

        var presuntoResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Presunto);
        presuntoResult.IsAllowed.Should().BeFalse();
        presuntoResult.BlockReason.Should().Contain("irregularidad fiscal ante SAT");

        var definitivoResult = policy.ValidateTaxBlacklist(VendorTaxBlacklistStatus.Definitivo);
        definitivoResult.IsAllowed.Should().BeFalse();
        definitivoResult.BlockReason.Should().Contain("irregularidad fiscal ante SAT");
    }

    [Fact]
    public void ValidatePurchaseOrderMatch_DefaultPolicy_AllowsWithin1PercentOr50Mxn()
    {
        var policy = new DefaultVendorInvoicingPolicy();

        var allowedResult = policy.ValidatePurchaseOrderMatch(10050.0m, 10000.0m);
        allowedResult.IsValid.Should().BeTrue();

        var rejectedResult = policy.ValidatePurchaseOrderMatch(10200.0m, 10000.0m);
        rejectedResult.IsValid.Should().BeFalse();
        rejectedResult.ErrorMessage.Should().Contain("Discrepancia en Orden de Compra");
    }

    [Fact]
    public void ValidatePurchaseOrderMatch_SpecializedPolicy_ZeroToleranceRejectsAnyDiscrepancy()
    {
        var policy = new StrictProfileVendorInvoicingPolicy();

        var exactResult = policy.ValidatePurchaseOrderMatch(50000.0m, 50000.0m);
        exactResult.IsValid.Should().BeTrue();

        var discrepancyResult = policy.ValidatePurchaseOrderMatch(50001.0m, 50000.0m);
        discrepancyResult.IsValid.Should().BeFalse();
        discrepancyResult.ErrorMessage.Should().Contain("Política estricta");
    }

    [Fact]
    public void CalculateFreightIvaWithholding_Applies4PercentForFreightCarriers()
    {
        var policy = new DefaultVendorInvoicingPolicy();
        var subtotal = 100000.0m;

        var withholding = policy.CalculateFreightIvaWithholding(subtotal, VendorExpenseCategory.FletePermisionarioTercero, true);

        withholding.Should().Be(4000.0m);
    }

    [Fact]
    public void EvaluateCarrierComplementRequirement_SpecializedPolicy_MandatoryForFreightsAndManeuvers()
    {
        var policy = new StrictProfileVendorInvoicingPolicy();

        var freightResult = policy.EvaluateCarrierComplementRequirement(VendorExpenseCategory.FletePermisionarioTercero, 15000m);
        freightResult.RequiresCarrierComplement.Should().BeTrue();
        freightResult.Reason.Should().Contain("Política estricta");

        var sparePartsResult = policy.EvaluateCarrierComplementRequirement(VendorExpenseCategory.RefaccionesTaller, 15000m);
        sparePartsResult.RequiresCarrierComplement.Should().BeFalse();
    }
}
