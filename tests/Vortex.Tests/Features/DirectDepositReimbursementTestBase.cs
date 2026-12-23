using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class DirectDepositReimbursementTestBase
{
    protected VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DirectDepositTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    protected Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IDirectDepositReimbursementPolicy>(1))
            .Returns(new DefaultDirectDepositReimbursementPolicy());
        mock.Setup(p => p.GetPolicy<IDirectDepositReimbursementPolicy>(2))
            .Returns(new StrictProfileDirectDepositReimbursementPolicy());
        return mock;
    }

    protected DirectDepositReimbursementService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        return new DirectDepositReimbursementService(context, policyMock.Object);
    }
}
