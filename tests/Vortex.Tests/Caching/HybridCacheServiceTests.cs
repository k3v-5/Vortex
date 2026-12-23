using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Common.Caching;
using Vortex.Infrastructure.Caching;
using Xunit;

namespace Vortex.Tests.Caching;

public class HybridCacheServiceTests
{
    private readonly ICacheService _cacheService;

    public HybridCacheServiceTests()
    {
        var services = new ServiceCollection();
        services.AddMemoryCache();
        services.AddDistributedMemoryCache();
        services.AddSingleton<ILogger<HybridCacheService>, NullLogger<HybridCacheService>>();
        services.AddSingleton<ICacheService, HybridCacheService>();

        var sp = services.BuildServiceProvider();
        _cacheService = sp.GetRequiredService<ICacheService>();
    }

    [Fact]
    public async Task GetAsync_ReturnsDefault_WhenKeyDoesNotExist()
    {
        string key = CacheKeyBuilder.BuildTenantKey(1, "testing", Guid.NewGuid().ToString());

        var result = await _cacheService.GetAsync<string>(key);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAsync_ReturnsCachedValue_WhenKeyExists()
    {
        string key = CacheKeyBuilder.BuildTenantKey(1, "testing", Guid.NewGuid().ToString());
        string expected = "vortex-cached-payload";

        await _cacheService.SetAsync(key, expected, TimeSpan.FromMinutes(1));
        var result = await _cacheService.GetAsync<string>(key);

        result.Should().Be(expected);
    }

    [Fact]
    public async Task GetOrCreateAsync_InvokesFactoryOnMiss_AndReturnsCachedOnSubsequentCall()
    {
        string key = CacheKeyBuilder.BuildTenantKey(1, "invoices", Guid.NewGuid().ToString());
        int factoryInvocations = 0;

        Task<string> Factory(CancellationToken _)
        {
            factoryInvocations++;
            return Task.FromResult($"invoice_data_{factoryInvocations}");
        }

        // 1. First call -> Cache Miss -> invokes factory
        var firstResult = await _cacheService.GetOrCreateAsync(key, Factory, TimeSpan.FromMinutes(2));
        firstResult.Should().Be("invoice_data_1");
        factoryInvocations.Should().Be(1);

        // 2. Second call -> Cache Hit -> returns cached without invoking factory
        var secondResult = await _cacheService.GetOrCreateAsync(key, Factory, TimeSpan.FromMinutes(2));
        secondResult.Should().Be("invoice_data_1");
        factoryInvocations.Should().Be(1);
    }

    [Fact]
    public async Task RemoveAsync_EvictsKeyFromCache()
    {
        string key = CacheKeyBuilder.BuildTenantKey(1, "orders", Guid.NewGuid().ToString());
        await _cacheService.SetAsync(key, "active_order", TimeSpan.FromMinutes(5));

        var initial = await _cacheService.GetAsync<string>(key);
        initial.Should().Be("active_order");

        await _cacheService.RemoveAsync(key);

        var afterRemoval = await _cacheService.GetAsync<string>(key);
        afterRemoval.Should().BeNull();
    }

    [Fact]
    public async Task RemoveByPrefixAsync_EvictsTenantKeysUnderPrefix_PreservingOtherTenants()
    {
        int tenantA = 101;
        int tenantB = 202;
        string prefixA = CacheKeyBuilder.BuildTenantPrefix(tenantA, "permissions");

        string keyA1 = CacheKeyBuilder.BuildTenantKey(tenantA, "permissions", "user_1");
        string keyA2 = CacheKeyBuilder.BuildTenantKey(tenantA, "permissions", "user_2");
        string keyB1 = CacheKeyBuilder.BuildTenantKey(tenantB, "permissions", "user_1");

        await _cacheService.SetAsync(keyA1, "perms_a1", TimeSpan.FromMinutes(5));
        await _cacheService.SetAsync(keyA2, "perms_a2", TimeSpan.FromMinutes(5));
        await _cacheService.SetAsync(keyB1, "perms_b1", TimeSpan.FromMinutes(5));

        // Invalidate Tenant A permissions
        await _cacheService.RemoveByPrefixAsync(prefixA);

        var valA1 = await _cacheService.GetAsync<string>(keyA1);
        var valA2 = await _cacheService.GetAsync<string>(keyA2);
        var valB1 = await _cacheService.GetAsync<string>(keyB1);

        valA1.Should().BeNull("Tenant A key 1 must be evicted");
        valA2.Should().BeNull("Tenant A key 2 must be evicted");
        valB1.Should().Be("perms_b1", "Tenant B data must remain untouched (Tenant Isolation)");
    }

    [Fact]
    public async Task StrictTenantIsolation_EnsuresKeysNeverCollideAcrossCompanies()
    {
        string keyCompany1 = CacheKeyBuilder.BuildTenantKey(1, "settings", "tax_rate");
        string keyCompany2 = CacheKeyBuilder.BuildTenantKey(2, "settings", "tax_rate");

        keyCompany1.Should().NotBe(keyCompany2);
        keyCompany1.Should().Contain(":1:settings:tax_rate");
        keyCompany2.Should().Contain(":2:settings:tax_rate");

        await _cacheService.SetAsync(keyCompany1, "0.16", TimeSpan.FromMinutes(5));
        await _cacheService.SetAsync(keyCompany2, "0.08", TimeSpan.FromMinutes(5));

        var val1 = await _cacheService.GetAsync<string>(keyCompany1);
        var val2 = await _cacheService.GetAsync<string>(keyCompany2);

        val1.Should().Be("0.16");
        val2.Should().Be("0.08");
    }

    [Theory]
    [InlineData("vtx:prod:1:permissions:42", "permissions")]
    [InlineData("vtx:prod:global:navigation:en", "navigation")]
    [InlineData("vtx:dev:2:tenant_rules:all", "tenant_rules")]
    [InlineData("custom_unstructured_key", "general")]
    [InlineData(null, "general")]
    public void CacheKeyBuilder_ExtractArea_ResolvesCorrectMetricArea(string? key, string expectedArea)
    {
        var area = CacheKeyBuilder.ExtractArea(key!);
        area.Should().Be(expectedArea);
    }
}
