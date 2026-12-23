using System;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class PayrollEngineTestBase
{
    protected readonly DefaultPayrollEnginePolicy DefaultPolicy = new();
    protected readonly StrictProfilePayrollEnginePolicy SpecializedPolicy = new();

    protected static (VortexDbContext Context, IPayrollService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1)
    {
        var services = new ServiceCollection();
        var dbName = Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(dbName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultPayrollEnginePolicy>();
        services.AddTransient<StrictProfilePayrollEnginePolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreatePayrollEnginePeriodRequest>, CreatePayrollEnginePeriodRequestValidator>();
        services.AddScoped<IValidator<AuthorizePayrollEnginePeriodRequest>, AuthorizePayrollEnginePeriodRequestValidator>();
        services.AddScoped<IValidator<CalculatePayrollEngineReceiptRequest>, CalculatePayrollEngineReceiptRequestValidator>();
        services.AddScoped<IValidator<CreatePayrollEnginePerceptionRequest>, CreatePayrollEnginePerceptionRequestValidator>();
        services.AddScoped<IValidator<CreatePayrollEngineDeductionRequest>, CreatePayrollEngineDeductionRequestValidator>();
        services.AddScoped<IValidator<PayrollEngineGrossNetSimulationRequest>, PayrollEngineGrossNetSimulationRequestValidator>();

        services.AddScoped<IPayrollService, PayrollService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IPayrollService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
