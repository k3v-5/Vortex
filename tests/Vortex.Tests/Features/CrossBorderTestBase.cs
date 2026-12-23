using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Features.CrossBorderAndForeignTrade.Services;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class CrossBorderTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly TenantPolicyProvider _tenantPolicyProvider;
    protected readonly CrossBorderAndForeignTradeService _service;

    protected CrossBorderTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_Phase177_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultCrossBorderAndForeignTradePolicy>();
        services.AddTransient<StrictProfileCrossBorderAndForeignTradePolicy>();
        services.AddScoped<ICrossBorderAndForeignTradePolicy, DefaultCrossBorderAndForeignTradePolicy>();
        services.AddScoped<ICrossBorderAndForeignTradePolicy, StrictProfileCrossBorderAndForeignTradePolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _service = new CrossBorderAndForeignTradeService(
            _dbContext,
            _tenantPolicyProvider,
            NullLogger<CrossBorderAndForeignTradeService>.Instance);
    }
}
