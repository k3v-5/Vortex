using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Tenancy;

public partial class AdversarialTenantAndStatusTests
{
    [Fact]
    public async Task TenantBusinessRules_CasingVariantsAndWhitespaceTrimming_ResolveConsistently()
    {
        var dbName = "TenantRules_CasingVariants_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(20, "Billing.Cfdi.TaxRoundingMode", "Upward", true, "TEST"),
            new TenantBusinessRule(20, "Billing.Cfdi.EnableValidation", "TRUE", true, "TEST"),
            new TenantBusinessRule(20, "Billing.Cfdi.MinTolerance", "0.005", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Exact match
        (await policyProvider.GetRuleValueAsync(20, "Billing.Cfdi.TaxRoundingMode")).Should().Be("Upward");

        // Lowercase query
        (await policyProvider.GetRuleValueAsync(20, "billing.cfdi.taxroundingmode")).Should().Be("Upward");

        // Uppercase query
        (await policyProvider.GetRuleValueAsync(20, "BILLING.CFDI.TAXROUNDINGMODE")).Should().Be("Upward");

        // Leading and trailing whitespace trimmed
        (await policyProvider.GetRuleValueAsync(20, "  Billing.Cfdi.TaxRoundingMode  ")).Should().Be("Upward");
        (await policyProvider.IsRuleActiveAsync(20, "  Billing.Cfdi.TaxRoundingMode  ")).Should().BeTrue();

        // Boolean parsing of uppercase "TRUE"
        (await policyProvider.GetRuleValueAsync<bool>(20, "Billing.Cfdi.EnableValidation")).Should().BeTrue();
    }

    [Fact]
    public async Task TenantBusinessRules_BooleanTypeParsing_CoversAllDialectsAndEdgeCases()
    {
        var dbName = "TenantRules_BoolDialects_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(30, "Bool.LowerTrue", "true", true, "TEST"),
            new TenantBusinessRule(30, "Bool.UpperTrue", "TRUE", true, "TEST"),
            new TenantBusinessRule(30, "Bool.MixedTrue", "TrUe", true, "TEST"),
            new TenantBusinessRule(30, "Bool.One", "1", true, "TEST"),
            new TenantBusinessRule(30, "Bool.LowerFalse", "false", true, "TEST"),
            new TenantBusinessRule(30, "Bool.UpperFalse", "FALSE", true, "TEST"),
            new TenantBusinessRule(30, "Bool.Zero", "0", true, "TEST"),
            new TenantBusinessRule(30, "Bool.InvalidNumber", "2", true, "TEST"),
            new TenantBusinessRule(30, "Bool.InvalidWord", "yes", true, "TEST"),
            new TenantBusinessRule(30, "Bool.InvalidNegative", "-1", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.LowerTrue")).Should().BeTrue();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.UpperTrue")).Should().BeTrue();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.MixedTrue")).Should().BeTrue();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.One")).Should().BeTrue();

        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.LowerFalse")).Should().BeFalse();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.UpperFalse")).Should().BeFalse();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.Zero")).Should().BeFalse();

        // Invalid bool strings fall back to defaultValue
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.InvalidNumber", defaultValue: false)).Should().BeFalse();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.InvalidNumber", defaultValue: true)).Should().BeTrue();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.InvalidWord", defaultValue: true)).Should().BeTrue();
        (await policyProvider.GetRuleValueAsync<bool>(30, "Bool.InvalidNegative", defaultValue: true)).Should().BeTrue();
    }

    [Fact]
    public async Task TenantBusinessRules_NumericTypeParsing_HandlesOverflowsAndMalformedData()
    {
        var dbName = "TenantRules_NumericParsing_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(40, "Num.StandardInt", "1024", true, "TEST"),
            new TenantBusinessRule(40, "Num.NegativeInt", "-500", true, "TEST"),
            new TenantBusinessRule(40, "Num.ZeroInt", "0", true, "TEST"),
            new TenantBusinessRule(40, "Num.IntWithDecimal", "1024.50", true, "TEST"),
            new TenantBusinessRule(40, "Num.MalformedInt", "1024abc", true, "TEST"),
            new TenantBusinessRule(40, "Num.IntOverflow", "99999999999999999999999999999", true, "TEST"),
            new TenantBusinessRule(40, "Num.StandardDecimal", "12345.6789", true, "TEST"),
            new TenantBusinessRule(40, "Num.NegativeDecimal", "-0.0001", true, "TEST"),
            new TenantBusinessRule(40, "Num.StandardLong", "9223372036854775800", true, "TEST"),
            new TenantBusinessRule(40, "Num.StandardDouble", "3.1415926535", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Int tests
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.StandardInt")).Should().Be(1024);
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.NegativeInt")).Should().Be(-500);
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.ZeroInt")).Should().Be(0);

        // Malformed / float int queries return defaultValue safely
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.IntWithDecimal", defaultValue: -99)).Should().Be(-99);
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.MalformedInt", defaultValue: -99)).Should().Be(-99);
        (await policyProvider.GetRuleValueAsync<int>(40, "Num.IntOverflow", defaultValue: -99)).Should().Be(-99);

        // Decimal tests
        (await policyProvider.GetRuleValueAsync<decimal>(40, "Num.StandardDecimal")).Should().Be(12345.6789m);
        (await policyProvider.GetRuleValueAsync<decimal>(40, "Num.NegativeDecimal")).Should().Be(-0.0001m);

        // Long and Double tests
        (await policyProvider.GetRuleValueAsync<long>(40, "Num.StandardLong")).Should().Be(9223372036854775800L);
        (await policyProvider.GetRuleValueAsync<double>(40, "Num.StandardDouble")).Should().BeApproximately(3.1415926535, 0.000000001);
    }

    [Fact]
    public async Task TenantBusinessRules_EnumParsing_ResolvesValidEnumsAndDefaultsOnInvalid()
    {
        var dbName = "TenantRules_EnumParsing_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(50, "Status.ActiveRule", "Active", true, "TEST"),
            new TenantBusinessRule(50, "Status.LowerPending", "pending", true, "TEST"),
            new TenantBusinessRule(50, "Status.InvalidValue", "NotAValidStatusName", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        (await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.ActiveRule")).Should().Be(CanonicalStatus.Active);
        (await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.LowerPending")).Should().Be(CanonicalStatus.Pending);

        // Invalid enum string should return default
        (await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.InvalidValue", defaultValue: CanonicalStatus.Error))
            .Should().Be(CanonicalStatus.Error);
    }

    [Fact]
    public async Task TenantBusinessRules_NullableTypeSupport_ReturnsNullWhenAppropriate()
    {
        var dbName = "TenantRules_NullableTypes_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(60, "Nullable.IntVal", "55", true, "TEST"),
            new TenantBusinessRule(60, "Nullable.DecVal", "88.99", true, "TEST"),
            new TenantBusinessRule(60, "Nullable.BoolVal", "true", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Present values
        var intVal = await policyProvider.GetRuleValueAsync<int?>(60, "Nullable.IntVal");
        intVal.Should().Be(55);

        var decVal = await policyProvider.GetRuleValueAsync<decimal?>(60, "Nullable.DecVal");
        decVal.Should().Be(88.99m);

        var boolVal = await policyProvider.GetRuleValueAsync<bool?>(60, "Nullable.BoolVal");
        boolVal.Should().BeTrue();

        // Non-existent values with default null
        var missingInt = await policyProvider.GetRuleValueAsync<int?>(60, "Nullable.MissingInt");
        missingInt.Should().BeNull();

        var malformedInt = await policyProvider.GetRuleValueAsync<int?>(60, "Nullable.BoolVal"); // "true" is not an int
        malformedInt.Should().BeNull();
    }

    [Fact]
    public async Task TenantBusinessRules_MultiTenantQueryFilterBypass_VerifiesDbContextIsolationAndProviderAccess()
    {
        var dbName = "TenantRules_FilterBypass_" + Guid.NewGuid();
        // Context initialized for Company 100
        var (context, tenant, provider) = CreateContextAndProvider(dbName, initialCompanyId: 100);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(100, "Rule.Company100", "Val100", true, "TEST"),
            new TenantBusinessRule(200, "Rule.Company200", "Val200", true, "TEST"),
            new TenantBusinessRule(100, "Rule.Deleted100", "Del100", true, "TEST") { IsDeleted = true }
        );
        await context.SaveChangesAsync();

        // 1. Direct query on context with CurrentCompanyId = 100
        var visibleRules = await context.TenantBusinessRules.ToListAsync();
        visibleRules.Should().ContainSingle();
        visibleRules[0].RuleKey.Should().Be("Rule.Company100");

        // 2. Switching tenant context to Company 200
        tenant.SetTenant(200);
        var company200Rules = await context.TenantBusinessRules.ToListAsync();
        company200Rules.Should().ContainSingle();
        company200Rules[0].RuleKey.Should().Be("Rule.Company200");

        // 3. Provider cross-tenant resolution uses IgnoreQueryFilters internally
        // TenantPolicyProvider can fetch Company 100 or 200 without being blocked by ambient tenant
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
        var p100 = await policyProvider.GetRuleValueAsync(100, "Rule.Company100");
        var p200 = await policyProvider.GetRuleValueAsync(200, "Rule.Company200");

        p100.Should().Be("Val100");
        p200.Should().Be("Val200");

        // 4. Soft-deleted rule is NEVER returned by provider even though it uses IgnoreQueryFilters
        var pDeleted = await policyProvider.GetRuleValueAsync(100, "Rule.Deleted100");
        pDeleted.Should().BeNull("provider explicitly filters out IsDeleted records");
    }

    [Fact]
    public async Task TenantBusinessRules_HighConcurrencyStress_ThreadSafeWithoutDeadlocksOrContention()
    {
        var dbName = "TenantRules_ConcurrencyStress_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        for (int c = 1; c <= 5; c++)
        {
            for (int r = 1; r <= 10; r++)
            {
                context.TenantBusinessRules.Add(new TenantBusinessRule(c, $"Key.{r}", $"Val_{c}_{r}", true, "TEST"));
            }
        }
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Concurrently query 100 tasks across multiple threads
        var tasks = Enumerable.Range(1, 100).Select(async i =>
        {
            var companyId = (i % 5) + 1;
            var ruleIndex = (i % 10) + 1;
            var expected = $"Val_{companyId}_{ruleIndex}";

            var actual = await policyProvider.GetRuleValueAsync(companyId, $"Key.{ruleIndex}");
            actual.Should().Be(expected);

            var active = await policyProvider.IsRuleActiveAsync(companyId, $"Key.{ruleIndex}");
            active.Should().BeTrue();

            var allRules = await policyProvider.GetRulesForCompanyAsync(companyId);
            allRules.Should().HaveCount(10);
        });

        await Task.WhenAll(tasks);
    }

    [Fact]
    public async Task TenantBusinessRules_SeedingIdempotency_CallingMultipleTimesDoesNotDuplicateOrThrow()
    {
        var dbName = "TenantRules_SeedIdempotency_" + Guid.NewGuid();
        var (context, _, _) = CreateContextAndProvider(dbName);
        var seeder = new DataSeederService(context, NullLogger<DataSeederService>.Instance);

        // Run seed 3 times consecutively (baseline mode without demo data)
        await seeder.SeedTenantBusinessRulesAsync();
        await seeder.SeedTenantBusinessRulesAsync();
        await seeder.SeedTenantBusinessRulesAsync();

        var baselineCount = await context.TenantBusinessRules.IgnoreQueryFilters().CountAsync();
        baselineCount.Should().Be(9, "SeedTenantBusinessRulesAsync seeds 9 baseline rules when SeedDemoData is disabled and guards against duplicates");

        var demoDbName = "TenantRules_SeedIdempotency_Demo_" + Guid.NewGuid();
        var (demoContext, _, _) = CreateContextAndProvider(demoDbName);
        var demoConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Database:SeedDemoData"] = "true" })
            .Build();
        var demoSeeder = new DataSeederService(demoContext, NullLogger<DataSeederService>.Instance, demoConfig);

        await demoSeeder.SeedTenantBusinessRulesAsync();
        await demoSeeder.SeedTenantBusinessRulesAsync();
        await demoSeeder.SeedTenantBusinessRulesAsync();

        var demoCount = await demoContext.TenantBusinessRules.IgnoreQueryFilters().CountAsync();
        demoCount.Should().Be(25, "SeedTenantBusinessRulesAsync seeds 9 baseline + 16 demo rules from demo_tenant_rules.json when SeedDemoData is enabled");
    }
}
