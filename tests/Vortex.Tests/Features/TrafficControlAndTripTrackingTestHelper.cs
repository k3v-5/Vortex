using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Contracts;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

public static class TrafficControlAndTripTrackingTestHelper
{
    public static VortexDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options);
    }

    public static TenantPolicyProvider CreateTenantPolicyProvider()
    {
        var services = new ServiceCollection();
        services.AddTransient<DefaultTrafficControlAndTripTrackingPolicy>();
        services.AddTransient<StrictProfileTrafficControlAndTripTrackingPolicy>();
        services.AddScoped<ITrafficControlAndTripTrackingPolicy, DefaultTrafficControlAndTripTrackingPolicy>();
        services.AddScoped<ITrafficControlAndTripTrackingPolicy, StrictProfileTrafficControlAndTripTrackingPolicy>();
        var serviceProvider = services.BuildServiceProvider();

        return new TenantPolicyProvider(serviceProvider);
    }

    public static TrafficControlAndTripTrackingService CreateService(
        VortexDbContext dbContext,
        TenantPolicyProvider tenantPolicyProvider)
    {
        return new TrafficControlAndTripTrackingService(
            dbContext,
            tenantPolicyProvider,
            NullLogger<TrafficControlAndTripTrackingService>.Instance);
    }
}
