using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Tests.Features;

internal static class RouteOperationTestHelper
{
    public class TestTenantContext : ITenantContext
    {
        public int CurrentCompanyId { get; set; } = 1;
        public string CurrentUser { get; set; } = "OPERADOR_RUTAS";
        public string CurrentCompanyRfc { get; set; } = "RUT800101AA1";
        public string CurrentCompanyName { get; set; } = "Transportes México E1";
        public bool IsSuperAdmin { get; set; } = false;

        public void SetTenant(int companyId, string companyName)
        {
            CurrentCompanyId = companyId;
            CurrentCompanyName = companyName;
        }
    }

    public class MockServiceProvider : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            if (serviceType == typeof(DefaultRouteOperationPolicy))
                return new DefaultRouteOperationPolicy();
            if (serviceType == typeof(StrictProfileRouteOperationPolicy))
                return new StrictProfileRouteOperationPolicy();

            return null;
        }
    }

    public static VortexDbContext CreateInMemoryDbContext(string dbName, ITenantContext? tenantContext = null)
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new VortexDbContext(options, tenantContext);
    }

    public static RouteOperationService CreateService(VortexDbContext context, ITenantContext tenantContext)
    {
        var provider = new MockServiceProvider();
        var policyProvider = new TenantPolicyProvider(provider, Vortex.Tests.Helpers.TenantTestRuleHelper.CreateStrictProfileCache(2));
        var logger = NullLogger<RouteOperationService>.Instance;

        return new RouteOperationService(
            context,
            policyProvider,
            tenantContext,
            logger,
            new CreateOperationalRouteValidator(),
            new CreateRouteSubSegmentValidator(),
            new CreateRouteCheckpointValidator(),
            new CreateRouteGeofenceValidator(),
            new CreateRouteTransitTimeMatrixValidator(),
            new CreateRouteSafetyRestrictionValidator(),
            new VerifyRouteComplianceValidator()
        );
    }
}
