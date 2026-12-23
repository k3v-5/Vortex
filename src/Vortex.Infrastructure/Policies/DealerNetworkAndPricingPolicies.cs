using System;
using System.Text.RegularExpressions;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultDealerNetworkAndPricingPolicy : IDealerNetworkAndPricingPolicy
{
    public bool ValidatePricingCalculations(decimal subtotal, decimal vatPercentage, decimal vatAmount, decimal retentionVatPercentage, decimal retentionVatAmount, decimal totalAmount)
    {
        var expectedVat = Math.Round(subtotal * (vatPercentage / 100.0m), 2);
        var expectedRet = Math.Round(subtotal * (retentionVatPercentage / 100.0m), 2);
        var expectedTotal = Math.Round(subtotal + expectedVat - expectedRet, 2);

        return Math.Abs(vatAmount - expectedVat) <= 0.05m &&
               Math.Abs(retentionVatAmount - expectedRet) <= 0.05m &&
               Math.Abs(totalAmount - expectedTotal) <= 0.05m;
    }

    public bool RequiresFormalAuthorizationForModification(decimal oldSubtotal, decimal newSubtotal)
    {
        if (oldSubtotal <= 0) return false;
        var diff = Math.Abs(newSubtotal - oldSubtotal);
        var pct = (diff / oldSubtotal) * 100.0m;
        return pct > 15.0m || diff > 5000.0m;
    }

    public bool ValidateDealerRegistration(string satLocationCode, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(postalCode) || postalCode.Length != 5) return false;
        return true;
    }

    public decimal GetMaxPermissibleB1BonusPercentage() => 10.0m;

    public bool CanDirectSettleWithoutDeposit(decimal requestedCreditLimit) => requestedCreditLimit <= 500000.00m;
}

public class StrictProfileDealerNetworkAndPricingPolicy : IDealerNetworkAndPricingPolicy
{
    private static readonly Regex PostalCodeRegex = new(@"^\d{5}$", RegexOptions.Compiled);

    public bool ValidatePricingCalculations(decimal subtotal, decimal vatPercentage, decimal vatAmount, decimal retentionVatPercentage, decimal retentionVatAmount, decimal totalAmount)
    {
        var expectedVat = Math.Round(subtotal * (vatPercentage / 100.0m), 2);
        var expectedRet = Math.Round(subtotal * (retentionVatPercentage / 100.0m), 2);
        var expectedTotal = Math.Round(subtotal + expectedVat - expectedRet, 2);

        return Math.Abs(vatAmount - expectedVat) == 0.00m &&
               Math.Abs(retentionVatAmount - expectedRet) == 0.00m &&
               Math.Abs(totalAmount - expectedTotal) == 0.00m;
    }

    public bool RequiresFormalAuthorizationForModification(decimal oldSubtotal, decimal newSubtotal)
    {
        if (oldSubtotal <= 0) return false;
        var diff = Math.Abs(newSubtotal - oldSubtotal);
        var pct = (diff / oldSubtotal) * 100.0m;

        return pct > 5.0m || diff > 1000.0m;
    }

    public bool ValidateDealerRegistration(string satLocationCode, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(satLocationCode)) return false;
        if (string.IsNullOrWhiteSpace(postalCode) || !PostalCodeRegex.IsMatch(postalCode)) return false;
        return true;
    }

    public decimal GetMaxPermissibleB1BonusPercentage() => 5.0m;

    public bool CanDirectSettleWithoutDeposit(decimal requestedCreditLimit) => requestedCreditLimit <= 250000.00m;
}
