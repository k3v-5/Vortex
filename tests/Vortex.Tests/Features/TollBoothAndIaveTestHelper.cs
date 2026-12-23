using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public static class TollBoothAndIaveTestHelper
{
    public static VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"TollBoothTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    public static Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ITollBoothAndIavePolicy>(1))
            .Returns(new DefaultTollBoothPolicy());
        mock.Setup(p => p.GetPolicy<ITollBoothAndIavePolicy>(2))
            .Returns(new StrictProfileTollBoothPolicy());
        return mock;
    }

    public static Mock<ITenantContext> CreateTenantContextMock(int companyId = 1)
    {
        var mock = new Mock<ITenantContext>();
        mock.Setup(t => t.CurrentCompanyId).Returns(companyId);
        return mock;
    }

    public static TollBoothAndIaveService CreateService(VortexDbContext context, int companyId = 1)
    {
        var policyMock = CreatePolicyProviderMock();
        var tenantMock = CreateTenantContextMock(companyId);

        return new TollBoothAndIaveService(
            context,
            policyMock.Object,
            tenantMock.Object,
            new CreateTollBoothMasterValidator(),
            new ImportIaveTagTransactionValidator(),
            new AuthorizeTollTransactionValidator(),
            new ReconcileTollWithCfdiValidator(),
            new RegisterTollDisputeValidator(),
            new AssignTollToTripLiquidationValidator()
        );
    }
}
