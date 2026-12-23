using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class HumanResourcesTestBase : IDisposable
{
    protected readonly VortexDbContext _context;
    protected readonly Mock<ITenantPolicyProvider> _mockPolicyProvider;
    protected readonly HumanResourcesService _service;

    protected HumanResourcesTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"HumanResourcesTestsDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);
        _mockPolicyProvider = new Mock<ITenantPolicyProvider>();

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IHumanResourcesPolicy>(1))
            .Returns(new DefaultHumanResourcesPolicy());

        _mockPolicyProvider
            .Setup(p => p.GetPolicy<IHumanResourcesPolicy>(2))
            .Returns(new StrictProfileHumanResourcesPolicy());

        _service = new HumanResourcesService(_context, _mockPolicyProvider.Object, NullLogger<HumanResourcesService>.Instance);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
