using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public abstract class TripSettlementAdvancedTestBase
{
    protected static (VortexDbContext Context, ITripSettlementAdvancedService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1, string? dbName = null)
    {
        var services = new ServiceCollection();
        var databaseName = dbName ?? Guid.NewGuid().ToString();
        services.AddDbContext<VortexDbContext>(options =>
            options.UseInMemoryDatabase(databaseName));

        services.AddScoped<ITenantContext>(_ =>
        {
            var tc = new TenantContext();
            tc.SetTenant(companyId);
            return tc;
        });

        services.AddTransient<DefaultTripSettlementAdvancedPolicy>();
        services.AddTransient<StrictProfileTripSettlementAdvancedPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateTripSettlementMasterRequest>, CreateTripSettlementMasterRequestValidator>();
        services.AddScoped<IValidator<CreatePartnerSettlementRequest>, CreatePartnerSettlementRequestValidator>();
        services.AddScoped<IValidator<AuthorizeTripSettlementRequest>, AuthorizeTripSettlementRequestValidator>();
        services.AddScoped<IValidator<RequestSettlementReopeningRequest>, RequestSettlementReopeningRequestValidator>();

        services.AddScoped<ITripSettlementAdvancedService, TripSettlementAdvancedService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ITripSettlementAdvancedService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
