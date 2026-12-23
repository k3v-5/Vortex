using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Identity;
using Vortex.Infrastructure.Tenancy;
using Xunit;

namespace Vortex.Tests.Features;

[Collection("ApiIntegrationTests")]
public class MultiTenantIsolationSecurityTests
{
    private readonly Vortex.Tests.ApiWebApplicationFactory _factory;

    public MultiTenantIsolationSecurityTests(Vortex.Tests.ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void VortexDbContext_AllRootCompanyIdEntities_MustHaveTenantFilterAndCompanyIdIndex()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase($"model-audit-{Guid.NewGuid()}")
            .Options;

        using var db = new VortexDbContext(options);
        var missingFilter = new List<string>();
        var missingIndex = new List<string>();

        foreach (var et in db.Model.GetEntityTypes())
        {
            if (et.IsOwned() || et.BaseType != null || et.ClrType == typeof(Company)) continue;
            if (et.FindProperty("CompanyId") == null) continue;

            string filterText = et.GetQueryFilter()?.ToString() ?? string.Empty;
            if (!filterText.Contains("CompanyId", StringComparison.Ordinal) &&
                !filterText.Contains("CurrentCompanyId", StringComparison.Ordinal))
            {
                missingFilter.Add(et.ClrType.Name);
            }

            if (et.FindPrimaryKey() != null)
            {
                bool hasLeadingCompanyIdx = et.GetIndexes()
                    .Any(ix => ix.Properties.Count > 0 && ix.Properties[0].Name == "CompanyId");
                if (!hasLeadingCompanyIdx)
                {
                    missingIndex.Add(et.ClrType.Name);
                }
            }
        }

        missingFilter.Should().BeEmpty("toda entidad raíz con CompanyId debe tener filtro global de tenant");
        missingIndex.Should().BeEmpty("toda entidad raíz con CompanyId debe tener índice sobre CompanyId");
    }

    [Fact]
    public async Task MultiTenantQueryFilters_ThreeCompanies_NeverLeakPreviouslyUnfilteredEntities()
    {
        string dbName = $"three-tenant-isolation-{Guid.NewGuid()}";
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        using (var seedCtx = new VortexDbContext(options))
        {
            seedCtx.StatusCatalog.AddRange(
                new StatusCatalogEntry { CompanyId = 0, Code = "GLOBAL_OK", EntityType = "Trip", DisplayName = "Global" },
                new StatusCatalogEntry { CompanyId = 101, Code = "A_ONLY", EntityType = "Trip", DisplayName = "Tenant 101" },
                new StatusCatalogEntry { CompanyId = 102, Code = "B_ONLY", EntityType = "Trip", DisplayName = "Tenant 102" },
                new StatusCatalogEntry { CompanyId = 103, Code = "C_ONLY", EntityType = "Trip", DisplayName = "Tenant 103" }
            );
            seedCtx.BankingAuditLogs.AddRange(
                new BankingAuditLog { CompanyId = 101, ActionDescription = "A_PAY", EventType = "PAY", EntityName = "Account", RecordId = 1 },
                new BankingAuditLog { CompanyId = 102, ActionDescription = "B_PAY", EventType = "PAY", EntityName = "Account", RecordId = 2 },
                new BankingAuditLog { CompanyId = 103, ActionDescription = "C_PAY", EventType = "PAY", EntityName = "Account", RecordId = 3 }
            );
            await seedCtx.SaveChangesAsync();
        }

        var tenantA = new TenantContext();
        tenantA.SetTenant(101, "userA");
        using var ctxA = new VortexDbContext(options, tenantA);

        var statusesA = await ctxA.StatusCatalog.Select(s => s.Code).ToListAsync();
        statusesA.Should().Contain(new[] { "GLOBAL_OK", "A_ONLY" });
        statusesA.Should().NotContain(new[] { "B_ONLY", "C_ONLY" });

        var auditA = await ctxA.BankingAuditLogs.Select(b => b.ActionDescription).ToListAsync();
        auditA.Should().Equal("A_PAY");
    }

    [Fact]
    public async Task Api_HeaderZeroOrQueryMismatch_MustBeRejectedBeforeEndpointExecutes()
    {
        using var scope = _factory.Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<Vortex.Application.Features.Identity.Interfaces.ITokenService>();
        var user = new SystemUser(991, "tenant.tester", "tester@vortex.mx", "Tenant Tester", "hash", defaultCompanyId: 1, isSuperAdmin: false);
        string jwt = tokenService.GenerateAccessToken(user, 1, new[] { "Operator" });

        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jwt);

