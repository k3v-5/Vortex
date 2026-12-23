using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultIndustrialFormulasWarehousePolicy : IIndustrialFormulasWarehousePolicy
{
    public virtual decimal GetMaxMixQuantityVariancePercentage(int companyId) => 8.0m;

    public virtual bool RequiresMassBalanceVerification(int companyId) => false;

    public virtual decimal GetMaxMassBalanceTolerancePercentage(int companyId) => 5.0m;

    public virtual bool RequiresSupervisoryApprovalForWarehouseScrap(int companyId) => true;

    public virtual int GetDefaultCgiValidityMonths(int companyId) => 12;

    public virtual bool AllowNegativeStockOverride(int companyId) => false;

    public virtual decimal CalculateReplenishmentOrderQuantity(decimal currentStock, decimal inTransitStock, decimal minStock, decimal maxStock, decimal reorderPoint)
    {
        var totalAvailable = currentStock + inTransitStock;
        if (totalAvailable <= reorderPoint)
        {
            var deficit = maxStock - totalAvailable;
            return deficit > 0 ? deficit : 0;
        }
        return 0m;
    }
}

public class StrictProfileIndustrialFormulasWarehousePolicy : DefaultIndustrialFormulasWarehousePolicy
{
    public override decimal GetMaxMixQuantityVariancePercentage(int companyId) => 2.5m;

    public override bool RequiresMassBalanceVerification(int companyId) => true;

    public override decimal GetMaxMassBalanceTolerancePercentage(int companyId) => 1.5m;

    public override bool RequiresSupervisoryApprovalForWarehouseScrap(int companyId) => true;

    public override int GetDefaultCgiValidityMonths(int companyId) => 24;

    public override bool AllowNegativeStockOverride(int companyId) => false;

    public override decimal CalculateReplenishmentOrderQuantity(decimal currentStock, decimal inTransitStock, decimal minStock, decimal maxStock, decimal reorderPoint)
    {
        var totalAvailable = currentStock + inTransitStock;
        if (totalAvailable <= reorderPoint)
        {

            var deficit = maxStock - totalAvailable;
            return deficit > 0 ? Math.Round(deficit * 1.10m, 2) : 0;
        }
        return 0m;
    }
}
