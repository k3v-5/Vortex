using System.Collections.Concurrent;
using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Tenancy;

/// <summary>
/// Empirical adversarial test harness challenging Milestone 1:
/// Canonical StatusCatalog invariants, TenantBusinessRules edge cases,
/// multi-tenant query filter bypass, high concurrency, and cache isolation.
/// </summary>
public partial class TenantBusinessRulesAdversarialTests
{
    private static (VortexDbContext Context, TenantContext Tenant, IServiceProvider ServiceProvider, IMemoryCache Cache) CreateEnvironment(string dbName, int currentCompanyId = 0)
    {
        var services = new ServiceCollection();
        var tenant = new TenantContext();
        if (currentCompanyId != 0)
        {
            tenant.SetTenant(currentCompanyId);
        }

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options, tenant);
        var memoryCache = new MemoryCache(new MemoryCacheOptions());

        // In production (DependencyInjection.cs:2450), VortexDbContext is registered as Scoped.
        // Registering with factory ensures each CreateScope() gets a dedicated DbContext instance.
        services.AddScoped<VortexDbContext>(_ => new VortexDbContext(options, tenant));
        services.AddSingleton<ITenantContext>(tenant);
        services.AddSingleton<IMemoryCache>(memoryCache);
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = services.BuildServiceProvider();
        return (context, tenant, provider, memoryCache);
    }

    // =========================================================================
    // GROUP A: STATUS CATALOG INVARIANTS & ADVERSARIAL EDGE CASES
    // =========================================================================

    [Fact]
    public void StatusCatalog_Enum_NoDuplicateIntegerValues()
    {
        var values = Enum.GetValues<CanonicalStatus>().Select(s => (int)s).ToList();
        values.Should().HaveCount(32);
        values.Distinct().Should().HaveCount(32, "cada miembro de CanonicalStatus debe tener un ID entero único");
    }

    [Fact]
    public void StatusCatalog_Enum_NoDuplicateNames()
    {
        var names = Enum.GetNames<CanonicalStatus>().ToList();
        names.Should().HaveCount(32);
        names.Distinct(StringComparer.OrdinalIgnoreCase).Should().HaveCount(32, "cada miembro de CanonicalStatus debe tener un nombre único case-insensitive");
    }

    [Fact]
    public void StatusCatalog_Enum_ContainsExactExpected31StatusesAndSentinel99()
    {
        var values = Enum.GetValues<CanonicalStatus>().Select(s => (int)s).ToHashSet();
        for (var i = 1; i <= 31; i++)
        {
            values.Should().Contain(i, $"el estado canónico {i} debe estar presente en CanonicalStatus");
        }
        values.Should().Contain(99, "el centinela All = 99 debe estar presente en CanonicalStatus");
    }

    [Theory]
    [InlineData(-100)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(32)]
    [InlineData(50)]
    [InlineData(98)]
    [InlineData(100)]
    [InlineData(999)]
    public void StatusCatalog_Enum_IsDefined_RejectsInvalidIntegers(int invalidId)
    {
        var isDefined = Enum.IsDefined(typeof(CanonicalStatus), invalidId);
        isDefined.Should().BeFalse($"el valor entero {invalidId} no debe ser reconocido como CanonicalStatus válido");
    }

    [Theory]
    [InlineData("Active", CanonicalStatus.Active)]
    [InlineData("ACTIVE", CanonicalStatus.Active)]
    [InlineData("active", CanonicalStatus.Active)]
    [InlineData("Cancelled", CanonicalStatus.Cancelled)]
    [InlineData("CANCELLED", CanonicalStatus.Cancelled)]
    [InlineData("ZeroBalance", CanonicalStatus.ZeroBalance)]
    [InlineData("zerobalance", CanonicalStatus.ZeroBalance)]
    [InlineData("All", CanonicalStatus.All)]
    [InlineData("all", CanonicalStatus.All)]
    public void StatusCatalog_Enum_TryParse_CaseInsensitive(string input, CanonicalStatus expected)
    {
        var success = Enum.TryParse<CanonicalStatus>(input, ignoreCase: true, out var parsed);
        success.Should().BeTrue($"debe parsear '{input}' independientemente de mayúsculas/minúsculas");
        parsed.Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("UNKNOWN_STATUS")]
    [InlineData("NOT_A_STATUS")]
    [InlineData("PARTIALLY_PAID")]
    [InlineData("DELETED_TEMPORARY")]
    public void StatusCatalog_Enum_TryParse_RejectsMalformedOrUnknownNames(string malformed)
    {
        var success = Enum.TryParse<CanonicalStatus>(malformed, ignoreCase: true, out _);
        success.Should().BeFalse($"no debe parsear el token inválido '{malformed}'");
    }

    [Fact]
    public void StatusCatalogEntry_Constructor_ValidatesRequiredParameters()
    {
        var act1 = () => new StatusCatalogEntry(1, null!, "Global", "Activo");
        act1.Should().Throw<ArgumentNullException>().WithParameterName("code");

        var act2 = () => new StatusCatalogEntry(1, "ACTIVE", null!, "Activo");
        act2.Should().Throw<ArgumentNullException>().WithParameterName("entityType");

        var act3 = () => new StatusCatalogEntry(1, "ACTIVE", "Global", null!);
        act3.Should().Throw<ArgumentNullException>().WithParameterName("displayName");
    }

    [Fact]
    public async Task StatusCatalog_Database_SoftDeleteFilter_HidesDeletedEntries()
    {
        var dbName = "StatusCatalog_SoftDelete_" + Guid.NewGuid();
        var (context, _, _, _) = CreateEnvironment(dbName);

        context.StatusCatalog.AddRange(
            new StatusCatalogEntry { Id = 1, Code = "ACTIVE", EntityType = "Global", DisplayName = "Activo", IsDeleted = false },
            new StatusCatalogEntry { Id = 2, Code = "DELETED", EntityType = "Global", DisplayName = "Eliminado", IsDeleted = true }
        );
        await context.SaveChangesAsync();

        // Standard query respects soft-delete filter
        var activeEntries = await context.StatusCatalog.ToListAsync();
        activeEntries.Should().ContainSingle(e => e.Id == 1);
        activeEntries.Should().NotContain(e => e.Id == 2);

        // IgnoreQueryFilters exposes soft-deleted entry
        var allEntries = await context.StatusCatalog.IgnoreQueryFilters().ToListAsync();
        allEntries.Should().HaveCount(2);
    }

    // =========================================================================
    // GROUP B: TENANT BUSINESS RULES & TENANT POLICY PROVIDER EDGE CASES
    // =========================================================================

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TenantPolicyProvider_NullOrWhitespaceKey_ReturnsSafeDefaults(string? invalidKey)
    {
        var dbName = "TenantRules_NullKey_" + Guid.NewGuid();
        var (_, _, provider, _) = CreateEnvironment(dbName);
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var strVal = await policyProvider.GetRuleValueAsync(1, invalidKey!);
        strVal.Should().BeNull();

        var intVal = await policyProvider.GetRuleValueAsync<int>(1, invalidKey!, defaultValue: 123);
        intVal.Should().Be(123);

        var isActive = await policyProvider.IsRuleActiveAsync(1, invalidKey!);
        isActive.Should().BeFalse();
    }

    [Fact]
    public async Task TenantPolicyProvider_NonExistentRuleKey_ReturnsNullOrFallback()
    {
        var dbName = "TenantRules_NonExistent_" + Guid.NewGuid();
        var (_, _, provider, _) = CreateEnvironment(dbName);
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var strVal = await policyProvider.GetRuleValueAsync(42, "NonExistent.Key.Foo");
        strVal.Should().BeNull();

        var boolFallback = await policyProvider.GetRuleValueAsync<bool>(42, "NonExistent.Key.Foo", defaultValue: true);
        boolFallback.Should().BeTrue();

        var decFallback = await policyProvider.GetRuleValueAsync<decimal>(42, "NonExistent.Key.Foo", defaultValue: 99.99m);
        decFallback.Should().Be(99.99m);

        var isActive = await policyProvider.IsRuleActiveAsync(42, "NonExistent.Key.Foo");
        isActive.Should().BeFalse();
    }

    [Fact]
    public async Task TenantPolicyProvider_InactiveRule_ReturnsNullOrFallback()
    {
        var dbName = "TenantRules_Inactive_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.Add(new TenantBusinessRule(7, "Accounting.FeatureX", "special_config", isActive: false, "TEST"));
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var strVal = await policyProvider.GetRuleValueAsync(7, "Accounting.FeatureX");
        strVal.Should().BeNull("una regla inactiva no debe entregar su valor en GetRuleValueAsync");

        var fallbackVal = await policyProvider.GetRuleValueAsync(7, "Accounting.FeatureX", defaultValue: "MY_FALLBACK");
        fallbackVal.Should().Be("MY_FALLBACK");

        var isActive = await policyProvider.IsRuleActiveAsync(7, "Accounting.FeatureX");
        isActive.Should().BeFalse();

        var dict = await policyProvider.GetRulesForCompanyAsync(7);
        dict.Should().NotContainKey("Accounting.FeatureX", "GetRulesForCompanyAsync debe filtrar reglas inactivas");
    }

    [Fact]
    public async Task TenantBusinessRule_NullRuleValue_Handling()
    {
        var dbName = "TenantRules_NullValue_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.Add(new TenantBusinessRule(8, "System.MarkerFlag", null, isActive: true, "TEST"));
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var strVal = await policyProvider.GetRuleValueAsync(8, "System.MarkerFlag");
        strVal.Should().BeNull();

        var fallback = await policyProvider.GetRuleValueAsync(8, "System.MarkerFlag", defaultValue: "DEFAULT");
        fallback.Should().Be("DEFAULT");

        var isActive = await policyProvider.IsRuleActiveAsync(8, "System.MarkerFlag");
        isActive.Should().BeTrue("la regla está activa aunque su valor sea null");

        var dict = await policyProvider.GetRulesForCompanyAsync(8);
        dict.Should().NotContainKey("System.MarkerFlag", "entradas con RuleValue == null se omiten del diccionario de valores no-nulos");
    }
}
