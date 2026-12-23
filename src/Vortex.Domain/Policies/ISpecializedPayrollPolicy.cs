using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface ISpecializedPayrollPolicy
{
    int CompanyId { get; }

        int GetStatutoryBonusDays();

        bool RequiresCryptographicAuthorizationForDisbursement();

        decimal GetBonusExemptUmas();

        decimal GetPtuExemptUmas();

        decimal CalculateCappedPtu(decimal rawPtu, decimal monthlySalary, decimal priorThreeYearsAverage);

        string GenerateCryptographicProof(string folio, decimal amount, string user);
}

public class SpecializedPayrollDefaultPolicy : ISpecializedPayrollPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;

    public int GetStatutoryBonusDays() => 15;

    public bool RequiresCryptographicAuthorizationForDisbursement() => false;

    public decimal GetBonusExemptUmas() => 30.0m;

    public decimal GetPtuExemptUmas() => 15.0m;

    public decimal CalculateCappedPtu(decimal rawPtu, decimal monthlySalary, decimal priorThreeYearsAverage)
    {
        var threeMonthsCap = monthlySalary * 3.0m;
        var highestCap = Math.Max(threeMonthsCap, priorThreeYearsAverage);
        return Math.Min(rawPtu, highestCap);
    }

    public string GenerateCryptographicProof(string folio, decimal amount, string user)
    {
        return $"VTX-PROOF-{folio}-{amount:F2}-{DateTime.UtcNow:yyyyMMdd}";
    }
}

public class SpecializedPayrollSpecializedPolicy : ISpecializedPayrollPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;

    public int GetStatutoryBonusDays() => 30;

    public bool RequiresCryptographicAuthorizationForDisbursement() => true;

    public decimal GetBonusExemptUmas() => 30.0m;

    public decimal GetPtuExemptUmas() => 15.0m;

    public decimal CalculateCappedPtu(decimal rawPtu, decimal monthlySalary, decimal priorThreeYearsAverage)
    {
        var threeMonthsCap = monthlySalary * 3.0m;
        var highestCap = Math.Max(threeMonthsCap, priorThreeYearsAverage);
        return Math.Min(rawPtu, highestCap);
    }

    public string GenerateCryptographicProof(string folio, decimal amount, string user)
    {
        var rawData = $"VTX-PAYROLL-PROOF:{folio}:{amount:F2}:{user}:{DateTime.UtcNow:yyyyMMddHHmmss}";
        using var hmac = SHA256.Create();
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToHexString(hash);
    }
}
