using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPurchaseApprovalPolicy : IPurchaseApprovalPolicy
{
    private const decimal StandardThreshold = 25000.00m;

    public PurchaseApprovalResult Evaluate(PurchaseOrder order, int companyId)
    {
        if (order.Totals == null || order.Totals.Total == 0)
        {

            return new PurchaseApprovalResult(RequiresApproval: false, IsApproved: false, Reason: "Orden en borrador sin partidas.");
        }

        if (order.Totals.Total > StandardThreshold)
        {
            return new PurchaseApprovalResult(
                RequiresApproval: true,
                IsApproved: false,
                Reason: $"El importe total (${order.Totals.Total:N2} {order.Currency}) supera el umbral estándar de autorización de ${StandardThreshold:N2} MXN.");
        }

        return new PurchaseApprovalResult(
            RequiresApproval: false,
            IsApproved: true,
            Reason: "Dentro del presupuesto operativo estándar.");
    }
}