        var zeroHeaderReq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, "/api/v1/navigation/user-menu");
        zeroHeaderReq.Headers.Add("X-Company-Id", "0");
        var zeroHeaderResp = await client.SendAsync(zeroHeaderReq);
        zeroHeaderResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var zeroQueryResp = await client.GetAsync("/api/v1/navigation/user-menu?companyId=0");
        zeroQueryResp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var mismatchReq = new System.Net.Http.HttpRequestMessage(System.Net.Http.HttpMethod.Get, "/api/v1/navigation/user-menu?companyId=2");
        mismatchReq.Headers.Add("X-Company-Id", "1");
        var mismatchResp = await client.SendAsync(mismatchReq);
        mismatchResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public void Services_IgnoreQueryFilters_MustNeverBypassTenantIsolationOnCompanyScopedEntities()
    {
        var repoRoot = LocateRepoRoot();
        var domainEntities = Directory.GetFiles(Path.Combine(repoRoot, "src", "Vortex.Domain", "Entities"), "*.cs", SearchOption.AllDirectories);
        var tenantEntities = new HashSet<string>(StringComparer.Ordinal);
        foreach (var file in domainEntities)
        {
            string content = File.ReadAllText(file);
            var blocks = System.Text.RegularExpressions.Regex.Split(content, @"(?=\b(?:public|internal)\s+(?:sealed\s+|abstract\s+)?class\s+\w+)");
            foreach (var block in blocks)
            {
                var clsMatch = System.Text.RegularExpressions.Regex.Match(block, @"\b(?:public|internal)\s+(?:sealed\s+|abstract\s+)?class\s+(\w+)");
                if (!clsMatch.Success) continue;
                if (block.Contains("ITenantScoped", StringComparison.Ordinal) ||
                    System.Text.RegularExpressions.Regex.IsMatch(block, @"\bpublic\s+int\s+CompanyId\b"))
                {
                    tenantEntities.Add(clsMatch.Groups[1].Value);
                }
            }
        }

        var dbSetToEntity = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var ctxFile in Directory.GetFiles(Path.Combine(repoRoot, "src", "Vortex.Infrastructure", "Data"), "VortexDbContext*.cs"))
        {
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(ctxFile), @"DbSet<(\w+)>\s+(\w+)"))
                dbSetToEntity[m.Groups[2].Value] = m.Groups[1].Value;
        }

        var leaks = new List<string>();
        foreach (var svcFile in Directory.GetFiles(Path.Combine(repoRoot, "src", "Vortex.Infrastructure", "Services"), "*.cs"))
        {
            string text = File.ReadAllText(svcFile);
            if (!text.Contains("IgnoreQueryFilters", StringComparison.Ordinal)) continue;
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text, @"[^;{}\n]*(?:\n[^;]*?)?\.IgnoreQueryFilters\(\)[^;]*"))
            {
                string stmt = m.Value;
                if (stmt.Contains("CompanyId", StringComparison.OrdinalIgnoreCase) || stmt.Contains("TargetCompanyId", StringComparison.Ordinal))
                    continue;
                var dbMatch = System.Text.RegularExpressions.Regex.Match(stmt, @"\.(\w+)\s*(?:\.\s*AsNoTracking\(\)\s*)?\.IgnoreQueryFilters\(\)");
                string prop = dbMatch.Success ? dbMatch.Groups[1].Value : string.Empty;
                if (dbSetToEntity.TryGetValue(prop, out var entity) && tenantEntities.Contains(entity))
                    leaks.Add($"{Path.GetFileName(svcFile)} ({prop} / {entity})");
            }
        }

        leaks.Should().BeEmpty("todo acceso con IgnoreQueryFilters() sobre entidades ITenantScoped debe filtrar explícitamente por CompanyId");
    }

    [Fact]
    public void FrontendApiClients_MustNotUseFailOpenCompanyIdEqualsOneDefaults()
    {
        var repoRoot = LocateRepoRoot();
        var apiFiles = Directory.GetFiles(Path.Combine(repoRoot, "frontend", "src", "api"), "*.ts", SearchOption.AllDirectories);
        var offenders = new List<string>();
        foreach (var file in apiFiles)
        {
            string text = File.ReadAllText(file);
            if (System.Text.RegularExpressions.Regex.IsMatch(text, @"companyId\s*:\s*number\s*=\s*1\b"))
                offenders.Add(Path.GetRelativePath(repoRoot, file));
        }
        offenders.Should().BeEmpty("los clientes HTTP del frontend deben resolver getActiveCompanyId() en lugar de usar companyId = 1");
    }

    private static string LocateRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Vortex.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("No se localizó la raíz del repositorio Vortex.");
    }
}
