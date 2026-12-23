namespace Vortex.Domain.Policies;

public interface IIndustrialFormulasWarehousePolicy
{
    decimal GetMaxMixQuantityVariancePercentage(int companyId);
    bool RequiresMassBalanceVerification(int companyId);
    decimal GetMaxMassBalanceTolerancePercentage(int companyId);
    bool RequiresSupervisoryApprovalForWarehouseScrap(int companyId);
    int GetDefaultCgiValidityMonths(int companyId);
    bool AllowNegativeStockOverride(int companyId);
    decimal CalculateReplenishmentOrderQuantity(decimal currentStock, decimal inTransitStock, decimal minStock, decimal maxStock, decimal reorderPoint);
}
