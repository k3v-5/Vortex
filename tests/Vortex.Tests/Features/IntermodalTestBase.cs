using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Features.Intermodal.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class IntermodalTestBase : IDisposable
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantContext> _tenantContextMock;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly IntermodalService _service;

    protected IntermodalTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"IntermodalTests_{Guid.NewGuid()}")
            .Options;

        _tenantContextMock = new Mock<ITenantContext>();
        _tenantContextMock.Setup(s => s.CurrentCompanyId).Returns(1);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        var defaultPolicy = new DefaultIntermodalAndCrossBorderPolicy();
        var specializedPolicy = new StrictProfileIntermodalAndCrossBorderPolicy();

        _policyProviderMock
            .Setup(p => p.GetPolicy<IIntermodalAndCrossBorderPolicy>(1))
            .Returns(defaultPolicy);
        _policyProviderMock
            .Setup(p => p.GetPolicy<IIntermodalAndCrossBorderPolicy>(2))
            .Returns(specializedPolicy);

        _dbContext = new VortexDbContext(options, _tenantContextMock.Object);

        _service = new IntermodalService(
            _dbContext,
            _tenantContextMock.Object,
            _policyProviderMock.Object,
            new CreateOrUpdateContainerValidator(),
            new CreateOrUpdateForeignUnitValidator(),
            new RegisterForeignBoxMovementValidator(),
            new CreateOrUpdateTeamCrewValidator(),
            new CreateOrUpdateDollyLinkValidator(),
            NullLogger<IntermodalService>.Instance);
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
