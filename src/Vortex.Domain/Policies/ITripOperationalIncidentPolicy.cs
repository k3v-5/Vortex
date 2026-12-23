using System;

namespace Vortex.Domain.Policies;

public interface ITripOperationalIncidentPolicy
{
    int CompanyId { get; }

        int MaxNotificationGraceMinutes { get; }

        bool RequirePoliceReportOnRoadAccidents { get; }

        decimal AutoApprovalPenaltyThreshold { get; }

        (string Severity, bool RequiresEscalation, bool RequiresCustomerNotice) AssessIncidentSeverity(
        string incidentTypeCode,
        int estimatedDelayMinutes,
        decimal estimatedEconomicCost);

        decimal CalculateSlaDelayPenalty(
        int delayMinutes,
        int allowedGraceMinutes,
        decimal penaltyPerHour,
        decimal maxCapAmount,
        bool isExemptForceMajeure);
}

public class DefaultTripOperationalIncidentPolicy : ITripOperationalIncidentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public int MaxNotificationGraceMinutes => 30;
    public bool RequirePoliceReportOnRoadAccidents => false;
    public decimal AutoApprovalPenaltyThreshold => 2500.00m;

    public (string Severity, bool RequiresEscalation, bool RequiresCustomerNotice) AssessIncidentSeverity(
        string incidentTypeCode,
        int estimatedDelayMinutes,
        decimal estimatedEconomicCost)
    {
        if (incidentTypeCode == "ACCIDENTE_CARRETERA" || incidentTypeCode == "ROBO_ASALTO" || estimatedDelayMinutes >= 240 || estimatedEconomicCost >= 20000.00m)
        {
            return ("CRITICA", true, true);
        }

        if (estimatedDelayMinutes >= 120 || estimatedEconomicCost >= 5000.00m || incidentTypeCode == "RECHAZO_MERCANCIA")
        {
            return ("ALTA", true, true);
        }

        if (estimatedDelayMinutes >= 45 || estimatedEconomicCost >= 1000.00m)
        {
            return ("MEDIA", false, true);
        }

        return ("BAJA", false, false);
    }

    public decimal CalculateSlaDelayPenalty(
        int delayMinutes,
        int allowedGraceMinutes,
        decimal penaltyPerHour,
        decimal maxCapAmount,
        bool isExemptForceMajeure)
    {
        if (isExemptForceMajeure) return 0m;
        if (delayMinutes <= allowedGraceMinutes) return 0m;

        var excessMinutes = delayMinutes - allowedGraceMinutes;
        var excessHours = (decimal)Math.Ceiling(excessMinutes / 60.0);
        var totalPenalty = excessHours * penaltyPerHour;

        return maxCapAmount > 0 ? Math.Min(totalPenalty, maxCapAmount) : totalPenalty;
    }
}

public class StrictProfileTripOperationalIncidentPolicy : ITripOperationalIncidentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public int MaxNotificationGraceMinutes => 15; 
    public bool RequirePoliceReportOnRoadAccidents => true;
    public decimal AutoApprovalPenaltyThreshold => 5000.00m;

    public (string Severity, bool RequiresEscalation, bool RequiresCustomerNotice) AssessIncidentSeverity(
        string incidentTypeCode,
        int estimatedDelayMinutes,
        decimal estimatedEconomicCost)
    {

        if (incidentTypeCode == "ACCIDENTE_CARRETERA" || incidentTypeCode == "ROBO_ASALTO" || estimatedDelayMinutes >= 60 || estimatedEconomicCost >= 10000.00m)
        {
            return ("CRITICA", true, true);
        }

        if (estimatedDelayMinutes >= 30 || estimatedEconomicCost >= 2500.00m || incidentTypeCode == "RECHAZO_MERCANCIA")
        {
            return ("ALTA", true, true);
        }

        if (estimatedDelayMinutes >= 15 || estimatedEconomicCost >= 500.00m)
        {
            return ("MEDIA", false, true);
        }

        return ("BAJA", false, true); 
    }

    public decimal CalculateSlaDelayPenalty(
        int delayMinutes,
        int allowedGraceMinutes,
        decimal penaltyPerHour,
        decimal maxCapAmount,
        bool isExemptForceMajeure)
    {
        if (isExemptForceMajeure) return 0m;
        if (delayMinutes <= allowedGraceMinutes) return 0m;

        var excessMinutes = delayMinutes - allowedGraceMinutes;
        var excessHours = (decimal)Math.Ceiling(excessMinutes / 60.0);
        var totalPenalty = excessHours * penaltyPerHour;

        return maxCapAmount > 0 ? Math.Min(totalPenalty, maxCapAmount) : totalPenalty;
    }
}
