namespace Vortex.Domain.Policies;

public interface IDealerNetworkAndPricingPolicy
{
        bool ValidatePricingCalculations(decimal subtotal, decimal vatPercentage, decimal vatAmount, decimal retentionVatPercentage, decimal retentionVatAmount, decimal totalAmount);

        bool RequiresFormalAuthorizationForModification(decimal oldSubtotal, decimal newSubtotal);

        bool ValidateDealerRegistration(string satLocationCode, string postalCode);

        decimal GetMaxPermissibleB1BonusPercentage();

        bool CanDirectSettleWithoutDeposit(decimal requestedCreditLimit);
}
