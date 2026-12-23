using System;

namespace Vortex.Domain.Policies
{
        public interface IPayrollFiscalPolicy
    {
        int CompanyId { get; }
        string PolicyName { get; }
        bool UsesCanacarAgreementForOperators { get; }
        decimal MinimumWageFloor { get; }
        bool RequiresCryptoTokenForSuaExport { get; }
        string RiskClassAssigned { get; }
        decimal GrossUpTolerance { get; }
        int BonusDaysDefault { get; }

                (bool IsValid, string Message) ValidateSbcChange(decimal previousSbc, decimal newSbc, string? cryptoToken);
    }

        public class PayrollFiscalDefaultPolicy : IPayrollFiscalPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
        public string PolicyName => "Vortex - Estándar LFT / IMSS General";
        public bool UsesCanacarAgreementForOperators => false;
        public decimal MinimumWageFloor => 278.80m; 
        public bool RequiresCryptoTokenForSuaExport => false;
        public string RiskClassAssigned => "V"; 
        public decimal GrossUpTolerance => 0.05m;
        public int BonusDaysDefault => 15;

        public (bool IsValid, string Message) ValidateSbcChange(decimal previousSbc, decimal newSbc, string? cryptoToken)
        {
            if (newSbc < MinimumWageFloor)
            {
                return (false, $"El SBC no puede ser inferior al salario mínimo de ley (${MinimumWageFloor:N2} MXN).");
            }
            return (true, "Validación estándar aprobada.");
        }
    }

        public class PayrollFiscalSpecializedPolicy : IPayrollFiscalPolicy
    {
        public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
        public string PolicyName => "Vortex - Operación Especializada & Convenio CANACAR";
        public bool UsesCanacarAgreementForOperators => true;
        public decimal MinimumWageFloor => 350.00m; 
        public bool RequiresCryptoTokenForSuaExport => true;
        public string RiskClassAssigned => "V";
        public decimal GrossUpTolerance => 0.01m;
        public int BonusDaysDefault => 30; 

        public (bool IsValid, string Message) ValidateSbcChange(decimal previousSbc, decimal newSbc, string? cryptoToken)
        {
            if (newSbc < MinimumWageFloor)
            {
                return (false, $"El SBC no cumple con el tabulador contractual especializado (${MinimumWageFloor:N2} MXN).");
            }

            if (previousSbc > 0)
            {
                var percentageChange = Math.Abs((newSbc - previousSbc) / previousSbc);
                if (percentageChange > 0.20m && string.IsNullOrWhiteSpace(cryptoToken))
                {
                    return (false, "Modificación de SBC con variación mayor al 20% requiere token de autorización gerencial.");
                }
            }

            return (true, "Validación especializada aprobada.");
        }
    }
}
