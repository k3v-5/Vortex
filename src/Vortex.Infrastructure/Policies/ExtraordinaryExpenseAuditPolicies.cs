using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultExtraordinaryExpenseAuditPolicy : IExtraordinaryExpenseAuditPolicy
{
    public decimal GetMaxUnapprovedExpenseReceiptThreshold(int companyId) => 5000m;

    public bool RequiresSupervisorApprovalForCancellation(int companyId, string moduleCategory)
    {

        if (moduleCategory == "FACTURA" || moduleCategory == "LIQUIDACION" || moduleCategory == "DESAUTORIZACION")
            return true;
        return false;
    }

    public bool AllowAutomaticReplenishmentOverdraft(int companyId) => false;

    public int GetMaxCancellationDaysWindow(int companyId) => 7;

    public bool RequiresTicketOrFiscalUuid(int companyId, decimal amountMxn) => amountMxn > 1500m;
}

public class StrictProfileExtraordinaryExpenseAuditPolicy : IExtraordinaryExpenseAuditPolicy
{
    public decimal GetMaxUnapprovedExpenseReceiptThreshold(int companyId) => 2500m;

    public bool RequiresSupervisorApprovalForCancellation(int companyId, string moduleCategory)
    {

        return true;
    }

    public bool AllowAutomaticReplenishmentOverdraft(int companyId) => false;

    public int GetMaxCancellationDaysWindow(int companyId) => 3;

    public bool RequiresTicketOrFiscalUuid(int companyId, decimal amountMxn) => amountMxn > 500m;
}
