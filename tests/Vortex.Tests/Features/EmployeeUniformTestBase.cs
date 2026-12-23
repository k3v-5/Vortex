using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class EmployeeUniformTestBase
{
    protected VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    protected ITenantPolicyProvider CreateTestPolicyProvider()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultUniformPolicy>();
        services.AddTransient<StrictProfileUniformPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        return new TenantPolicyProvider(serviceProvider);
    }
}
