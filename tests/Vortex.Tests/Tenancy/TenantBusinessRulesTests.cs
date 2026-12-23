using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Tenancy;

public class TenantBusinessRulesTests
{
    private static (VortexDbContext Context, TenantContext Tenant, IServiceProvider ServiceProvider) CreateContextAndProvider(string dbName)
    {
        var services = new ServiceCollection();
        var tenant = new TenantContext();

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

    [Fact]
    public void CanonicalStatusEnum_ContainsAll31StatusesAndSentinel()
    {
        Enum.GetValues<CanonicalStatus>().Should().HaveCount(32);
        ((int)CanonicalStatus.Active).Should().Be(1);
        ((int)CanonicalStatus.Deleted).Should().Be(2);
        ((int)CanonicalStatus.Cancelled).Should().Be(3);
        ((int)CanonicalStatus.Completed).Should().Be(4);
        ((int)CanonicalStatus.Pending).Should().Be(5);
        ((int)CanonicalStatus.InProcess).Should().Be(6);
        ((int)CanonicalStatus.Closed).Should().Be(7);
        ((int)CanonicalStatus.Open).Should().Be(8);
        ((int)CanonicalStatus.Authorized).Should().Be(9);
        ((int)CanonicalStatus.Rejected).Should().Be(10);
        ((int)CanonicalStatus.Inactive).Should().Be(11);
        ((int)CanonicalStatus.Applied).Should().Be(12);
        ((int)CanonicalStatus.Generated).Should().Be(13);
        ((int)CanonicalStatus.Assigned).Should().Be(14);
        ((int)CanonicalStatus.Invoiced).Should().Be(15);
        ((int)CanonicalStatus.Paid).Should().Be(16);
        ((int)CanonicalStatus.Valid).Should().Be(17);
        ((int)CanonicalStatus.Blocked).Should().Be(18);
        ((int)CanonicalStatus.Error).Should().Be(19);
        ((int)CanonicalStatus.Available).Should().Be(20);
        ((int)CanonicalStatus.Recovered).Should().Be(21);
        ((int)CanonicalStatus.Reforwarded).Should().Be(22);
        ((int)CanonicalStatus.Resolved).Should().Be(23);
        ((int)CanonicalStatus.Downloading).Should().Be(24);
        ((int)CanonicalStatus.Duplicate).Should().Be(25);
        ((int)CanonicalStatus.Modified).Should().Be(26);
        ((int)CanonicalStatus.PendingDelete).Should().Be(27);
        ((int)CanonicalStatus.Cancelling).Should().Be(28);
        ((int)CanonicalStatus.ZeroBalance).Should().Be(29);
        ((int)CanonicalStatus.Production).Should().Be(30);
        ((int)CanonicalStatus.Test).Should().Be(31);
        ((int)CanonicalStatus.All).Should().Be(99);
    }

    [Fact]
    public async Task DataSeeder_SeedsStatusCatalog_WithAll31CanonicalStatuses()
    {
        var dbName = "StatusCatalog_Seed_" + Guid.NewGuid();
        var (context, _, _) = CreateContextAndProvider(dbName);
        var seeder = new DataSeederService(context, NullLogger<DataSeederService>.Instance);

        await seeder.SeedStatusCatalogAsync();

        var entries = await context.StatusCatalog.ToListAsync();
        entries.Should().HaveCount(32);

        var active = entries.First(e => e.Id == 1);
        active.Code.Should().Be("ACTIVE");
        active.DisplayName.Should().Be("Activo");
        active.EntityType.Should().Be("Global");
        active.CreatedBy.Should().Be("DATA_SEEDER");
        active.IsDeleted.Should().BeFalse();

        var zeroBalance = entries.First(e => e.Id == 29);
        zeroBalance.Code.Should().Be("ZERO_BALANCE");
        zeroBalance.DisplayName.Should().Be("Póliza Cero");
        zeroBalance.EntityType.Should().Be("Accounting");
    }

    [Fact]
    public async Task DataSeeder_SeedsBaselineTenantRules_Successfully()
    {
        var dbName = "TenantRules_Seed_" + Guid.NewGuid();
        var (context, _, _) = CreateContextAndProvider(dbName);
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Database:SeedDemoData"] = "true" })
            .Build();
        var seeder = new DataSeederService(context, NullLogger<DataSeederService>.Instance, config);

        await seeder.SeedTenantBusinessRulesAsync();

        var rules = await context.TenantBusinessRules.IgnoreQueryFilters().ToListAsync();
        rules.Should().NotBeEmpty();

        const int specializedCo2 = 2;
        const int mobileWorkersCo57 = 57;
        const int azureWorkersCo92 = 92;
        rules.Should().Contain(r => r.CompanyId == specializedCo2 && r.RuleKey == "Accounting.InvoiceVoucher.AllowCentDifferenceAdjustment" && r.RuleValue == "true");
        rules.Should().Contain(r => r.CompanyId == specializedCo2 && r.RuleKey == "Accounting.InvoiceVoucher.MaxDifferenceTolerance" && r.RuleValue == "1.00");
        rules.Should().Contain(r => r.CompanyId == mobileWorkersCo57 && r.RuleKey == "Payroll.MobileWorkers.CatalogSource" && r.RuleValue == "Local");
        rules.Should().Contain(r => r.CompanyId == azureWorkersCo92 && r.RuleKey == "Payroll.MobileWorkers.HostingEnvironment" && r.RuleValue == "AzureCloud");
    }

    [Fact]
    public async Task TenantPolicyProvider_ResolvesRuleValue_StringAndTyped()
    {
        var dbName = "TenantRules_Resolve_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.AllowCentDifferenceAdjustment", "true", true, "TEST"),
            new TenantBusinessRule(2, "Accounting.InvoiceVoucher.MaxDifferenceTolerance", "1.50", true, "TEST"),
            new TenantBusinessRule(2, "MaxRetryCount", "3", true, "TEST"),
            new TenantBusinessRule(2, "InactiveRule", "some_value", false, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // String lookup
        var strVal = await policyProvider.GetRuleValueAsync(2, "Accounting.InvoiceVoucher.AllowCentDifferenceAdjustment");
        strVal.Should().Be("true");

        // Typed boolean
        var boolVal = await policyProvider.GetRuleValueAsync<bool>(2, "Accounting.InvoiceVoucher.AllowCentDifferenceAdjustment");
        boolVal.Should().BeTrue();

        // Typed decimal
        var decVal = await policyProvider.GetRuleValueAsync<decimal>(2, "Accounting.InvoiceVoucher.MaxDifferenceTolerance");
        decVal.Should().Be(1.50m);

        // Typed integer
        var intVal = await policyProvider.GetRuleValueAsync<int>(2, "MaxRetryCount");
        intVal.Should().Be(3);

        // Inactive rule returns null / default
        var inactiveStr = await policyProvider.GetRuleValueAsync(2, "InactiveRule");
        inactiveStr.Should().BeNull();

        var inactiveWithDefault = await policyProvider.GetRuleValueAsync<int>(2, "InactiveRule", defaultValue: 99);
        inactiveWithDefault.Should().Be(99);

        // Non-existent rule returns null / default
        var nonExistent = await policyProvider.GetRuleValueAsync<string>(2, "NonExistentKey", defaultValue: "FALLBACK");
        nonExistent.Should().Be("FALLBACK");
    }

    [Fact]
    public async Task TenantPolicyProvider_IsRuleActiveAsync_EvaluatesCorrectly()
    {
        var dbName = "TenantRules_IsActive_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(10, "Feature.BetaEnabled", "true", true, "TEST"),
            new TenantBusinessRule(10, "Feature.LegacyDisabled", "false", false, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var isActive1 = await policyProvider.IsRuleActiveAsync(10, "Feature.BetaEnabled");
        var isActive2 = await policyProvider.IsRuleActiveAsync(10, "Feature.LegacyDisabled");
        var isMissing = await policyProvider.IsRuleActiveAsync(10, "Feature.Unknown");

        isActive1.Should().BeTrue();
        isActive2.Should().BeFalse();
        isMissing.Should().BeFalse();
    }

    [Fact]
    public async Task TenantPolicyProvider_GetRulesForCompanyAsync_EnforcesTenantIsolation()
    {
        var dbName = "TenantRules_Isolation_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        context.TenantBusinessRules.AddRange(
            new TenantBusinessRule(1, "Rule.Shared", "Value1", true, "TEST"),
            new TenantBusinessRule(1, "Rule.OnlyFor1", "Alpha", true, "TEST"),
            new TenantBusinessRule(2, "Rule.Shared", "Value2", true, "TEST"),
            new TenantBusinessRule(2, "Rule.OnlyFor2", "Beta", true, "TEST"),
            new TenantBusinessRule(2, "Rule.Inactive", "Gamma", false, "TEST")
        );
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        var rulesComp1 = await policyProvider.GetRulesForCompanyAsync(1);
        var rulesComp2 = await policyProvider.GetRulesForCompanyAsync(2);

        rulesComp1.Should().HaveCount(2);
        rulesComp1["Rule.Shared"].Should().Be("Value1");
        rulesComp1["Rule.OnlyFor1"].Should().Be("Alpha");
        rulesComp1.Should().NotContainKey("Rule.OnlyFor2");

        rulesComp2.Should().HaveCount(2);
        rulesComp2["Rule.Shared"].Should().Be("Value2");
        rulesComp2["Rule.OnlyFor2"].Should().Be("Beta");
        rulesComp2.Should().NotContainKey("Rule.OnlyFor1");
        rulesComp2.Should().NotContainKey("Rule.Inactive");
    }

    [Fact]
    public async Task TenantPolicyProvider_CachesRulesInMemory()
    {
        var dbName = "TenantRules_Cache_" + Guid.NewGuid();
        var (context, _, provider) = CreateContextAndProvider(dbName);

        var rule = new TenantBusinessRule(5, "CachedKey", "InitialValue", true, "TEST");
        context.TenantBusinessRules.Add(rule);
        await context.SaveChangesAsync();

        var policyProvider = provider.GetRequiredService<ITenantPolicyProvider>();

        // First call populates cache
        var val1 = await policyProvider.GetRuleValueAsync(5, "CachedKey");
        val1.Should().Be("InitialValue");

        // Direct DB modification bypassing cache
        rule.RuleValue = "ModifiedDirectlyInDb";
        await context.SaveChangesAsync();

        // Second call should return cached value
        var val2 = await policyProvider.GetRuleValueAsync(5, "CachedKey");
        val2.Should().Be("InitialValue", "el resultado debe provenir de la memoria caché de alto rendimiento");
    }
}
