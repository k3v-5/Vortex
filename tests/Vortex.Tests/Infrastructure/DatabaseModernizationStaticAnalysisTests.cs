using System.Data;
using System.Text.RegularExpressions;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;
using RegexMatch = System.Text.RegularExpressions.Match;

namespace Vortex.Tests.Infrastructure;

public partial class DatabaseModernizationStaticAnalysisTests
{
    private static readonly string[] TargetLinkedServerIps = new[]
    {
        "192.168.1.22",
        "192.168.1.188",
        "192.168.1.21",
        "192.168.1.218",
        "192.168.1.118",
        "192.168.1.20",
        "192.168.1.229",
        "192.168.1.228",
        "40.76.10.2",
        "200.56.117.159"
    };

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

    private static readonly string[] RequiredAuditColumns = new[]
    {
        "CreatedAtUtc",
        "CreatedBy",
        "UpdatedAtUtc",
        "UpdatedBy",
        "IsDeleted",
        "DeletedAtUtc",
        "DeletedBy"
    };

    private static readonly string[] DualCompatibilityViews = new[]
    {
        "dbo.e_Unidades",
        "dbo.e_ordenAsignacion",
        "dbo.e_Trabajadores",
        "dbo.e_Empresa",
        "dbo.e_OrdenServicio",
        "dbo.e_ContabilidadPoliza",
        "dbo.e_ContabilidadPolizaDetalle",
        "dbo.e_Factura",
        "dbo.e_FacturaDetalle",
        "dbo.e_FacturaProveedor",
        "dbo.e_Beneficiarios",
        "dbo.e_Proveedores",
        "dbo.e_CatalogodeCuentas",
        "dbo.e_BancoCuenta",
        "dbo.e_BancoMovimientosCuenta",
        "dbo.e_Articulo",
        "dbo.e_Almacen",
        "dbo.e_Almacenes",
        "dbo.e_Rutas",
        "dbo.e_CargasDiesel",
        "dbo.e_Liquidacion",
        "dbo.e_GastosViaje",
        "dbo.e_ComplementoPago",
        "dbo.e_NominaRecibos",
        "dbo.e_SubLineasNegocio"
    };

    #region Static Analysis: Linked Server and 4-Part Name Elimination (R1)

    [Fact]
    public void StaticAnalysis_SpCsv_ContainsZeroLinkedServerIps()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull("RARA/sp.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(spCsvPath!);
        lines.Length.Should().BeGreaterThan(0);

        var violations = new List<string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var spName = parts[1];
            var definition = parts[3];

            foreach (var ip in TargetLinkedServerIps)
            {
                if (definition.Contains(ip, StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add($"{spName}: contains linked server IP {ip}");
                }
            }
        }

        violations.Should().BeEmpty("RARA/sp.csv no debe contener ninguna referencia a IPs de linked servers");
    }

    [Fact]
    public void StaticAnalysis_SpCsv_ContainsZeroFourPartCrossDatabaseNames()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull("RARA/sp.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(spCsvPath!);
        var violations = new List<string>();

        var fourPartRegex = new Regex(@"(?:\[\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\]|\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b)\.\[?\w+\]?\.\[?\w+\]?\.\[?\w+\]?", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var spName = parts[1];
            var definition = parts[3];

            var matches = fourPartRegex.Matches(definition);
            if (matches.Count > 0)
            {
                foreach (RegexMatch m in matches)
                {
                    violations.Add($"{spName}: 4-part cross-database reference found: '{m.Value}'");
                }
            }
        }

        violations.Should().BeEmpty("RARA/sp.csv no debe contener referencias de 4 partes a bases de datos remotas");
    }

    #endregion

    #region Static Analysis: Status Catalog and String Status Eradication (R2)

    [Fact]
    public void StaticAnalysis_SpCsv_ContainsZeroStringStatusComparisons()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull("RARA/sp.csv debe existir en el repositorio");

        var lines = File.ReadAllLines(spCsvPath!);
        var violations = new List<string>();

        var colPattern = @"(?:(\[[a-zA-Z0-9_]+\]|\b[a-zA-Z0-9_]+)\.)?\[?(Status|Estatus|EstatusReg|StatusRegistro|EstatusRegistro|cveEstatus|EstatusFleet|StatusFleet|subEstatus|subStatus)\]?";
        var compCheck = new Regex($@"{colPattern}\s*(=|<>|!=|\bin\b|\bnot\s+in\b)\s*(\([^\)]+\)|'[^']*')", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        var setCheck = new Regex($@"\bSET\s+{colPattern}\s*=\s*('[^']*')", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        var isnullCheck = new Regex($@"ISNULL\s*\(\s*{colPattern}\s*,\s*('[^']*')\s*\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        var ignoredTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "", "%", "%activo%", "-1", "0", " + @PivotColumnHeaders + "
        };

        var literalRegex = new Regex(@"'([^']*)'", RegexOptions.Compiled);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var spName = parts[1];
            var definition = parts[3];

            foreach (RegexMatch m in compCheck.Matches(definition))
            {
                var val = m.Groups[4].Value;
                foreach (RegexMatch lit in literalRegex.Matches(val))
                {
                    var token = lit.Groups[1].Value.Trim();
                    if (!ignoredTokens.Contains(token))
                    {
                        violations.Add($"{spName}: comparison violation '{m.Value}' (token: '{token}')");
                    }
                }
            }

            foreach (RegexMatch m in setCheck.Matches(definition))
            {
                var val = m.Groups[3].Value;
                foreach (RegexMatch lit in literalRegex.Matches(val))
                {
                    var token = lit.Groups[1].Value.Trim();
                    if (!ignoredTokens.Contains(token))
                    {
                        violations.Add($"{spName}: SET violation '{m.Value}' (token: '{token}')");
                    }
                }
            }

            foreach (RegexMatch m in isnullCheck.Matches(definition))
            {
                var val = m.Groups[3].Value;
                foreach (RegexMatch lit in literalRegex.Matches(val))
                {
                    var token = lit.Groups[1].Value.Trim();
                    if (!ignoredTokens.Contains(token))
                    {
                        violations.Add($"{spName}: ISNULL violation '{m.Value}' (token: '{token}')");
                    }
                }
            }
        }

        violations.Should().BeEmpty("RARA/sp.csv no debe contener comparaciones ni asignaciones de estatus basadas en strings");
    }

    [Fact]
    public void StatusCatalog_EnumCompleteness_ContainsAll31CanonicalStatusesAndSentinel()
    {
        var values = Enum.GetValues<CanonicalStatus>();
        values.Length.Should().BeGreaterOrEqualTo(32, "Debe contener 31 estados canónicos más el centinela All");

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
    public void StatusCatalog_TableDefinition_ExistsInTableCsv_WithAuditColumns()
    {
        var tableCsvPath = LocateRepoPath("RARA", "table.csv");
        tableCsvPath.Should().NotBeNull();

        var lines = File.ReadAllLines(tableCsvPath!);
        var statusColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            if (string.Equals(parts[0].Trim(), "Master", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(parts[1].Trim(), "StatusCatalog", StringComparison.OrdinalIgnoreCase))
            {
                statusColumns.Add(parts[2].Trim());
            }
        }

        statusColumns.Should().Contain("Id");
        statusColumns.Should().Contain("Code");
        statusColumns.Should().Contain("EntityType");
        statusColumns.Should().Contain("DisplayName");
        foreach (var audit in RequiredAuditColumns)
        {
            statusColumns.Should().Contain(audit, $"[Master].[StatusCatalog] debe incluir {audit}");
        }
    }

    #endregion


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