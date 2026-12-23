using System.Collections.Generic;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class RemediationPhaseC1Tests
{
    private readonly SqlProcedureExecutor _executor;
    private readonly DynamicBrowserService _browserService;
    private readonly DynamicLookupService _lookupService;

    public RemediationPhaseC1Tests()
    {
        var options = new DatabaseOptions
        {
            Provider = "PostgreSQL",
            ConnectionString = "Host=localhost;Port=5432;Database=vortex_db;Username=vortex_user;Password=test;",
            CommandTimeoutSeconds = 5
        };
        _executor = new SqlProcedureExecutor(options);
        _browserService = new DynamicBrowserService(_executor);
        _lookupService = new DynamicLookupService(_executor);
    }

    [Theory]
    [InlineData("BRW_MAPA_DISTRIBUIDORES")]
    [InlineData("BRW_MAPA_LOCALIDADES")]
    [InlineData("areas-trabajo")]
    [InlineData("brw-autoriza-orden-compra")]
    [InlineData("brw-liquidaciones-socios")]
    [InlineData("eventos-bitacora-grid")]
    public async Task GetMetadataAsync_ForPreviouslyMissingBrowserKeys_MustReturnSuccess(string browserKey)
    {
        var result = await _browserService.GetMetadataAsync(browserKey);

        result.IsSuccess.Should().BeTrue($"Browser key '{browserKey}' must be registered and return success");
        result.Value.Should().NotBeNull();
        result.Value.Key.Should().Be(browserKey);
        result.Value.Columns.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("PICK_DISTRIBUIDOR")]
    [InlineData("PICK_DISTRIBUIDOR_CARGA")]
    [InlineData("PICK_DISTRIBUIDOR_CLIENTE")]
    [InlineData("PICK_ACUERDO_SERVICIO_DISTRIBUIDOR")]
    [InlineData("PICK_LOCALIDADES_RUTAS")]
    [InlineData("PICK_PARAMETROS_RUTA_TRAMO")]
    [InlineData("pick-cliente")]
    public async Task GetMetadataAsync_ForPreviouslyMissingLookupKeys_MustReturnSuccess(string lookupKey)
    {
        var result = await _lookupService.GetMetadataAsync(lookupKey);

        result.IsSuccess.Should().BeTrue($"Lookup key '{lookupKey}' must be registered and return success");
        result.Value.Should().NotBeNull();
        result.Value.Columns.Should().NotBeEmpty();
    }

    [Fact]
    public async Task DynamicBrowserService_ProjectsCanonicalAliases_Bidirectionally()
    {
        // Arrange: Create a mock or direct executor returning EF Core PascalCase columns
        var fakeData = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 101,
                ["CompanyId"] = 1,
                ["LegalName"] = "Vortex Transportes S.A. de C.V.",
                ["TaxId"] = "TDN850101XYZ",
                ["EconomicNumber"] = "ECO-404",
                ["PlateNumber"] = "88-AA-1B",
                ["CurrentStock"] = 150.5m,
                ["State"] = "Nuevo León",
                ["Municipality"] = "Monterrey",
                ["Subtotal"] = 10000m,
                ["Total"] = 11600m
            }
        };

        var mockExecutor = new FakeSqlProcedureExecutor(fakeData);
        var browser = new DynamicBrowserService(mockExecutor);

        // Act
        var request = new BrowserQueryRequest
        {
            BrowserKey = "BRW_MAPA_DISTRIBUIDORES",
            PageIndex = 1,
            PageSize = 10
        };
        var result = await browser.QueryAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var row = result.Value.Items[0];

        // Spanish legacy aliases must be populated from EF Core properties
        row.Should().ContainKey("Razon").WhoseValue.Should().Be("Vortex Transportes S.A. de C.V.");
        row.Should().ContainKey("RFC").WhoseValue.Should().Be("TDN850101XYZ");
        row.Should().ContainKey("NoEconomico").WhoseValue.Should().Be("ECO-404");
        row.Should().ContainKey("Placas").WhoseValue.Should().Be("88-AA-1B");
        row.Should().ContainKey("Existencia").WhoseValue.Should().Be(150.5m);
        row.Should().ContainKey("EdoMun").WhoseValue.Should().Be("Nuevo León / Monterrey");
        row.Should().ContainKey("idEmpresa").WhoseValue.Should().Be(1);
        row.Should().ContainKey("SubTotal").WhoseValue.Should().Be(10000m);
        row.Should().ContainKey("ImporteTotal").WhoseValue.Should().Be(11600m);
    }

    private sealed class FakeSqlProcedureExecutor : ISqlProcedureExecutor
    {
        private readonly List<IDictionary<string, object?>> _data;

        public FakeSqlProcedureExecutor(List<IDictionary<string, object?>> data)
        {
            _data = data;
        }

        public Task<Result<IReadOnlyList<IDictionary<string, object?>>>> QueryDynamicListAsync(
            string procedureName,
            object? parameters = null,
            System.Data.CommandType commandType = System.Data.CommandType.StoredProcedure,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(_data));
        }

        public Task<Result<IReadOnlyList<T>>> QueryAsync<T>(
            string procedureName,
            object? parameters = null,
            System.Data.CommandType commandType = System.Data.CommandType.StoredProcedure,
            CancellationToken cancellationToken = default) => throw new System.NotImplementedException();

        public Task<Result<T?>> QuerySingleOrDefaultAsync<T>(
            string procedureName,
            object? parameters = null,
            System.Data.CommandType commandType = System.Data.CommandType.StoredProcedure,
            CancellationToken cancellationToken = default) => throw new System.NotImplementedException();

        public Task<Result<T>> ExecuteScalarAsync<T>(
            string procedureName,
            object? parameters = null,
            System.Data.CommandType commandType = System.Data.CommandType.StoredProcedure,
            CancellationToken cancellationToken = default) => throw new System.NotImplementedException();
    }
}
