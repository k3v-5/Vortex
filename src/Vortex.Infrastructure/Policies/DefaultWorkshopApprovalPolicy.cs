using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultWorkshopApprovalPolicy : IWorkshopApprovalPolicy
{
    private const decimal StandardApprovalThreshold = 15_000m;

    public bool RequiresSpecialApproval(WorkOrder workOrder)
    {
        ArgumentNullException.ThrowIfNull(workOrder);
        return workOrder.Costs.TotalCost > StandardApprovalThreshold;
    }

    public Result ValidateWorkOrderExecution(WorkOrder workOrder)
    {
        ArgumentNullException.ThrowIfNull(workOrder);

        if (string.Equals(workOrder.Status, "CANCELADA", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure("No se puede ejecutar una orden de taller en estatus CANCELADA.", "POL_WORKORDER_CANCELLED");
        }

        if (RequiresSpecialApproval(workOrder) && !workOrder.Costs.IsApproved)
        {
            return Result.Failure(
                $"La orden de taller excede el presupuesto estándar de ${StandardApprovalThreshold:N2} MXN (Total: ${workOrder.Costs.TotalCost:N2} MXN) y requiere autorización de gerencia antes de comenzar.",
                "POL_APPROVAL_REQUIRED");
        }

        return Result.Success();
    }
}
