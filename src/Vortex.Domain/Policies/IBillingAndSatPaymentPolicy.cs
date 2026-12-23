using System;

namespace Vortex.Domain.Policies;

public interface IBillingAndSatPaymentPolicy
{
    int MaxDaysToCancelInvoiceWithoutAcceptance(int companyId);
    bool RequiresDualAuthorizationForCreditNotes(int companyId, decimal totalAmount);
    decimal MaximumCashBillingAllowed(int companyId);
    bool EnforceStampBeforeDispatch(int companyId);
    string DefaultSatRelationTypeForCreditNote(int companyId);
    string ComputeDigitalSeal(string folio, decimal total, string rfc, DateTime dateUtc);
}
