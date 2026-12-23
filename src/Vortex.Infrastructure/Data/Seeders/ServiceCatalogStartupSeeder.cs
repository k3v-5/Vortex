using System.Threading;
using System.Threading.Tasks;
using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Infrastructure.Data.Seeders;

public static class ServiceCatalogStartupSeeder
{
    public static async Task SeedAllAsync(VortexDbContext context, int companyId, CancellationToken ct = default)
    {
        await AdvancedInventoryCatalogSeeder.SeedAsync(context, companyId, ct);
        await BankingAndReconciliationCatalogSeeder.SeedAsync(context, companyId, ct);
        await CommercialCrmCatalogSeeder.SeedAsync(context, companyId, ct);
        await CorporateGovernanceCatalogSeeder.SeedAsync(context, companyId, ct);
        await DealerNetworkAndPricingCatalogSeeder.SeedAsync(context, companyId, ct);
        await EquipmentChecklistCatalogSeeder.SeedAsync(context, companyId, ct);
        await ErpAccountingCatalogSeeder.SeedAsync(context, companyId, ct);
        await FinancialStatementCatalogSeeder.SeedAsync(context, companyId, ct: ct);
        await FixedAssetCatalogSeeder.SeedAsync(context, companyId, ct);
        await ImssFiscalConfrontaCatalogSeeder.SeedAsync(context, companyId, ct);
        await OperationalExpenseVerificationCatalogSeeder.SeedAsync(context, companyId, cancellationToken: ct);
        await OperatorCompensationCatalogSeeder.SeedAsync(context, companyId, ct);
        await OperatorTripSettlementCatalogSeeder.SeedAsync(context, companyId, ct);
        await PayrollFiscalCatalogSeeder.SeedAsync(context, companyId, ct: ct);
        await PayrollIncidentsCatalogSeeder.SeedAsync(context, companyId, ct);
        await ProcurementPaymentCatalogSeeder.SeedAsync(context, companyId, ct);
        await SeveranceSettlementCatalogSeeder.SeedAsync(context, companyId, ct);
        await ShippingOrderSpecializedCatalogSeeder.SeedAsync(context, companyId, ct);
        await SpecializedOperationsPayrollCatalogSeeder.SeedAsync(context, companyId, ct: ct);
        await SpecializedPayrollCatalogSeeder.SeedAsync(context, companyId, ct);
        await WorkforceAttendanceCatalogSeeder.SeedAsync(context, companyId, ct);
        await YardOperationsYmsCatalogSeeder.SeedAsync(context, companyId, ct);
    }
}
