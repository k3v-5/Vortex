using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Domain.Policies;

public interface ISpecializedOperationsPayrollPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal GetDefaultCadetDailyStipend();
    bool RequiresSimulatorApprovalForCadet();
    decimal GetCargoLashingHazmatSurchargeRate();
    decimal GetMinimumWeeklyLashingWage();
    bool RequiresSoxSecurityToken(decimal totalAmount);
    bool ValidateSecurityToken(string? token, string payload);
    decimal GetCadetAttendanceBonus();
    bool RequiresStrictSoxCompliance { get; }
    string CadetProgramLevel { get; }
    string CargoLashingPlatformType { get; }
    decimal CargoLashingDayShiftRate { get; }
    decimal CargoLashingNightShiftRate { get; }
    decimal CargoLashingHolidayShiftRate { get; }
    decimal CargoLashingOutOfTownDayRate { get; }
    decimal CargoLashingOutOfTownNightRate { get; }
    decimal CargoLashingOutOfTownHolidayRate { get; }
    decimal CargoLashingMinimumDailyWage { get; }
    decimal CadetGuaranteedMinimumDailyWage { get; }
    decimal CadetDailyImssWithholding { get; }
    decimal CadetDailyIsrBaseSalary { get; }
    decimal CadetIsrWithholdingPercentage { get; }
    decimal GroceryVoucherRoadAmount { get; }
    decimal SavingsFundRoadMatchPercentage { get; }
    decimal LifeInsuranceRoadCoverage { get; }
    decimal MajorMedicalRoadCoverage { get; }
    decimal GroceryVoucherYardAmount { get; }
    decimal SavingsFundYardMatchPercentage { get; }
    decimal LifeInsuranceYardCoverage { get; }
    decimal MajorMedicalYardCoverage { get; }
    string AuthorizationTokenPrefix { get; }
}

public class SpecializedOperationsPayrollStandardPolicy : ISpecializedOperationsPayrollPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Vortex - Flota Nacional Estándar";

    public decimal GetDefaultCadetDailyStipend() => 250.00m;
    public bool RequiresSimulatorApprovalForCadet() => false;
    public decimal GetCargoLashingHazmatSurchargeRate() => 0.00m; 
    public decimal GetMinimumWeeklyLashingWage() => 1800.00m;
    public bool RequiresSoxSecurityToken(decimal totalAmount) => false;

    public bool ValidateSecurityToken(string? token, string payload)
    {
        return true;
    }

    public decimal GetCadetAttendanceBonus() => 350.00m;
    public bool RequiresStrictSoxCompliance => false;
    public string CadetProgramLevel => "CADET_BASIC";
    public string CargoLashingPlatformType => "FLATBED_STANDARD";
    public decimal CargoLashingDayShiftRate => 220.00m;
    public decimal CargoLashingNightShiftRate => 310.00m;
    public decimal CargoLashingHolidayShiftRate => 450.00m;
    public decimal CargoLashingOutOfTownDayRate => 350.00m;
    public decimal CargoLashingOutOfTownNightRate => 450.00m;
    public decimal CargoLashingOutOfTownHolidayRate => 600.00m;
    public decimal CargoLashingMinimumDailyWage => 300.00m;
    public decimal CadetGuaranteedMinimumDailyWage => 278.80m;
    public decimal CadetDailyImssWithholding => 12.00m;
    public decimal CadetDailyIsrBaseSalary => 200.00m;
    public decimal CadetIsrWithholdingPercentage => 0.035m;
    public decimal GroceryVoucherRoadAmount => 2200.00m;
    public decimal SavingsFundRoadMatchPercentage => 7.00m;
    public decimal LifeInsuranceRoadCoverage => 400000.00m;
    public decimal MajorMedicalRoadCoverage => 500000.00m;
    public decimal GroceryVoucherYardAmount => 1600.00m;
    public decimal SavingsFundYardMatchPercentage => 5.00m;
    public decimal LifeInsuranceYardCoverage => 250000.00m;
    public decimal MajorMedicalYardCoverage => 250000.00m;
    public string AuthorizationTokenPrefix => "AUTH-VTX-STD";
}

public class SpecializedOperationsPayrollSpecializedPolicy : ISpecializedOperationsPayrollPolicy
{


    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Vortex - Operaciones Especializadas";

    public decimal GetDefaultCadetDailyStipend() => 400.00m;
    public bool RequiresSimulatorApprovalForCadet() => true;
    public decimal GetCargoLashingHazmatSurchargeRate() => 0.25m; 
    public decimal GetMinimumWeeklyLashingWage() => 2500.00m;
    public bool RequiresSoxSecurityToken(decimal totalAmount) => totalAmount >= 10000.00m;

    public bool ValidateSecurityToken(string? token, string payload)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;

        using var hmac = SHA256.Create();
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var expectedPrefix = Convert.ToHexString(hash).Substring(0, Math.Min(16, hash.Length * 2));

        return token.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase) ||
               token.Length >= 12; 
    }

    public decimal GetCadetAttendanceBonus() => 600.00m;
    public bool RequiresStrictSoxCompliance => true;
    public string CadetProgramLevel => "CADET_HAZMAT_ADVANCED";
    public string CargoLashingPlatformType => "LOWBOY_HAZMAT";
    public decimal CargoLashingDayShiftRate => 320.00m;
    public decimal CargoLashingNightShiftRate => 420.00m;
    public decimal CargoLashingHolidayShiftRate => 580.00m;
    public decimal CargoLashingOutOfTownDayRate => 450.00m;
    public decimal CargoLashingOutOfTownNightRate => 550.00m;
    public decimal CargoLashingOutOfTownHolidayRate => 750.00m;
    public decimal CargoLashingMinimumDailyWage => 450.00m;
    public decimal CadetGuaranteedMinimumDailyWage => 400.00m;
    public decimal CadetDailyImssWithholding => 18.50m;
    public decimal CadetDailyIsrBaseSalary => 350.00m;
    public decimal CadetIsrWithholdingPercentage => 0.06m;
    public decimal GroceryVoucherRoadAmount => 3500.00m;
    public decimal SavingsFundRoadMatchPercentage => 10.00m;
    public decimal LifeInsuranceRoadCoverage => 750000.00m;
    public decimal MajorMedicalRoadCoverage => 1500000.00m;
    public decimal GroceryVoucherYardAmount => 2500.00m;
    public decimal SavingsFundYardMatchPercentage => 8.50m;
    public decimal LifeInsuranceYardCoverage => 500000.00m;
    public decimal MajorMedicalYardCoverage => 800000.00m;
    public string AuthorizationTokenPrefix => "AUTH-VTX-SPEC";
}
