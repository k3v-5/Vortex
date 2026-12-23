using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record FactoringCalculationResult(
    decimal TotalInvoiced,
    decimal FinancedAmount,
    decimal InterestAmount,
    decimal ReserveAmount,
    decimal NetDisbursement
);

public record FactoringValidationResult(
    bool IsAllowed,
    string Message,
    string DigitalSealSha256
);

public interface IFinancialFactoringPolicy
{
    string PolicyCode { get; }
    decimal MaxFinancingAdvancePercentage { get; }
    decimal MinimumRetentionPercentage { get; }
    bool RequiresRecourseRecission { get; }
    int MaxDaysForPaymentReceiptIssuance { get; }
    bool EnforceInstantSameDayReconciliation { get; }

    FactoringCalculationResult CalculateFactoringDisbursement(decimal invoiceTotal, decimal discountRate, decimal retentionPercentage);
    FactoringValidationResult ValidateContractCreation(FinancialFactoringContract contract);
    string GenerateContractAuditSeal(FinancialFactoringContract contract);
    string GenerateDepositAuditSeal(ClientBankDeposit deposit);
}

public class DefaultFinancialFactoringPolicy : IFinancialFactoringPolicy
{
    public string PolicyCode => "VTX-FACTORING-STANDARD";
    public decimal MaxFinancingAdvancePercentage => 85.0m; 
    public decimal MinimumRetentionPercentage => 15.0m;    
    public bool RequiresRecourseRecission => false;        
    public int MaxDaysForPaymentReceiptIssuance => 5;      
    public bool EnforceInstantSameDayReconciliation => false; 

    public FactoringCalculationResult CalculateFactoringDisbursement(decimal invoiceTotal, decimal discountRate, decimal retentionPercentage)
    {
        if (invoiceTotal <= 0)
            return new FactoringCalculationResult(0m, 0m, 0m, 0m, 0m);

        var retentionRate = Math.Max(retentionPercentage, MinimumRetentionPercentage);
        var reserve = Math.Round(invoiceTotal * (retentionRate / 100m), 2);
        var financed = invoiceTotal - reserve;
        var interest = Math.Round(financed * (discountRate / 100m), 2);
        var net = financed - interest;

        return new FactoringCalculationResult(invoiceTotal, financed, interest, reserve, net);
    }

    public FactoringValidationResult ValidateContractCreation(FinancialFactoringContract contract)
    {
        if (contract == null)
            return new FactoringValidationResult(false, "El contrato no puede ser nulo.", string.Empty);

        if (contract.TotalAssignedInvoicesAmount <= 0)
            return new FactoringValidationResult(false, "El monto total de facturas cedidas debe ser mayor a cero.", string.Empty);

        var seal = GenerateContractAuditSeal(contract);
        return new FactoringValidationResult(true, "Contrato autorizado bajo política estándar Vortex.", seal);
    }

    public string GenerateContractAuditSeal(FinancialFactoringContract contract)
    {
        var raw = $"VTX-FACT|CO:{contract.CompanyId}|FOL:{contract.Folio}|INST:{contract.FactoringInstitutionId}|" +
                  $"INV:{contract.TotalAssignedInvoicesAmount:F2}|FIN:{contract.TotalFinancedAmount:F2}|DATE:{contract.ContractDateUtc:yyyyMMdd}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }

    public string GenerateDepositAuditSeal(ClientBankDeposit deposit)
    {
        var raw = $"VTX-DEP|CO:{deposit.CompanyId}|FOL:{deposit.DepositFolio}|CUST:{deposit.CustomerId}|" +
                  $"AMT:{deposit.TotalDepositAmount:F2}|BAL:{deposit.AvailableBalance:F2}|DATE:{deposit.DepositDateUtc:yyyyMMdd}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }
}

public class StrictProfileFinancialFactoringPolicy : IFinancialFactoringPolicy
{
    public string PolicyCode => "VTX-FACTORING-SPECIALIZED";
    public decimal MaxFinancingAdvancePercentage => 80.0m; 
    public decimal MinimumRetentionPercentage => 20.0m;    
    public bool RequiresRecourseRecission => true;         
    public int MaxDaysForPaymentReceiptIssuance => 0;      
    public bool EnforceInstantSameDayReconciliation => true; 

    public FactoringCalculationResult CalculateFactoringDisbursement(decimal invoiceTotal, decimal discountRate, decimal retentionPercentage)
    {
        if (invoiceTotal <= 0)
            return new FactoringCalculationResult(0m, 0m, 0m, 0m, 0m);

        var retentionRate = Math.Max(retentionPercentage, MinimumRetentionPercentage);
        var reserve = Math.Round(invoiceTotal * (retentionRate / 100m), 2);
        var financed = invoiceTotal - reserve;
        var interest = Math.Round(financed * (discountRate / 100m), 2);
        var net = financed - interest;

        return new FactoringCalculationResult(invoiceTotal, financed, interest, reserve, net);
    }

    public FactoringValidationResult ValidateContractCreation(FinancialFactoringContract contract)
    {
        if (contract == null)
            return new FactoringValidationResult(false, "El contrato no puede ser nulo.", string.Empty);

        if (contract.FactoringType != "SIN_RECURSO")
            return new FactoringValidationResult(false, "La política especializada exige factoraje estrictamente SIN RECURSO.", string.Empty);

        if (contract.RetentionReservePercentage < MinimumRetentionPercentage)
            return new FactoringValidationResult(false, $"La reserva de garantía no puede ser menor al {MinimumRetentionPercentage}% en política especializada.", string.Empty);

        if (contract.TotalAssignedInvoicesAmount <= 0)
            return new FactoringValidationResult(false, "El monto total cedido debe ser superior a cero.", string.Empty);

        var seal = GenerateContractAuditSeal(contract);
        return new FactoringValidationResult(true, "Contrato autorizado bajo política especializada.", seal);
    }

    public string GenerateContractAuditSeal(FinancialFactoringContract contract)
    {
        var raw = $"VTX-SPEC-FACT|CO:{contract.CompanyId}|FOL:{contract.Folio}|TYPE:{contract.FactoringType}|" +
                  $"INV:{contract.TotalAssignedInvoicesAmount:F2}|RES:{contract.TotalReserveAmount:F2}|NET:{contract.TotalFinancedAmount:F2}|TS:{contract.CreatedAtUtc:s}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }

    public string GenerateDepositAuditSeal(ClientBankDeposit deposit)
    {
        var raw = $"VTX-SPEC-DEP|CO:{deposit.CompanyId}|FOL:{deposit.DepositFolio}|REF:{deposit.BankMovementReference}|" +
                  $"AMT:{deposit.TotalDepositAmount:F2}|STATUS:{deposit.ReconciliationStatus}|TS:{deposit.CreatedAtUtc:s}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }
}
