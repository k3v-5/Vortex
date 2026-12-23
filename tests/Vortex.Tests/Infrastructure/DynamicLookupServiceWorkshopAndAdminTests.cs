using System.Data;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DynamicLookupServiceWorkshopAndAdminTests
{
    private readonly Mock<ISqlProcedureExecutor> _mockSql = new();

    [Fact]
    public async Task DynamicLookup_WhenQueryingTalleres_ReturnsWorkshops()
    {
        var fakeWorkshops = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?> { ["ID"] = 1, ["Nombre"] = "Taller Central Mty", ["Descripcion"] = "Base Operativa Mty", ["Estatus"] = "ACTIVO" },
            new Dictionary<string, object?> { ["ID"] = 2, ["Nombre"] = "Taller Diesel Saltillo", ["Descripcion"] = "Mantenimiento Mayor", ["Estatus"] = "ACTIVO" }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Talleres_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeWorkshops));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "talleres",
            Filter = "Taller",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Description.Should().Be("Taller Central Mty");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingMecanicos_ReturnsMechanics()
    {
        var fakeMechanics = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idTrabajador"] = 401,
                ["NombreCompleto"] = "CARLOS RAMIREZ GONZALEZ",
                ["RFC"] = "RAGC850101XYZ",
                ["Puesto"] = "Mecánico Diesel A",
                ["Apodo"] = "Charlie"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Trabajadores_GetTrabajadoresByTaller",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeMechanics));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "mecanicos-taller",
            Filter = "Carlos",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value[0].Id.Should().Be("401");
        result.Value[0].Description.Should().Be("CARLOS RAMIREZ GONZALEZ");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingProductosAlmacen_ReturnsItemsWithStock()
    {
        var fakeProducts = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 501,
                ["Codigo"] = "FLT-001",
                ["Descripcion"] = "Filtro de Aceite Donaldson",
                ["Almacen"] = "Almacén Monterrey",
                ["Existencia"] = 25.0m,
                ["Unidad"] = "PZA",
                ["Marca"] = "DONALDSON",
                ["Familia"] = "FILTROS"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Productos_Almacen_Filtros_3",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeProducts));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "productos-almacen",
            Filter = "Filtro",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("501");
        result.Value[0].Code.Should().Be("FLT-001");
        result.Value[0].Description.Should().Be("Filtro de Aceite Donaldson");
        result.Value[0].AdditionalData["Existencia"].Should().Be(25.0m);
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingOrdenesCompra_ReturnsPurchaseOrders()
    {
        var fakeOrders = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 7701,
                ["Proveedor"] = "Tractopartes del Norte",
                ["Solicita"] = "Juan Pérez",
                ["Destino"] = "Taller Central",
                ["Estatus"] = "AUTORIZADA",
                ["Fecha"] = "13/10/2026"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_OrdenDeCompra_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeOrders));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "ordenes-compra",
            Filter = "Tracto",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("7701");
        result.Value[0].Description.Should().Be("Tractopartes del Norte");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingFacturasCfdi_ReturnsStampedInvoices()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["id"] = 501,
                ["Folio"] = "FACT-2026-001",
                ["Cliente"] = "ACEROS Y PERFILES MONTERREY",
                ["Total"] = 50400m,
                ["Fecha"] = DateTime.UtcNow,
                ["UUID"] = "4A5B6C7D-8E9F-4012-B345-6789ABCDEF01"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_depositosFacturas_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "facturas-cfdi",
            Filter = "FACT",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Description.Should().Be("FACT-2026-001");
        result.Value[0].Code.Should().Be("4A5B6C7D-8E9F-4012-B345-6789ABCDEF01");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingEmpleadosActivos_ReturnsMappedEmployees()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idTrabajador"] = 101,
                ["NoNomina"] = "NOM-101",
                ["NombreCompleto"] = "Manuel Santos Herrera",
                ["Puesto"] = "OPERADOR",
                ["Departamento"] = "OPERACIONES",
                ["Estatus"] = "ACTIVO"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_e_Trabajadores_List",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "empleados-activos",
            Filter = "Manuel",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("101");
        result.Value[0].Description.Should().Be("Manuel Santos Herrera");
        result.Value[0].Code.Should().Be("NOM-101");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingVortexMovilAcceso_ReturnsMappedItems()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["idAcceso"] = 10,
                ["numeroTrabajador"] = "EMP-045",
                ["usuarioApp"] = "operador.vortex",
                ["activo"] = 1,
                ["ultimoLogin"] = "2026-10-18"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_VortexMovil_Acceso_Pick_v1",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "pick-vortex-movil-acceso",
            Filter = "operador",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("10");
        result.Value[0].Code.Should().Be("EMP-045");
        result.Value[0].Description.Should().Be("operador.vortex");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingUnidadesVortexAvl_ReturnsMappedItems()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["Id"] = 55,
                ["EconomicNumber"] = "TR-901",
                ["Plates"] = "98-ABC-1",
                ["Brand"] = "Kenworth",
                ["Model"] = "T680",
                ["GpsStatus"] = "ONLINE",
                ["LastSignal"] = "2026-10-18 10:00:00"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_UnidadesVortexAVL",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "pick-unidades-vortex-avl",
            Filter = "TR-901",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(1);
        result.Value[0].Id.Should().Be("55");
        result.Value[0].Code.Should().Be("TR-901");
        result.Value[0].Description.Should().Be("98-ABC-1");
    }
}
