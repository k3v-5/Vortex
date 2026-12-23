using System;
using Microsoft.EntityFrameworkCore;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class CarHaulerTestBase
{
    protected VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"CarHaulerTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    protected Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ICarHaulerPolicy>(1))
            .Returns(new DefaultCarHaulerPolicy());
        mock.Setup(p => p.GetPolicy<ICarHaulerPolicy>(2))
            .Returns(new StrictProfileCarHaulerPolicy());
        return mock;
    }

    protected CarHaulerService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();

        return new CarHaulerService(
            context,
            policyMock.Object,
            new CreateCarHaulerCarrierValidator(),
            new CreateVehicleVinMasterValidator(),
            new UpdateVinDealershipDestinationValidator(),
            new BatchUpdateVinDealershipValidator(),
            new CreateCarHaulerLoadingAssignmentValidator(),
            new StowVinInCarrierValidator(),
            new UnstowVinFromCarrierValidator(),
            new CreateAiagDamageClaimValidator(),
            new ApproveDamageClaimQualityValidator(),
            new AssessDriverDamageLiabilityValidator(),
            new CreateVinDeliveryPreManifestValidator(),
            new CompleteVinDeliveryValidator()
        );
    }
}
