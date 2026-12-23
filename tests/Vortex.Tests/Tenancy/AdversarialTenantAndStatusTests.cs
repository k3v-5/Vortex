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

public partial class AdversarialTenantAndStatusTests
{
    private static (VortexDbContext Context, TenantContext Tenant, IServiceProvider ServiceProvider) CreateContextAndProvider(string dbName, int initialCompanyId = 0)
    {
        var services = new ServiceCollection();
        var tenant = new TenantContext();
        tenant.SetTenant(initialCompanyId);

        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new VortexDbContext(options, tenant);

        services.AddSingleton(context);
        services.AddSingleton<ITenantContext>(tenant);
        services.AddMemoryCache();
        services.AddScoped<ITenantPolicyProvider, TenantPolicyProvider>();

        var provider = services.BuildServiceProvider();
        return (context, tenant, provider);
    }

    #region StatusCatalog Adversarial Tests

    [Fact]
    public void StatusCatalog_All31StatusesAndSentinel_AreContiguousAndStrictlyDefined()
    {
        var allEnumValues = Enum.GetValues<CanonicalStatus>().Cast<int>().OrderBy(x => x).ToList();

        // 31 consecutive IDs 1..31 plus sentinel 99 = 32 total
        allEnumValues.Should().HaveCount(32);
        for (int i = 1; i <= 31; i++)
        {
            allEnumValues.Should().Contain(i);
            Enum.IsDefined(typeof(CanonicalStatus), i).Should().BeTrue();
        }
        allEnumValues.Should().Contain(99);
        Enum.IsDefined(typeof(CanonicalStatus), 99).Should().BeTrue();

        // Adversarial check: invalid / out-of-range IDs must not be defined
        int[] invalidIds = [0, -1, -99, 32, 33, 98, 100, 999];
        foreach (var invId in invalidIds)
        {
            Enum.IsDefined(typeof(CanonicalStatus), invId).Should().BeFalse($"Id {invId} must not be a defined CanonicalStatus");
        }
    }

    [Fact]
    public void StatusCatalog_EnumRoundtrips_HandleCasingAndNamespacesSafely()
    {
        // Parse with exact and case-insensitive matching
        Enum.Parse<CanonicalStatus>("Active", false).Should().Be(CanonicalStatus.Active);
        Enum.Parse<CanonicalStatus>("active", true).Should().Be(CanonicalStatus.Active);
        Enum.Parse<CanonicalStatus>("ACTIVE", true).Should().Be(CanonicalStatus.Active);
        Enum.Parse<CanonicalStatus>("ZeroBalance", false).Should().Be(CanonicalStatus.ZeroBalance);
        Enum.Parse<CanonicalStatus>("zerobalance", true).Should().Be(CanonicalStatus.ZeroBalance);
        Enum.Parse<CanonicalStatus>("All", false).Should().Be(CanonicalStatus.All);
        Enum.Parse<CanonicalStatus>("all", true).Should().Be(CanonicalStatus.All);

        // TryParse with invalid names
        Enum.TryParse<CanonicalStatus>("NonExistentStatus", true, out _).Should().BeFalse();
        Enum.TryParse<CanonicalStatus>("", true, out _).Should().BeFalse();
        Enum.TryParse<CanonicalStatus>("   ", true, out _).Should().BeFalse();
    }

    [Fact]
    public async Task StatusCatalog_SeedingIdempotency_CallingMultipleTimesDoesNotDuplicateOrThrow()
    {
        var dbName = "StatusCatalog_Idempotency_" + Guid.NewGuid();
        var (context, _, _) = CreateContextAndProvider(dbName);
        var seeder = new DataSeederService(context, NullLogger<DataSeederService>.Instance);

        // Run seed 3 times consecutively
        await seeder.SeedStatusCatalogAsync();
        await seeder.SeedStatusCatalogAsync();
        await seeder.SeedStatusCatalogAsync();

        var count = await context.StatusCatalog.CountAsync();
        count.Should().Be(32, "DataSeederService should guard against duplicate inserts when catalog already contains data");

        // Assert all 32 IDs are strictly unique
        var distinctIds = await context.StatusCatalog.Select(s => s.Id).Distinct().CountAsync();
        distinctIds.Should().Be(32);

        // Assert all 32 Codes are strictly unique
        var distinctCodes = await context.StatusCatalog.Select(s => s.Code).Distinct().CountAsync();
        distinctCodes.Should().Be(32);
    }

