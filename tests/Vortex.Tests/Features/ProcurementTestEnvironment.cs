using System;
using Vortex.Application.Features.Procurement;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public static class ProcurementTestEnvironment
{
    public static (VortexDbContext Context, IProcurementService Service, ITenantPolicyProvider PolicyProvider) Create(int companyId = 1)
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

        services.AddTransient<DefaultProcurementPolicy>();
        services.AddTransient<StrictProfileProcurementPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreatePurchaseRequisitionRequest>, CreatePurchaseRequisitionRequestValidator>();
        services.AddScoped<IValidator<CreatePurchaseRequisitionItemRequest>, CreatePurchaseRequisitionItemRequestValidator>();
        services.AddScoped<IValidator<CreateVendorQuotationRequest>, CreateVendorQuotationRequestValidator>();
        services.AddScoped<IValidator<CreateVendorQuotationItemRequest>, CreateVendorQuotationItemRequestValidator>();
        services.AddScoped<IValidator<CreateProcurementOrderRequest>, CreateProcurementOrderRequestValidator>();
        services.AddScoped<IValidator<CreateProcurementOrderItemRequest>, CreateProcurementOrderItemRequestValidator>();
        services.AddScoped<IValidator<ApproveProcurementOrderRequest>, ApproveProcurementOrderRequestValidator>();

        services.AddScoped<IProcurementService, ProcurementService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IProcurementService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
