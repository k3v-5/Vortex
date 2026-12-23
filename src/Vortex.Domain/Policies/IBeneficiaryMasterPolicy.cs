using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IBeneficiaryMasterPolicy
{
    Result<bool> ValidateBeneficiaryTaxData(BeneficiaryMaster beneficiary, BeneficiaryTaxAndFiscalProfile profile);
    Result<bool> ValidateBankAccountClabe(string clabe, string bankCodeSat);
    bool RequiresDualApprovalForBankChange();
    bool RequiresSatOpinion32DVerification();
    int GetDefaultCreditDays();
    decimal GetDefaultCreditLimit();
}
