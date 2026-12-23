using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfilePurchaseApprovalPolicy : IPurchaseApprovalPolicy
{
    private const decimal SpecializedThreshold = 15000.00m;

    public PurchaseApprovalResult Evaluate(PurchaseOrder order, int companyId)
    {
        if (order.WarehouseId <= 0)
        {
            return new PurchaseApprovalResult(
                RequiresApproval: true,
                IsApproved: false,
                Reason: "Debe asignarse un almacén físico válido a la orden de compra.");
        }

        if (string.IsNullOrWhiteSpace(order.Destination))
        {
            return new PurchaseApprovalResult(
                RequiresApproval: true,
                IsApproved: false,
                Reason: "Es obligatorio especificar el Centro de Costo o Destino de la compra.");
        }

        if (order.Totals == null || order.Totals.Total == 0)
        {
            return new PurchaseApprovalResult(
                RequiresApproval: false,
                IsApproved: false,
                Reason: "Orden en borrador sin partidas.");
        }

        if (order.Totals.Total > SpecializedThreshold)
        {
            return new PurchaseApprovalResult(
                RequiresApproval: true,
                IsApproved: false,
                Reason: $"El importe total (${order.Totals.Total:N2} {order.Currency}) excede el límite de compras de ${SpecializedThreshold:N2} MXN.");
        }

        return new PurchaseApprovalResult(
            RequiresApproval: false,
            IsApproved: true,
            Reason: "Aprobada bajo política de compras especializada.");
    }
}
