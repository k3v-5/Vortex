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
    #region Static Analysis: Tenant Business Rules (R3)

    [Fact]
    public void TenantBusinessRules_TableDefinition_ExistsInTableCsv_WithAuditColumns()
    {
        var tableCsvPath = LocateRepoPath("RARA", "table.csv");
        tableCsvPath.Should().NotBeNull();

        var lines = File.ReadAllLines(tableCsvPath!);
        var ruleColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            if (string.Equals(parts[0].Trim(), "Master", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(parts[1].Trim(), "TenantBusinessRules", StringComparison.OrdinalIgnoreCase))
            {
                ruleColumns.Add(parts[2].Trim());
            }
        }

        ruleColumns.Should().Contain("Id");
        ruleColumns.Should().Contain("CompanyId");
        ruleColumns.Should().Contain("RuleKey");
        ruleColumns.Should().Contain("RuleValue");
        ruleColumns.Should().Contain("IsActive");
        foreach (var audit in RequiredAuditColumns)
        {
            ruleColumns.Should().Contain(audit, $"[Master].[TenantBusinessRules] debe incluir {audit}");
        }
    }

    [Fact]
    public void StaticAnalysis_SpCsv_ContainsZeroHardcodedCompanyConditionals()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull();

        var lines = File.ReadAllLines(spCsvPath!);
        var violations = new List<string>();

        var hardcodedCompanyRegex = new Regex(@"\bif\s*\(\s*@?idEmpresa\s*=\s*\d+\s*\)|\bif\s+@?idEmpresa\s*=\s*\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var spName = parts[1];
            var definition = parts[3];

            if (hardcodedCompanyRegex.IsMatch(definition))
            {
                violations.Add($"{spName}: contiene condicional hardcodeado de idEmpresa");
            }
        }

        violations.Should().BeEmpty("RARA/sp.csv no debe contener condicionales 'if idEmpresa = <number>' hardcodeados");
    }

    #endregion

    #region Static Analysis: Legacy Tables & Dual Views Decommissioning (R4)

    [Fact]
    public void StaticAnalysis_SpCsv_ContainsZeroLegacyETableReferences()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        spCsvPath.Should().NotBeNull();

        var lines = File.ReadAllLines(spCsvPath!);
        var violations = new List<string>();

        var eTableRegex = new Regex(@"(?:FROM|JOIN|INTO|UPDATE)\s+(?:\[dbo\]\.)?\[?e_([a-zA-Z0-9_]+)\]?", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 4) continue;

            var spName = parts[1];
            var definition = parts[3];

            var matches = eTableRegex.Matches(definition);
            foreach (RegexMatch m in matches)
            {
                var tableName = m.Groups[1].Value;
                if (!tableName.StartsWith("temp", StringComparison.OrdinalIgnoreCase) &&
                    !tableName.StartsWith("tmp", StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add($"{spName}: tabla legacy e_{tableName} referenciada");
                }
            }
        }

        violations.Should().BeEmpty("RARA/sp.csv no debe contener referencias a tablas legacy con prefijo e_*");
    }

    [Fact]
    public void StaticAnalysis_OneSpCsv_ContainsZeroDualCompatibilityViews()
    {
        var oneSpCsvPath = LocateRepoPath("RARA", "1sp.csv") ?? LocateRepoPath("RARA", "sp.csv");
        oneSpCsvPath.Should().NotBeNull();

        var lines = File.ReadAllLines(oneSpCsvPath!);
        var violations = new List<string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            var routineType = parts[2].Trim();
            var routineName = parts[1].Trim();
            var schema = parts[0].Trim();
            var fullName = $"{schema}.{routineName}";

            if (string.Equals(routineType, "VIEW", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var dualView in DualCompatibilityViews)
                {
                    if (string.Equals(fullName, dualView, StringComparison.OrdinalIgnoreCase))
                    {
                        violations.Add($"Dual compatibility view '{dualView}' sigue presente en RARA/1sp.csv");
                    }
                }
            }
        }

        violations.Should().BeEmpty("Las 25 Vistas de Compatibilidad Dual deben haber sido removidas de RARA/1sp.csv");
    }

    #endregion

    #region Service Layer Synchronization: DynamicLookupService, DynamicBrowserService & SqlProcedureExecutor (R5)

    [Fact]
    public async Task DynamicLookupService_ResolvesCanonicalProcedureAndMapsPascalCaseColumns()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 101,
                ["UnitId"] = 101,
                ["EconomicNumber"] = "ECO-101",
                ["PlateNumber"] = "88-AA-1B",
                ["CompanyId"] = 1,
                ["StatusId"] = 1
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "Fleet.UnitLookup",
            Filter = "ECO",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("101");
        result.Value[0].Description.Should().Be("ECO-101");
        result.Value[0].Code.Should().Be("88-AA-1B");
    }

    [Fact]
    public async Task DynamicBrowserService_ResolvesCanonicalStandardNameAndEnrichesRowAliases()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 201,
                ["EconomicNumber"] = "TR-201",
                ["PlateNumber"] = "77-BB-2C",
                ["CompanyId"] = 2,
                ["StatusId"] = 1
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicBrowserService(mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "Fleet.AssignmentOrderBrowser",
            PageIndex = 1,
            PageSize = 10,
            CompanyId = 2
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);

        var row = result.Value.Items[0];
        row.Should().ContainKey("ID");
        row.Should().ContainKey("Id");
        row.Should().ContainKey("EconomicNumber");
        row.Should().ContainKey("NoEconomico");
        row.Should().ContainKey("PlateNumber");
        row.Should().ContainKey("Placas");
        row.Should().ContainKey("CompanyId");
        row.Should().ContainKey("idEmpresa");
        row.Should().ContainKey("StatusId");
        row.Should().ContainKey("Status");
        row.Should().ContainKey("Estatus");
    }

    [Theory]
    [InlineData("stp_OrdenesAsignacion_List_v2", "usp_Fleet_AssignmentOrder_List")]
    [InlineData("stp_Unidades_List_v3", "usp_Fleet_Unit_Pick")]
    [InlineData("stp_SubLineasNegocio_List_v1", "usp_Master_BusinessSubLine_Pick")]
    public void SqlProcedureExecutor_NormalizesLegacyProceduresToCanonical(string legacySp, string expectedCanonicalPrefix)
    {
        var options = new DatabaseOptions
        {
            ConnectionString = "Server=localhost;Database=VortexCore;TrustServerCertificate=True;",
            CommandTimeoutSeconds = 5
        };
        var executor = new SqlProcedureExecutor(options);

        var normalized = executor.NormalizeProcedureName(legacySp);
        normalized.Should().StartWith(expectedCanonicalPrefix);
    }

    [Theory]
    [InlineData("usp_Fleet; DROP TABLE Users;")]
    [InlineData("usp_Billing'; TRUNCATE TABLE Invoices; --")]
    [InlineData("ALTER PROCEDURE sp_Malicious")]
    public async Task SqlProcedureExecutor_BlocksMaliciousExecution(string dangerousInput)
    {
        var options = new DatabaseOptions
        {
            ConnectionString = "Server=localhost;Database=VortexCore;TrustServerCertificate=True;",
            CommandTimeoutSeconds = 5
        };
        var executor = new SqlProcedureExecutor(options);

        var spResult = await executor.QueryAsync<dynamic>(dangerousInput, commandType: CommandType.StoredProcedure);
        spResult.IsFailure.Should().BeTrue();

        var textResult = await executor.QueryAsync<dynamic>(dangerousInput, commandType: CommandType.Text);
        textResult.IsFailure.Should().BeTrue();
    }

    #endregion
}