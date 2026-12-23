using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Services;

namespace Vortex.Tests.Features;

public abstract class CartaPorte31TestBase
{
    protected readonly VortexDbContext _dbContext;
    protected readonly Mock<ITenantPolicyProvider> _policyProviderMock;
    protected readonly CartaPorte31Service _service;

    protected CartaPorte31TestBase()
    {
        var options = new DbContextOptionsBuilder<VortexDbContext>()
            .UseInMemoryDatabase(databaseName: $"CartaPorte31Tests_{Guid.NewGuid()}")
            .Options;

        var tenantContextMock = new Mock<ITenantContext>();
        tenantContextMock.Setup(tc => tc.CurrentCompanyId).Returns(0);

        _dbContext = new VortexDbContext(options, tenantContextMock.Object);

        _policyProviderMock = new Mock<ITenantPolicyProvider>();
        _policyProviderMock.Setup(p => p.GetPolicy<ICartaPorte31Policy>(1))
            .Returns(new DefaultCartaPorte31Policy());
        _policyProviderMock.Setup(p => p.GetPolicy<ICartaPorte31Policy>(2))
            .Returns(new StrictProfileCartaPorte31Policy());

        _service = new CartaPorte31Service(
            _dbContext,
            _policyProviderMock.Object,
            NullLogger<CartaPorte31Service>.Instance,
            new CreateCartaPorteComprobanteDtoValidator(),
            new UpdateCartaPorteStatusDtoValidator(),
            new AddCartaPorteLocationDtoValidator(),
            new AddCartaPorteStretchDtoValidator(),
            new AddCartaPorteGoodItemDtoValidator(),
            new StampCartaPorteDtoValidator(),
            new CancelCartaPorteDtoValidator(),
            new ReorderCartaPorteStretchesDtoValidator());
    }

    protected async Task<CartaPorte31ComprobanteDto> CreateBaseComprobanteAsync(int companyId)
    {
        var dto = new CreateCartaPorteComprobanteDto(
            CompanyId: companyId,
            TipoComprobante: "I",
            AssignmentOrderId: 100,
            AssignmentOrderFolio: "OA-2026-00100",
            CustomerId: 10,
            CustomerRfc: "GMA920814V42",
            CustomerLegalName: "GRUPO MODELO",
            OriginLocationCode: "LOC-MTY-01",
            OriginLocationName: "Monterrey",
            DestinationLocationCode: "LOC-GDL-01",
            DestinationLocationName: "Guadalajara",
            TotalDistanceKm: 785.5m,
            TotalWeightKg: 20000.0m,
            TotalGrossVehicleWeightKg: 38000.0m,
            IsInternationalTransport: false,
            CustomsRegimeSat: null,
            HasReverseLogistics: false,
            TractorUnitId: 1,
            TractorUnitCode: "TR-101",
            TractorLicensePlate: "88-AA-1A",
            SctPermitNumber: "SCT-TPAF-001928",
            SctPermitType: "TPAF01",
            VehicleConfigurationSat: "T3S2",
            Trailer1Id: 1,
            Trailer1Code: "REM-501",
            Trailer1LicensePlate: "99-TY-2B",
            Trailer1SubtypeSat: "CTR001",
            Trailer2Id: null,
            Trailer2Code: null,
            Trailer2LicensePlate: null,
            Trailer2SubtypeSat: null,
            DriverEmployeeId: 1,
            DriverFullName: "Juan Pérez",
            DriverRfc: "PEDJ820512AB3",
            DriverFederalLicense: "FED-8829104",
            CivilLiabilityInsurer: "Quálitas",
            CivilLiabilityPolicyNumber: "POL-RC-99201",
            EnvironmentalInsurer: null,
            EnvironmentalPolicyNumber: null,
            CargoInsurer: "Chubb",
            CargoPolicyNumber: "POL-CRG-44012",
            Subtotal: 30000.0m,
            Currency: "MXN",
            Notes: "Base test",
            CreatedByUser: "OPERADOR_TEST"
        );

        var result = await _service.CreateComprobanteAsync(dto);
        return result.Value;
    }

    protected async Task AddBasicLocationsAsync(int comprobanteId)
    {
        await _service.CreateLocationAsync(new AddCartaPorteLocationDto(
            CartaPorteComprobanteId: comprobanteId,
            LocationType: CartaPorteLocationType.Origen,
            SequenceNumber: 1,
            LocationIdSat: "OR000001",
            LocationName: "Origen Test",
            RfcRemitenteDestinatario: "GMA920814V42",
            NombreRemitenteDestinatario: "GRUPO MODELO",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(1),
            PostalCode: "64000",
            State: "NLE",
            City: "Monterrey",
            Municipality: "Monterrey",
            Colony: "Bella Vista",
            StreetAddress: "Av. Universidad 100",
            DistanceKmFromPrevious: 0,
            Latitude: 25.6866m,
            Longitude: -100.3161m
        ));

        await _service.CreateLocationAsync(new AddCartaPorteLocationDto(
            CartaPorteComprobanteId: comprobanteId,
            LocationType: CartaPorteLocationType.DestinoFinal,
            SequenceNumber: 2,
            LocationIdSat: "DE000001",
            LocationName: "Destino Test",
            RfcRemitenteDestinatario: "GMA920814V42",
            NombreRemitenteDestinatario: "GRUPO MODELO",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(12),
            PostalCode: "44100",
            State: "JAL",
            City: "Guadalajara",
            Municipality: "Guadalajara",
            Colony: "Atlas",
            StreetAddress: "Av. Vallarta 200",
            DistanceKmFromPrevious: 750.0m,
            Latitude: 20.6597m,
            Longitude: -103.3496m
        ));
    }
}
