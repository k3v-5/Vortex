using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Browsers.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DynamicBrowserServiceOperationsTests
{
    private readonly Mock<ISqlProcedureExecutor> _mockSql = new();

    [Fact]
    public async Task DynamicBrowser_WhenQueryingSalidaAlmacen_ReturnsPagedResults()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 101,
                ["Codigo"] = "REF-FIL-01",
                ["Articulo"] = "Filtro de Aceite Donaldson",
                ["Almacen"] = "Almacén Central",
                ["Destino"] = "Taller Monterrey",
                ["Cantidad"] = 4.0m,
                ["Fecha"] = "2026-03-15"
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 102,
                ["Codigo"] = "REF-BAL-02",
                ["Articulo"] = "Juego de Balatas Delanteras",
                ["Almacen"] = "Almacén Central",
                ["Destino"] = "Taller Laredo",
                ["Cantidad"] = 2.0m,
                ["Fecha"] = "2026-03-16"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Productos_SalidaAlmacen1_v5",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "salida-almacen",
            PageIndex = 1,
            PageSize = 10,
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(2);
        result.Value.PageIndex.Should().Be(1);
        result.Value.PageSize.Should().Be(10);
        result.Value.Items.Should().HaveCount(2);
        result.Value.Items[0]["Codigo"].Should().Be("REF-FIL-01");
        result.Value.Items[0]["Cantidad"].Should().Be(4.0m);
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingRutas_ReturnsPagedResultsAndPopulatesDefaultFilterParams()
    {
        var fakeRoutes = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 1,
                ["LocalidadOrigen"] = "Monterrey, N.L.",
                ["LocalidadDestino"] = "Nuevo Laredo, Tamps.",
                ["Kilometros"] = 224.5m,
                ["No. Tramos"] = 2,
                ["Predeterminada"] = "SI",
                ["Aprovadapor"] = "Ing. Garza"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Rutas_SelectPick",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRoutes));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "rutas",
            PageIndex = 1,
            PageSize = 25,
            Filters = new Dictionary<string, string?> { ["filtro"] = "Laredo" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["LocalidadOrigen"].Should().Be("Monterrey, N.L.");
        result.Value.Items[0]["Kilometros"].Should().Be(224.5m);
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingCatalogoRutasAlias_ResolvesSuccessfully()
    {
        var fakeRoutes = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 2,
                ["LocalidadOrigen"] = "Querétaro, Qro.",
                ["LocalidadDestino"] = "San Luis Potosí, S.L.P.",
                ["Kilometros"] = 205.0m,
                ["No. Tramos"] = 1,
                ["Predeterminada"] = "NO",
                ["Aprovadapor"] = "Lic. Treviño"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Rutas_SelectPick",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRoutes));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "catalogo-rutas",
            PageIndex = 1,
            PageSize = 10
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Items.Should().HaveCount(1);
        result.Value.Items[0]["LocalidadOrigen"].Should().Be("Querétaro, Qro.");
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingDisponibilidadRemolques_ReturnsPagedResults()
    {
        var fakeTrailers = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Unidad"] = "R-101",
                ["Tipo"] = "Caja Seca 53ft",
                ["Estatus"] = "DISPONIBLE",
                ["Cliente"] = "Femsa Logística",
                ["Origen"] = "Patio Escobedo",
                ["Destino"] = "CEDIS Apodaca",
                ["FechaMovimiento"] = "2026-03-20 08:30",
                ["TipoMovimiento"] = "Entrada Patio",
                ["CargadaVacia"] = "VACIA"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_MonitoreoUnidades_Remolques",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeTrailers));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "disponibilidad-remolques",
            PageIndex = 1,
            PageSize = 15,
            Filters = new Dictionary<string, string?> { ["FUnidad"] = "R-101" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["Unidad"].Should().Be("R-101");
        result.Value.Items[0]["Estatus"].Should().Be("DISPONIBLE");
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingClientes_ReturnsPagedClients()
    {
        var fakeClients = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 55,
                ["Razon"] = "Acero y Perfiles del Norte S.A. de C.V.",
                ["RFC"] = "APN850412XYZ",
                ["Alias"] = "Acero del Norte",
                ["Telefono"] = "818-300-1234",
                ["EdoMun"] = "Monterrey, N.L.",
                ["CtaCliente"] = "1105-001-055"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Beneficiarios_Filtra9",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeClients));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "clientes",
            PageIndex = 1,
            PageSize = 20,
            Filters = new Dictionary<string, string?> { ["filtro"] = "Acero" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["RFC"].Should().Be("APN850412XYZ");
        result.Value.Items[0]["Alias"].Should().Be("Acero del Norte");
    }
}
