using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ISeverancePolicy
{
    bool RequiresConstitutionalIndemnity(TerminationType type);
    bool Requires20DaysPerYearIndemnity(TerminationType type);
    bool RequiresSeniorityPremium(TerminationType type, int seniorityYears);
    decimal CalculateSeniorityPremiumDailySalaryCap(decimal dailySalary, decimal minimumDailyWage);
    decimal GetGratificationBonusAmount(TerminationType type, decimal dailySalary);
    bool RequiresMandatoryCfcrlRatification(TerminationType type, decimal netAmount);
    bool RequiresLegalDepartmentSignoff();
    decimal CalculateExemptSeveranceAmount(decimal umaDailyValue, int seniorityYears);
}

public class DefaultSeverancePolicy : ISeverancePolicy
{
    public bool RequiresConstitutionalIndemnity(TerminationType type)
    {
        return type == TerminationType.DespidoInjustificadoArt48;
    }

    public bool Requires20DaysPerYearIndemnity(TerminationType type)
    {
        return type == TerminationType.DespidoInjustificadoArt48;
    }

    public bool RequiresSeniorityPremium(TerminationType type, int seniorityYears)
    {

        if (type == TerminationType.DespidoInjustificadoArt48 ||
            type == TerminationType.SeparacionJustificadaArt47 ||
            type == TerminationType.MutuoConsentimiento ||
            type == TerminationType.IncapacidadPermanente)
        {
            return true;
        }

        return seniorityYears >= 15;
    }

    public decimal CalculateSeniorityPremiumDailySalaryCap(decimal dailySalary, decimal minimumDailyWage)
    {

        decimal doubleMinimumWage = minimumDailyWage * 2m;
        return Math.Min(dailySalary, doubleMinimumWage);
    }

    public decimal GetGratificationBonusAmount(TerminationType type, decimal dailySalary)
    {
        return 0m; 
    }

    public bool RequiresMandatoryCfcrlRatification(TerminationType type, decimal netAmount)
    {
        return type == TerminationType.DespidoInjustificadoArt48 || netAmount >= 100000m;
    }

    public bool RequiresLegalDepartmentSignoff()
    {
        return false; 
    }

    public decimal CalculateExemptSeveranceAmount(decimal umaDailyValue, int seniorityYears)
    {

        int effectiveYears = Math.Max(1, seniorityYears);
        return Math.Round(umaDailyValue * 90m * effectiveYears, 2);
    }
}

public class StrictProfileSeverancePolicy : ISeverancePolicy
{
    public bool RequiresConstitutionalIndemnity(TerminationType type)
    {
        return type == TerminationType.DespidoInjustificadoArt48;
    }

    public bool Requires20DaysPerYearIndemnity(TerminationType type)
    {
        return type == TerminationType.DespidoInjustificadoArt48;
    }

    public bool RequiresSeniorityPremium(TerminationType type, int seniorityYears)
    {

        if (type == TerminationType.DespidoInjustificadoArt48 ||
            type == TerminationType.SeparacionJustificadaArt47 ||
            type == TerminationType.MutuoConsentimiento ||
            type == TerminationType.IncapacidadPermanente)
        {
            return true;
        }

        return seniorityYears >= 5;
    }

    public decimal CalculateSeniorityPremiumDailySalaryCap(decimal dailySalary, decimal minimumDailyWage)
    {

        return dailySalary;
    }

    public decimal GetGratificationBonusAmount(TerminationType type, decimal dailySalary)
    {

        if (type == TerminationType.MutuoConsentimiento || type == TerminationType.JubilacionRetiro)
        {
            return Math.Round(dailySalary * 15m, 2);
        }

        return 0m;
    }

    public bool RequiresMandatoryCfcrlRatification(TerminationType type, decimal netAmount)
    {
        return true; 
    }

    public bool RequiresLegalDepartmentSignoff()
    {
        return true; 
    }

    public decimal CalculateExemptSeveranceAmount(decimal umaDailyValue, int seniorityYears)
    {
        int effectiveYears = Math.Max(1, seniorityYears);
        return Math.Round(umaDailyValue * 90m * effectiveYears, 2);
    }
}
