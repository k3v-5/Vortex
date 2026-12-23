using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public abstract class EmployeeSavingsTestBase
{
    protected static (VortexDbContext context, EmployeeSavingsService service) CreateTestContext(int companyId = 1)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new VortexDbContext(options);

        var services = new ServiceCollection();
        services.AddTransient<DefaultEmployeeSavingsPolicy>();
        services.AddTransient<StrictProfileEmployeeSavingsPolicy>();
        var sp = services.BuildServiceProvider();

        var policyProvider = new TenantPolicyProvider(sp);

        var service = new EmployeeSavingsService(
            context,
            policyProvider,
            new CreateSavingsFundCycleValidator(),
            new UpdateSavingsFundCycleValidator(),
            new EnrollEmployeeSavingsAccountValidator(),
            new UpdateEmployeeSavingsAccountValidator(),
            new CreateSavingsBeneficiaryValidator(),
            new CreateSavingsContributionValidator(),
            new RequestSavingsLoanValidator(),
            new AuthorizeSavingsLoanValidator(),
            new DisburseSavingsLoanValidator(),
            new RecordSavingsLoanPaymentValidator()
        );

        return (context, service);
    }
}
