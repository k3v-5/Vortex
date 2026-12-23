using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class OccupationalHealthAndQualityTestBase
{
    protected readonly VortexDbContext _context;
    protected readonly ITenantContext _tenantContext;
    protected readonly ITenantPolicyProvider _policyProvider;
    protected readonly OccupationalHealthAndQualityService _service;

    protected OccupationalHealthAndQualityTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"OccupationalHealthDb_{Guid.NewGuid()}")
            .Options;

        _tenantContext = new MockTenantContext(companyId: 0);

        var services = new ServiceCollection();
        services.AddTransient<DefaultOccupationalHealthAndQualityPolicy>();
        services.AddTransient<StrictProfileOccupationalHealthAndQualityPolicy>();
        var sp = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(sp);
        _context = new VortexDbContext(options, _tenantContext);
        _service = new OccupationalHealthAndQualityService(_context, _policyProvider);
    }

    protected class MockTenantContext : ITenantContext
    {
        public MockTenantContext(int companyId)
        {
            CurrentCompanyId = companyId;
            CurrentUser = "SYSTEM";
        }

        public int CurrentCompanyId { get; private set; }
        public string CurrentUser { get; private set; } = "SYSTEM";

        public void SetTenant(int companyId, string user = "SYSTEM")
        {
            CurrentCompanyId = companyId;
            CurrentUser = user;
        }
    }
}
