using System.Data;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Application.Features.Screens.Services;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public partial class CanonicalScreenResolutionTests
{
    [Fact]
    public async Task DynamicLookupService_ResolvesViaStandardNameAndLegacyAlias()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idTrabajador"] = 42,
                ["NumeroEmpleado"] = "EMP-042",
                ["NombreCompleto"] = "Juan Perez Lopez",
                ["Licencia"] = "FED-998877"
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Trabajadores_Operadores_List_v2",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var lookupService = new DynamicLookupService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaFromStd = await lookupService.GetMetadataAsync("Fleet.OperatorLookup");
        var searchFromStd = await lookupService.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "Fleet.OperatorLookup",
            CompanyId = 1,
            Limit = 10
        });

        var metaFromLegacy = await lookupService.GetMetadataAsync("PickOperadores.aspx");
        var searchFromLegacy = await lookupService.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "PickOperadores.aspx",
            CompanyId = 1,
            Limit = 10
        });

        var metaFromKebab = await lookupService.GetMetadataAsync("pick-operadores");

        metaFromStd.IsSuccess.Should().BeTrue();
        metaFromStd.Value.Key.Should().Be("operadores");
        metaFromStd.Value.Title.Should().Be("Operadores / Choferes");

        searchFromStd.IsSuccess.Should().BeTrue();
        searchFromStd.Value.Should().HaveCount(1);
        searchFromStd.Value[0].Id.Should().Be("42");
        searchFromStd.Value[0].Description.Should().Be("Juan Perez Lopez");

        metaFromLegacy.IsSuccess.Should().BeTrue();
        metaFromLegacy.Value.Key.Should().Be("operadores");
        searchFromLegacy.IsSuccess.Should().BeTrue();

        metaFromKebab.IsSuccess.Should().BeTrue();
        metaFromKebab.Value.Key.Should().Be("operadores");
    }

    [Fact]
    public async Task DynamicBrowserService_ResolvesViaStandardNameAndLegacyAlias()
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 101,
                ["Codigo"] = "ART-01",
                ["Articulo"] = "Filtro de Aceite",
                ["Almacen"] = "Central",
                ["Destino"] = "Taller",
                ["Cantidad"] = 5.0m,
                ["Fecha"] = new DateTime(2026, 10, 18)
            }
        };

        mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Productos_SalidaAlmacen1_v5",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var browserService = new DynamicBrowserService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaLegacy = await browserService.GetMetadataAsync("brwSalidaAlmacen.aspx");

        var queryLegacy = await browserService.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "brwSalidaAlmacen.aspx",
            CompanyId = 1,
            PageIndex = 1,
            PageSize = 10
        });

        metaLegacy.IsSuccess.Should().BeTrue();
        metaLegacy.Value.Key.Should().Be("salida-almacen");
        metaLegacy.Value.Title.Should().Be("Salidas de Almacén");

        queryLegacy.IsSuccess.Should().BeTrue();
        queryLegacy.Value.TotalCount.Should().Be(1);
        queryLegacy.Value.Items.Should().HaveCount(1);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task DynamicLookupService_NullOrEmptyKey_ReturnsFailureResult(string? invalidKey)
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var lookupService = new DynamicLookupService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaResult = await lookupService.GetMetadataAsync(invalidKey!);
        var searchResult = await lookupService.SearchAsync(new LookupQueryRequest
        {
            LookupKey = invalidKey!,
            CompanyId = 1
        });

        metaResult.IsFailure.Should().BeTrue();
        metaResult.ErrorCode.Should().Be("INVALID_LOOKUP_IDENTIFIER");

        searchResult.IsFailure.Should().BeTrue();
        searchResult.ErrorCode.Should().Be("INVALID_LOOKUP_IDENTIFIER");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task DynamicBrowserService_NullOrEmptyKey_ReturnsFailureResult(string? invalidKey)
    {
        var mockSql = new Mock<ISqlProcedureExecutor>();
        var browserService = new DynamicBrowserService(mockSql.Object, CanonicalScreenRegistry.Default);

        var metaResult = await browserService.GetMetadataAsync(invalidKey!);
        var queryResult = await browserService.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = invalidKey!,
            CompanyId = 1
        });

        metaResult.IsFailure.Should().BeTrue();
        metaResult.ErrorCode.Should().Be("INVALID_BROWSER_IDENTIFIER");

        queryResult.IsFailure.Should().BeTrue();
        queryResult.ErrorCode.Should().Be("INVALID_BROWSER_IDENTIFIER");
    }
}
