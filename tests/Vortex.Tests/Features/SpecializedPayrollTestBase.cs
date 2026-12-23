using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Data.Seeders.ServiceCatalogs;

namespace Vortex.Tests.Features;

public abstract class SpecializedPayrollTestBase
{
    protected static VortexDbContext CreateInMemoryDbContext(string dbName, int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var db = new VortexDbContext(options);
        Vortex.Tests.Helpers.TenantTestRuleHelper.SeedStrictProfile(db, 2);
        SpecializedPayrollCatalogSeeder.SeedAsync(db, companyId).GetAwaiter().GetResult();
        return db;
    }

    protected static IEnumerable<ISpecializedPayrollPolicy> GetPolicies()
    {
        return new List<ISpecializedPayrollPolicy>
        {
            new SpecializedPayrollDefaultPolicy(),
            new SpecializedPayrollSpecializedPolicy()
        };
    }
}
