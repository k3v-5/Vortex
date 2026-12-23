using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record DepositValidationResult(
    bool IsAllowed,
    string Message,
    string DigitalSealSha256
);

public record DispersalCalculationResult(
    decimal GrossAmount,
    decimal Deductions,
    decimal NetDispersableAmount,
    bool RequiresDualToken,
    string LayoutFormat
);

public interface IDirectDepositReimbursementPolicy
{
    string PolicyCode { get; }
    decimal MaxDirectDepositWithoutExecutiveApproval { get; }
    decimal MaxAdditionalViaticoLimit { get; }
    bool RequireValidCfdiForReimbursement { get; }
    int MaxReimbursementClaimDaysWindow { get; }
    bool BlockNewDepositsIfUnreconciledExpensesExist { get; }
    string DefaultDispersalLayoutFormat { get; }
    bool RequireDualTokenAuthorizationForPettyCashLayout { get; }

    DepositValidationResult ValidateDirectDeposit(DirectDepositRequest request, bool hasUnreconciledExpenses);
    DepositValidationResult ValidateRouteExpenseClaim(RouteExpenseReimbursement reimbursement);
    DispersalCalculationResult CalculatePettyCashDispersal(decimal amount, string bankFormat);
    string GenerateDepositAuditSeal(DirectDepositRequest request);
    string GenerateReimbursementAuditSeal(RouteExpenseReimbursement reimbursement);
}

public class DefaultDirectDepositReimbursementPolicy : IDirectDepositReimbursementPolicy
{
    public string PolicyCode => "VTX-DIRECT-DEPOSIT-STANDARD";
    public decimal MaxDirectDepositWithoutExecutiveApproval => 15000.00m;
    public decimal MaxAdditionalViaticoLimit => 8000.00m;
    public bool RequireValidCfdiForReimbursement => false; 
    public int MaxReimbursementClaimDaysWindow => 7;        
    public bool BlockNewDepositsIfUnreconciledExpensesExist => false;
    public string DefaultDispersalLayoutFormat => "BBVA_MULTIPAGOS";
    public bool RequireDualTokenAuthorizationForPettyCashLayout => false;

    public DepositValidationResult ValidateDirectDeposit(DirectDepositRequest request, bool hasUnreconciledExpenses)
    {
        if (request.Amount <= 0)
        {
            return new DepositValidationResult(false, "El importe del depósito directo debe ser mayor a cero.", string.Empty);
        }

        if (BlockNewDepositsIfUnreconciledExpensesExist && hasUnreconciledExpenses)
        {
            return new DepositValidationResult(
                false,
                "El operador cuenta con gastos pendientes de comprobación en viajes previos.",
                string.Empty
            );
        }

        if (string.IsNullOrWhiteSpace(request.BeneficiaryClabe) || request.BeneficiaryClabe.Trim().Length != 18)
        {
            return new DepositValidationResult(false, "Se requiere CLABE interbancaria válida de exactamente 18 dígitos.", string.Empty);
        }

        var seal = GenerateDepositAuditSeal(request);

        if (request.Amount > MaxDirectDepositWithoutExecutiveApproval)
        {
            return new DepositValidationResult(
                true,
                $"El importe ${request.Amount:N2} supera el límite operativo de ${MaxDirectDepositWithoutExecutiveApproval:N2}. Requiere autorización gerencial.",
                seal
            );
        }

        return new DepositValidationResult(true, "Solicitud de depósito directo validada.", seal);
    }

    public DepositValidationResult ValidateRouteExpenseClaim(RouteExpenseReimbursement reimbursement)
    {
        if (reimbursement.ClaimedAmount <= 0)
        {
            return new DepositValidationResult(false, "El monto comprobado a reembolsar debe ser mayor a cero.", string.Empty);
        }

        if (RequireValidCfdiForReimbursement)
        {
            if (!reimbursement.HasFiscalInvoice || string.IsNullOrWhiteSpace(reimbursement.FiscalUuid))
            {
                return new DepositValidationResult(
                    false,
                    "Todo reembolso de gasto en ruta debe contar con CFDI 4.0 y Folio Fiscal UUID verificado ante el SAT.",
                    string.Empty
                );
            }
        }

        var daysElapsed = (DateTime.UtcNow - reimbursement.ExpenseDateUtc).TotalDays;
        if (daysElapsed > MaxReimbursementClaimDaysWindow)
        {
            return new DepositValidationResult(
                false,
                $"Plazo de comprobación excedido: El reembolso debió ingresarse en un máximo de {MaxReimbursementClaimDaysWindow} días (transcurridos: {daysElapsed:F0} días).",
                string.Empty
            );
        }

        var seal = GenerateReimbursementAuditSeal(reimbursement);
        return new DepositValidationResult(true, "Reembolso con comprobante registrado satisfactoriamente.", seal);
    }

    public DispersalCalculationResult CalculatePettyCashDispersal(decimal amount, string bankFormat)
    {
        var net = Math.Max(0, amount);
        var fmt = string.IsNullOrWhiteSpace(bankFormat) ? DefaultDispersalLayoutFormat : bankFormat;
        return new DispersalCalculationResult(amount, 0m, net, RequireDualTokenAuthorizationForPettyCashLayout, fmt);
    }

