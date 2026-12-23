using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class FinancialFactoringTestBase
{
    protected VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"FinancialFactoringTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    protected Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<IFinancialFactoringPolicy>(1))
            .Returns(new DefaultFinancialFactoringPolicy());
        mock.Setup(p => p.GetPolicy<IFinancialFactoringPolicy>(2))
            .Returns(new StrictProfileFinancialFactoringPolicy());
        return mock;
    }

    protected FinancialFactoringService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        return new FinancialFactoringService(context, policyMock.Object);
    }
}
