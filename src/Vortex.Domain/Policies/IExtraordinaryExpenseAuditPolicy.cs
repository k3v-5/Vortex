namespace Vortex.Domain.Policies;

public interface IExtraordinaryExpenseAuditPolicy
{
    decimal GetMaxUnapprovedExpenseReceiptThreshold(int companyId);
    bool RequiresSupervisorApprovalForCancellation(int companyId, string moduleCategory);
    bool AllowAutomaticReplenishmentOverdraft(int companyId);
    int GetMaxCancellationDaysWindow(int companyId);
    bool RequiresTicketOrFiscalUuid(int companyId, decimal amountMxn);
}
