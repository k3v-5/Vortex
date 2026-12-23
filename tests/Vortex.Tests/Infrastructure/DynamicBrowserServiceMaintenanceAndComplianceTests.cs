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

public class DynamicBrowserServiceMaintenanceAndComplianceTests
{
    private readonly Mock<ISqlProcedureExecutor> _mockSql = new();

    [Fact]
    public async Task DynamicBrowser_WhenQueryingOrdenesMantenimiento_ReturnsPagedWorkOrders()
    {
        var fakeOrders = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 801,
                ["RowId"] = "OT-2026-0801",
                ["Unidad"] = "TR-301",
                ["Taller"] = "Taller Central Allende",
                ["TipoOrden"] = "PREVENTIVO",
                ["Fecha"] = "2026-03-10",
                ["FechaEntrega"] = "2026-03-12",
                ["Estatus"] = "CERRADA",
                ["Proveedor"] = "Mantenimiento Interno"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_PickOrdenesMtto_Select_V6",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeOrders));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "ordenes-mantenimiento",
            PageIndex = 1,
            PageSize = 10,
            Filters = new Dictionary<string, string?> { ["filtro"] = "TR-301" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["RowId"].Should().Be("OT-2026-0801");
        result.Value.Items[0]["TipoOrden"].Should().Be("PREVENTIVO");
        result.Value.Items[0]["Unidad"].Should().Be("TR-301");
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingCitasTaller_ReturnsAppointments()
    {
        var fakeAppointments = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 405,
                ["Unidad"] = "TR-102",
                ["Taller"] = "Taller Monterrey",
                ["Fecha"] = "2026-03-25 10:00",
                ["Observaciones"] = "Alineación y balanceo preventivo",
                ["Estatus"] = "CONFIRMADA",
                ["OM"] = 802
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_ConfirmacionCitasTaller_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeAppointments));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "citas-taller",
            PageIndex = 1,
            PageSize = 20,
            Filters = new Dictionary<string, string?> { ["Unidad"] = "TR-102" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["Unidad"].Should().Be("TR-102");
        result.Value.Items[0]["Estatus"].Should().Be("CONFIRMADA");
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingMonitoreoOrdenesCompra_ReturnsMonitoredLines()
    {
        var fakePoLines = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Orden"] = 5021,
                ["Proveedor"] = "Refacciones Diésel del Norte",
                ["Solicita"] = "Ing. Garza",
                ["Codigo"] = "REF-TURB-01",
                ["Estatus"] = "AUTORIZADA",
                ["Factura"] = "FAC-9921",
                ["Importe"] = 45000.00m,
                ["Total"] = 52200.00m,
                ["Partidas"] = 3,
                ["Fecha"] = "2026-03-18"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Productos_OrdenCompra_Monitoreo_Partidas_v2",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakePoLines));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "monitoreo-ordenes-compra",
            PageIndex = 1,
            PageSize = 10,
            Filters = new Dictionary<string, string?> { ["Orden"] = "5021" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["Orden"].Should().Be(5021);
        result.Value.Items[0]["Total"].Should().Be(52200.00m);
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingReporteFacturacion_ReturnsInvoicesGrid()
    {
        var fakeInvoices = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 9001,
                ["Folio"] = "FA-4412",
                ["UUID"] = "4A21A15E-9F3C-431B-B059-E654DC3F6AA1",
                ["Cliente"] = "Comercializadora Continental",
                ["Subtotal"] = 100000.00m,
                ["TaxIvaAmount"] = 16000.00m,
                ["RetentionIvaAmount"] = 4000.00m,
                ["Total"] = 112000.00m,
                ["Status"] = "TIMBRADA",
                ["IssueDateUtc"] = "2026-03-19"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_ReporteLiberarFacturas_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeInvoices));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "reporte-facturacion",
            PageIndex = 1,
            PageSize = 25,
            Filters = new Dictionary<string, string?> { ["filtro"] = "FA-4412" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["Folio"].Should().Be("FA-4412");
        result.Value.Items[0]["Total"].Should().Be(112000.00m);
    }

    [Fact]
    public async Task DynamicBrowser_WhenQueryingLicenciasPorVencer_ReturnsAlertsGrid()
    {
        var fakeLicenses = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["id"] = 77,
                ["NombreCompleto"] = "Pedro González López",
                ["TipoTrabajador"] = "OPERADOR FORANEO",
                ["Departamento"] = "TRAFICO",
                ["FechaVigenciaLicencia"] = "2026-04-10",
                ["diasVencimientoLicencia"] = "15",
                ["Vigencia"] = "PROXIMA_A_VENCER"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "Stp_Get_LicenciasTrabajadorPorVencer",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeLicenses));

        var service = new DynamicBrowserService(_mockSql.Object);

        var result = await service.QueryAsync(new BrowserQueryRequest
        {
            BrowserKey = "licencias-por-vencer",
            PageIndex = 1,
            PageSize = 10,
            Filters = new Dictionary<string, string?> { ["DiasMargen"] = "30" }
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCount.Should().Be(1);
        result.Value.Items[0]["NombreCompleto"].Should().Be("Pedro González López");
        result.Value.Items[0]["Vigencia"].Should().Be("PROXIMA_A_VENCER");
    }
}
