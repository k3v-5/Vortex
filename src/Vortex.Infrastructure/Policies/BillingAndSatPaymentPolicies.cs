using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultBillingAndSatPaymentPolicy : IBillingAndSatPaymentPolicy
{
    public int MaxDaysToCancelInvoiceWithoutAcceptance(int companyId) => 1;

    public bool RequiresDualAuthorizationForCreditNotes(int companyId, decimal totalAmount)
    {
        return totalAmount > 50000m;
    }

    public decimal MaximumCashBillingAllowed(int companyId) => 2000.00m;

    public bool EnforceStampBeforeDispatch(int companyId) => true;

    public string DefaultSatRelationTypeForCreditNote(int companyId) => "01";

    public string ComputeDigitalSeal(string folio, decimal total, string rfc, DateTime dateUtc)
    {
        var rawData = $"FOLIO:{folio}|TOTAL:{total:F2}|RFC:{rfc}|DATE:{dateUtc:O}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}

public class StrictProfileBillingAndSatPaymentPolicy : IBillingAndSatPaymentPolicy
{
    public int MaxDaysToCancelInvoiceWithoutAcceptance(int companyId) => 0; 

    public bool RequiresDualAuthorizationForCreditNotes(int companyId, decimal totalAmount)
    {
        return totalAmount > 10000m; 
    }

    public decimal MaximumCashBillingAllowed(int companyId) => 0.00m; 

    public bool EnforceStampBeforeDispatch(int companyId) => true;

    public string DefaultSatRelationTypeForCreditNote(int companyId) => "01";

    public string ComputeDigitalSeal(string folio, decimal total, string rfc, DateTime dateUtc)
    {
        var rawData = $"SPECIALIZED|FOLIO:{folio}|TOTAL:{total:F2}|RFC:{rfc}|DATE:{dateUtc:O}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
