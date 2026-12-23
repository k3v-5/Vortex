using System.Data;
using Vortex.Application.Contracts;
using Vortex.Application.Features.Lookups.DTOs;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace Vortex.Tests.Infrastructure;

public class DynamicLookupServiceFleetAndCommercialTests
{
    private readonly Mock<ISqlProcedureExecutor> _mockSql = new();

    [Fact]
    public async Task DynamicLookup_WhenValidQuery_ReturnsMappedLookupItems()
    {
        var fakeRows = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?> { ["idSubLinea"] = 1, ["nombreLinea"] = "SUB01", ["nombreSubLinea"] = "Transporte Pesado" },
            new Dictionary<string, object?> { ["idSubLinea"] = 2, ["nombreLinea"] = "SUB02", ["nombreSubLinea"] = "Transporte Ligero" }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_SubLineasNegocio_List_v1",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRows));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "sublineas-negocio",
            Filter = "Transporte",
            CompanyId = 10
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Id.Should().Be("1");
        result.Value[0].Code.Should().Be("SUB01");
        result.Value[0].Description.Should().Be("Transporte Pesado");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingRemolques_ReturnsTrailersWithMetadata()
    {
        var fakeTrailers = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 501,
                ["NoEconomico"] = "R-501",
                ["Placas"] = "55-AA-1B",
                ["SubTipoUnidad"] = "Caja Seca 53ft",
                ["MARCA"] = "Utility",
                ["Modelo"] = "2023",
                ["Proprietario"] = "Vortex Transportes"
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 502,
                ["NoEconomico"] = "R-502",
                ["Placas"] = "66-BB-2C",
                ["SubTipoUnidad"] = "Plataforma 40ft",
                ["MARCA"] = "Great Dane",
                ["Modelo"] = "2022",
                ["Proprietario"] = "Vortex Logistics"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_RemolquesAsignacion_List_v3",
            It.Is<IDictionary<string, object?>>(p =>
                p.ContainsKey("TipoActivo") && (string?)p["TipoActivo"] == "REMOLQUE" &&
                p.ContainsKey("User") && (string?)p["User"] == "" &&
                p.ContainsKey("idEmpresa") && (int?)p["idEmpresa"] == 1 &&
                p.ContainsKey("filtro") && (string?)p["filtro"] == "R-50"),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeTrailers));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "remolques",
            Filter = "R-50",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Id.Should().Be("501");
        result.Value[0].Description.Should().Be("R-501");
        result.Value[0].Code.Should().Be("55-AA-1B");
        result.Value[0].AdditionalData.Should().ContainKey("SubTipoUnidad");
        result.Value[0].AdditionalData["SubTipoUnidad"].Should().Be("Caja Seca 53ft");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingRutas_ReturnsRoutesWithComposedOriginDestination()
    {
        var fakeRoutes = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 10,
                ["Kilometros"] = "225.50",
                ["LocalidadOrigen"] = "Monterrey, N.L.",
                ["LocalidadDestino"] = "Nuevo Laredo, Tamps.",
                ["No. Tramos"] = 2,
                ["Predeterminada"] = "SI",
                ["Aprovadapor"] = "OPERACIONES",
                ["nota"] = "Ruta autopista cuota"
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 11,
                ["Kilometros"] = "920.00",
                ["LocalidadOrigen"] = "Monterrey, N.L.",
                ["LocalidadDestino"] = "Ciudad de México",
                ["No. Tramos"] = 5,
                ["Predeterminada"] = "NO",
                ["Aprovadapor"] = "OPERACIONES",
                ["nota"] = "Ruta centro 57"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Rutas_SelectPick",
            It.Is<IDictionary<string, object?>>(p =>
                p.ContainsKey("LocalidadDestino") && (string?)p["LocalidadDestino"] == "" &&
                p.ContainsKey("LocalidadOrigen") && (string?)p["LocalidadOrigen"] == "" &&
                p.ContainsKey("idEmpresa") && (int?)p["idEmpresa"] == 1 &&
                p.ContainsKey("filtro") && (string?)p["filtro"] == "Monterrey"),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeRoutes));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "rutas",
            Filter = "Monterrey",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Id.Should().Be("10");
        result.Value[0].Description.Should().Be("Monterrey, N.L. → Nuevo Laredo, Tamps.");
        result.Value[0].Code.Should().Be("225.50");
        result.Value[0].AdditionalData["LocalidadOrigen"].Should().Be("Monterrey, N.L.");
        result.Value[0].AdditionalData["LocalidadDestino"].Should().Be("Nuevo Laredo, Tamps.");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingClientes_ReturnsClientsWithMetadata()
    {
        var fakeClients = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 1001,
                ["Razon"] = "ACEROS Y PERFILES DEL NORTE S.A. DE C.V.",
                ["RFC"] = "APN980101XYZ",
                ["Alias"] = "ACEROS DEL NORTE",
                ["Telefono"] = "8181234567",
                ["EdoMun"] = "NUEVO LEON/MONTERREY",
                ["CtaCliente"] = "1105-001-002"
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 1002,
                ["Razon"] = "LOGISTICA Y DISTRIBUCION NACIONAL S.A. DE C.V.",
                ["RFC"] = "LDN050505ABC",
                ["Alias"] = "LOGIDIST",
                ["Telefono"] = "5551234567",
                ["EdoMun"] = "CIUDAD DE MEXICO/AZCAPOTZALCO",
                ["CtaCliente"] = "1105-001-003"
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_Beneficiarios_Filtra9",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeClients));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "clientes",
            Filter = "Aceros",
            CompanyId = 1
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[0].Id.Should().Be("1001");
        result.Value[0].Description.Should().Be("ACEROS Y PERFILES DEL NORTE S.A. DE C.V.");
        result.Value[0].Code.Should().Be("APN980101XYZ");
        result.Value[0].AdditionalData["Alias"].Should().Be("ACEROS DEL NORTE");
        result.Value[0].AdditionalData["EdoMun"].Should().Be("NUEVO LEON/MONTERREY");
    }

    [Fact]
    public async Task DynamicLookup_WhenQueryingConveniosVenta_ReturnsAgreements()
    {
        var fakeAgreements = new List<IDictionary<string, object?>>
        {
            new Dictionary<string, object?>
            {
                ["ID"] = 1001,
                ["Nombre"] = "ACEROS Y PERFILES DEL NORTE S.A. DE C.V."
            },
            new Dictionary<string, object?>
            {
                ["ID"] = 1005,
                ["Nombre"] = "CEMEX CONCRETOS S.A. DE C.V."
            }
        };

        _mockSql.Setup(x => x.QueryDynamicListAsync(
            "stp_PickClientesConvenios_Select",
            It.IsAny<object?>(),
            CommandType.StoredProcedure,
            It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IReadOnlyList<IDictionary<string, object?>>>.Success(fakeAgreements));

        var service = new DynamicLookupService(_mockSql.Object);

        var result = await service.SearchAsync(new LookupQueryRequest
        {
            LookupKey = "convenios-venta",
            Filter = "CEMEX"
        });

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2);
        result.Value[1].Id.Should().Be("1005");
        result.Value[1].Description.Should().Be("CEMEX CONCRETOS S.A. DE C.V.");
    }
}
