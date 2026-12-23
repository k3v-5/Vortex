using System.Data;
using System.Text.RegularExpressions;
using FluentAssertions;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Screens.Services;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalStoredProcedureResolutionTests
{
    [Fact]
    public void SqlProcedureExecutor_NormalizesProcedureNames_Transparently()
    {
        var options = new DatabaseOptions
        {
            ConnectionString = "Server=127.0.0.1;Database=Test;User Id=sa;Password=test;TrustServerCertificate=True;"
        };

        var executor = new SqlProcedureExecutor(options, CanonicalScreenRegistry.Default);

        // Legacy to Canonical normalization
        executor.NormalizeProcedureName("stp_OrdenesAsignacion_List_v2")
            .Should().Be("usp_Fleet_AssignmentOrder_List");

        executor.NormalizeProcedureName("stp_Unidades_List_v3")
            .Should().Be("usp_Fleet_Unit_Pick");

        // Canonical idempotent normalization
        executor.NormalizeProcedureName("usp_Fleet_AssignmentOrder_List")
            .Should().Be("usp_Fleet_AssignmentOrder_List");

        // Case insensitivity
        executor.NormalizeProcedureName("STP_ORDENESASIGNACION_LIST_V2")
            .Should().Be("usp_Fleet_AssignmentOrder_List");

        // Unmapped passthrough
        executor.NormalizeProcedureName("custom_unmapped_sp")
            .Should().Be("custom_unmapped_sp");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SqlProcedureResolver_EdgeCases_NullOrEmptyInput_ReturnsEmptyOrFalse(string? emptyInput)
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        resolver.ResolveCanonicalProcedureName(emptyInput!).Should().BeEmpty();
        resolver.ResolveLegacyProcedureName(emptyInput!).Should().BeEmpty();
        resolver.Normalize(emptyInput!).Should().BeEmpty();

        var canOk = resolver.TryResolveCanonical(emptyInput!, out var canOut);
        var legOk = resolver.TryResolveLegacy(emptyInput!, out var legOut);

        canOk.Should().BeFalse();
        canOut.Should().BeEmpty();
        legOk.Should().BeFalse();
        legOut.Should().BeEmpty();
    }

    [Fact]
    public void SqlProcedureResolver_CaseInsensitiveResolution()
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        resolver.ResolveCanonicalProcedureName("STP_SUBLINEASNEGOCIO_LIST_V1")
            .Should().Be("usp_Master_BusinessSubLine_Pick");

        resolver.ResolveLegacyProcedureName("USP_MASTER_BUSINESSSUBLINE_PICK")
            .Should().Be("stp_SubLineasNegocio_List_v1");
    }

    [Theory]
    [InlineData("[dbo].[stp_Unidades_List_v3]", "usp_Fleet_Unit_Pick")]
    [InlineData("dbo.stp_Unidades_List_v3", "usp_Fleet_Unit_Pick")]
    [InlineData("[stp_Unidades_List_v3]", "usp_Fleet_Unit_Pick")]
    [InlineData("  [dbo] . [stp_OrdenesAsignacion_List_v2]  ", "usp_Fleet_AssignmentOrder_List")]
    public void SqlProcedureResolver_ResolvesSchemaQualifiedAndBracketedProcedures(
        string qualifiedInput,
        string expectedCanonical)
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        resolver.ResolveCanonicalProcedureName(qualifiedInput).Should().Be(expectedCanonical);
        resolver.Normalize(qualifiedInput).Should().Be(expectedCanonical);

        var success = resolver.TryResolveCanonical(qualifiedInput, out var canonicalOut);
        success.Should().BeTrue();
        canonicalOut.Should().Be(expectedCanonical);
    }

    [Theory]
    [InlineData("[dbo].[usp_Fleet_Unit_Pick]", "stp_Unidades_List_v3")]
    [InlineData("dbo.usp_Fleet_Unit_Pick", "stp_Unidades_List_v3")]
    [InlineData("[usp_Fleet_Unit_Pick]", "stp_Unidades_List_v3")]
    public void SqlProcedureResolver_ResolvesLegacyFromSchemaQualifiedAndBracketedCanonical(
        string qualifiedInput,
        string expectedLegacy)
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        resolver.ResolveLegacyProcedureName(qualifiedInput).Should().Be(expectedLegacy);

        var success = resolver.TryResolveLegacy(qualifiedInput, out var legacyOut);
        success.Should().BeTrue();
        legacyOut.Should().Be(expectedLegacy);
    }

    [Fact]
    public void SqlProcedureResolver_FiltersPlaceholderNames_DesconocidoDoesNotPolluteMappings()
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        // Desconocido should NOT resolve to any arbitrary canonical SP
        resolver.TryResolveCanonical("Desconocido", out _).Should().BeFalse();
        resolver.TryResolveLegacy("Desconocido", out _).Should().BeFalse();

        // Screen with Desconocido legacy SP should NOT resolve legacy as "Desconocido"
        var screenWithDesconocido = CanonicalScreenRegistry.Default.GetAllScreens()
            .FirstOrDefault(s => string.Equals(s.LegacyStoredProcedure, "Desconocido", StringComparison.OrdinalIgnoreCase));

        if (screenWithDesconocido != null)
        {
            var canonical = screenWithDesconocido.StandardStoredProcedure!;
            resolver.TryResolveLegacy(canonical, out var legOut).Should().BeFalse();
            resolver.ResolveLegacyProcedureName(canonical).Should().NotBe("Desconocido");
        }
    }

    [Fact]
    public void SqlProcedureExecutor_HandlesSchemaAndBracketQualifiers_Correctly()
    {
        var options = new DatabaseOptions
        {
            ConnectionString = "Server=127.0.0.1;Database=Test;User Id=sa;Password=test;TrustServerCertificate=True;"
        };

        var executor = new SqlProcedureExecutor(options, CanonicalScreenRegistry.Default);

        executor.NormalizeProcedureName("[dbo].[stp_Unidades_List_v3]")
            .Should().Be("usp_Fleet_Unit_Pick");

        executor.NormalizeProcedureName("dbo.stp_Unidades_List_v3")
            .Should().Be("usp_Fleet_Unit_Pick");

        executor.NormalizeProcedureName("[dbo].[usp_Fleet_Unit_Pick]")
            .Should().Be("usp_Fleet_Unit_Pick");

        executor.NormalizeProcedureName("[dbo].[custom_unmapped_procedure]")
            .Should().Be("custom_unmapped_procedure");
    }

    [Fact]
    public void RaraSpCsv_Integrity_AllRoutinesFollowCanonicalNomenclatureAndValidHeaders()
    {
        var spCsvPath = LocateRepoPath("RARA", "sp.csv");
        if (spCsvPath == null || !File.Exists(spCsvPath))
            return;

        using var reader = new StreamReader(spCsvPath, System.Text.Encoding.UTF8);
        string? line;
        var validPrefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "usp", "udf", "tvf", "trg", "vw" };
        var validDomains = new HashSet<string>(StringComparer.Ordinal)
        {
            "Fleet", "Workshop", "Billing", "Fuel", "Payroll", "Treasury", "Commercial", "Master", "Executive"
        };

        var rowCount = 0;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var parts = line.Split(';');
            if (parts.Length < 3) continue;

            rowCount++;
            var name = parts[1];
            var objType = parts[2];
            var defn = parts.Length > 3 ? parts[3] : string.Empty;

            var nameParts = name.Split('_');
            nameParts.Length.Should().BeGreaterOrEqualTo(3, $"el nombre '{name}' debe tener prefijo, dominio y acción");

            var prefix = nameParts[0];
            var domain = nameParts[1];

            validPrefixes.Should().Contain(prefix.ToLowerInvariant(), $"el prefijo '{prefix}' debe ser uno de los válidos");
            validDomains.Should().Contain(domain, $"el dominio '{domain}' en '{name}' debe ser uno de los 9 oficiales");

            var headerRegex = new Regex(
                $@"\b(CREATE|ALTER)\s+(PROCEDURE|PROC|FUNCTION|TRIGGER|VIEW)\s+(?:\[dbo\]\.|dbo\.)?\[?{Regex.Escape(name)}\]?",
                RegexOptions.IgnoreCase);

            headerRegex.IsMatch(defn).Should().BeTrue($"la definición de '{name}' debe contener la declaración de rutina canónica");
        }

        rowCount.Should().Be(1981);
    }
}
