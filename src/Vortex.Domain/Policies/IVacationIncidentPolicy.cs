using System;

namespace Vortex.Domain.Policies;

public interface IVacationIncidentPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    decimal GetVacationBonusRate();
    int CalculateEarnedVacationDays(int seniorityYears);
    bool RequiresDualApproval();
    int GetMaxConsecutiveVacationDaysWithoutSpecialPermit();
    decimal CalculateHolidayOvertimeMultiplier();
    decimal CalculateVacationBonus(decimal dailySalary, int vacationDays);
    (bool IsValid, string Reason) ValidateVacationRequest(int seniorityYears, int requestedDays, int currentBalance);
}

public class DefaultVacationIncidentPolicy : IVacationIncidentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Política Estándar Vacaciones Dignas LFT (Vortex Transportes)";

    public decimal GetVacationBonusRate() => 0.25m; 

    public int CalculateEarnedVacationDays(int seniorityYears)
    {
        if (seniorityYears <= 0) return 0;

        return seniorityYears switch
        {
            1 => 12,
            2 => 14,
            3 => 16,
            4 => 18,
            5 => 20,
            <= 10 => 22,
            <= 15 => 24,
            <= 20 => 26,
            <= 25 => 28,
            <= 30 => 30,
            _ => 32
        };
    }

    public bool RequiresDualApproval() => false;

    public int GetMaxConsecutiveVacationDaysWithoutSpecialPermit() => 12;

    public decimal CalculateHolidayOvertimeMultiplier() => 2.0m; 

    public decimal CalculateVacationBonus(decimal dailySalary, int vacationDays)
    {
        if (dailySalary <= 0 || vacationDays <= 0) return 0m;
        var bonus = dailySalary * vacationDays * GetVacationBonusRate();
        return Math.Round(bonus, 2, MidpointRounding.AwayFromZero);
    }

    public (bool IsValid, string Reason) ValidateVacationRequest(int seniorityYears, int requestedDays, int currentBalance)
    {
        if (requestedDays <= 0)
            return (false, "Los días solicitados deben ser mayores a 0.");

        if (requestedDays > currentBalance)
            return (false, $"Días solicitados ({requestedDays}) exceden el saldo vacacional disponible ({currentBalance} días).");

        return (true, "Solicitud conforme a política estándar.");
    }
}

public class StrictProfileVacationIncidentPolicy : IVacationIncidentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Política Superior Vortex Logistics Seguridad / FAST";

    public decimal GetVacationBonusRate() => 0.50m; 

    public int CalculateEarnedVacationDays(int seniorityYears)
    {
        if (seniorityYears <= 0) return 0;

        int lftBase = seniorityYears switch
        {
            1 => 12,
            2 => 14,
            3 => 16,
            4 => 18,
            5 => 20,
            <= 10 => 22,
            <= 15 => 24,
            <= 20 => 26,
            <= 25 => 28,
            <= 30 => 30,
            _ => 32
        };

        return lftBase + 2;
    }

    public bool RequiresDualApproval() => true; 

    public int GetMaxConsecutiveVacationDaysWithoutSpecialPermit() => 14;

    public decimal CalculateHolidayOvertimeMultiplier() => 2.5m; 

    public decimal CalculateVacationBonus(decimal dailySalary, int vacationDays)
    {
        if (dailySalary <= 0 || vacationDays <= 0) return 0m;
        var bonus = dailySalary * vacationDays * GetVacationBonusRate();
        return Math.Round(bonus, 2, MidpointRounding.AwayFromZero);
    }

    public (bool IsValid, string Reason) ValidateVacationRequest(int seniorityYears, int requestedDays, int currentBalance)
    {
        if (requestedDays <= 0)
            return (false, "Los días solicitados deben ser mayores a 0.");

        if (requestedDays > currentBalance)
            return (false, $"Días solicitados ({requestedDays}) exceden el saldo vacacional disponible ({currentBalance} días).");

        return (true, "Solicitud validada conforme a política superior Vortex Seguridad.");
    }
}
