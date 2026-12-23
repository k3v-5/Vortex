using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class MobileTelephonyTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly ITenantPolicyProvider _tenantPolicyProvider;
    protected readonly ITenantContext _tenantContext;
    protected readonly MobileTelephonyService _service;

    protected MobileTelephonyTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"MobileTelephonyTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultMobileTelephonyPolicy>();
        services.AddTransient<StrictProfileMobileTelephonyPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        _tenantPolicyProvider = new TenantPolicyProvider(serviceProvider);
        _tenantContext = new TenantContext();
        _tenantContext.SetTenant(1);

        _service = new MobileTelephonyService(
            _dbContext,
            _tenantContext,
            _tenantPolicyProvider,
            NullLogger<MobileTelephonyService>.Instance
        );
    }
}
