using System;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Vortex.Tests.Features;

public static class RoutePlanningTestHelper
{
    public static VortexDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new VortexDbContext(options);
    }

    public static RoutePlanningService BuildService(
        VortexDbContext context,
        Mock<ITenantContext> tenantContextMock,
        Mock<ITenantPolicyProvider>? policyProviderMock = null)
    {
        if (policyProviderMock == null)
        {
            policyProviderMock = new Mock<ITenantPolicyProvider>();
            var defaultPolicy = new DefaultRoutePlanningPolicy();
            var specializedPolicy = new StrictProfileRoutePlanningPolicy();

            policyProviderMock
                .Setup(p => p.GetPolicy<IRoutePlanningPolicy>(1))
                .Returns(defaultPolicy);

            policyProviderMock
                .Setup(p => p.GetPolicy<IRoutePlanningPolicy>(2))
                .Returns(specializedPolicy);
        }

        return new RoutePlanningService(
            context,
            policyProviderMock.Object,
            tenantContextMock.Object,
            NullLogger<RoutePlanningService>.Instance
        );
    }
}
