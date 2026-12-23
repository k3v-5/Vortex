namespace Vortex.Domain.Policies;

public interface IFreightCommercialPolicy
{
    bool RequiresGeneralManagerApprovalForAgreement(decimal profitMarginPercentage, decimal generalAdjustmentPercentage);
    bool RequiresDualApprovalForCreditNote(decimal creditNoteAmountMxn, decimal discountPercentage);
    decimal MaxAllowedDepositRefundWithoutDirectorAuthorizationMxn { get; }
    bool AllowPartialDepositRefunds { get; }
    int MinimumCreditDaysForAgreement { get; }
    int MaximumCreditDaysForAgreement { get; }
}
