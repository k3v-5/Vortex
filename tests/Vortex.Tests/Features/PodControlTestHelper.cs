using System;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

internal static class PodControlTestHelper
{
    public static (VortexDbContext Context, IPodControlService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1, string? dbName = null)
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

        services.AddTransient<DefaultPodControlPolicy>();
        services.AddTransient<StrictProfilePodControlPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreatePodTripMasterRequest>, CreatePodTripMasterRequestValidator>();
        services.AddScoped<IValidator<UploadPodDocumentFileRequest>, UploadPodDocumentFileRequestValidator>();
        services.AddScoped<IValidator<AuditPodDocumentFileRequest>, AuditPodDocumentFileRequestValidator>();
        services.AddScoped<IValidator<RegisterPodDiscrepancyRequest>, RegisterPodDiscrepancyRequestValidator>();
        services.AddScoped<IValidator<ResolvePodDiscrepancyRequest>, ResolvePodDiscrepancyRequestValidator>();
        services.AddScoped<IValidator<LiberatePodForBillingRequest>, LiberatePodForBillingRequestValidator>();

        services.AddScoped<IPodControlService, PodControlService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<IPodControlService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
