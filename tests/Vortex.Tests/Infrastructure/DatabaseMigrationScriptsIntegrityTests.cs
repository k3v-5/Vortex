using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DatabaseMigrationScriptsIntegrityTests
{
    private static string ResolveSqlDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "scripts", "sql");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("No se encontró el directorio scripts/sql en la raíz del repositorio.");
    }

    [Fact]
    public void MigrationScripts_ShouldExistHaveUniquePrefixesAndContainNoDestructiveDdl()
    {
        var sqlDir = ResolveSqlDirectory();
        var files = Directory.GetFiles(sqlDir, "*.sql")
            .OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase)
            .ToList();

        files.Count.Should().BeGreaterThanOrEqualTo(9);

        var prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            var match = Regex.Match(name, @"^(\d{3})_[a-z0-9_]+\.sql$");
            match.Success.Should().BeTrue($"el script {name} debe cumplir con el formato NNN_nombre.sql");
            prefixes.Add(match.Groups[1].Value).Should().BeTrue($"prefijo numérico duplicado en {name}");

            var content = File.ReadAllText(file, Encoding.UTF8);
            content.Trim().Should().NotBeNullOrWhiteSpace($"el script {name} no debe estar vacío");
            Regex.IsMatch(content, @"\bDROP\s+TABLE\b", RegexOptions.IgnoreCase).Should().BeFalse($"DDL destructivo prohibido en {name}");
            Regex.IsMatch(content, @"\bTRUNCATE\s+TABLE\b", RegexOptions.IgnoreCase).Should().BeFalse($"TRUNCATE destructivo prohibido en {name}");
        }

        var mig009 = File.ReadAllText(Path.Combine(sqlDir, "009_enable_pgvector_and_control_schema.sql"), Encoding.UTF8);
        mig009.Should().Contain("CREATE SCHEMA IF NOT EXISTS \"Control\"");
        mig009.Should().Contain("CREATE EXTENSION IF NOT EXISTS vector");

        var mig010 = File.ReadAllText(Path.Combine(sqlDir, "010_create_screen_control_tables.sql"), Encoding.UTF8);
        mig010.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenManifests\"");
        mig010.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenFieldSpecs\"");
        mig010.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenActionSpecs\"");
        mig010.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"TenantFeatureFlags\"");
        mig010.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenBusinessRuleBindings\"");

        var mig011 = File.ReadAllText(Path.Combine(sqlDir, "011_create_visual_guides_tables.sql"), Encoding.UTF8);
        mig011.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenVisualGuides\"");
        mig011.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"ScreenVisualGuideSteps\"");

        var mig012 = File.ReadAllText(Path.Combine(sqlDir, "012_create_rag_knowledge_chunks.sql"), Encoding.UTF8);
        mig012.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"KnowledgeChunks\"");
        mig012.Should().Contain("vector(768)");
        mig012.Should().Contain("USING hnsw");
        mig012.Should().Contain("USING gin");

        var mig013 = File.ReadAllText(Path.Combine(sqlDir, "013_create_copilot_quotas_and_mcp_audit.sql"), Encoding.UTF8);
        mig013.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"TenantCopilotQuotas\"");
        mig013.Should().Contain("CREATE TABLE IF NOT EXISTS \"Control\".\"McpToolInvocationAudits\"");

        var mig014 = File.ReadAllText(Path.Combine(sqlDir, "014_pgvector_hybrid_rag_sync.sql"), Encoding.UTF8);
        mig014.Should().Contain("CREATE INDEX IF NOT EXISTS \"IX_KnowledgeChunks_Active_Company_Screen\"");
        mig014.Should().Contain("CAST(\"EmbeddingVectorJson\" AS vector(768))");

        var mig015 = File.ReadAllText(Path.Combine(sqlDir, "015_upgrade_rag_bilingual_768_hnsw.sql"), Encoding.UTF8);
        mig015.Should().Contain("OfficialGuidanceEs");
        mig015.Should().Contain("UiActionHintEn");
        mig015.Should().Contain("vector(768)");
        mig015.Should().Contain("IX_KnowledgeChunks_Embedding_Hnsw");
        mig015.Should().Contain("IX_KnowledgeChunks_SearchTsvEs_Gin");
        mig015.Should().Contain("IX_KnowledgeChunks_SearchTsvEn_Gin");
    }
}
