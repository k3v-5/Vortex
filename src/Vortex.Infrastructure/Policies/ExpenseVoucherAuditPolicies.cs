using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultExpenseVoucherAuditPolicy : IExpenseVoucherAuditPolicy
{
    private const decimal MaxNonFiscalVoucherLimit = 2000.00m;
    private const int MaxDaysToVerify = 7; 
    private const decimal OverdraftPercentageTolerance = 0.10m; 
    private const decimal MaxOverdraftAmount = 1500.00m;
    private const decimal ExecutiveApprovalThreshold = 3000.00m;

    public bool ValidateVoucherDeductibility(
        decimal netAmount,
        string documentType,
        string fiscalUuid,
        string supplierRfc,
        out string validationError)
    {
        validationError = string.Empty;

        if (netAmount <= 0)
        {
            validationError = "El monto neto del comprobante debe ser estrictamente mayor a cero.";
            return false;
        }

        if (netAmount > MaxNonFiscalVoucherLimit)
        {
            if (string.IsNullOrWhiteSpace(fiscalUuid) || fiscalUuid.Length < 32)
            {
                validationError = $"Los comprobantes que superan ${MaxNonFiscalVoucherLimit:N2} MXN exigen obligatoriamente folio fiscal UUID del SAT.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(supplierRfc) || supplierRfc.Length < 12)
            {
                validationError = "Se requiere un RFC válido del emisor para comprobantes fiscales de viáticos.";
                return false;
            }
        }

        return true;
    }

    public bool ValidateVerificationTimeWindow(
        DateTime returnDate,
        DateTime submissionDate,
        out string validationError)
    {
        validationError = string.Empty;
        var elapsedDays = (submissionDate.Date - returnDate.Date).TotalDays;

        if (elapsedDays < 0)
        {
            validationError = "La fecha de comprobación no puede ser anterior a la fecha de regreso de ruta.";
            return false;
        }

        if (elapsedDays > MaxDaysToVerify)
        {
            validationError = $"La comprobación excede el límite máximo de {MaxDaysToVerify} días posteriores al viaje ({elapsedDays:N0} días transcurridos).";
            return false;
        }

        return true;
    }

    public bool ValidateExpenseOverdraftLimit(
        decimal disbursedAmount,
        decimal verifiedAmount,
        out decimal allowedOverdraft,
        out string validationError)
    {
        validationError = string.Empty;
        var calculatedTolerance = disbursedAmount * OverdraftPercentageTolerance;
        allowedOverdraft = Math.Min(calculatedTolerance, MaxOverdraftAmount);

        if (verifiedAmount > disbursedAmount + allowedOverdraft)
        {
            var excess = verifiedAmount - (disbursedAmount + allowedOverdraft);
            validationError = $"El monto comprobado excede la tolerancia permitida de sobregiro (${allowedOverdraft:N2} MXN). Exceso no autorizado: ${excess:N2} MXN.";
            return false;
        }

        return true;
    }

    public bool ValidateExtraordinaryExpenseThreshold(
        decimal requestedAmount,
        string concept,
        out bool requiresExecutiveApproval,
        out string validationError)
    {
        validationError = string.Empty;
        requiresExecutiveApproval = requestedAmount > ExecutiveApprovalThreshold;

        if (requestedAmount <= 0)
        {
            validationError = "El importe solicitado para gasto extraordinario debe ser mayor a cero.";
            return false;
        }

        return true;
    }
}

public class StrictProfileExpenseVoucherAuditPolicy : IExpenseVoucherAuditPolicy
{
    private const decimal MaxNonFiscalVoucherLimit = 500.00m;
    private const int MaxDaysToVerify = 3; 
    private const decimal ExecutiveApprovalThreshold = 1000.00m;

    public bool ValidateVoucherDeductibility(
        decimal netAmount,
        string documentType,
        string fiscalUuid,
        string supplierRfc,
        out string validationError)
    {
        validationError = string.Empty;

        if (netAmount <= 0)
        {
            validationError = "El monto neto del comprobante debe ser estrictamente mayor a cero.";
            return false;
        }

        var docUpper = documentType?.ToUpperInvariant() ?? string.Empty;
        if (docUpper.Contains("COMBUSTIBLE") || docUpper.Contains("CASETA") || netAmount > MaxNonFiscalVoucherLimit)
        {
            if (string.IsNullOrWhiteSpace(fiscalUuid) || fiscalUuid.Length < 32)
            {
                validationError = $"En operaciones internacionales Seguridad, todo gasto de combustible, peaje o mayor a ${MaxNonFiscalVoucherLimit:N2} MXN exige UUID SAT obligatorio.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(supplierRfc) || supplierRfc.Length < 12)
            {
                validationError = "Se exige RFC homologado ante el SAT en el padrón Seguridad.";
                return false;
            }
        }

        return true;
    }

    public bool ValidateVerificationTimeWindow(
        DateTime returnDate,
        DateTime submissionDate,
        out string validationError)
    {
        validationError = string.Empty;
        var elapsedDays = (submissionDate.Date - returnDate.Date).TotalDays;

        if (elapsedDays < 0)
        {
            validationError = "La fecha de comprobación no puede ser anterior al retorno del cruce fronterizo.";
            return false;
        }

        if (elapsedDays > MaxDaysToVerify)
        {
            validationError = $"Política Seguridad: El límite estricto de comprobación es de {MaxDaysToVerify} días naturales ({elapsedDays:N0} días transcurridos).";
            return false;
        }

        return true;
    }

    public bool ValidateExpenseOverdraftLimit(
        decimal disbursedAmount,
        decimal verifiedAmount,
        out decimal allowedOverdraft,
        out string validationError)
    {
        validationError = string.Empty;

        allowedOverdraft = 0.00m;

        if (verifiedAmount > disbursedAmount)
        {
            var excess = verifiedAmount - disbursedAmount;
            validationError = $"En operaciones Seguridad la tolerancia de sobregiro es $0.00 MXN. Se requiere aprobación expresa de Contraloría por ${excess:N2} MXN.";
            return false;
        }

        return true;
    }

    public bool ValidateExtraordinaryExpenseThreshold(
        decimal requestedAmount,
        string concept,
        out bool requiresExecutiveApproval,
        out string validationError)
    {
        validationError = string.Empty;
        requiresExecutiveApproval = requestedAmount > ExecutiveApprovalThreshold;

        if (requestedAmount <= 0)
        {
            validationError = "El importe solicitado para gasto extraordinario debe ser mayor a cero.";
            return false;
        }

        return true;
    }
}
