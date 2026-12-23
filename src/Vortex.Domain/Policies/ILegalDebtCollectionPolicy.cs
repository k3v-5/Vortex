namespace Vortex.Domain.Policies;

public interface ILegalDebtCollectionPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    int OverdueDaysToLegalThreshold { get; }
    decimal DefaultMonthlyMoratoriumInterestRate { get; }
    decimal MaxDiscountQuitaPercentage { get; }
    int MaxInstallmentsMonthsAllowed { get; }
    bool RequiresPromissoryNotesBacking { get; }
    string CryptoSealPrefix { get; }

    bool CanAuthorizeQuita(decimal debtAmount, decimal discountQuitaAmount);
    decimal CalculateMoratoriumInterest(decimal principalAmount, int overdueDays);
}

public class DefaultLegalDebtCollectionPolicy : ILegalDebtCollectionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Política Estándar de Cobranza Legal y Recuperación de Cartera";
    public int OverdueDaysToLegalThreshold => 90; 
    public decimal DefaultMonthlyMoratoriumInterestRate => 3.0m; 
    public decimal MaxDiscountQuitaPercentage => 10.0m; 
    public int MaxInstallmentsMonthsAllowed => 12; 
    public bool RequiresPromissoryNotesBacking => true;
    public string CryptoSealPrefix => "VTX-LEGAL-LITIGATION-STD";

    public bool CanAuthorizeQuita(decimal debtAmount, decimal discountQuitaAmount)
    {
        if (debtAmount <= 0) return false;
        var percentage = (discountQuitaAmount / debtAmount) * 100m;
        return percentage <= MaxDiscountQuitaPercentage;
    }

    public decimal CalculateMoratoriumInterest(decimal principalAmount, int overdueDays)
    {
        if (principalAmount <= 0 || overdueDays <= 0) return 0m;
        var dailyRate = (DefaultMonthlyMoratoriumInterestRate / 100m) / 30m;
        return Math.Round(principalAmount * dailyRate * overdueDays, 2);
    }
}

public class StrictProfileLegalDebtCollectionPolicy : ILegalDebtCollectionPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Política Especializada de Cobranza Legal y Recuperación";
    public int OverdueDaysToLegalThreshold => 60; 
    public decimal DefaultMonthlyMoratoriumInterestRate => 4.5m; 
    public decimal MaxDiscountQuitaPercentage => 0.0m; 
    public int MaxInstallmentsMonthsAllowed => 6; 
    public bool RequiresPromissoryNotesBacking => true; 
    public string CryptoSealPrefix => "VTX-LEGAL-LITIGATION-SPEC";

    public bool CanAuthorizeQuita(decimal debtAmount, decimal discountQuitaAmount)
    {
        return discountQuitaAmount <= 0.001m;
    }

    public decimal CalculateMoratoriumInterest(decimal principalAmount, int overdueDays)
    {
        if (principalAmount <= 0 || overdueDays <= 0) return 0m;
        var dailyRate = (DefaultMonthlyMoratoriumInterestRate / 100m) / 30m;
        return Math.Round(principalAmount * dailyRate * overdueDays, 2);
    }
}
