using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IShippingOrderPricingPolicy
{
        decimal MaximumAllowedPriceVariancePercentage { get; }

        bool RequiresDualApprovalForPriceReduction(decimal previousTotal, decimal newTotal);

        (bool IsValid, string Reason) ValidateCofeprisCargo(CofeprisSanitarySectorDetail cofeprisDetail);

        (bool IsValid, string Reason) ValidateInternationalBondedCargo(InternationalBondedCargoDetail customsDetail);

        int MaximumTankerWashCertificateValidityHours { get; }

        bool IsTankerWashCertificateValid(DateTime washDateUtc, DateTime shipmentDateUtc);
}
