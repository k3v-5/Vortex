namespace Vortex.Domain.Policies;

public interface ISeveranceSettlementPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

        decimal VacationPremiumPercentage { get; }

        bool StrictFifteenYearsSeniorityForResignation { get; }

        decimal HmacThresholdAmount { get; }

        bool RequiresLaborConciliationRatification { get; }

        decimal SeniorityDailySalaryCapSmg { get; }

        decimal UnitHandoverBonusAmount { get; }

        (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
        decimal totalNetPayable,
        bool isFullSeverance,
        string? hmacToken,
        string? laborConciliationFolio);
}

public class SeveranceSettlementDefaultPolicy : ISeveranceSettlementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex Standard LFT Severance Policy";
    public decimal VacationPremiumPercentage => 0.25m; 
    public bool StrictFifteenYearsSeniorityForResignation => true; 
    public decimal HmacThresholdAmount => 30000m; 
    public bool RequiresLaborConciliationRatification => false; 
    public decimal SeniorityDailySalaryCapSmg => 557.60m; 
    public decimal UnitHandoverBonusAmount => 0m;

    public (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
        decimal totalNetPayable,
        bool isFullSeverance,
        string? hmacToken,
        string? laborConciliationFolio)
    {
        if (totalNetPayable > HmacThresholdAmount && string.IsNullOrWhiteSpace(hmacToken))
        {
            return (false, $"Importe de finiquito (${totalNetPayable:N2} MXN) excede el umbral de ${HmacThresholdAmount:N2} MXN y requiere Token de autorización gerencial.");
        }

        return (true, null);
    }
}

public class SeveranceSettlementSpecializedPolicy : ISeveranceSettlementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex Specialized High-Security Severance Policy";
    public decimal VacationPremiumPercentage => 0.35m; 
    public bool StrictFifteenYearsSeniorityForResignation => false; 
    public decimal HmacThresholdAmount => 15000m; 
    public bool RequiresLaborConciliationRatification => true; 
    public decimal SeniorityDailySalaryCapSmg => 749.58m; 
    public decimal UnitHandoverBonusAmount => 3000m; 

    public (bool IsValid, string? ErrorMessage) ValidateSettlementAuthorization(
        decimal totalNetPayable,
        bool isFullSeverance,
        string? hmacToken,
        string? laborConciliationFolio)
    {

        if (totalNetPayable >= HmacThresholdAmount && string.IsNullOrWhiteSpace(hmacToken))
        {
            return (false, $"Liquidación por ${totalNetPayable:N2} MXN requiere Token de autorización gerencial validado por Contraloría y Dirección Legal.");
        }

        if (isFullSeverance && string.IsNullOrWhiteSpace(laborConciliationFolio))
        {
            return (false, "Para procesar una Liquidación Indemnizatoria completa (Art. 48/50 LFT) es mandatorio capturar el Folio de Ratificación del Convenio ante el Centro Federal de Conciliación y Registro Laboral (CFCRL).");
        }

        return (true, null);
    }
}
