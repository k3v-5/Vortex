using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IWorkshopApprovalPolicy
{
        bool RequiresSpecialApproval(WorkOrder workOrder);

        Result ValidateWorkOrderExecution(WorkOrder workOrder);
}
