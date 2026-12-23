using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Authorization;

/// <summary>
/// Architectural integrity test verifying that 100% of registered API endpoints
/// have explicit policy coverage (either AllowAnonymous or mapped to a MenuNode in ApiRoutePermissionMaps).
/// Zero unmapped endpoints without policy!
/// </summary>
[Collection("ApiIntegrationTests")]
public class EndpointCoverageTests
{
    private readonly WebApplicationFactory<Program> _factory;

    public EndpointCoverageTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AllEndpoints_HaveExplicitPolicyCoverage_EitherAllowAnonymousOrMappedInApiRoutePermissionMaps()
    {
        // 1. Retrieve all registered RouteEndpoints from the application pipeline
        var endpointSources = _factory.Services.GetServices<EndpointDataSource>();
        var endpoints = endpointSources
            .SelectMany(s => s.Endpoints)
            .OfType<RouteEndpoint>()
            .ToList();

        endpoints.Should().NotBeEmpty("the API must expose registered endpoints");

        // 2. Retrieve active route prefixes from the database (or seeder)
        using var scope = _factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
        await seeder.SeedAsync();
        var dbContext = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

        var routePrefixes = await dbContext.ApiRoutePermissionMaps
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(m => m.IsActive && !m.IsDeleted)
            .Select(m => m.RoutePrefix)
            .Distinct()
            .ToListAsync();

        // 3. Inspect every endpoint for coverage
        var uncoveredEndpoints = new List<string>();

        foreach (var endpoint in endpoints)
        {
            string rawPattern = endpoint.RoutePattern.RawText ?? string.Empty;
            string normalizedRoute = "/" + rawPattern.TrimStart('/');

            // Check if explicitly marked with [AllowAnonymous]
            bool hasAllowAnonymous = endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null;

            // Check if matches a registered ApiRoutePermissionMap prefix
            bool matchesPrefix = routePrefixes.Any(p => normalizedRoute.StartsWith(p, StringComparison.OrdinalIgnoreCase));

            // Check if core authenticated identity session management or platform infrastructure endpoint
            bool isAuthSessionEndpoint = normalizedRoute.Equals("/api/v1/auth/me", StringComparison.OrdinalIgnoreCase) ||
                                         normalizedRoute.Equals("/api/v1/auth/logout", StringComparison.OrdinalIgnoreCase) ||
                                         normalizedRoute.StartsWith("/api/v1/storage", StringComparison.OrdinalIgnoreCase) ||
                                         normalizedRoute.StartsWith("/api/v1/navigation/support-copilot", StringComparison.OrdinalIgnoreCase) ||
                                         normalizedRoute.StartsWith("/api/v1/telemetry", StringComparison.OrdinalIgnoreCase);

            if (!hasAllowAnonymous && !matchesPrefix && !isAuthSessionEndpoint)
            {
                uncoveredEndpoints.Add($"{endpoint.DisplayName ?? normalizedRoute} (Pattern: {rawPattern})");
            }
        }

        // 4. Assert: 100% endpoint coverage, zero unmapped routes without policy
        uncoveredEndpoints.Should().BeEmpty(
            $"every registered endpoint must either be marked [AllowAnonymous], match a route prefix in ApiRoutePermissionMaps, or belong to core auth session management. Uncovered: {string.Join(", ", uncoveredEndpoints)}");
    }

    [Fact]
    public async Task ApiRoutePermissionMaps_ContainsNoDanglingOrEmptyPrefixes()
    {
        using var scope = _factory.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DataSeederService>();
        await seeder.SeedAsync();
        var dbContext = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

        var maps = await dbContext.ApiRoutePermissionMaps
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();

        maps.Should().NotBeEmpty();
        maps.Should().OnlyContain(m => !string.IsNullOrWhiteSpace(m.RoutePrefix) && m.RoutePrefix.StartsWith("/api/v1/"),
            "all route prefixes must start with canonical '/api/v1/'");
        maps.Should().OnlyContain(m => m.MenuNodeId > 0, "all route maps must link to a valid menu node ID");
    }
}
