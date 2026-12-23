using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IDriverTravelExpensePolicy
{
    decimal MaxDailyFoodAllowance { get; }
    decimal MaxDailyLodgingAllowance { get; }
    decimal MaxNonInvoicedPercentage { get; }
    bool AllowSimplifiedTicketsWithoutRfc { get; }
    bool BlockNewAdvanceIfUnsettledExist { get; }

    (bool IsValid, string Message) ValidateAdvanceRequest(DriverTravelAdvance advance, int existingUnsettledCount);
    (bool IsValid, string Message) ValidateExpenseProof(TravelExpenseProof proof, DriverTravelAdvance advance);
    (bool CanClose, string Message) ValidateAdvanceLiquidation(DriverTravelAdvance advance, decimal totalVerified);
}
