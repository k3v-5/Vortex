using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class LegalDebtCollectionTestBase
{
    protected VortexDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"LegalDebtCollectionTestDb_{Guid.NewGuid()}")
            .Options;

        return new VortexDbContext(options);
    }

    protected Mock<ITenantPolicyProvider> CreatePolicyProviderMock()
    {
        var mock = new Mock<ITenantPolicyProvider>();
        mock.Setup(p => p.GetPolicy<ILegalDebtCollectionPolicy>(1))
            .Returns(new DefaultLegalDebtCollectionPolicy());
        mock.Setup(p => p.GetPolicy<ILegalDebtCollectionPolicy>(2))
            .Returns(new StrictProfileLegalDebtCollectionPolicy());
        return mock;
    }

    protected LegalDebtCollectionService CreateService(VortexDbContext context)
    {
        var policyMock = CreatePolicyProviderMock();
        var logger = NullLogger<LegalDebtCollectionService>.Instance;
        return new LegalDebtCollectionService(context, policyMock.Object, logger);
    }

    protected record RegisterPrecautionandoEmbargoRequestWrapper(
        string AssetType,
        string AssetDescription,
        decimal EstimatedAssetValueMxn,
        DateTime EmbargoDateUtc,
        string OfficialActuatorName,
        string DepositaryTrusteeName,
        string CourtOrderFolio)
    {
        public RegisterPrecautionaryEmbargoRequest ToRequest() =>
            new(AssetType, AssetDescription, EstimatedAssetValueMxn, EmbargoDateUtc, OfficialActuatorName, DepositaryTrusteeName, CourtOrderFolio);
    }
}
