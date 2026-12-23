using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using Vortex.Infrastructure.Data;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class OperationalBrowserViewsTests
{
    private static readonly string[] ExpectedViews =
    [
        "\"Fleet\".\"vw_AssignmentOrders_Browser\"",
        "\"Fleet\".\"vw_Units_Browser\"",
        "\"Billing\".\"vw_Invoices_Browser\"",
        "\"Treasury\".\"vw_TripSettlements_Browser\"",
        "\"Workshop\".\"vw_WorkOrders_Browser\"",
        "\"Treasury\".\"vw_BankMovements_Browser\"",
        "\"Master\".\"vw_PurchaseOrders_Browser\"",
        "\"Payroll\".\"vw_Employees_Browser\""
    ];

    [Fact]
    public void Migration007_ShouldDefineAllEightOperationalViews_AndEveryColumnMustExistInEfSchemaSnapshot()
    {
        var repoRoot = LocateRepoRoot();
        string migrationSql = File.ReadAllText(Path.Combine(repoRoot, "scripts", "sql", "007_operational_browser_views.sql"));
        string snapshotSql = File.ReadAllText(Path.Combine(repoRoot, "tests", "Vortex.Tests", "Snapshots", "ef_schema.snapshot.sql"));

        var snapshotColumns = ParseSnapshotTableColumns(snapshotSql);

        foreach (string viewFullName in ExpectedViews)
        {
            migrationSql.Should().Contain($"CREATE OR REPLACE VIEW {viewFullName}",
                $"la migración 007 debe definir la vista operacional {viewFullName}");
        }

        // Extrae bloques CREATE OR REPLACE VIEW ...; para validar alias de tabla y columnas reales contra ef_schema.snapshot.sql
        var viewBlocks = Regex.Matches(
            migrationSql,
            @"CREATE OR REPLACE VIEW\s+(?<view>""[^""]+""\.""[^""]+"")\s+AS\s+(?<body>[\s\S]*?);",
            RegexOptions.IgnoreCase);

        viewBlocks.Count.Should().Be(8);

        foreach (Match viewMatch in viewBlocks)
        {
            string viewName = viewMatch.Groups["view"].Value;
            string body = viewMatch.Groups["body"].Value;

            // Removemos subconsultas LATERAL antes de mapear alias externos
            string outerBody = Regex.Replace(body, @"LEFT JOIN LATERAL\s*\([\s\S]*?\)\s*\w+\s+ON\s+true", string.Empty, RegexOptions.IgnoreCase);
            var aliasMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (Match tblMatch in Regex.Matches(outerBody, @"(?:FROM|JOIN)\s+""(?<schema>[^""]+)""\.""(?<table>[^""]+)""\s+(?<alias>[a-zA-Z_][a-zA-Z0-9_]*)", RegexOptions.IgnoreCase))
            {
                string fullTable = $"{tblMatch.Groups["schema"].Value}.{tblMatch.Groups["table"].Value}";
                string alias = tblMatch.Groups["alias"].Value;
                snapshotColumns.Should().ContainKey(fullTable, $"la vista {viewName} referencia una tabla real del esquema EF");
                aliasMap[alias] = fullTable;
            }

            foreach (Match colMatch in Regex.Matches(outerBody, @"\b(?<alias>[a-zA-Z_][a-zA-Z0-9_]*)\.""(?<col>[^""]+)"""))
            {
                string alias = colMatch.Groups["alias"].Value;
                string col = colMatch.Groups["col"].Value;
                if (!aliasMap.TryGetValue(alias, out string? fullTable))
                    continue;

                snapshotColumns[fullTable].Should().Contain(
                    col,
                    $"la vista {viewName} referencia {alias}.\"{col}\" que debe existir en \"{fullTable}\" del snapshot EF");
            }
        }
    }

    [Theory]
    [InlineData("Fleet", "AssignmentOrders", "\"Fleet\".\"vw_AssignmentOrders_Browser\"", "\"DriverFullName\"")]
    [InlineData("Fleet", "Units", "\"Fleet\".\"vw_Units_Browser\"", "\"InsurancePolicyNumber\"")]
    [InlineData("Billing", "Invoices", "\"Billing\".\"vw_Invoices_Browser\"", "\"FiscalUuid\"")]
    [InlineData("Treasury", "TripSettlements", "\"Treasury\".\"vw_TripSettlements_Browser\"", "\"TripOrigin\"")]
    [InlineData("Workshop", "WorkOrders", "\"Workshop\".\"vw_WorkOrders_Browser\"", "\"EstimatedCost\"")]
    [InlineData("Treasury", "BankMovements", "\"Treasury\".\"vw_BankMovements_Browser\"", "\"BankAccountAlias\"")]
    [InlineData("Master", "PurchaseOrders", "\"Master\".\"vw_PurchaseOrders_Browser\"", "\"ApprovedBy\"")]
    [InlineData("Payroll", "Employees", "\"Payroll\".\"vw_Employees_Browser\"", "\"Department\"")]
    public void SqlProcedureExecutor_BuildTableQuery_RoutesOperationalBrowsersToJoinedViews_AndPreservesTenantIsolation(
        string schema,
        string table,
        string expectedView,
        string expectedEnrichedColumn)
    {
        var executor = new SqlProcedureExecutor(new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = "Host=localhost;Database=vortex_test;Username=vortex_test;"
        });

        var (selectSql, selectParams) = executor.BuildTableQuery(schema, table, new { CompanyId = 7 }, isCountOnly: false);
        selectSql.Should().Contain($"FROM {expectedView}");
        selectSql.Should().Contain(expectedEnrichedColumn);
        selectSql.Should().Contain("\"CompanyId\" = @ResolvedCompanyId");
        selectParams.Get<int>("ResolvedCompanyId").Should().Be(7);

        var (countSql, _) = executor.BuildTableQuery(schema, table, new { CompanyId = 7 }, isCountOnly: true);
        countSql.Should().Contain($"FROM \"{schema}\".\"{table}\"");
        countSql.Should().NotContain(expectedView);
    }

    [Fact]
    public void Wave17To26Services_MustUseLegacyWaveOperationRecords_NotDigitalAttachmentRecords()
    {
        var repoRoot = LocateRepoRoot();
        string migration008 = File.ReadAllText(Path.Combine(repoRoot, "scripts", "sql", "008_legacy_wave_operation_records.sql"));
        migration008.Should().Contain("CREATE TABLE IF NOT EXISTS \"Master\".\"LegacyWaveOperationRecords\"");

        var servicesDir = Path.Combine(repoRoot, "src", "Vortex.Infrastructure", "Services");
        var waveFiles = Directory.GetFiles(servicesDir, "*.cs")
            .Where(f => Regex.IsMatch(Path.GetFileName(f), @"Wave(?:1[7-9]|2[0-6])"))
            .ToList();

        waveFiles.Count.Should().BeGreaterThan(0);

        var offenders = waveFiles
            .Where(f => File.ReadAllText(f).Contains("DigitalAttachmentRecord", StringComparison.Ordinal))
            .Select(Path.GetFileName)
            .ToList();

        offenders.Should().BeEmpty("los servicios Wave 17-26 deben persistir en Master.LegacyWaveOperationRecords y no sobrecargar DigitalAttachmentRecords");
    }

    private static Dictionary<string, HashSet<string>> ParseSnapshotTableColumns(string snapshotSql)
    {
        var map = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (Match tblMatch in Regex.Matches(snapshotSql, @"CREATE TABLE ""(?<schema>[^""]+)""\.""(?<table>[^""]+)""\s*\((?<body>[\s\S]*?)\);", RegexOptions.Multiline))
        {
            string key = $"{tblMatch.Groups["schema"].Value}.{tblMatch.Groups["table"].Value}";
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match colMatch in Regex.Matches(tblMatch.Groups["body"].Value, @"^\s*""([^""]+)""", RegexOptions.Multiline))
                cols.Add(colMatch.Groups[1].Value);
            map[key] = cols;
        }
        return map;
    }

    private static string LocateRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "Vortex.slnx")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("No se localizó la raíz del repositorio Vortex.");
    }
}
