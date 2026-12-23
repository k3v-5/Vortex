using System;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Tests.Features;

public abstract class TripTrackingTestBase
{
    protected static (VortexDbContext Context, ITripTrackingService Service, ITenantPolicyProvider PolicyProvider) CreateTestEnvironment(int companyId = 1, string? dbName = null)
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

        services.AddTransient<DefaultTripTrackingPolicy>();
        services.AddTransient<StrictProfileTripTrackingPolicy>();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        services.AddScoped<IValidator<CreateTripTrackingMasterRequest>, CreateTripTrackingMasterRequestValidator>();
        services.AddScoped<IValidator<RecordCheckpointArrivalRequest>, RecordCheckpointArrivalRequestValidator>();
        services.AddScoped<IValidator<ReportTrackingIncidentRequest>, ReportTrackingIncidentRequestValidator>();
        services.AddScoped<IValidator<ResolveTrackingIncidentRequest>, ResolveTrackingIncidentRequestValidator>();
        services.AddScoped<IValidator<IngestGpsPingRequest>, IngestGpsPingRequestValidator>();
        services.AddScoped<IValidator<CloseTripTrackingRequest>, CloseTripTrackingRequestValidator>();

        services.AddScoped<ITripTrackingService, TripTrackingService>();

        var provider = Vortex.Tests.Helpers.TenantTestRuleHelper.AddStrictProfileCache(services, 2).BuildServiceProvider();
        var context = provider.GetRequiredService<VortexDbContext>();
        var service = provider.GetRequiredService<ITripTrackingService>();
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        return (context, service, policyProvider);
    }
}
