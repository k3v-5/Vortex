using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
        public interface IOperatorTripSettlementPolicy
    {
        string TenantCode { get; }

                (decimal BaseSalary, decimal SafetyBonus, decimal CrossBorderBonus) CalculateDriverSalary(
            decimal loadedKm,
            decimal emptyKm,
            decimal baseFreightAmount,
            bool isB1CrossBorder);

                (decimal DeductionAmount, bool ExceededTolerance, decimal VariancePercentage) CalculateFuelExcessDeduction(
            decimal actualFuelLiters,
            decimal standardFuelLiters,
            decimal dieselPricePerLiter);

                decimal CalculateDocumentHoldAmount(string documentType, decimal tripFreightAmount);

                (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
            OperatorTripSettlement settlement,
            bool hasPendingPodHold,
            string? authorizationToken);

                string GenerateSettlementDigitalStamp(OperatorTripSettlement settlement, string authorizingUser);
    }
}
