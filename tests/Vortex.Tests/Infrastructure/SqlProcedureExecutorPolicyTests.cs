using System.Data;
using Vortex.Infrastructure.Data;
using FluentAssertions;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class SqlProcedureExecutorPolicyTests
{
    private readonly SqlProcedureExecutor _executor;

    public SqlProcedureExecutorPolicyTests()
    {
        var options = new DatabaseOptions
        {
            ConnectionString = "Server=192.168.100.31,1435;Database=VortexCore;User Id=sa;Password=test;TrustServerCertificate=True;",
            CommandTimeoutSeconds = 5
        };
        _executor = new SqlProcedureExecutor(options);
    }

    [Theory]
    [InlineData("ALTER TABLE Clientes ADD ColumnaNueva INT")]
    [InlineData("DROP TABLE Facturas")]
    [InlineData("TRUNCATE TABLE Polizas")]
    [InlineData("DELETE FROM Usuarios")]
    [InlineData("UPDATE CatProveedores SET Activo = 0")]
    public async Task DirectModificationStatements_MustBeBlockedByGeminiPolicy(string directSql)
    {
        var result = await _executor.QueryAsync<dynamic>(directSql, commandType: CommandType.Text);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DB_MODIFICATION_BLOCKED");
        result.Error.Should().Contain("GEMINI.md");
    }

    [Theory]
    [InlineData("stp_Clientes_List; DROP TABLE Usuarios--")]
    [InlineData("stp_Invalid'Name")]
    [InlineData("stp_Invalid Name With Spaces")]
    public async Task MalformedStoredProcedureNames_MustBeBlocked(string dangerousProcedureName)
    {
        var result = await _executor.QueryAsync<dynamic>(dangerousProcedureName, commandType: CommandType.StoredProcedure);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DB_INVALID_SP_NAME");
    }

    [Theory]
    [InlineData("stp_OrdenAsignacion_List_v8", "usp_Fleet_AssignmentOrder_List")]
    [InlineData("stp_OrdenesAsignacion_List_v2", "usp_Fleet_AssignmentOrder_List")]
    [InlineData("stp_Unidades_List_v3", "usp_Fleet_Unit_Pick")]
    [InlineData("stp_Rutas_SelectPick", "usp_Fleet_Route_List")]
    public void NormalizeProcedureName_MapsLegacyProceduresToCanonical(string legacyProcedure, string expectedCanonical)
    {
        var normalized = _executor.NormalizeProcedureName(legacyProcedure);
        normalized.Should().Be(expectedCanonical);
    }

    [Fact]
    public async Task PostgreSqlExecutor_WithInvalidConnection_FailsGracefullyWithDbError_NotKeywordHostException()
    {
        var pgOptions = new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = "Host=localhost;Port=5432;Database=vortex_db_nonexistent;Username=vortex_user;Password=placeholder;Timeout=1;",
            CommandTimeoutSeconds = 2
        };

        var pgExecutor = new SqlProcedureExecutor(pgOptions);
        var result = await pgExecutor.QueryDynamicListAsync("usp_Fleet_AssignmentOrder_List");

        // Must fail gracefully with DB_SQL_ERROR / DB_UNEXPECTED_ERROR, not "Keyword not supported: host"
        result.IsFailure.Should().BeTrue();
        result.Error.Should().NotContain("Keyword not supported: 'host'");
    }

    [Theory]
    [InlineData("usp_Fleet_CanonicalGpsPosition_List", "Fleet", "GpsPositions")]
    [InlineData("usp_Treasury_CanonicalJournalEntry_List", "Treasury", "JournalEntries")]
    [InlineData("usp_Master_StatusCatalogEntry_List", "Master", "StatusCatalog")]
    [InlineData("usp_Master_ServiceDeskTicket_List", "ServiceDesk", "ServiceDeskTickets")]
    [InlineData("usp_Workshop_WorkOrders_List", "Workshop", "WorkOrders")]
    [InlineData("stp_Unidades_List_v3", "Fleet", "Units")]
    [InlineData("stp_Trabajadores_Operadores_List_v2", "Payroll", "Employees")]
    [InlineData("stp_MonitoreoUnidades_Remolques", "Fleet", "Units")]
    public void ResolveTableMapping_ResolvesAllPreseededEntitiesAndTables(
        string procedureOrEntityName,
        string expectedSchema,
        string expectedTable)
    {
        var resolved = _executor.ResolveTableMapping(procedureOrEntityName);

        resolved.Should().NotBeNull();
        resolved!.Value.Schema.Should().Be(expectedSchema);
        resolved.Value.Table.Should().Be(expectedTable);
    }

    [Fact]
    public void BuildTableQuery_AppliesIsDeletedAndCompanyIdFiltersFromPreseededDomainColumns()
    {
        var (sql, queryParams) = _executor.BuildTableQuery(
            "Fleet",
            "GpsPositions",
            new { CompanyId = 7, filtro = "NORTE" });

        sql.Should().Contain("FROM \"Fleet\".\"GpsPositions\"");
        sql.Should().Contain("\"IsDeleted\" = false");
        sql.Should().Contain("\"CompanyId\" = @ResolvedCompanyId");
        sql.Should().Contain("ORDER BY \"Id\" DESC");
        queryParams.Get<int>("ResolvedCompanyId").Should().Be(7);
    }

    [Fact]
    public void BuildTableQuery_MustProjectExplicitColumnsWithoutSelectStar()
    {
        var (sql, _) = _executor.BuildTableQuery("Fleet", "GpsPositions", new { CompanyId = 1 });

        sql.Should().NotContain("SELECT *");
        sql.Should().Contain("\"Id\"");
        sql.Should().Contain("\"CompanyId\"");
        sql.Should().Contain("FROM \"Fleet\".\"GpsPositions\"");
    }
}
