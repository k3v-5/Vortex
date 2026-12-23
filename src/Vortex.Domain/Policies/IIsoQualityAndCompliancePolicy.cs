using System;

namespace Vortex.Domain.Policies;

public interface IIsoQualityAndCompliancePolicy
{
        int GetDefaultRetentionYears(string hierarchyLevel);

        bool IsWatermarkMandatoryForUncontrolledCopies(int companyId);

        bool RequireDualApprovalForDocumentRelease(string hierarchyLevel);

        decimal GetVolumetricExpansionTolerancePercentage(string fuelOrCargoType);

        bool ValidateDeliverySlaCompliance(DateTime scheduledDate, DateTime estimatedDate);
}
