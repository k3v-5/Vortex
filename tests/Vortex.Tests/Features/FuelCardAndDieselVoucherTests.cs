using FluentAssertions;
using Xunit;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Tests.Features;

public class FuelCardAndDieselVoucherTests
{
    [Fact]
    public void Policy_DefaultTCU_ShouldReflectDomesticFlexibleThresholds()
    {
        var policy = new DefaultFuelCardAndDieselVoucherPolicy();

        policy.PolicyCode.Should().Be("VTX-FUEL-STANDARD");
        policy.MaxLitersWithoutPriorAuthorization.Should().Be(1200.00m);
        policy.AcceptableYieldKmPerLiterRange.MinYield.Should().Be(1.80m);
        policy.AcceptableYieldKmPerLiterRange.MaxYield.Should().Be(3.50m);
        policy.MaxVolumeVariancePercentageForAutoReconciliation.Should().Be(2.00m);
        policy.RequirePriorAuthorizationForReeferFuel.Should().BeFalse();
        policy.EnforceStrictOdometerValidation.Should().BeFalse();
        policy.SecurityHashAlgorithm.Should().Be("SHA256");
    }

    [Fact]
    public void Policy_SpecializedRLO_ShouldEnforceStrictSmartWayAndSecurityThresholds()
    {
        var policy = new StrictProfileFuelCardAndDieselVoucherPolicy();

        policy.PolicyCode.Should().Be("VTX-FUEL-SPECIALIZED");
        policy.MaxLitersWithoutPriorAuthorization.Should().Be(800.00m);
        policy.AcceptableYieldKmPerLiterRange.MinYield.Should().Be(2.10m);
        policy.AcceptableYieldKmPerLiterRange.MaxYield.Should().Be(3.10m);
        policy.MaxVolumeVariancePercentageForAutoReconciliation.Should().Be(0.50m);
        policy.RequirePriorAuthorizationForReeferFuel.Should().BeTrue();
        policy.EnforceStrictOdometerValidation.Should().BeTrue();
        policy.BlockNewVouchersIfUnresolvedDiscrepanciesExist.Should().BeTrue();
        policy.SecurityHashAlgorithm.Should().Be("HMACSHA256");
    }

    [Fact]
    public void Standard_Policy_AllowsFuelVoucher_WithinNormalVolume()
    {
        var policy = new DefaultFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 1,
            Folio = "VDI-TEST-001",
            AuthorizedLiters = 1000m,
            CurrentOdometerKm = 102500m,
            PreviousOdometerKm = 100000m,
            TotalAmount = 24500m,
            OperatorName = "Carlos Mendoza",
            TractorUnitCode = "T-101"
        };

        var result = policy.ValidateFuelVoucher(voucher, false);

        result.IsAllowed.Should().BeTrue();
        result.EstimatedYieldKmPerLiter.Should().Be(2.50m);
        result.SecurityDigest.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Standard_Policy_RequiresToken_WhenExceeding1200L()
    {
        var policy = new DefaultFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 1,
            AuthorizedLiters = 1500m,
            AuthorizationToken = null
        };

        var result = policy.ValidateFuelVoucher(voucher, false);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("excede el límite operativo de 1,200.00 L sin token");
    }

    [Fact]
    public void Specialized_Policy_EnforcesSmartWayYieldRange()
    {
        var policy = new StrictProfileFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 2,
            AuthorizedLiters = 500m,
            PreviousOdometerKm = 50000m,
            CurrentOdometerKm = 50500m
        };

        var result = policy.ValidateFuelVoucher(voucher, false);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("fuera del rango admisible");
    }

    [Fact]
    public void Specialized_Policy_RejectsReeferFuel_WithoutTrailerCode()
    {
        var policy = new StrictProfileFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 2,
            VoucherType = "TERMO_REEFER",
            ReeferUnitCode = null,
            AuthorizedLiters = 200m
        };

        var result = policy.ValidateFuelVoucher(voucher, false);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("Para vales de combustible de Termo / Reefer es obligatorio");
    }

    [Fact]
    public void Specialized_Policy_BlocksVouchers_WhenUnresolvedDiscrepanciesExist()
    {
        var policy = new StrictProfileFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 2,
            AuthorizedLiters = 400m
        };

        var result = policy.ValidateFuelVoucher(voucher, hasUnresolvedDiscrepancies: true);

        result.IsAllowed.Should().BeFalse();
        result.Message.Should().Contain("Operación bloqueada");
    }

    [Fact]
    public void Standard_AutoReconciles_WhenVolumeVarianceWithin2Percent()
    {
        var policy = new DefaultFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 1,
            DispatchedLiters = 1000m,
            TotalAmount = 24000m
        };

        var result = policy.EvaluateDispensationReconciliation(voucher, invoicedLiters: 1015m, invoicedAmount: 24360m);

        result.CanAutoReconcile.Should().BeTrue();
        result.ReconciliationStatus.Should().Be("CONCILIADO");
    }

    [Fact]
    public void Specialized_FlagsDiscrepancy_WhenVolumeVarianceExceedsHalfPercent()
    {
        var policy = new StrictProfileFuelCardAndDieselVoucherPolicy();
        var voucher = new ElectronicDieselVoucher
        {
            CompanyId = 2,
            DispatchedLiters = 600m,
            TotalAmount = 14400m
        };

        var result = policy.EvaluateDispensationReconciliation(voucher, invoicedLiters: 610m, invoicedAmount: 14640m);

        result.CanAutoReconcile.Should().BeFalse();
        result.ReconciliationStatus.Should().Be("DISCREPANCIA_VOLUMEN");
        result.DiscrepancyReason.Should().Contain("supera el límite permitido de 0.50%");
    }
}
