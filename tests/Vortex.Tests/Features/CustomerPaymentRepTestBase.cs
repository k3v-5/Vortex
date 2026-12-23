using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Vortex.Tests.Features;

public abstract class CustomerPaymentRepTestBase
{
    protected readonly DefaultCustomerPaymentApplicationPolicy StandardPolicy = new();
    protected readonly StrictProfileCustomerPaymentApplicationPolicy SpecializedPolicy = new();

    protected static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new VortexDbContext(options);
    }

    protected static CustomerPaymentApplicationService CreateService(VortexDbContext context, ITenantPolicyProvider? policyProvider = null)
    {
        if (policyProvider == null)
        {
            var mock = new Mock<ITenantPolicyProvider>();
            mock.Setup(p => p.GetPolicy<ICustomerPaymentApplicationPolicy>(2)).Returns(new StrictProfileCustomerPaymentApplicationPolicy());
            mock.Setup(p => p.GetPolicy<ICustomerPaymentApplicationPolicy>(It.Is<int>(id => id != 2))).Returns(new DefaultCustomerPaymentApplicationPolicy());
            policyProvider = mock.Object;
        }

        return new CustomerPaymentApplicationService(
            context,
            NullLogger<CustomerPaymentApplicationService>.Instance,
            new RegisterCustomerBankDepositValidator(),
            new ReconcileDepositSpeiValidator(),
            new CreateCustomerPaymentApplicationValidator(),
            new GeneratePaymentComplementRepValidator(),
            policyProvider
        );
    }
}
