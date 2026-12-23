using System.Data;
using System.Text.RegularExpressions;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Domain.Screens;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalScreenResolutionTests
{
    private static readonly Regex CanonicalTaxonomyRegex = new(
        @"^(Fleet|Workshop|Billing|Fuel|Payroll|Treasury|Commercial|Master|Executive)\.[A-Za-z0-9]+(Browser|Lookup|Management|Report|Dashboard|Process)$",
        RegexOptions.Compiled);

    [Fact]
    public void CanonicalScreenRegistry_Default_LoadsCatalogAndMeetsThreshold()
    {

        var registry = CanonicalScreenRegistry.Default;
        var count = registry.Count;

        count.Should().BeGreaterOrEqualTo(3551, "el registro debe cargar la totalidad de las 3,551 pantallas de migration_catalog.json");
    }

    [Fact]
    public void CanonicalScreenRegistry_AllScreensMatchRegexTaxonomy()
    {

        var registry = CanonicalScreenRegistry.Default;
        var screens = registry.GetAllScreens();

        var allowedDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Fleet", "Workshop", "Billing", "Fuel", "Payroll", "Treasury", "Commercial", "Master", "Executive"
        };

        var allowedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Browser", "Lookup", "Management", "Report", "Dashboard", "Process"
        };

        screens.Should().NotBeEmpty();
        foreach (var screen in screens)
        {
            CanonicalTaxonomyRegex.IsMatch(screen.StandardName)
                .Should().BeTrue($"StandardName '{screen.StandardName}' debe cumplir con la taxonomía regex canónica");

            allowedDomains.Should().Contain(screen.Domain, $"Domain '{screen.Domain}' debe pertenecer a los 9 dominios oficiales");
            allowedTypes.Should().Contain(screen.FunctionalType, $"FunctionalType '{screen.FunctionalType}' debe ser uno de los 6 tipos canónicos");
        }
    }

    [Theory]
    [InlineData("Fleet.AssignmentOrderBrowser", "ordenes-asignacion", "Fleet", "Browser")]
    [InlineData("Fleet.AssignmentOrderManagement", "abc-orden-asignacion", "Fleet", "Management")]
    [InlineData("Fleet.OperatorLookup", "operadores", "Fleet", "Lookup")]
    [InlineData("Fleet.UnitLookup", "unidades-tracto", "Fleet", "Lookup")]
    [InlineData("Workshop.WarehouseDispatchBrowser", "salida-almacen", "Workshop", "Browser")]
    [InlineData("Workshop.MaintenanceOrderBrowser", "ordenes-mantenimiento", "Workshop", "Browser")]
    [InlineData("Billing.BillingReportBrowser", "reporte-facturacion", "Billing", "Browser")]
    [InlineData("Treasury.ExpenseAuthorizationBrowser", "autoriza-gasto", "Treasury", "Browser")]
    [InlineData("Treasury.TripsettlementBrowser", "monitor-liquidaciones-viaje", "Treasury", "Browser")]
    [InlineData("Treasury.FuelloadBrowser", "control-cargas-diesel", "Treasury", "Browser")]
    [InlineData("Payroll.SatDeductionLookup", "conceptos-sat", "Payroll", "Lookup")]
    [InlineData("Master.BusinessSubLineLookup", "sublineas-negocio", "Master", "Lookup")]
    [InlineData("Master.WarehouseLookup", "almacenes", "Master", "Lookup")]
    public void CanonicalScreenRegistry_BidirectionalResolution_ByStandardName(
        string standardName,
        string expectedPrimaryKey,
        string expectedDomain,
        string expectedType)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(standardName);
        var successPk = registry.TryResolvePrimaryKey(standardName, out var primaryKey);
        var resolvedPk = registry.ResolvePrimaryKey(standardName);

        result.IsSuccess.Should().BeTrue();
        result.Value.Found.Should().BeTrue();
        result.Value.PrimaryKey.Should().Be(expectedPrimaryKey);
        result.Value.StandardName.Should().Be(standardName);
        result.Value.Domain.Should().Be(expectedDomain);
        result.Value.FunctionalType.Should().Be(expectedType);

        successPk.Should().BeTrue();
        primaryKey.Should().Be(expectedPrimaryKey);
        resolvedPk.Should().Be(expectedPrimaryKey);
    }

    [Theory]
    [InlineData("ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("operadores", "Fleet.OperatorLookup")]
    [InlineData("unidades-tracto", "Fleet.UnitLookup")]
    public void CanonicalScreenRegistry_BidirectionalResolution_ByPrimaryKey(
        string primaryKey,
        string expectedStandardName)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(primaryKey);
        var successStd = registry.TryResolveStandardName(primaryKey, out var standardName);

        result.IsSuccess.Should().BeTrue();
        result.Value.StandardName.Should().Be(expectedStandardName);
        result.Value.PrimaryKey.Should().Be(primaryKey);

        successStd.Should().BeTrue();
        standardName.Should().Be(expectedStandardName);
    }

    [Theory]
    [InlineData("brwOrdenAsignacion.aspx", "ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("brwOrdenAsignacion", "ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("brw-orden-asignacion", "ordenes-asignacion", "Fleet.AssignmentOrderBrowser")]
    [InlineData("PickOperadores.aspx", "operadores", "Fleet.OperatorLookup")]
    [InlineData("PickOperadores", "operadores", "Fleet.OperatorLookup")]
    [InlineData("pick-operadores", "operadores", "Fleet.OperatorLookup")]
    public void CanonicalScreenRegistry_BidirectionalResolution_ByLegacyVariants(
        string legacyInput,
        string expectedPrimaryKey,
        string expectedStandardName)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(legacyInput);
        var resolvedPk = registry.ResolvePrimaryKey(legacyInput);
        var hasStd = registry.TryResolveStandardName(legacyInput, out var stdName);

        result.IsSuccess.Should().BeTrue();
        result.Value.PrimaryKey.Should().Be(expectedPrimaryKey);
        result.Value.StandardName.Should().Be(expectedStandardName);

        resolvedPk.Should().Be(expectedPrimaryKey);
        hasStd.Should().BeTrue();
        stdName.Should().Be(expectedStandardName);
    }

    [Fact]
    public void CanonicalScreenRegistry_CaseInsensitiveResolution()
    {

        var registry = CanonicalScreenRegistry.Default;

        registry.Resolve("fleet.assignmentorderbrowser").IsSuccess.Should().BeTrue();
        registry.Resolve("ORDENES-ASIGNACION").IsSuccess.Should().BeTrue();
        registry.Resolve("PICKOPERADORES.ASPX").IsSuccess.Should().BeTrue();
        registry.Resolve("pick-operadores").IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void CanonicalScreenRegistry_FallbackPassthrough()
    {

        var registry = CanonicalScreenRegistry.Default;
        const string unknownKey = "custom-unregistered-screen-xyz";

        var resolveResult = registry.Resolve(unknownKey);
        var passthrough = registry.ResolvePrimaryKey(unknownKey);
        var hasPk = registry.TryResolvePrimaryKey(unknownKey, out var pk);
        var hasStd = registry.TryResolveStandardName(unknownKey, out var std);

        resolveResult.IsFailure.Should().BeTrue();
        resolveResult.ErrorCode.Should().Be("SCREEN_NOT_FOUND");
        passthrough.Should().Be(unknownKey, "ResolvePrimaryKey debe aplicar passthrough defensivo seguro");
        hasPk.Should().BeFalse();
        pk.Should().BeEmpty();
        hasStd.Should().BeFalse();
        std.Should().BeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CanonicalScreenRegistry_InvalidInput_ReturnsFailure(string? invalidInput)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(invalidInput!);

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("INVALID_SCREEN_IDENTIFIER");
    }

    [Fact]
    public void CanonicalScreenRegistry_ManualRegistrationAndCustomAliases()
    {

        var isolatedRegistry = new CanonicalScreenRegistry();
        var def = new CanonicalScreenDefinition(
            Key: "demo-test-screen",
            StandardName: "Commercial.CustomQuoteBrowser",
            Domain: "Commercial",
            FunctionalType: "Browser",
            LegacyScreen: "brwDemoCotizacion.aspx",
            StoredProcedure: "stp_Demo_List",
            Aliases: new[] { "cotizaciones-rapidas", "quick-quotes" });

        isolatedRegistry.Register(def);
        isolatedRegistry.RegisterAlias("alias-adicional", "Commercial.CustomQuoteBrowser");

        isolatedRegistry.Resolve("Commercial.CustomQuoteBrowser").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("demo-test-screen").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("brwDemoCotizacion.aspx").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("brw-demo-cotizacion").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("cotizaciones-rapidas").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("quick-quotes").IsSuccess.Should().BeTrue();
        isolatedRegistry.Resolve("alias-adicional").IsSuccess.Should().BeTrue();
        isolatedRegistry.ResolvePrimaryKey("quick-quotes").Should().Be("demo-test-screen");
    }

    [Theory]
    [InlineData("brwOrdenServicio.aspx", "ordenes-mantenimiento", "Workshop.MaintenanceOrderBrowser")]
    [InlineData("ordenes-servicio", "ordenes-mantenimiento", "Workshop.MaintenanceOrderBrowser")]
    [InlineData("brwFacturacion.aspx", "reporte-facturacion", "Billing.BillingReportBrowser")]
    [InlineData("facturacion-cfdi", "reporte-facturacion", "Billing.BillingReportBrowser")]
    [InlineData("brwLiquidacion.aspx", "monitor-liquidaciones-viaje", "Treasury.TripsettlementBrowser")]
    [InlineData("liquidacion-viajes", "monitor-liquidaciones-viaje", "Treasury.TripsettlementBrowser")]
    [InlineData("cargas-combustible", "control-cargas-diesel", "Treasury.FuelloadBrowser")]
    [InlineData("Fuel.FuelLoadBrowser", "control-cargas-diesel", "Treasury.FuelloadBrowser")]
    [InlineData("brwCargasCombustible.aspx", "control-cargas-diesel", "Treasury.FuelloadBrowser")]
    [InlineData("PickSubLineas.aspx", "sublineas-negocio", "Master.BusinessSubLineLookup")]
    public void CanonicalScreenRegistry_CrossCompatibilityAliases_ResolveToCanonicalKey(
        string aliasInput,
        string expectedPrimaryKey,
        string expectedStandardName)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(aliasInput);
        var resolvedPk = registry.ResolvePrimaryKey(aliasInput);

        result.IsSuccess.Should().BeTrue();
        result.Value.PrimaryKey.Should().Be(expectedPrimaryKey);
        result.Value.StandardName.Should().Be(expectedStandardName);
        resolvedPk.Should().Be(expectedPrimaryKey);
    }

    [Theory]
    [InlineData("PickOperadores.aspx?companyId=1#top", "operadores")]
    [InlineData("/PickOperadores.aspx?mode=popup-picker", "operadores")]
    [InlineData("Fleet.OperatorLookup?companyId=2", "operadores")]
    [InlineData("brwOrdenAsignacion.aspx?folio=OA-2026-001#details", "ordenes-asignacion")]
    public void CanonicalScreenRegistry_Resolve_WithQueryStringOrAnchor_NormalizesCorrectly(
        string inputWithQueryOrHash,
        string expectedPrimaryKey)
    {

        var registry = CanonicalScreenRegistry.Default;

        var result = registry.Resolve(inputWithQueryOrHash);
        var resolvedPk = registry.ResolvePrimaryKey(inputWithQueryOrHash);

        result.IsSuccess.Should().BeTrue();
        result.Value.PrimaryKey.Should().Be(expectedPrimaryKey);
        resolvedPk.Should().Be(expectedPrimaryKey);
    }

    [Theory]
    [InlineData("PickCFDIFactura", "pick-cfdi-factura")]
    [InlineData("PickSATAnexo24", "pick-sat-anexo24")]
    [InlineData("PickOperadores", "pick-operadores")]
    [InlineData("brwOrdenAsignacion", "brw-orden-asignacion")]
    public void CanonicalScreenRegistry_ToKebabCase_HandlesAcronyms(string input, string expectedKebab)
    {

        var kebab = CanonicalScreenRegistry.ToKebabCase(input);

        kebab.Should().Be(expectedKebab);
    }
}
