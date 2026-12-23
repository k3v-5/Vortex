using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class EmployeeDiningTestBase
{
    protected readonly VortexDbContext Context;
    protected readonly ITenantPolicyProvider PolicyProvider;
    protected readonly EmployeeDiningService Service;

    protected EmployeeDiningTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"DiningTestDb_{Guid.NewGuid()}")
            .Options;

        Context = new VortexDbContext(options);

        var mockPolicyProvider = new Mock<ITenantPolicyProvider>();
        mockPolicyProvider
            .Setup(p => p.GetPolicy<IDiningPolicy>(1))
            .Returns(new DefaultDiningPolicy());
        mockPolicyProvider
            .Setup(p => p.GetPolicy<IDiningPolicy>(2))
            .Returns(new StrictProfileDiningPolicy());
        mockPolicyProvider
            .Setup(p => p.GetPolicy<IDiningPolicy>(It.IsNotIn(1, 2)))
            .Returns(new DefaultDiningPolicy());

        PolicyProvider = mockPolicyProvider.Object;

        Service = new EmployeeDiningService(
            Context,
            PolicyProvider,
            new CreateIndustrialDiningFacilityDtoValidator(),
            new CreateMealServiceShiftDtoValidator(),
            new IssueMealVoucherDtoValidator(),
            new RedeemMealVoucherDtoValidator(),
            new RegisterMealConsumptionDtoValidator(),
            new GenerateCateringSettlementDtoValidator(),
            new ApproveCateringSettlementDtoValidator(),
            NullLogger<EmployeeDiningService>.Instance
        );
    }
}
