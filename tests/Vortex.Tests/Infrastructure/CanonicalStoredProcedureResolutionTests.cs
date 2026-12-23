using System.Data;
using System.Text.RegularExpressions;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalStoredProcedureResolutionTests
{
    private static readonly Regex CanonicalSpRegex = new(
        @"^usp_(Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)_[A-Za-z0-9]+_[A-Za-z0-9]+$",
        RegexOptions.Compiled);

    [Fact]
    public void AllCatalogScreens_HaveStandardStoredProcedure_MatchingCanonicalRegex()
    {
        var registry = CanonicalScreenRegistry.Default;
        var screens = registry.GetAllScreens();

        screens.Should().NotBeEmpty();
        screens.Count.Should().BeGreaterOrEqualTo(3551);

        foreach (var screen in screens)
        {
            screen.StandardStoredProcedure.Should().NotBeNullOrWhiteSpace(
                $"la pantalla '{screen.Key}' ({screen.StandardName}) debe tener StandardStoredProcedure definido");

            CanonicalSpRegex.IsMatch(screen.StandardStoredProcedure!)
                .Should().BeTrue($"StandardStoredProcedure '{screen.StandardStoredProcedure}' debe cumplir con el regex canónico ^usp_[Domain]_[Entity]_[Action]$");
        }
    }

    [Fact]
    public void AllCatalogScreens_HaveUniqueStandardStoredProcedures_ZeroCollisions()
    {
        var registry = CanonicalScreenRegistry.Default;
        var screens = registry.GetAllScreens();

        var seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var screen in screens)
        {
            var sp = screen.StandardStoredProcedure!;
            if (seen.TryGetValue(sp, out var existingKey))
            {
                sp.Should().BeNull($"Colisión detectada: '{sp}' duplicado en '{screen.Key}' y '{existingKey}'");
            }
            seen[sp] = screen.Key;
        }

        seen.Count.Should().BeGreaterOrEqualTo(3551);
    }

    [Theory]
    [InlineData("stp_OrdenesAsignacion_List_v2", "usp_Fleet_AssignmentOrder_List")]
    [InlineData("stp_OrdenesAsignacion_Guardar_v2", "usp_Fleet_AssignmentOrder_Insert")]
    [InlineData("stp_Unidades_List_v3", "usp_Fleet_Unit_Pick")]
    [InlineData("stp_Trabajadores_Operadores_List_v2", "usp_Fleet_Operator_Pick")]
    [InlineData("stp_Productos_SalidaAlmacen1_v5", "usp_Workshop_WarehouseDispatch_List")]
    [InlineData("stp_WorkOrder_Browser_v1", "usp_Workshop_MaintenanceOrder_List")]
    [InlineData("stp_Facturacion_List_v2", "usp_Billing_BillingReport_List")]
    [InlineData("stp_CargasDiesel_Browser_v1", "usp_Treasury_Fuelload_List")]
    [InlineData("stp_ConceptosDeduccionSAT_List_v1", "usp_Payroll_SatDeduction_Pick")]
    [InlineData("stp_CuentasContables_List_2", "usp_Treasury_Account_Pick")]
    [InlineData("stp_Gastos_Autorizacion_List_v2", "usp_Treasury_ExpenseAuthorization_List")]
    [InlineData("stp_Liquidacion_Browser_v1", "usp_Treasury_Tripsettlement_List")]
    [InlineData("stp_SubLineasNegocio_List_v1", "usp_Master_BusinessSubLine_Pick")]
    [InlineData("stp_Almacenes_list", "usp_Master_Warehouse_Pick")]
    public void SqlProcedureResolver_BidirectionalResolution_BetweenLegacyAndCanonical(
        string legacySp,
        string canonicalSp)
    {
        ISqlProcedureResolver resolver = CanonicalScreenRegistry.Default;

        // 1. Legacy -> Canonical
        var resolvedCanonical = resolver.ResolveCanonicalProcedureName(legacySp);
        var successCan = resolver.TryResolveCanonical(legacySp, out var canOut);
        var normalized = resolver.Normalize(legacySp);

        resolvedCanonical.Should().Be(canonicalSp);
        successCan.Should().BeTrue();
        canOut.Should().Be(canonicalSp);
        normalized.Should().Be(canonicalSp);

        // 2. Canonical -> Legacy
        var resolvedLegacy = resolver.ResolveLegacyProcedureName(canonicalSp);
        var successLeg = resolver.TryResolveLegacy(canonicalSp, out var legOut);

        resolvedLegacy.Should().Be(legacySp);
        successLeg.Should().BeTrue();
        legOut.Should().Be(legacySp);

        // 3. Idempotent resolution
        resolver.ResolveCanonicalProcedureName(canonicalSp).Should().Be(canonicalSp);
        resolver.Normalize(canonicalSp).Should().Be(canonicalSp);
    }

    [Theory]
    [InlineData("usp_Fleet_AssignmentOrder_List", "ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("stp_OrdenesAsignacion_List_v2", "ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("usp_Fleet_Unit_Pick", "unidades-tracto", "Fleet.UnitLookup")]
    [InlineData("stp_Unidades_List_v3", "unidades-tracto", "Fleet.UnitLookup")]
    [InlineData("usp_Fleet_Operator_Pick", "operadores", "Fleet.OperatorLookup")]
    [InlineData("stp_Trabajadores_Operadores_List_v2", "operadores", "Fleet.OperatorLookup")]
    [InlineData("usp_Workshop_WarehouseDispatch_List", "salida-almacen", "Workshop.WarehouseDispatchBrowser")]
    [InlineData("stp_Productos_SalidaAlmacen1_v5", "salida-almacen", "Workshop.WarehouseDispatchBrowser")]
    public void ScreenResolver_ResolvesDefinition_ByEitherCanonicalOrLegacyStoredProcedure(
        string procedureName,
        string expectedPrimaryKey,
        string expectedStandardName)
    {
        IScreenNameResolver resolver = CanonicalScreenRegistry.Default;

        var result = resolver.Resolve(procedureName);
        var primaryKey = resolver.ResolvePrimaryKey(procedureName);
        var hasPk = resolver.TryResolvePrimaryKey(procedureName, out var pkOut);
        var hasStd = resolver.TryResolveStandardName(procedureName, out var stdOut);

        result.IsSuccess.Should().BeTrue();
        result.Value.PrimaryKey.Should().Be(expectedPrimaryKey);
        result.Value.StandardName.Should().Be(expectedStandardName);

        primaryKey.Should().Be(expectedPrimaryKey);
        hasPk.Should().BeTrue();
        pkOut.Should().Be(expectedPrimaryKey);
        hasStd.Should().BeTrue();
        stdOut.Should().Be(expectedStandardName);
    }

    [Theory]
    [InlineData("unidades-tracto")]
    [InlineData("Fleet.UnitLookup")]
    [InlineData("PickUnidades.aspx")]
    [InlineData("usp_Fleet_Unit_Pick")]
    [InlineData("stp_Unidades_List_v3")]
    [InlineData("[dbo].[stp_Unidades_List_v3]")]
    [InlineData("[dbo].[usp_Fleet_Unit_Pick]")]
    public async Task DynamicLookupService_ResolvesMetadataAndSearch_AcrossAll5VariantIdentifiers(string variantKey)
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idUnidad"] = 101,
                ["NumeroEconomico"] = "TR-101",
                ["Placas"] = "ABC-123",
                ["Modelo"] = 2024,
                ["Marca"] = "Kenworth"
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var lookupService = new DynamicLookupService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaResult = await lookupService.GetMetadataAsync(variantKey);
        var searchResult = await lookupService.SearchAsync(new LookupQueryRequest
        {
            LookupKey = variantKey,
            CompanyId = 1,
            Filter = "TR"
        });

        metaResult.IsSuccess.Should().BeTrue($"GetMetadataAsync con variante '{variantKey}' debe resolver exitosamente");
        metaResult.Value.Key.Should().Be("unidades-tracto");

        searchResult.IsSuccess.Should().BeTrue($"SearchAsync con variante '{variantKey}' debe resolver exitosamente");
        searchResult.Value.Should().HaveCount(1);
        searchResult.Value[0].Description.Should().Be("TR-101");
    }

    [Theory]
    [InlineData("salida-almacen")]
    [InlineData("Workshop.WarehouseDispatchBrowser")]
    [InlineData("brwSalidaAlmacen.aspx")]
    [InlineData("usp_Workshop_WarehouseDispatch_List")]
    [InlineData("stp_Productos_SalidaAlmacen1_v5")]
    [InlineData("[dbo].[stp_Productos_SalidaAlmacen1_v5]")]
    [InlineData("[dbo].[usp_Workshop_WarehouseDispatch_List]")]
    public async Task DynamicBrowserService_ResolvesMetadataAndQuery_AcrossAll5VariantIdentifiers(string variantKey)
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 1,
                ["Codigo"] = "REF-001",
                ["Articulo"] = "Filtro de Aire",
                ["Almacen"] = "Central",
                ["Destino"] = "Taller",
                ["Cantidad"] = 2.0,
                ["Fecha"] = "2026-03-15"
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            It.IsAny<string>(),
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var browserService = new DynamicBrowserService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaResult = await browserService.GetMetadataAsync(variantKey);
        var queryResult = await browserService.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = variantKey,
            CompanyId = 1,
            PageIndex = 1,
            PageSize = 10
        });

        metaResult.IsSuccess.Should().BeTrue($"GetMetadataAsync con variante '{variantKey}' debe resolver exitosamente");
        metaResult.Value.Key.Should().Be("salida-almacen");

        queryResult.IsSuccess.Should().BeTrue($"QueryAsync con variante '{variantKey}' debe resolver exitosamente");
        queryResult.Value.TotalCount.Should().Be(1);
        queryResult.Value.Items.Should().HaveCount(1);
    }

    private static string? LocateRepoPath(params string[] subPaths)
    {
        var current = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(current))
        {
            var candidate = Path.Combine(new[] { current }.Concat(subPaths).ToArray());
            if (File.Exists(candidate))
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
            if (File.Exists(candidate))
                return candidate;

            var parent = Directory.GetParent(current);
            if (parent == null || parent.FullName == current)
                break;
            current = parent.FullName;
        }

        return null;
    }
}
