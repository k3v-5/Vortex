using System.Data;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DynamicLookupAndBrowserServiceAdversarialTests
{
    private readonly Mock<ISqlProcedureExecutor> _mockSql = new();

    [Fact]
    public async Task DynamicLookup_UnregisteredKey_ShouldReturnFailure()
    {
        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "inexistente"
        });

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("LOOKUP_NOT_FOUND");
    }

    [Fact]
    public async Task DynamicBrowser_UnregisteredKey_ShouldReturnFailure()
    {
        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "inexistente"
        });

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("BROWSER_NOT_FOUND");
    }

    [Fact]
    public async Task DynamicLookup_WhenDbFails_ReturnsFailureResult()
    {
        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_RemolquesAsignacion_List_v3",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Failure("Timeout", "DB_TIMEOUT"));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "remolques",
            CompanyId = 1
        });

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DB_TIMEOUT");
    }

    [Fact]
    public async Task DynamicBrowser_WhenDbFails_ReturnsFailureResult()
    {
        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Rutas_SelectPick",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Failure("Timeout", "DB_TIMEOUT"));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "rutas",
            CompanyId = 1
        });

        result.IsFailure.Should().BeTrue();
        result.ErrorCode.Should().Be("DB_TIMEOUT");
    }

    [Fact]
    public void DynamicLookup_AvailableKeys_IncludesStandardDomains()
    {
        var service = new DynamicLookupService(_mockSql.Object);
        var keys = service.GetAvailableLookupKeys();

        keys.Should().Contain("remolques");
        keys.Should().Contain("rutas");
        keys.Should().Contain("clientes");
        keys.Should().Contain("proveedores");
        keys.Should().Contain("convenios-venta");
        keys.Should().Contain("talleres");
        keys.Should().Contain("mecanicos-taller");
        keys.Should().Contain("tipos-orden-mtto");
    }

    [Fact]
    public void DynamicBrowser_AvailableKeys_IncludesStandardDomains()
    {
        var service = new DynamicBrowserService(_mockSql.Object);
        var keys = service.GetAvailableBrowserKeys();

        keys.Should().Contain("rutas");
        keys.Should().Contain("catalogo-rutas");
        keys.Should().Contain("disponibilidad-remolques");
        keys.Should().Contain("salida-almacen");
        keys.Should().Contain("clientes");
    }

    [Fact]
    public async Task DynamicLookup_Rutas_WhenMissingOriginOrDestination_ComposesDefensively()
    {
        var edgeCaseRoutes = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 20,
                ["Kilometros"] = "100.00",
                ["LocalidadOrigen"] = null,
                ["LocalidadDestino"] = "Guadalajara",
                ["No. Tramos"] = 1
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 21,
                ["Kilometros"] = "150.00",
                ["LocalidadOrigen"] = "Monterrey",
                ["LocalidadDestino"] = null,
                ["No. Tramos"] = 1
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 22,
                ["Kilometros"] = "50.00",
                ["LocalidadOrigen"] = "  ",
                ["LocalidadDestino"] = "",
                ["No. Tramos"] = 1
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 23,
                ["Kilometros"] = "80.00",
                ["LocalidadOrigen"] = "  Saltillo  ",
                ["LocalidadDestino"] = "  Laredo  ",
                ["No. Tramos"] = 1
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Rutas_SelectPick",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(edgeCaseRoutes));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "rutas",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(4);

        result.Value[0].Id.Should().Be("20");
        result.Value[0].Description.Should().Be("Guadalajara");

        result.Value[1].Id.Should().Be("21");
        result.Value[1].Description.Should().Be("Monterrey");

        result.Value[2].Id.Should().Be("22");
        result.Value[2].Description.Should().Be("22");

        result.Value[3].Id.Should().Be("23");
        result.Value[3].Description.Should().Be("Saltillo → Laredo");
    }
}
