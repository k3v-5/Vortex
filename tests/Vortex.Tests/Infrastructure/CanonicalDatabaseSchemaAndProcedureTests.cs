using System.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalDatabaseSchemaAndProcedureTests
{
    private static readonly HashSet<string> OfficialDomains = new(StringComparer.OrdinalIgnoreCase)
    {
        "Fleet",
        "Workshop",
        "Billing",
        "Fuel",
        "Payroll",
        "Treasury",
        "Commercial",
        "Master",
        "Executive"
    };

    private static readonly HashSet<string> CanonicalEntities = new(StringComparer.OrdinalIgnoreCase)
    {
        "Units",
        "Trailers",
        "Routes",
        "AssignmentOrders",
        "WorkOrders",
        "CfdiInvoices",
        "Employees",
        "BankAccounts",
        "Customers",
        "Companies"
    };

    private static readonly HashSet<string> RequiredAuditColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "CreatedAtUtc",
        "CreatedBy",
        "UpdatedAtUtc",
        "UpdatedBy",
        "IsDeleted",
        "DeletedAtUtc",
        "DeletedBy"
    };

    [Fact]
    public void CanonicalTables_InTableCsv_BelongToOfficialDomains_AndHaveAuditColumns()
    {
        var tableCsvPath = LocateRepoPath("RARA", "table.csv");
        tableCsvPath.Should().NotBeNull("RARA/table.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(tableCsvPath!);
        lines.Length.Should().BeGreaterThan(1, "RARA/table.csv no debe estar vacío");

        var canonicalTables = new Dictionary<string, (string Schema, string Table, HashSet<string> Columns)>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            var schema = parts[0].Trim();
            var tableName = parts[1].Trim();
            var colName = parts[2].Trim();

            if (OfficialDomains.Contains(schema))
            {
                var fullKey = $"{schema}.{tableName}";
                if (!canonicalTables.TryGetValue(fullKey, out var entry))
                {
                    entry = (schema, tableName, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                    canonicalTables[fullKey] = entry;
                }
                entry.Columns.Add(colName);
            }
        }

        canonicalTables.Count.Should().BeGreaterOrEqualTo(60, "Debe haber al menos 60 tablas canónicas en RARA/table.csv");

        foreach (var (fullKey, entry) in canonicalTables)
        {
            OfficialDomains.Should().Contain(entry.Schema, $"El esquema '{entry.Schema}' de la tabla '{fullKey}' debe ser uno de los 9 dominios oficiales");

            // Check PK Id and Tenant CompanyId
            entry.Columns.Should().Contain("Id", $"La tabla canónica '{fullKey}' debe tener la columna PK 'Id'");
            entry.Columns.Should().Contain("CompanyId", $"La tabla canónica '{fullKey}' debe tener la columna multi-tenant 'CompanyId'");

            // Check 7 audit columns
            foreach (var auditCol in RequiredAuditColumns)
            {
                entry.Columns.Should().Contain(auditCol, $"La tabla canónica '{fullKey}' debe contener el campo de auditoría '{auditCol}'");
            }
        }
    }

    [Fact]
    public void CanonicalTables_In1TableCsv_HaveAuditColumnsAndPrimaryKey()
    {
        var oneTableCsvPath = LocateRepoPath("RARA", "1table.csv");
        oneTableCsvPath.Should().NotBeNull("RARA/1table.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(oneTableCsvPath!);
        lines.Length.Should().BeGreaterThan(1, "RARA/1table.csv no debe estar vacío");

        var canonicalTables = new Dictionary<string, (string Schema, string Table, HashSet<string> Columns)>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            var schema = parts[0].Trim();
            var tableName = parts[1].Trim();
            var colName = parts[2].Trim();

            if (OfficialDomains.Contains(schema))
            {
                var fullKey = $"{schema}.{tableName}";
                if (!canonicalTables.TryGetValue(fullKey, out var entry))
                {
                    entry = (schema, tableName, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
                    canonicalTables[fullKey] = entry;
                }
                entry.Columns.Add(colName);
            }
        }

        canonicalTables.Count.Should().BeGreaterOrEqualTo(60, "Debe haber al menos 60 tablas canónicas en RARA/1table.csv");

        foreach (var (fullKey, entry) in canonicalTables)
        {
            entry.Columns.Should().Contain("Id", $"La tabla canónica '{fullKey}' debe tener 'Id' en RARA/1table.csv");
            entry.Columns.Should().Contain("CompanyId", $"La tabla canónica '{fullKey}' debe tener 'CompanyId' en RARA/1table.csv");

            foreach (var auditCol in RequiredAuditColumns)
            {
                entry.Columns.Should().Contain(auditCol, $"La tabla canónica '{fullKey}' debe tener el campo de auditoría '{auditCol}' en RARA/1table.csv");
            }
        }
    }

    [Fact]
    public void CanonicalIndices_InIndexCsv_FollowCanonicalConventions()
    {
        var indexCsvPath = LocateRepoPath("RARA", "index.csv");
        indexCsvPath.Should().NotBeNull("RARA/index.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(indexCsvPath!);
        lines.Length.Should().BeGreaterThan(1);

        var canonicalIndices = new List<(string Table, string IndexName, string IsPk)>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var table = parts[0].Trim();
            var indexName = parts[1].Trim();
            var isPk = parts[3].Trim();

            if (CanonicalEntities.Contains(table))
            {
                canonicalIndices.Add((table, indexName, isPk));
            }
        }

        canonicalIndices.Should().NotBeEmpty("Deben existir índices canónicos registrados");

        foreach (var (table, indexName, isPk) in canonicalIndices)
        {
            indexName.Should().NotStartWith("IX_HEBER_", $"No debe haber índices con nombres personales en '{table}'");
            indexName.Should().NotStartWith("NonClusteredIndex-", $"No debe haber índices autogenerados en '{table}'");

            if (isPk == "1" || isPk.Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                indexName.Should().StartWith("PK_", $"El índice primario de '{table}' debe comenzar con PK_");
            }
            else
            {
                indexName.Should().StartWith("IX_", $"El índice secundario de '{table}' debe comenzar con IX_");
            }
        }
    }

    [Fact]
    public void StoredProcedures_InSpCsv_ReferenceCanonicalSchemas()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull("RARA/sp.csv debe existir en el repositorio");

        using var reader = new StreamReader(spCsvPath!, System.Text.Encoding.UTF8);
        string? line;
        var canonicalSchemaReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rowCount = 0;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            rowCount++;
            var defn = parts.Length > 3 ? parts[3] : string.Empty;

            if (defn.Contains("[Fleet].[Units]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Fleet].[Units]");
            if (defn.Contains("[Payroll].[Employees]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Payroll].[Employees]");
            if (defn.Contains("[Billing].[CfdiInvoices]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Billing].[CfdiInvoices]");
            if (defn.Contains("[Treasury].[BankAccounts]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Treasury].[BankAccounts]");
            if (defn.Contains("[Commercial].[Customers]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Commercial].[Customers]");
            if (defn.Contains("[Master].[Companies]", StringComparison.OrdinalIgnoreCase)) canonicalSchemaReferences.Add("[Master].[Companies]");
        }

        rowCount.Should().Be(1981, "Deben procesarse las 1981 rutinas de RARA/sp.csv");

        canonicalSchemaReferences.Should().Contain("[Fleet].[Units]", "RARA/sp.csv debe referenciar [Fleet].[Units]");
        canonicalSchemaReferences.Should().Contain("[Payroll].[Employees]", "RARA/sp.csv debe referenciar [Payroll].[Employees]");
        canonicalSchemaReferences.Should().Contain("[Billing].[CfdiInvoices]", "RARA/sp.csv debe referenciar [Billing].[CfdiInvoices]");
        canonicalSchemaReferences.Should().Contain("[Treasury].[BankAccounts]", "RARA/sp.csv debe referenciar [Treasury].[BankAccounts]");
        canonicalSchemaReferences.Should().Contain("[Commercial].[Customers]", "RARA/sp.csv debe referenciar [Commercial].[Customers]");
        canonicalSchemaReferences.Should().Contain("[Master].[Companies]", "RARA/sp.csv debe referenciar [Master].[Companies]");

        var oneSpCsvPath = LocateRepoPath("RARA", "1sp.csv") ?? LocateRepoPath("RARA", "sp.csv");
        oneSpCsvPath.Should().NotBeNull("RARA/sp.csv debe existir en el repositorio");

        using var oneSpReader = new StreamReader(oneSpCsvPath!, System.Text.Encoding.UTF8);
        var oneSpReferences = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while ((line = oneSpReader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;
            var defn = parts[3];

            if (defn.Contains("[Fleet].[AssignmentOrders]", StringComparison.OrdinalIgnoreCase)) oneSpReferences.Add("[Fleet].[AssignmentOrders]");
            if (defn.Contains("[Workshop].[WorkOrders]", StringComparison.OrdinalIgnoreCase)) oneSpReferences.Add("[Workshop].[WorkOrders]");
            if (defn.Contains("[Fuel].[FuelLoads]", StringComparison.OrdinalIgnoreCase)) oneSpReferences.Add("[Fuel].[FuelLoads]");
            if (defn.Contains("[Fuel].[SettlementFuelVouchers]", StringComparison.OrdinalIgnoreCase)) oneSpReferences.Add("[Fuel].[SettlementFuelVouchers]");
        }

        oneSpReferences.Should().Contain("[Fleet].[AssignmentOrders]", "RARA/1sp.csv debe referenciar [Fleet].[AssignmentOrders]");
        oneSpReferences.Should().Contain("[Workshop].[WorkOrders]", "RARA/1sp.csv debe referenciar [Workshop].[WorkOrders]");
        oneSpReferences.Should().Contain("[Fuel].[FuelLoads]", "RARA/1sp.csv debe referenciar [Fuel].[FuelLoads]");
        oneSpReferences.Should().Contain("[Fuel].[SettlementFuelVouchers]", "RARA/1sp.csv debe referenciar [Fuel].[SettlementFuelVouchers]");
    }

    [Fact]
    public void DualCompatibilityViews_ExistAndMapLegacyToCanonicalTables()
    {
        var compCsvPath = LocateRepoPath("RARA", "compatibility_views.csv");
        compCsvPath.Should().NotBeNull("RARA/compatibility_views.csv debe existir");

        var compSqlPath = LocateRepoPath("RARA", "compatibility_views.sql");
        compSqlPath.Should().NotBeNull("RARA/compatibility_views.sql debe existir");

        var csvLines = File.ReadAllLines(compCsvPath!);
        csvLines.Length.Should().BeGreaterOrEqualTo(25, "Deben existir al menos 25 vistas de compatibilidad dual registradas");

        var sqlContent = File.ReadAllText(compSqlPath!);
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_Unidades]");
        sqlContent.Should().Contain("FROM [Fleet].[Units]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_ordenAsignacion]");
        sqlContent.Should().Contain("FROM [Fleet].[AssignmentOrders]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_Trabajadores]");
        sqlContent.Should().Contain("FROM [Payroll].[Employees]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_AreaTrabajo]");
        sqlContent.Should().Contain("FROM [Fleet].[WorkAreas]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_Geocercas]");
        sqlContent.Should().Contain("FROM [Fleet].[Geofences]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_PosicionesSatelite]");
        sqlContent.Should().Contain("FROM [Fleet].[VehiclePositionFixes]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_Talleres]");
        sqlContent.Should().Contain("FROM [Workshop].[MaintenanceWorkshops]");
        sqlContent.Should().Contain("CREATE OR ALTER VIEW [dbo].[e_EstacionesDiesel]");
        sqlContent.Should().Contain("FROM [Fuel].[FuelStations]");
    }
    [Fact]
    public void RaraCsvFiles_HaveValidLineEndingsAndZeroEmptyRows()
    {
        var raraFiles = new[] { "table.csv", "1table.csv", "index.csv", "1index.csv", "sp.csv", "compatibility_views.csv" };
        foreach (var fname in raraFiles)
        {
            var p = LocateRepoPath("RARA", fname);
            p.Should().NotBeNull($"RARA/{fname} debe existir");

            var bytes = File.ReadAllBytes(p!);
            for (int i = 0; i < bytes.Length - 2; i++)
            {
                if (bytes[i] == (byte)'\r' && bytes[i + 1] == (byte)'\r' && bytes[i + 2] == (byte)'\n')
                {
                    Assert.Fail($"El archivo RARA/{fname} contiene corrupcion de retorno de carro \\r\\r\\n en el byte {i}");
                }
            }
        }

        var spPath = LocateRepoPath("RARA", "sp.csv");
        var spLines = File.ReadAllLines(spPath!);
        var nonEmptyLines = spLines.Where(l => !string.IsNullOrWhiteSpace(l)).ToList();
        nonEmptyLines.Count.Should().Be(1981, "RARA/sp.csv debe tener exactamente 1981 rutinas");
        spLines.Length.Should().Be(1981, "RARA/sp.csv no debe contener líneas en blanco interlineadas");
    }
    private static string? LocateRepoPath(params string[] subPaths)
    {
        var current = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(new[] { current }.Concat(subPaths).ToArray());
            if (File.Exists(candidate) || Directory.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(current);
            if (parent == null || parent.FullName == current)
                break;
            current = parent.FullName;
        }

        current = Directory.GetCurrentDirectory();
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(new[] { current }.Concat(subPaths).ToArray());
            if (File.Exists(candidate) || Directory.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(current);
            if (parent == null || parent.FullName == current)
                break;
            current = parent.FullName;
        }

        return null;
    }
}
