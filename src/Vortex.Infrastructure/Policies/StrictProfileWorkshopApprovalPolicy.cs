using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileWorkshopApprovalPolicy : IWorkshopApprovalPolicy
{
    private const decimal CorrectiveThreshold = 10_000m;
    private const decimal PreventiveThreshold = 25_000m;

    public bool RequiresSpecialApproval(WorkOrder workOrder)
    {
        ArgumentNullException.ThrowIfNull(workOrder);

        if (string.Equals(workOrder.OrderType, "CORRECTIVO", StringComparison.OrdinalIgnoreCase))
        {
            return workOrder.Costs.TotalCost > CorrectiveThreshold;
        }

        return workOrder.Costs.TotalCost > PreventiveThreshold;
    }

    public Result ValidateWorkOrderExecution(WorkOrder workOrder)
    {
        ArgumentNullException.ThrowIfNull(workOrder);

        if (string.Equals(workOrder.Status, "CANCELADA", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure("No se puede ejecutar una orden de taller en estatus CANCELADA.", "POL_WORKORDER_CANCELLED");
        }

        if (workOrder.Mileage <= 0)
        {
            return Result.Failure("Es obligatorio capturar el odómetro/kilometraje de ingreso a taller.", "POL_MILEAGE_MANDATORY");
        }

        if (RequiresSpecialApproval(workOrder) && !workOrder.Costs.IsApproved)
        {
            var threshold = string.Equals(workOrder.OrderType, "CORRECTIVO", StringComparison.OrdinalIgnoreCase)
                ? CorrectiveThreshold
                : PreventiveThreshold;

            return Result.Failure(
                $"Mantenimiento {workOrder.OrderType} excede el límite de ${threshold:N2} MXN (Total: ${workOrder.Costs.TotalCost:N2} MXN) y requiere autorización de dirección de mantenimiento.",
                "POL_SPECIAL_APPROVAL_REQUIRED");
        }

        return Result.Success();
    }
}
