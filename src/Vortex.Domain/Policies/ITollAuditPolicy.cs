using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITollAuditPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }

        bool RequiresGpsWindowVerification { get; }

        int GpsToleranceMinutes { get; }

        decimal CentavosTolerance { get; }

        bool RequiresStrictUuidSat { get; }

        Result<bool> ValidateCrossing(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles);

        Result<TollDiscrepancyAudit?> AuditCrossingDiscrepancy(TollCrossingEvent crossing, ElectronicTollBooth? booth, int authorizedAxles);

        Result<bool> ValidateConcessionaireStatementReconciliation(TollConcessionaireStatement statement, decimal calculatedTotal);
}