    public string GenerateDepositAuditSeal(DirectDepositRequest request)
    {
        var rawData = $"VTX|DEP|{request.CompanyId}|{request.Folio}|{request.BeneficiaryId}|{request.Amount:F2}|{request.BeneficiaryClabe}|{request.CreatedBy}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string GenerateReimbursementAuditSeal(RouteExpenseReimbursement reimbursement)
    {
        var rawData = $"VTX|REB|{reimbursement.CompanyId}|{reimbursement.Folio}|{reimbursement.OperatorId}|{reimbursement.ClaimedAmount:F2}|{reimbursement.FiscalUuid ?? "SIN_UUID"}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}

public class StrictProfileDirectDepositReimbursementPolicy : IDirectDepositReimbursementPolicy
{
    public string PolicyCode => "VTX-DIRECT-DEPOSIT-SPECIALIZED";
    public decimal MaxDirectDepositWithoutExecutiveApproval => 5000.00m;
    public decimal MaxAdditionalViaticoLimit => 4000.00m;
    public bool RequireValidCfdiForReimbursement => true;  
    public int MaxReimbursementClaimDaysWindow => 3;       
    public bool BlockNewDepositsIfUnreconciledExpensesExist => true;
    public string DefaultDispersalLayoutFormat => "BANORTE_EMPRESARIAL";
    public bool RequireDualTokenAuthorizationForPettyCashLayout => true; 

    public DepositValidationResult ValidateDirectDeposit(DirectDepositRequest request, bool hasUnreconciledExpenses)
    {
        if (request.Amount <= 0)
        {
            return new DepositValidationResult(false, "El importe del depósito directo debe ser mayor a cero.", string.Empty);
        }

        if (BlockNewDepositsIfUnreconciledExpensesExist && hasUnreconciledExpenses)
        {
            return new DepositValidationResult(
                false,
                "El operador cuenta con gastos pendientes de comprobación en viajes previos.",
                string.Empty
            );
        }

        if (string.IsNullOrWhiteSpace(request.BeneficiaryClabe) || request.BeneficiaryClabe.Trim().Length != 18)
        {
            return new DepositValidationResult(false, "Se requiere CLABE interbancaria válida de exactamente 18 dígitos para dispersión certificada.", string.Empty);
        }

        var seal = GenerateDepositAuditSeal(request);

        if (request.Amount > MaxDirectDepositWithoutExecutiveApproval)
        {
            return new DepositValidationResult(
                true,
                $"El importe ${request.Amount:N2} supera el límite normativo de ${MaxDirectDepositWithoutExecutiveApproval:N2}. Requiere doble autorización y validación tokenizada.",
                seal
            );
        }

        return new DepositValidationResult(true, "Solicitud de depósito directo validada.", seal);
    }

    public DepositValidationResult ValidateRouteExpenseClaim(RouteExpenseReimbursement reimbursement)
    {
        if (reimbursement.ClaimedAmount <= 0)
        {
            return new DepositValidationResult(false, "El monto comprobado a reembolsar debe ser mayor a cero.", string.Empty);
        }

        if (RequireValidCfdiForReimbursement)
        {
            if (!reimbursement.HasFiscalInvoice || string.IsNullOrWhiteSpace(reimbursement.FiscalUuid))
            {
                return new DepositValidationResult(
                    false,
                    "Todo reembolso de gasto en ruta debe contar con CFDI 4.0 y Folio Fiscal UUID verificado ante el SAT.",
                    string.Empty
                );
            }
        }

        var daysElapsed = (DateTime.UtcNow - reimbursement.ExpenseDateUtc).TotalDays;
        if (daysElapsed > MaxReimbursementClaimDaysWindow)
        {
            return new DepositValidationResult(
                false,
                $"Plazo de comprobación excedido: El reembolso debió ingresarse en un máximo de {MaxReimbursementClaimDaysWindow} días hábiles (transcurridos: {daysElapsed:F0} días).",
                string.Empty
            );
        }

        var seal = GenerateReimbursementAuditSeal(reimbursement);
        return new DepositValidationResult(true, "Reembolso con CFDI verificado y aprobado.", seal);
    }

    public DispersalCalculationResult CalculatePettyCashDispersal(decimal amount, string bankFormat)
    {
        var net = Math.Max(0, amount);
        var fmt = string.IsNullOrWhiteSpace(bankFormat) ? DefaultDispersalLayoutFormat : bankFormat;
        return new DispersalCalculationResult(amount, 0m, net, RequireDualTokenAuthorizationForPettyCashLayout, fmt);
    }

    public string GenerateDepositAuditSeal(DirectDepositRequest request)
    {
        var rawData = $"VTX-SPEC|DEP|{request.CompanyId}|{request.Folio}|{request.BeneficiaryId}|{request.Amount:F2}|{request.BeneficiaryClabe}|{request.SecurityHash}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string GenerateReimbursementAuditSeal(RouteExpenseReimbursement reimbursement)
    {
        var rawData = $"VTX-SPEC|REB|{reimbursement.CompanyId}|{reimbursement.Folio}|{reimbursement.OperatorId}|{reimbursement.ClaimedAmount:F2}|{reimbursement.FiscalUuid}";
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
