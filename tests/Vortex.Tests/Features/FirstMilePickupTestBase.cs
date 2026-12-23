using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class FirstMilePickupTestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly Mock<ITenantContext> _tenantContextMock;
    protected readonly IFirstMilePickupService _service;

    protected FirstMilePickupTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FirstMilePickupTestsDb_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<IFirstMilePickupPolicy>(It.Is<int>(id => id == 2)))
            .Returns(new StrictProfileFirstMilePickupPolicy());
        _policyProviderMock.Setup(p => p.GetPolicy<IFirstMilePickupPolicy>(It.Is<int>(id => id != 2)))
            .Returns(new DefaultFirstMilePickupPolicy());

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(t => t.CurrentCompanyId).Returns(1);

        _service = new FirstMilePickupService(
            _dbContext,
            _policyProviderMock.Object,
            _tenantContextMock.Object,
            NullLogger<FirstMilePickupService>.Instance
        );
    }
}
