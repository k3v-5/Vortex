using System;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Vortex.Tests.Features;

public abstract class IndustrialMachineryTestBase : IDisposable
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantPolicyProvider> _tenantPolicyProviderMock;
    protected readonly Mock<ITenantContext> _tenantContextMock;
    protected readonly IndustrialMachineryWeighingService _service;

    protected IndustrialMachineryTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"IndustrialMachinery_Db_{Guid.NewGuid()}")
            .Options;

        _dbContext = new VortexDbContext(options);

        _tenantPolicyProviderMock = new Mock<ITenantPolicyProvider>();
        _tenantContextMock = new Mock<ITenantContext>();

        _tenantContextMock.Setup(c => c.CurrentCompanyId).Returns(1);

        _tenantPolicyProviderMock.Setup(p => p.GetPolicy<IIndustrialMachineryWeighingPolicy>(1))
            .Returns(new DefaultIndustrialMachineryWeighingPolicy());
        _tenantPolicyProviderMock.Setup(p => p.GetPolicy<IIndustrialMachineryWeighingPolicy>(2))
            .Returns(new StrictProfileIndustrialMachineryWeighingPolicy());

        _service = new IndustrialMachineryWeighingService(
            _dbContext,
            _tenantPolicyProviderMock.Object,
            _tenantContextMock.Object);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        GC.SuppressFinalize(this);
    }
}
