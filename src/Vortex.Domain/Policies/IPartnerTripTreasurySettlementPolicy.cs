using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IPartnerTripTreasurySettlementPolicy
{
    Result<bool> ValidateSettlementAuthorization(PartnerTripSettlement settlement, decimal authorizedAmount, int userId, string userRole);
    decimal CalculateWithholdingTax(decimal grossAmount, string recipientType);
    bool RequiresDualAuthorization(PartnerTripSettlement settlement);
    string GetPreferredBankLayoutFormat();
    bool RequiresExpenseXmlValidation();
}
