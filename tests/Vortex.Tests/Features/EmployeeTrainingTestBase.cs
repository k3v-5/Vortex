using System;
using System.Linq;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Vortex.Tests.Features;

public abstract class EmployeeTrainingTestBase
{
    protected readonly DbContextOptions<VortexDbContext> _dbOptions;

    protected EmployeeTrainingTestBase()
    {
        _dbOptions = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"VortexTrainingTests_{Guid.NewGuid()}")
            .Options;
    }

    protected (EmployeeTrainingService Service, VortexDbContext DbContext) CreateService()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultTrainingPolicy>();
        services.AddTransient<StrictProfileTrainingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var tenantPolicyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var dbContext = new VortexDbContext(_dbOptions);
        var service = new EmployeeTrainingService(dbContext, tenantPolicyProvider, NullLogger<EmployeeTrainingService>.Instance);

        return (service, dbContext);
    }
}
