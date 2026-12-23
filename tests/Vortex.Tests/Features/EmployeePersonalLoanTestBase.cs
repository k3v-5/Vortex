using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class EmployeePersonalLoanTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly TenantPolicyProvider _policyProvider;
    protected readonly EmployeePersonalLoanService _service;

    protected EmployeePersonalLoanTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PersonalLoanTestDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultPersonalLoanPolicy>();
        services.AddTransient<StrictProfilePersonalLoanPolicy>();
        var serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(serviceProvider);
        var loggerMock = new Mock<ILogger<EmployeePersonalLoanService>>();

        _service = new EmployeePersonalLoanService(
            _dbContext,
            _policyProvider,
            loggerMock.Object
        );
    }
}
