namespace Vortex.Domain.Policies;

public interface ITravelExpensePolicy
{
    string PolicyName { get; }
    decimal DailyPerDiemRate { get; }
    decimal SimpleAuthorizationCapAmount { get; }
    decimal MaxNonDeductiblePercentageAllowed { get; }
    int MaxDaysToReconcileAfterTrip { get; }
    bool RequiresDualAuthorization(decimal requestedAmount);
    bool RequiresAccountingPreAudit { get; }
    bool AllowCashExpensesWithoutXml { get; }
}

public class DefaultTravelExpensePolicy : ITravelExpensePolicy
{
    public string PolicyName => "Politica E1 - Vortex Transportes (Ruta Nacional)";
    public decimal DailyPerDiemRate => 800.00m;
    public decimal SimpleAuthorizationCapAmount => 15000.00m;
    public decimal MaxNonDeductiblePercentageAllowed => 0.15m; 
    public int MaxDaysToReconcileAfterTrip => 5;
    public bool RequiresDualAuthorization(decimal requestedAmount) => requestedAmount > SimpleAuthorizationCapAmount;
    public bool RequiresAccountingPreAudit => false;
    public bool AllowCashExpensesWithoutXml => true;
}

public class StrictProfileTravelExpensePolicy : ITravelExpensePolicy
{
    public string PolicyName => "Politica E2 - Vortex Logistics Seguridad / Transfronterizo (Auditoria Fiscal Estricta)";
    public decimal DailyPerDiemRate => 1400.00m;
    public decimal SimpleAuthorizationCapAmount => 8000.00m;
    public decimal MaxNonDeductiblePercentageAllowed => 0.05m; 
    public int MaxDaysToReconcileAfterTrip => 3;
    public bool RequiresDualAuthorization(decimal requestedAmount) => requestedAmount > SimpleAuthorizationCapAmount;
    public bool RequiresAccountingPreAudit => true;
    public bool AllowCashExpensesWithoutXml => false;
}
