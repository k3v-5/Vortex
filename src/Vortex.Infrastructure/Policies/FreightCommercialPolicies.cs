using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFreightCommercialPolicy : IFreightCommercialPolicy
{
    public bool RequiresGeneralManagerApprovalForAgreement(decimal profitMarginPercentage, decimal generalAdjustmentPercentage)
    {

        return profitMarginPercentage < 15.0m || generalAdjustmentPercentage > 10.0m;
    }

    public bool RequiresDualApprovalForCreditNote(decimal creditNoteAmountMxn, decimal discountPercentage)
    {

        return creditNoteAmountMxn > 25000.00m || discountPercentage > 8.0m;
    }

    public decimal MaxAllowedDepositRefundWithoutDirectorAuthorizationMxn => 100000.00m;

    public bool AllowPartialDepositRefunds => true;

    public int MinimumCreditDaysForAgreement => 7;

    public int MaximumCreditDaysForAgreement => 45;
}

public class StrictProfileFreightCommercialPolicy : IFreightCommercialPolicy
{
    public bool RequiresGeneralManagerApprovalForAgreement(decimal profitMarginPercentage, decimal generalAdjustmentPercentage)
    {

        return profitMarginPercentage < 20.0m || generalAdjustmentPercentage > 5.0m;
    }

    public bool RequiresDualApprovalForCreditNote(decimal creditNoteAmountMxn, decimal discountPercentage)
    {

        return creditNoteAmountMxn > 10000.00m || discountPercentage > 5.0m;
    }

    public decimal MaxAllowedDepositRefundWithoutDirectorAuthorizationMxn => 30000.00m;

    public bool AllowPartialDepositRefunds => false;

    public int MinimumCreditDaysForAgreement => 15;

    public int MaximumCreditDaysForAgreement => 30;
}
