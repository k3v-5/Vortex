using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Features.PayrollExecution.Services;
using Vortex.Application.Features.PayrollExecution.Validators;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class PayrollExecutionTestBase : IDisposable
{
    protected readonly VortexDbContext _context;
    protected readonly ServiceProvider _serviceProvider;
    protected readonly ITenantPolicyProvider _policyProvider;
    protected readonly IPayrollExecutionService _service;

    protected PayrollExecutionTestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"PayrollExecutionDb_{Guid.NewGuid()}")
            .Options;

        var tenantContext = new TenantContext();
        tenantContext.SetTenant(1, "Vortex Transportes");

        _context = new VortexDbContext(options, tenantContext);

        var services = new ServiceCollection();
        services.AddTransient<DefaultPayrollExecutionPolicy>();
        services.AddTransient<StrictProfilePayrollExecutionPolicy>();
        _serviceProvider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();

        _policyProvider = new TenantPolicyProvider(_serviceProvider);

        var periodValidator = new CreatePayrollPeriodValidator();
        var receiptValidator = new CalculatePayrollReceiptValidator();
        var loanValidator = new CreateEmployeeLoanValidator();

        _service = new PayrollExecutionService(
            _context,
            _policyProvider,
            periodValidator,
            receiptValidator,
            loanValidator);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
        _serviceProvider.Dispose();
    }
}
