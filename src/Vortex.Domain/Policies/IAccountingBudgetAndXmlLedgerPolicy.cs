using System;

namespace Vortex.Domain.Policies;

public interface IAccountingBudgetAndXmlLedgerPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal GetMaxAllowedBudgetOverrunPercentage();
    decimal GetDefaultEmployerIsnPercentage();
    bool RequiresStrictDoubleSignatureOnPeriodClose();
    bool ValidateBudgetOverrun(decimal annualBudget, decimal executedAmount, out string? errorMessage);
    bool ValidateSatXmlRequestMetadata(string documentType, string requestType, string? orderNumber, string? procedureNumber, out string? errorMessage);
    string ComputeAuditFolio(string rfc, int fiscalYear, int fiscalMonth, string documentType, string sendType);
}

public class DefaultAccountingBudgetAndXmlLedgerPolicy : IAccountingBudgetAndXmlLedgerPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex - Política Estándar de Presupuesto Contable y Anexo 24 SAT";
    public decimal GetMaxAllowedBudgetOverrunPercentage() => 10.0m; 
    public decimal GetDefaultEmployerIsnPercentage() => 3.0m; 
    public bool RequiresStrictDoubleSignatureOnPeriodClose() => false;

    public bool ValidateBudgetOverrun(decimal annualBudget, decimal executedAmount, out string? errorMessage)
    {
        errorMessage = null;
        if (annualBudget <= 0)
        {
            errorMessage = "El presupuesto anual asignado debe ser mayor a cero.";
            return false;
        }

        var maxAllowed = annualBudget * (1m + (GetMaxAllowedBudgetOverrunPercentage() / 100m));
        if (executedAmount > maxAllowed)
        {
            errorMessage = $"El monto ejercido (${executedAmount:N2}) supera el límite máximo permitido con tolerancia del 10% (${maxAllowed:N2}).";
            return false;
        }
        return true;
    }

    public bool ValidateSatXmlRequestMetadata(string documentType, string requestType, string? orderNumber, string? procedureNumber, out string? errorMessage)
    {
        errorMessage = null;
        if (documentType == "POLIZAS_PERIODO")
        {
            if ((requestType == "AF" || requestType == "FC") && string.IsNullOrWhiteSpace(orderNumber))
            {
                errorMessage = "El Número de Orden (NumOrden) es obligatorio conforme al Anexo 24 del SAT cuando el Tipo de Solicitud es Acto de Fiscalización (AF) o Fiscalización Compulsa (FC).";
                return false;
            }
            if ((requestType == "DE" || requestType == "CO") && string.IsNullOrWhiteSpace(procedureNumber))
            {
                errorMessage = "El Número de Trámite (NumTramite) es obligatorio conforme al Anexo 24 del SAT cuando el Tipo de Solicitud es Devolución (DE) o Compensación (CO).";
                return false;
            }
        }
        return true;
    }

    public string ComputeAuditFolio(string rfc, int fiscalYear, int fiscalMonth, string documentType, string sendType)
    {
        return $"VTX-ANEXO24-{rfc}-{fiscalYear}{fiscalMonth:D2}-{documentType}-{sendType}";
    }
}

public class StrictProfileAccountingBudgetAndXmlLedgerPolicy : IAccountingBudgetAndXmlLedgerPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex - Política Estricta de Presupuesto Cero Sobregiro y Anexo 24 SAT";
    public decimal GetMaxAllowedBudgetOverrunPercentage() => 0.0m; 
    public decimal GetDefaultEmployerIsnPercentage() => 3.5m; 
    public bool RequiresStrictDoubleSignatureOnPeriodClose() => true;

    public bool ValidateBudgetOverrun(decimal annualBudget, decimal executedAmount, out string? errorMessage)
    {
        errorMessage = null;
        if (annualBudget <= 0)
        {
            errorMessage = "El presupuesto anual asignado debe ser mayor a cero.";
            return false;
        }

        if (executedAmount > annualBudget)
        {
            errorMessage = $"Política Estricta: Cero tolerancia a sobregiros presupuestales. El monto ejercido (${executedAmount:N2}) excede el presupuesto autorizado (${annualBudget:N2}).";
            return false;
        }
        return true;
    }

    public bool ValidateSatXmlRequestMetadata(string documentType, string requestType, string? orderNumber, string? procedureNumber, out string? errorMessage)
    {
        errorMessage = null;
        if (documentType == "POLIZAS_PERIODO")
        {
            if ((requestType == "AF" || requestType == "FC") && string.IsNullOrWhiteSpace(orderNumber))
            {
                errorMessage = "Anexo 24 SAT: El Número de Orden (NumOrden) es estrictamente obligatorio para solicitudes AF o FC.";
                return false;
            }
            if ((requestType == "DE" || requestType == "CO") && string.IsNullOrWhiteSpace(procedureNumber))
            {
                errorMessage = "Anexo 24 SAT: El Número de Trámite (NumTramite) es estrictamente obligatorio para solicitudes DE o CO.";
                return false;
            }
        }
        return true;
    }

    public string ComputeAuditFolio(string rfc, int fiscalYear, int fiscalMonth, string documentType, string sendType)
    {
        return $"VTX-SPEC-ANEXO24-{rfc}-{fiscalYear}{fiscalMonth:D2}-{documentType}-{sendType}";
    }
}
