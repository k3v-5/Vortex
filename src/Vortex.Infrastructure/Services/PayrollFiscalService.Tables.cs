using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Infrastructure.Services;

public partial class PayrollFiscalService
{
    public async Task<List<TaxWithholdingBracketDto>> SeedDefaultFiscalTablesAsync(int companyId, int fiscalYear, CancellationToken ct = default)
    {
        await PayrollFiscalCatalogSeeder.SeedAsync(_dbContext, companyId, fiscalYear, ct, forceRecreate: true);
        return await GetTaxBracketsAsync(companyId, fiscalYear, null, null, ct);
    }
}