    [Fact]
    public async Task StatusCatalog_SoftDeleteQueryFilter_ExcludesDeletedRecordsFromStandardQueries()
    {
        var dbName = "StatusCatalog_SoftDelete_" + Guid.NewGuid();
        var (context, _, _) = CreateContextAndProvider(dbName);

        var activeEntry = new StatusCatalogEntry(1, "ACTIVE", "Global", "Activo", "TEST");
        var deletedEntry = new StatusCatalogEntry(2, "DELETED_ENTRY", "Global", "Eliminado", "TEST")
        {
            IsDeleted = true,
            DeletedAtUtc = DateTime.UtcNow,
            DeletedBy = "TEST_ADMIN"
        };

        context.StatusCatalog.AddRange(activeEntry, deletedEntry);
        await context.SaveChangesAsync();

        // Standard query respects query filter
        var visibleEntries = await context.StatusCatalog.ToListAsync();
        visibleEntries.Should().ContainSingle();
        visibleEntries[0].Id.Should().Be(1);

        // IgnoreQueryFilters exposes soft-deleted entry
        var allEntries = await context.StatusCatalog.IgnoreQueryFilters().ToListAsync();
        allEntries.Should().HaveCount(2);
        allEntries.Should().Contain(e => e.Id == 2 && e.IsDeleted);
    }

    #endregion

    #region TenantBusinessRules Adversarial Tests

    [Fact]
    public async Task TenantBusinessRules_NullAndWhitespaceKeys_SafelyReturnNullOrDefault()
    {
        var dbName = "TenantRules_NullKeys_" + Guid.NewGuid();
        var (_, _, provider) = CreateContextAndProvider(dbName);
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Null key
        var nullVal = await policyProvider.GetRuleValueAsync(1, null!);
        nullVal.Should().BeNull();

        var nullTyped = await policyProvider.GetRuleValueAsync<int>(1, null!, defaultValue: 42);
        nullTyped.Should().Be(42);

        var nullActive = await policyProvider.IsRuleActiveAsync(1, null!);
        nullActive.Should().BeFalse();

        // Empty key
        var emptyVal = await policyProvider.GetRuleValueAsync(1, "");
        emptyVal.Should().BeNull();

        var emptyTyped = await policyProvider.GetRuleValueAsync<string>(1, "", defaultValue: "DEF");
        emptyTyped.Should().Be("DEF");

        // Whitespace-only key
        var wsVal = await policyProvider.GetRuleValueAsync(1, "   \t\r\n   ");
        wsVal.Should().BeNull();

        var wsActive = await policyProvider.IsRuleActiveAsync(1, "   ");
        wsActive.Should().BeFalse();
    }

    [Fact]
    public async Task TenantBusinessRules_NullRuleValuesInDb_HandledSafely()
    {
        var dbName = "TenantRules_NullValuesInDb_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(10, "Rule.WithNullValue", null, isActive: true, "TEST"),
            new TenantBusinessRule(10, "Rule.WithEmptyValue", "", isActive: true, "TEST"),
            new TenantBusinessRule(10, "Rule.WithWhitespaceValue", "   ", isActive: true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Null value rule is active
        var isActive = await policyProvider.IsRuleActiveAsync(10, "Rule.WithNullValue");
        isActive.Should().BeTrue("a rule can be active even if its value payload is null");

        // String lookup returns null
        var strVal = await policyProvider.GetRuleValueAsync(10, "Rule.WithNullValue");
        strVal.Should().BeNull();

        // Typed lookups return defaults
        var intVal = await policyProvider.GetRuleValueAsync<int>(10, "Rule.WithNullValue", defaultValue: 77);
        intVal.Should().Be(77);

        var boolVal = await policyProvider.GetRuleValueAsync<bool>(10, "Rule.WithNullValue", defaultValue: true);
        boolVal.Should().BeTrue();

        // GetRulesForCompanyAsync excludes null RuleValues
        var rulesMap = await policyProvider.GetRulesForCompanyAsync(10);
        rulesMap.Should().NotContainKey("Rule.WithNullValue", "rules with null value are omitted from string dictionary");
        rulesMap.Should().ContainKey("Rule.WithEmptyValue");
        rulesMap["Rule.WithEmptyValue"].Should().Be("");
    }

    #endregion
}
