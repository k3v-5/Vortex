using System;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Vortex.Tests.Features;

public abstract class EmployeeSocialSecurityTestBase
{
    protected readonly DbContextOptions<VortexDbContext> DbOptions;

    protected EmployeeSocialSecurityTestBase()
    {
        DbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexSocialSecurityTests_{Guid.NewGuid()}")
            .Options;
    }

    protected (EmployeeSocialSecurityService Service, VortexDbContext DbContext) CreateService()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultSocialSecurityPolicy>();
        services.AddTransient<StrictProfileSocialSecurityPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var tenantPolicyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var dbContext = new VortexDbContext(DbOptions);
        var service = new EmployeeSocialSecurityService(dbContext, tenantPolicyProvider, NullLogger<EmployeeSocialSecurityService>.Instance);

        return (service, dbContext);
    }
}
