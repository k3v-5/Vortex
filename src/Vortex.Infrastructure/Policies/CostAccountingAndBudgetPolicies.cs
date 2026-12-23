using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCostAccountingAndBudgetPolicy : ICostAccountingAndBudgetPolicy
{
    public decimal GetMaxBudgetVarianceTolerancePercentage(int companyId) => 10.0m; 

    public bool EnforceCostCenterRequiredOnTransactions(int companyId) => true;

    public int GetCashFlowForecastHorizonDays(int companyId) => 30; 

    public decimal GetMaxAllowableFuelIepsIncentive(int companyId) => 8.50m; 

    public (bool IsValid, string Reason) ValidateBudgetVariance(decimal budgeted, decimal executed, int companyId)
    {
        if (budgeted <= 0)
        {
            return (false, "El presupuesto programado debe ser un monto positivo mayor a cero.");
        }

        if (executed < 0)
        {
            return (false, "El importe ejecutado no puede ser un valor negativo.");
        }

        var variancePct = ((executed - budgeted) / budgeted) * 100m;
        var tolerance = GetMaxBudgetVarianceTolerancePercentage(companyId);

        if (variancePct > tolerance)
        {
            return (false, $"El sobregiro presupuestal de {variancePct:F2}% excede el umbral máximo permitido de {tolerance:F2}%. Se requiere autorización de Dirección General.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Reason) ValidateFuelIepsQuota(decimal incentiveAmount, decimal quotaAmount, int companyId)
    {
        if (incentiveAmount < 0 || quotaAmount < 0)
        {
            return (false, "Los importes de estímulo y cuota IEPS deben ser positivos.");
        }

        var maxIncentive = GetMaxAllowableFuelIepsIncentive(companyId);
        if (incentiveAmount > maxIncentive)
        {
            return (false, $"El estímulo capturado (${incentiveAmount:F4}) supera el tope fiscal decretado de ${maxIncentive:F4} MXN por litro.");
        }

        return (true, string.Empty);
    }
}

public class StrictProfileCostAccountingAndBudgetPolicy : ICostAccountingAndBudgetPolicy
{
    public decimal GetMaxBudgetVarianceTolerancePercentage(int companyId) => 5.0m; 

    public bool EnforceCostCenterRequiredOnTransactions(int companyId) => true;

    public int GetCashFlowForecastHorizonDays(int companyId) => 60; 

    public decimal GetMaxAllowableFuelIepsIncentive(int companyId) => 12.00m; 

    public (bool IsValid, string Reason) ValidateBudgetVariance(decimal budgeted, decimal executed, int companyId)
    {
        if (budgeted <= 0)
        {
            return (false, "Para la entidad especializada, el presupuesto base debe ser estrictamente positivo.");
        }

        if (executed < 0)
        {
            return (false, "El importe real ejercido no puede ser negativo.");
        }

        var variancePct = ((executed - budgeted) / budgeted) * 100m;
        var tolerance = GetMaxBudgetVarianceTolerancePercentage(companyId);

        if (variancePct > tolerance)
        {
            return (false, $"[Operación Especializada] Desviación de {variancePct:F2}% supera la tolerancia estricta corporativa de {tolerance:F2}%. Requiere dictamen de auditoría y aprobación de Comité de Finanzas.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Reason) ValidateFuelIepsQuota(decimal incentiveAmount, decimal quotaAmount, int companyId)
    {
        if (incentiveAmount < 0 || quotaAmount < 0)
        {
            return (false, "Las variables fiscales de IEPS no pueden ser negativas.");
        }

        var maxIncentive = GetMaxAllowableFuelIepsIncentive(companyId);
        if (incentiveAmount > maxIncentive)
        {
            return (false, $"[Operación Especializada] El estímulo IEPS solicitado (${incentiveAmount:F4}) excede el tope corporativo autorizado de ${maxIncentive:F4} MXN por litro.");
        }

        return (true, string.Empty);
    }
}
