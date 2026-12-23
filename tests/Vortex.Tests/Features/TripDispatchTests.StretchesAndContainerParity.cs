using System;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public partial class TripDispatchTests
{
    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenContainerLoadHasNoContainerNumber_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenContainerLoadHasNoContainerNumber_ParityTest));

        // Pedido con tipo de carga Contenedor Marítimo pero sin número de contenedor registrado
        var orderWithoutContainer = new CustomerFreightOrder
        {
            CompanyId = 1,
            Folio = "PED-CONT-001",
            CustomerId = 50,
            CustomerName = "Cargas Marítimas del Golfo",
            Status = FreightOrderStatus.ConfirmadoPendienteAsignar,
            CargoType = FreightCargoType.ContenedorMaritimo,
            ContainerNumber = "", // Vacío
            OriginLocationName = "Veracruz, VER",
            DestinationLocationName = "Altamira, TAM",
            FreightRateAmount = 35000m,
            IsDeleted = false
        };
        context.CustomerFreightOrders.Add(orderWithoutContainer);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: orderWithoutContainer.Id,
            FreightOrderFolio: orderWithoutContainer.Folio,
            AssignmentOrderId: 401,
            AssignmentOrderFolio: "ASG-2026-0401",
            DriverEmployeeId: 15,
            DriverFullName: "Héctor Valenzuela",
            TractorUnitCode: "TR-505",
            Trailer1Code: "REM-801",
            Trailer2Code: null,
            RouteOrigin: "Veracruz, VER",
            RouteDestination: "Altamira, TAM",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "AAAA1111-2222-3333-4444-555566667777",
            SecuritySealNumber1: "SEAL-CONT-01",
            SecuritySealNumber2: null,
            Notes: "Prueba contenedor sin número"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("tipoCargaConvenio CONTENEDOR");
        result.Error.Should().Contain("No se puede despachar sin un numero de contenedor");
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldSucceed_WhenContainerLoadHasContainerNumber_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldSucceed_WhenContainerLoadHasContainerNumber_ParityTest));

        var orderWithContainer = new CustomerFreightOrder
        {
            CompanyId = 1,
            Folio = "PED-CONT-002",
            CustomerId = 50,
            CustomerName = "Cargas Marítimas del Golfo",
            Status = FreightOrderStatus.ConfirmadoPendienteAsignar,
            CargoType = FreightCargoType.ContenedorMaritimo,
            ContainerNumber = "MSKU-987654-3",
            OriginLocationName = "Veracruz, VER",
            DestinationLocationName = "Altamira, TAM",
            FreightRateAmount = 35000m,
            IsDeleted = false
        };
        context.CustomerFreightOrders.Add(orderWithContainer);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: orderWithContainer.Id,
            FreightOrderFolio: orderWithContainer.Folio,
            AssignmentOrderId: 402,
            AssignmentOrderFolio: "ASG-2026-0402",
            DriverEmployeeId: 16,
            DriverFullName: "Héctor Valenzuela",
            TractorUnitCode: "TR-506",
            Trailer1Code: "REM-802",
            Trailer2Code: null,
            RouteOrigin: "Veracruz, VER",
            RouteDestination: "Altamira, TAM",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "AAAA1111-2222-3333-4444-555566667778",
            SecuritySealNumber1: "SEAL-CONT-02",
            SecuritySealNumber2: null,
            Notes: "Prueba contenedor con número válido"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(TripDispatchStatus.ListoParaDespacho);
    }

    [Fact]
    public async Task CreateDispatchAsync_ShouldFail_WhenFreightOrderIsCancelled_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(CreateDispatchAsync_ShouldFail_WhenFreightOrderIsCancelled_ParityTest));

        var cancelledOrder = new CustomerFreightOrder
        {
            CompanyId = 1,
            Folio = "PED-CANC-003",
            CustomerId = 51,
            CustomerName = "Distribuidora del Norte",
            Status = FreightOrderStatus.Cancelado,
            CargoType = FreightCargoType.GeneralSeca,
            OriginLocationName = "Monterrey, NL",
            DestinationLocationName = "Saltillo, COA",
            FreightRateAmount = 12000m,
            IsDeleted = false
        };
        context.CustomerFreightOrders.Add(cancelledOrder);
        await context.SaveChangesAsync();

        var dto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 1,
            FreightOrderId: cancelledOrder.Id,
            FreightOrderFolio: cancelledOrder.Folio,
            AssignmentOrderId: 403,
            AssignmentOrderFolio: "ASG-2026-0403",
            DriverEmployeeId: 17,
            DriverFullName: "Raúl Castañeda",
            TractorUnitCode: "TR-507",
            Trailer1Code: "REM-803",
            Trailer2Code: null,
            RouteOrigin: "Monterrey, NL",
            RouteDestination: "Saltillo, COA",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(2),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "AAAA1111-2222-3333-4444-555566667779",
            SecuritySealNumber1: "SEAL-03",
            SecuritySealNumber2: null,
            Notes: "Prueba pedido cancelado"
        );

        var result = await service.CreateDispatchAsync(dto);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("ValidaPedidoActivo");
        result.Error.Should().Contain("cancelado");
    }

    [Fact]
    public async Task ReleaseDispatchAtGateAsync_ShouldFail_WhenTripHasNoRouteStretches_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(ReleaseDispatchAtGateAsync_ShouldFail_WhenTripHasNoRouteStretches_ParityTest));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 88,
            FreightOrderFolio: "PED-2026-0088",
            AssignmentOrderId: 188,
            AssignmentOrderFolio: "ASG-2026-0188",
            DriverEmployeeId: 30,
            DriverFullName: "Gerardo Ramos",
            TractorUnitCode: "TR-900",
            Trailer1Code: "REM-900",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "San Antonio, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "88888888-9999-0000-1111-222233334444",
            SecuritySealNumber1: "SEAL-A88",
            SecuritySealNumber2: "SEAL-B88"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authorized = await service.AuthorizeDispatchAsync(new AuthorizeTripDispatchDto(
            created.Value.Id,
            "SUPERVISOR_E2",
            true,
            "SEAL-A88",
            "SEAL-B88"
        ));
        authorized.IsSuccess.Should().BeTrue();

        // Intentar liberar salida a patio SIN haber registrado tramos de ruta
        var releaseDto = new ReleaseTripDispatchDto(
            DispatchId: created.Value.Id,
            GateOfficerUser: "OFICIAL_CASETA",
            DepartureOdometerKm: 140000m,
            SecuritySealVerified: "SEAL-A88",
            Notes: "Sin tramos asignados"
        );

        var releaseResult = await service.ReleaseDispatchAtGateAsync(releaseDto);

        resultFailCheck(releaseResult);

        static void resultFailCheck(Vortex.Common.Results.Result<TripDispatchAuthorizationDto> res)
        {
            res.IsSuccess.Should().BeFalse();
            res.Error.Should().Contain("ValidaTramos");
            res.Error.Should().Contain("sin tramos de ruta registrados");
        }
    }

    [Fact]
    public async Task ReleaseDispatchAtGateAsync_ShouldSucceed_WhenTripHasRouteStretches_ParityTest()
    {
        var (context, service) = CreateContextAndService(nameof(ReleaseDispatchAtGateAsync_ShouldSucceed_WhenTripHasRouteStretches_ParityTest));

        var createDto = new CreateTripDispatchAuthorizationDto(
            CompanyId: 2,
            FreightOrderId: 89,
            FreightOrderFolio: "PED-2026-0089",
            AssignmentOrderId: 189,
            AssignmentOrderFolio: "ASG-2026-0189",
            DriverEmployeeId: 31,
            DriverFullName: "Gerardo Ramos",
            TractorUnitCode: "TR-901",
            Trailer1Code: "REM-901",
            Trailer2Code: null,
            RouteOrigin: "Nuevo Laredo, TAM",
            RouteDestination: "San Antonio, TX",
            ScheduledDepartureTimeUtc: DateTime.UtcNow.AddHours(1),
            CartaPorteInvoiced: true,
            CartaPorteFiscalUuid: "88888888-9999-0000-1111-222233334445",
            SecuritySealNumber1: "SEAL-A89",
            SecuritySealNumber2: "SEAL-B89"
        );

        var created = await service.CreateDispatchAsync(createDto);
        created.IsSuccess.Should().BeTrue();

        var authorized = await service.AuthorizeDispatchAsync(new AuthorizeTripDispatchDto(
            created.Value.Id,
            "SUPERVISOR_E2",
            true,
            "SEAL-A89",
            "SEAL-B89"
        ));
        authorized.IsSuccess.Should().BeTrue();

        // Registrar tramo de ruta conforme a regla canónica ValidaTramos
        var stretchResult = await service.CreateRouteStretchAsync(new AddTripRouteStretchDto(
            DispatchAuthorizationId: created.Value.Id,
            DispatchFolio: created.Value.DispatchFolio,
            StretchOrder: 1,
            OriginLocationName: "Nuevo Laredo, TAM",
            DestinationLocationName: "San Antonio, TX",
            DistanceKm: 240.0m,
            EstimatedHours: 3.5m,
            IsTollHighway: true,
            IsCriticalRiskRoute: false
        ));
        stretchResult.IsSuccess.Should().BeTrue();

        // Ahora la liberación de salida a caseta debe proceder exitosamente
        var releaseDto = new ReleaseTripDispatchDto(
            DispatchId: created.Value.Id,
            GateOfficerUser: "OFICIAL_CASETA",
            DepartureOdometerKm: 140000m,
            SecuritySealVerified: "SEAL-A89",
            Notes: "Tramos y sellos verificados correctamente"
        );

        var releaseResult = await service.ReleaseDispatchAtGateAsync(releaseDto);

        releaseResult.IsSuccess.Should().BeTrue();
        releaseResult.Value.Status.Should().Be(TripDispatchStatus.DespachadoEnRuta);
        releaseResult.Value.ActualDepartureTimeUtc.Should().NotBeNull();
    }
}
