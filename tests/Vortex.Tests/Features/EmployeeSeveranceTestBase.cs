using System;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class EmployeeSeveranceTestBase
{
    protected readonly VortexDbContext _context;
    protected readonly ITenantPolicyProvider _policyProvider;
    protected readonly EmployeeSeveranceService _service;

    protected EmployeeSeveranceTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"SeveranceTestDb_{Guid.NewGuid()}")
            .Options;

        _context = new VortexDbContext(options);

        var mockPolicyProvider = new Moq.Mock<ITenantPolicyProvider>();
        mockPolicyProvider
            .Setup(p => p.GetPolicy<ISeverancePolicy>(1))
            .Returns(new DefaultSeverancePolicy());
        mockPolicyProvider
            .Setup(p => p.GetPolicy<ISeverancePolicy>(2))
            .Returns(new StrictProfileSeverancePolicy());
        mockPolicyProvider
            .Setup(p => p.GetPolicy<ISeverancePolicy>(Moq.It.IsNotIn(1, 2)))
            .Returns(new DefaultSeverancePolicy());

        _policyProvider = mockPolicyProvider.Object;

        _service = new EmployeeSeveranceService(
            _context,
            _policyProvider,
            new CalculateSeveranceSettlementDtoValidator(),
            new ApproveSeveranceSettlementDtoValidator(),
            new DisburseSeveranceSettlementDtoValidator(),
            new AddSeveranceDeductionDtoValidator(),
            new ScheduleCfcrlAgreementDtoValidator(),
            new UpdateCfcrlAgreementStatusDtoValidator()
        );
    }
}
