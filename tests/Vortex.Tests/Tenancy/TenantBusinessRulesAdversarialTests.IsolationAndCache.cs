using System.Collections.Concurrent;
using System.Globalization;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Tenancy;

public partial class TenantBusinessRulesAdversarialTests
{
    [Fact]
    public async Task TenantPolicyProvider_StrictTenantIsolation_NoCrossTenantLeakage()
    {
        var dbName = "TenantRules_StrictIsolation_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(10, "Tax.Rate", "0.16", true, "TEST"),
            new TenantBusinessRule(10, "Fleet.AllowAutoDispatch", "true", true, "TEST"),
            new TenantBusinessRule(20, "Tax.Rate", "0.08", true, "TEST"),
            new TenantBusinessRule(20, "Fleet.SpecialTollCode", "TOLL_BORDER", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Company 10 checks
        var c10Tax = await policyProvider.GetRuleValueAsync<decimal>(10, "Tax.Rate");
        c10Tax.Should().Be(0.16m);
        var c10SpecialToll = await policyProvider.GetRuleValueAsync(10, "Fleet.SpecialTollCode");
        c10SpecialToll.Should().BeNull("Company 10 no debe ver reglas exclusivas de Company 20");

        // Company 20 checks
        var c20Tax = await policyProvider.GetRuleValueAsync<decimal>(20, "Tax.Rate");
        c20Tax.Should().Be(0.08m);
        var c20AutoDispatch = await policyProvider.GetRuleValueAsync(20, "Fleet.AllowAutoDispatch");
        c20AutoDispatch.Should().BeNull("Company 20 no debe ver reglas exclusivas de Company 10");

        // Company 30 (no rules) checks
        var c30Tax = await policyProvider.GetRuleValueAsync(30, "Tax.Rate");
        c30Tax.Should().BeNull("Company 30 no tiene reglas configuradas");
        var c30Dict = await policyProvider.GetRulesForCompanyAsync(30);
        c30Dict.Should().BeEmpty();
    }

    [Fact]
    public async Task TenantPolicyProvider_GlobalQueryFilter_BypassVerification()
    {
        // Scenario: TenantContext is scoped to Company 1.
        // Direct query on context.TenantBusinessRules applies global query filter: CompanyId == CurrentCompanyId (1).
        // A rule exists in DB for Company 99.
        // TenantPolicyProvider MUST be able to resolve rules for Company 99 via .IgnoreQueryFilters().
        var dbName = "TenantRules_FilterBypass_" + Guid.NewGuid();
        var (context, tenant, provider, _) = CreateEnvironment(dbName, currentCompanyId: 1);

        // Add rule directly using IgnoreQueryFilters context
        context.TenantBusinessRules.Add(new TenantBusinessRule(99, "CrossCompany.PolicyKey", "TargetValue99", true, "TEST"));
        await context.SaveChangesAsync();

        // 1. Direct query through scoped context hides Company 99 due to CurrentCompanyId == 1 filter
        var directScopedRules = await context.TenantBusinessRules.ToListAsync();
        directScopedRules.Should().NotContain(r => r.CompanyId == 99, "el filtro multi-tenant a nivel DbContext oculta empresas ajenas");

        // 2. TenantPolicyProvider MUST resolve Company 99 rule cleanly using IgnoreQueryFilters
        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();
        var resolvedVal = await policyProvider.GetRuleValueAsync(99, "CrossCompany.PolicyKey");
        resolvedVal.Should().Be("TargetValue99", "TenantPolicyProvider debe consultar reglas de cualquier tenant usando AsNoTracking().IgnoreQueryFilters()");
    }

    [Theory]
    // Booleans
    [InlineData("true", typeof(bool), true, false)]
    [InlineData("TRUE", typeof(bool), true, false)]
    [InlineData("True", typeof(bool), true, false)]
    [InlineData("1", typeof(bool), true, false)]
    [InlineData("false", typeof(bool), false, true)]
    [InlineData("FALSE", typeof(bool), false, true)]
    [InlineData("False", typeof(bool), false, true)]
    [InlineData("0", typeof(bool), false, true)]
    [InlineData("invalid_bool", typeof(bool), false, false)]
    // Integers
    [InlineData("42", typeof(int), 42, 0)]
    [InlineData("-15", typeof(int), -15, 0)]
    [InlineData("2147483647", typeof(int), int.MaxValue, 0)]
    [InlineData("not_an_int", typeof(int), 999, 999)]
    // Longs
    [InlineData("9223372036854775807", typeof(long), long.MaxValue, 0L)]
    [InlineData("-9223372036854775808", typeof(long), long.MinValue, 0L)]
    [InlineData("not_a_long", typeof(long), -1L, -1L)]
    // Decimals
    [InlineData("123.45", typeof(decimal), 123.45, 0.0)]
    [InlineData("-0.01", typeof(decimal), -0.01, 0.0)]
    [InlineData("not_a_decimal", typeof(decimal), 9.99, 9.99)]
    // Doubles
    [InlineData("1.5e3", typeof(double), 1500.0, 0.0)]
    [InlineData("-45.67", typeof(double), -45.67, 0.0)]
    [InlineData("not_a_double", typeof(double), 3.14, 3.14)]
    public async Task TenantPolicyProvider_TypeConversions_AdversarialInputs(string rawValue, Type targetType, object expectedValue, object defaultValue)
    {
        var dbName = "TenantRules_Types_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.Add(new TenantBusinessRule(33, "Test.TypeKey", rawValue, true, "TEST"));
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        if (targetType == typeof(bool))
        {
            var res = await policyProvider.GetRuleValueAsync<bool>(33, "Test.TypeKey", (bool)defaultValue);
            res.Should().Be((bool)expectedValue);
        }
        else if (targetType == typeof(int))
        {
            var res = await policyProvider.GetRuleValueAsync<int>(33, "Test.TypeKey", (int)defaultValue);
            res.Should().Be((int)expectedValue);
        }
        else if (targetType == typeof(long))
        {
            var res = await policyProvider.GetRuleValueAsync<long>(33, "Test.TypeKey", (long)defaultValue);
            res.Should().Be((long)expectedValue);
        }
        else if (targetType == typeof(decimal))
        {
            var expectedDec = Convert.ToDecimal(expectedValue, CultureInfo.InvariantCulture);
            var defaultDec = Convert.ToDecimal(defaultValue, CultureInfo.InvariantCulture);
            var res = await policyProvider.GetRuleValueAsync<decimal>(33, "Test.TypeKey", defaultDec);
            res.Should().Be(expectedDec);
        }
        else if (targetType == typeof(double))
        {
            var expectedDbl = Convert.ToDouble(expectedValue, CultureInfo.InvariantCulture);
            var defaultDbl = Convert.ToDouble(defaultValue, CultureInfo.InvariantCulture);
            var res = await policyProvider.GetRuleValueAsync<double>(33, "Test.TypeKey", defaultDbl);
            res.Should().Be(expectedDbl);
        }
    }

    [Fact]
    public async Task TenantPolicyProvider_EnumConversion_ValidAndInvalid()
    {
        var dbName = "TenantRules_EnumConversion_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(50, "Status.ActiveKey", "Active", true, "TEST"),
            new TenantBusinessRule(50, "Status.CompletedUpper", "COMPLETED", true, "TEST"),
            new TenantBusinessRule(50, "Status.InvalidName", "BOGUS_STATUS", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var s1 = await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.ActiveKey", defaultValue: CanonicalStatus.Test);
        s1.Should().Be(CanonicalStatus.Active);

        var s2 = await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.CompletedUpper", defaultValue: CanonicalStatus.Test);
        s2.Should().Be(CanonicalStatus.Completed);

        var s3 = await policyProvider.GetRuleValueAsync<CanonicalStatus>(50, "Status.InvalidName", defaultValue: CanonicalStatus.Test);
        s3.Should().Be(CanonicalStatus.Test, "nombre inválido debe retornar el valor por defecto provisto");
    }

    [Fact]
    public async Task TenantPolicyProvider_HighConcurrency_CacheStress()
    {
        var dbName = "TenantRules_Concurrency_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        // Pre-populate 5 companies with 10 rules each
        for (var comp = 1; comp <= 5; comp++)
        {
            for (var r = 1; r <= 10; r++)
            {
                context.TenantBusinessRules.Add(new TenantBusinessRule(comp, $"Rule.{r}", $"Val_{comp}_{r}", true, "CONCURRENCY_TEST"));
            }
        }
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // Launch 100 concurrent tasks across all 5 companies and 10 rules
        var tasks = new List<Task>();
        var failureBag = new ConcurrentBag<string>();

        for (var i = 0; i < 100; i++)
        {
            var comp = (i % 5) + 1;
            var ruleNum = (i % 10) + 1;
            var expected = $"Val_{comp}_{ruleNum}";
            var key = $"Rule.{ruleNum}";

            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    var val = await policyProvider.GetRuleValueAsync(comp, key);
                    if (val != expected)
                    {
                        failureBag.Add($"Mismatch for Comp={comp}, Key={key}: Expected '{expected}', Got '{val}'");
                    }
                }
                catch (Exception ex)
                {
                    failureBag.Add($"Exception on task: {ex.Message}");
                }
            }));
        }

        await Task.WhenAll(tasks);
        failureBag.Should().BeEmpty("la lectura concurrente y población simultánea de caché debe ser 100% thread-safe");
    }

    [Fact]
    public async Task TenantPolicyProvider_CacheIsolationBetweenTenants_SameKeyDifferentValues()
    {
        var dbName = "TenantRules_CacheCollision_" + Guid.NewGuid();
        var (context, _, provider, _) = CreateEnvironment(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(101, "SharedKey", "AlphaValue", true, "TEST"),
            new TenantBusinessRule(102, "SharedKey", "BetaValue", true, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var v101 = await policyProvider.GetRuleValueAsync(101, "SharedKey");
        var v102 = await policyProvider.GetRuleValueAsync(102, "SharedKey");

        v101.Should().Be("AlphaValue");
        v102.Should().Be("BetaValue");

        // Verify repeated calls stay distinct (no cross-tenant cache pollution)
        (await policyProvider.GetRuleValueAsync(101, "SharedKey")).Should().Be("AlphaValue");
        (await policyProvider.GetRuleValueAsync(102, "SharedKey")).Should().Be("BetaValue");
    }

    [Fact]
    public async Task TenantPolicyProvider_CacheInvalidation_UponExplicitCacheClear()
    {
        var dbName = "TenantRules_Invalidation_" + Guid.NewGuid();
        var (context, _, provider, cache) = CreateEnvironment(dbName);

        var rule = new TenantBusinessRule(88, "MutableKey", "OldValue", true, "TEST");
        context.TenantBusinessRules.Add(rule);
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // 1. First read populates cache
        var val1 = await policyProvider.GetRuleValueAsync(88, "MutableKey");
        val1.Should().Be("OldValue");

        // 2. Direct modification in database
        rule.RuleValue = "NewValueUpdated";
        await context.SaveChangesAsync();

        // 3. Without cache invalidation, old value is still cached
        var cachedVal = await policyProvider.GetRuleValueAsync(88, "MutableKey");
        cachedVal.Should().Be("OldValue");

        // 4. Invalidate cache key for company 88
        cache.Remove(Vortex.Application.Common.Caching.CacheKeyBuilder.BuildTenantKey(88, "tenant_rules", "map"));

        // 5. Subsequent read should fetch fresh value from database
        var refreshedVal = await policyProvider.GetRuleValueAsync(88, "MutableKey");
        refreshedVal.Should().Be("NewValueUpdated", "tras remover la clave de la caché en memoria, la siguiente consulta debe refrescarse desde la base de datos");
    }
}
