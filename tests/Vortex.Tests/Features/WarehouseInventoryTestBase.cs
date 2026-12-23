using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class WarehouseInventoryTestBase
{
    protected static (VortexDbContext Context, WarehouseInventoryService Service, Mock<ISqlProcedureExecutor> MockSql) CreateTestEnvironment(string dbName)
    {
        var services = new ServiceCollection();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddTransient<DefaultWarehouseInventoryPolicy>();
        services.AddTransient<StrictProfileWarehouseInventoryPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var mockSql = new Mock<ISqlProcedureExecutor>();
        services.AddSingleton(mockSql.Object);

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var service = new WarehouseInventoryService(context, policyProvider);
        return (context, service, mockSql);
    }
}
