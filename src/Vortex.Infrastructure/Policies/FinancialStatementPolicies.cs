using System;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class FinancialStatementDefaultPolicy : IFinancialStatementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyCode => "POL-FIN-STMT-VTX-01";
    public string PolicyName => "Vortex - Política Financiera y Contable Estándar";
    public decimal MaxAllowedBudgetVariancePercent => 10.0m;
    public int MaxDaysForMonthlyClosingGracePeriod => 10;
    public bool RequireHmacSha256ApprovalForFinancialStatements => false;
    public bool RequireSatGroupCodeValidationOnAllAccounts => false;
    public decimal ThresholdAmountForDualSignatureReclassificationMxn => 50000.0m;
    public string DefaultPrefix => "VTX";
    public string DefaultAccountantName => "C.P. Roberto Silva Morales";
    public string DefaultProfessionalLicense => "CP-654812-VTX";
    public string DefaultAuthorizerName => "Ing. Carlos Mendoza (Dir. General)";
    public string DefaultAuthorizerPosition => "Director General de Operaciones";
    public string DefaultStrictClosingControl => "NO";
    public string DefaultMonthlyGraceDaysParam => "10";
    public decimal DefaultNetRevenueKpi => 4950000m;
    public decimal DefaultGrossProfitKpi => 1732500m;
    public decimal DefaultOperatingIncomeKpi => 891000m;
    public decimal DefaultNetIncomeKpi => 623700m;
    public decimal DefaultTotalAssetsKpi => 28400000m;
    public decimal DefaultTotalLiabilitiesKpi => 9940000m;
    public decimal DefaultBaseMonthRevenue => 420000m;
    public decimal GetInitialAccountBalance(string accountNumber) => accountNumber switch
    {
        "1101-001" => 4200000m,
        "1102-001" => 8900000m,
        "1201-001" => 15300000m,
        "2101-001" => 9940000m,
        "3101-001" => 12000000m,
        "3201-001" => 6460000m,
        _ => 1000000m
    };

    public Result<bool> ValidateFinancialStatementPublishing(
        string statementType,
        int fiscalYear,
        int fiscalMonth,
        decimal totalAssets,
        decimal totalLiabilitiesAndEquity,
        string? approvalTokenHmac)
    {
        if (fiscalYear < 2000 || fiscalYear > 2100)
            return Result<bool>.Failure("El ejercicio fiscal especificado no es válido.", "FIN_INVALID_YEAR");

        if (fiscalMonth < 1 || fiscalMonth > 13)
            return Result<bool>.Failure("El periodo mensual debe estar entre 1 y 13.", "FIN_INVALID_MONTH");

        if (statementType.Equals("BalanceGeneral", StringComparison.OrdinalIgnoreCase))
        {
            decimal diff = Math.Abs(totalAssets - totalLiabilitiesAndEquity);
            if (diff > 0.05m)
            {
                return Result<bool>.Failure(
                    $"El Balance General no cuadra. Activo (${totalAssets:N2}) != Pasivo + Capital (${totalLiabilitiesAndEquity:N2}). Diferencia: ${diff:N2}.",
                    "VTX_UNBALANCED_SHEET");
            }
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateAccountingPeriodClosure(
        int fiscalYear,
        int fiscalMonth,
        bool hasUnbalancedEntries,
        string? authorizationTokenHmac)
    {
        if (hasUnbalancedEntries)
        {
            return Result<bool>.Failure(
                "No se puede cerrar el periodo contable porque existen pólizas desbalanceadas.",
                "VTX_UNBALANCED_POLICIES");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateAccountMovementReclassification(
        decimal amountMxn,
        string sourceAccount,
        string targetAccount,
        string? authorizationTokenHmac)
    {
        if (amountMxn <= 0m)
            return Result<bool>.Failure("El importe a reclasificar debe ser mayor a cero.", "FIN_INVALID_AMOUNT");

        if (string.IsNullOrWhiteSpace(sourceAccount) || string.IsNullOrWhiteSpace(targetAccount))
            return Result<bool>.Failure("Las cuentas de origen y destino son obligatorias.", "FIN_ACCOUNTS_REQUIRED");

        if (amountMxn >= ThresholdAmountForDualSignatureReclassificationMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"Reclasificaciones contables mayores o iguales a ${ThresholdAmountForDualSignatureReclassificationMxn:N2} MXN requieren token de autorización gerencial.",
                "VTX_AUTHORIZATION_REQUIRED");
        }

        return Result<bool>.Success(true);
    }
}

public class FinancialStatementSpecializedPolicy : IFinancialStatementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyCode => "POL-FIN-STMT-VTX-SPEC";
    public string PolicyName => "Vortex - Política Financiera y Contable Corporativa Especializada";
    public decimal MaxAllowedBudgetVariancePercent => 3.0m;
    public int MaxDaysForMonthlyClosingGracePeriod => 5;
    public bool RequireHmacSha256ApprovalForFinancialStatements => true;
    public bool RequireSatGroupCodeValidationOnAllAccounts => true;
    public decimal ThresholdAmountForDualSignatureReclassificationMxn => 15000.0m;
    public string DefaultPrefix => "VTX";
    public string DefaultAccountantName => "C.P.C. Valeria Domínguez Garza";
    public string DefaultProfessionalLicense => "CP-982144-VTX";
    public string DefaultAuthorizerName => "Lic. Fernando Elizondo (CFO)";
    public string DefaultAuthorizerPosition => "Director Corporativo de Finanzas";
    public string DefaultStrictClosingControl => "SI";
    public string DefaultMonthlyGraceDaysParam => "5";
    public decimal DefaultNetRevenueKpi => 6850000m;
    public decimal DefaultGrossProfitKpi => 2603000m;
    public decimal DefaultOperatingIncomeKpi => 1438500m;
    public decimal DefaultNetIncomeKpi => 1006950m;
    public decimal DefaultTotalAssetsKpi => 45200000m;
    public decimal DefaultTotalLiabilitiesKpi => 15820000m;
    public decimal DefaultBaseMonthRevenue => 650000m;
    public decimal GetInitialAccountBalance(string accountNumber) => accountNumber switch
    {
        "1101-001" => 8500000m,
        "1102-001" => 14200000m,
        "1201-001" => 22500000m,
        "2101-001" => 15820000m,
        "3101-001" => 20000000m,
        "3201-001" => 9380000m,
        _ => 2000000m
    };

    public Result<bool> ValidateFinancialStatementPublishing(
        string statementType,
        int fiscalYear,
        int fiscalMonth,
        decimal totalAssets,
        decimal totalLiabilitiesAndEquity,
        string? approvalTokenHmac)
    {
        if (fiscalYear < 2000 || fiscalYear > 2100)
            return Result<bool>.Failure("El ejercicio fiscal especificado no es válido.", "FIN_INVALID_YEAR");

        if (fiscalMonth < 1 || fiscalMonth > 13)
            return Result<bool>.Failure("El periodo mensual debe estar entre 1 y 13.", "FIN_INVALID_MONTH");

        if (RequireHmacSha256ApprovalForFinancialStatements && string.IsNullOrWhiteSpace(approvalTokenHmac))
        {
            return Result<bool>.Failure(
                "Se requiere token de autorización del Director de Finanzas para publicar estados financieros bajo política especializada.",
                "VTX_FINANCIAL_APPROVAL_REQUIRED");
        }

        if (statementType.Equals("BalanceGeneral", StringComparison.OrdinalIgnoreCase))
        {
            decimal diff = Math.Abs(totalAssets - totalLiabilitiesAndEquity);
            if (diff > 0.001m)
            {
                return Result<bool>.Failure(
                    $"Control Interno: El Balance General presenta descuadre absoluto. Activo (${totalAssets:N2}) != Pasivo + Capital (${totalLiabilitiesAndEquity:N2}). Diferencia: ${diff:N2}.",
                    "VTX_SOX_UNBALANCED_SHEET");
            }
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateAccountingPeriodClosure(
        int fiscalYear,
        int fiscalMonth,
        bool hasUnbalancedEntries,
        string? authorizationTokenHmac)
    {
        if (hasUnbalancedEntries)
        {
            return Result<bool>.Failure(
                "Bloqueo: No se permite el cierre contable con pólizas desbalanceadas o en estatus borrador.",
                "VTX_SOX_UNBALANCED_POLICIES");
        }

        if (string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                "El cierre del periodo contable bajo política especializada requiere token de aprobación del Contralor General.",
                "VTX_SOX_CLOSING_APPROVAL_REQUIRED");
        }

        return Result<bool>.Success(true);
    }

    public Result<bool> ValidateAccountMovementReclassification(
        decimal amountMxn,
        string sourceAccount,
        string targetAccount,
        string? authorizationTokenHmac)
    {
        if (amountMxn <= 0m)
            return Result<bool>.Failure("El importe a reclasificar debe ser mayor a cero.", "FIN_INVALID_AMOUNT");

        if (string.IsNullOrWhiteSpace(sourceAccount) || string.IsNullOrWhiteSpace(targetAccount))
            return Result<bool>.Failure("Las cuentas de origen y destino son obligatorias.", "FIN_ACCOUNTS_REQUIRED");

        if (amountMxn >= ThresholdAmountForDualSignatureReclassificationMxn && string.IsNullOrWhiteSpace(authorizationTokenHmac))
        {
            return Result<bool>.Failure(
                $"Control especializado: Reclasificaciones mayores o iguales a ${ThresholdAmountForDualSignatureReclassificationMxn:N2} MXN requieren firma dual con token de autorización.",
                "VTX_RECLASSIFICATION_APPROVAL_REQUIRED");
        }

        return Result<bool>.Success(true);
    }
}
