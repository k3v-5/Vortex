using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Vortex.Application.Features.LoadPlanningAndLogistics.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class LoadPlanningAndLogisticsTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly Mock<ILogger<LoadPlanningAndLogisticsService>> _loggerMock;
    protected readonly LoadPlanningAndLogisticsService _service;

    protected LoadPlanningAndLogisticsTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"LoadPlanningDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<ILoadPlanningAndLogisticsPolicy>(1))
            .Returns(new DefaultLoadPlanningAndLogisticsPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<ILoadPlanningAndLogisticsPolicy>(2))
            .Returns(new StrictProfileLoadPlanningAndLogisticsPolicy());

        _loggerMock = new Mock<ILogger<LoadPlanningAndLogisticsService>>();

        _service = new LoadPlanningAndLogisticsService(
            _dbContext,
            _policyProviderMock.Object,
            _loggerMock.Object
        );
    }
}
