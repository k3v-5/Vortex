using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Vortex.Tests.Features;

public abstract class CorporateSecurityTestBase
{
    protected readonly VortexDbContext DbContext;
    protected readonly TenantPolicyProvider TenantPolicyProvider;
    protected readonly CorporateSecurityAndUserCredentialsService Service;

    protected CorporateSecurityTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase176_{System.Guid.NewGuid()}")
            .Options;

        DbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultCorporateSecurityAndUserCredentialsPolicy>();
        services.AddTransient<StrictProfileCorporateSecurityAndUserCredentialsPolicy>();
        services.AddScoped<ICorporateSecurityAndUserCredentialsPolicy, DefaultCorporateSecurityAndUserCredentialsPolicy>();
        services.AddScoped<ICorporateSecurityAndUserCredentialsPolicy, StrictProfileCorporateSecurityAndUserCredentialsPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        TenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        Service = new CorporateSecurityAndUserCredentialsService(
            DbContext,
            TenantPolicyProvider,
            NullLogger<CorporateSecurityAndUserCredentialsService>.Instance);
    }
}
