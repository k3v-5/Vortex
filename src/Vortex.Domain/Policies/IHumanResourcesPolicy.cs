using System;

namespace Vortex.Domain.Policies;

public interface IHumanResourcesPolicy
{
    int CalculateEntitledVacationDays(int seniorityYears);
    decimal GetVacationBonusPercentage();
    int GetEntitledAnnualBonusDays();
    int GetDaysAdvanceNoticeForVacations();
    bool RequiresBackupDriverForVacation();
    int GetUnjustifiedAbsenceToleranceBeforeSanction();
    bool RequiresImssDigitalValidation();
    decimal CalculateUmaExemptionAmount(decimal umaDailyValue, int factor);
}

public class DefaultHumanResourcesPolicy : IHumanResourcesPolicy
{
    public int CalculateEntitledVacationDays(int seniorityYears)
    {
        if (seniorityYears <= 0) return 0;
        if (seniorityYears == 1) return 12;
        if (seniorityYears == 2) return 14;
        if (seniorityYears == 3) return 16;
        if (seniorityYears == 4) return 18;
        if (seniorityYears == 5) return 20;
        if (seniorityYears <= 10) return 22;
        if (seniorityYears <= 15) return 24;
        if (seniorityYears <= 20) return 26;
        if (seniorityYears <= 25) return 28;
        if (seniorityYears <= 30) return 30;
        return 32;
    }

    public decimal GetVacationBonusPercentage() => 25.0m;

    public int GetEntitledAnnualBonusDays() => 15;

    public int GetDaysAdvanceNoticeForVacations() => 7;

    public bool RequiresBackupDriverForVacation() => false;

    public int GetUnjustifiedAbsenceToleranceBeforeSanction() => 3;

    public bool RequiresImssDigitalValidation() => false;

    public decimal CalculateUmaExemptionAmount(decimal umaDailyValue, int factor)
    {
        return Math.Round(umaDailyValue * factor, 2);
    }
}

public class StrictProfileHumanResourcesPolicy : IHumanResourcesPolicy
{
    public int CalculateEntitledVacationDays(int seniorityYears)
    {
        if (seniorityYears <= 0) return 0;

        int baseDays;
        if (seniorityYears == 1) baseDays = 12;
        else if (seniorityYears == 2) baseDays = 14;
        else if (seniorityYears == 3) baseDays = 16;
        else if (seniorityYears == 4) baseDays = 18;
        else if (seniorityYears == 5) baseDays = 20;
        else if (seniorityYears <= 10) baseDays = 22;
        else if (seniorityYears <= 15) baseDays = 24;
        else if (seniorityYears <= 20) baseDays = 26;
        else if (seniorityYears <= 25) baseDays = 28;
        else if (seniorityYears <= 30) baseDays = 30;
        else baseDays = 32;

        return baseDays + 2;
    }

    public decimal GetVacationBonusPercentage() => 50.0m;

    public int GetEntitledAnnualBonusDays() => 30;

    public int GetDaysAdvanceNoticeForVacations() => 15;

    public bool RequiresBackupDriverForVacation() => true;

    public int GetUnjustifiedAbsenceToleranceBeforeSanction() => 1;

    public bool RequiresImssDigitalValidation() => true;

    public decimal CalculateUmaExemptionAmount(decimal umaDailyValue, int factor)
    {
        return Math.Round(umaDailyValue * factor, 2);
    }
}
