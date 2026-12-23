using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultIsoQualityAndCompliancePolicy : IIsoQualityAndCompliancePolicy
{
    public int GetDefaultRetentionYears(string hierarchyLevel)
    {
        if (string.IsNullOrWhiteSpace(hierarchyLevel))
            return 5;

        var lower = hierarchyLevel.ToLowerInvariant();
        if (lower.Contains("manual") || lower.Contains("nivel 1"))
            return 10;
        if (lower.Contains("procedimiento") || lower.Contains("nivel 2"))
            return 5;
        if (lower.Contains("formato") || lower.Contains("registro"))
            return 3;

        return 5;
    }

    public bool IsWatermarkMandatoryForUncontrolledCopies(int companyId) => false;

    public bool RequireDualApprovalForDocumentRelease(string hierarchyLevel)
    {
        if (string.IsNullOrWhiteSpace(hierarchyLevel))
            return false;

        var lower = hierarchyLevel.ToLowerInvariant();
        return lower.Contains("manual") || lower.Contains("nivel 1");
    }

    public decimal GetVolumetricExpansionTolerancePercentage(string fuelOrCargoType)
    {
        if (string.IsNullOrWhiteSpace(fuelOrCargoType))
            return 0.50m;

        var lower = fuelOrCargoType.ToLowerInvariant();
        if (lower.Contains("gasolina"))
            return 1.00m;

        return 0.50m; 
    }

    public bool ValidateDeliverySlaCompliance(DateTime scheduledDate, DateTime estimatedDate)
    {

        return estimatedDate <= scheduledDate.AddHours(2);
    }
}

public class StrictProfileIsoQualityAndCompliancePolicy : IIsoQualityAndCompliancePolicy
{
    public int GetDefaultRetentionYears(string hierarchyLevel)
    {
        if (string.IsNullOrWhiteSpace(hierarchyLevel))
            return 10;

        var lower = hierarchyLevel.ToLowerInvariant();
        if (lower.Contains("manual") || lower.Contains("nivel 1"))
            return 15;
        if (lower.Contains("procedimiento") || lower.Contains("nivel 2"))
            return 10;
        if (lower.Contains("formato") || lower.Contains("registro"))
            return 5;

        return 10;
    }

    public bool IsWatermarkMandatoryForUncontrolledCopies(int companyId) => true;

    public bool RequireDualApprovalForDocumentRelease(string hierarchyLevel) => true;

    public decimal GetVolumetricExpansionTolerancePercentage(string fuelOrCargoType)
    {

        return 0.25m;
    }

    public bool ValidateDeliverySlaCompliance(DateTime scheduledDate, DateTime estimatedDate)
    {

        return estimatedDate <= scheduledDate;
    }
}
