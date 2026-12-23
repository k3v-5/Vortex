using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Xunit;

namespace Vortex.Tests.Features;

public class CartaPorte31Tests : CartaPorte31TestBase
{
    [Fact]
    public async Task CreateComprobante_ShouldGenerateCanonicalFolioAndCalculateLivaTaxes()
    {
        var dto = new CreateCartaPorteComprobanteDto(
            CompanyId: 1,
            TipoComprobante: "I",
            AssignmentOrderId: 101,
            AssignmentOrderFolio: "OA-2026-00101",
            CustomerId: 10,
            CustomerRfc: "GMA920814V42",
            CustomerLegalName: "GRUPO MODELO S. DE R.L. DE C.V.",
            OriginLocationCode: "LOC-MTY-01",
            OriginLocationName: "Planta Monterrey",
            DestinationLocationCode: "LOC-GDL-01",
            DestinationLocationName: "CEDIS Guadalajara",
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
            DriverFullName: "Juan Pérez Delgado",
            DriverRfc: "PEDJ820512AB3",
            DriverFederalLicense: "FED-8829104",
            CivilLiabilityInsurer: "Quálitas Compañía de Seguros",
            CivilLiabilityPolicyNumber: "POL-RC-99201",
            EnvironmentalInsurer: null,
            EnvironmentalPolicyNumber: null,
            CargoInsurer: "Chubb Seguros",
            CargoPolicyNumber: "POL-CRG-44012",
            Subtotal: 50000.00m,
            Currency: "MXN",
            Notes: "Flete directo cervecera",
            CreatedByUser: "OPERADOR_TEST"
        );

        var result = await _service.CreateComprobanteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Folio.Should().StartWith("CP-2026-");
        result.Value.IdCCP.Should().NotBeEmpty();
        result.Value.Status.Should().Be(CartaPorte31Status.Borrador);

        result.Value.Subtotal.Should().Be(50000.00m);
        result.Value.VatPercentage.Should().Be(16.0m);
        result.Value.VatAmount.Should().Be(8000.00m);
        result.Value.VatRetentionPercentage.Should().Be(4.0m);
        result.Value.VatRetentionAmount.Should().Be(2000.00m);
        result.Value.TotalAmount.Should().Be(56000.00m);
    }

    [Fact]
    public async Task CreateComprobante_Traslado_ShouldHaveZeroVatAndZeroRetention()
    {
        var dto = new CreateCartaPorteComprobanteDto(
            CompanyId: 1,
            TipoComprobante: "T",
            AssignmentOrderId: null,
            AssignmentOrderFolio: null,
            CustomerId: 10,
            CustomerRfc: "GMA920814V42",
            CustomerLegalName: "GRUPO MODELO S. DE R.L. DE C.V.",
            OriginLocationCode: "LOC-MTY-01",
            OriginLocationName: "Planta Monterrey",
            DestinationLocationCode: "LOC-SLP-01",
            DestinationLocationName: "Planta San Luis",
            TotalDistanceKm: 320.0m,
            TotalWeightKg: 15000.0m,
            TotalGrossVehicleWeightKg: 30000.0m,
            IsInternationalTransport: false,
            CustomsRegimeSat: null,
            HasReverseLogistics: false,
            TractorUnitId: 2,
            TractorUnitCode: "TR-102",
            TractorLicensePlate: "88-AA-2B",
            SctPermitNumber: "SCT-TPAF-001928",
            SctPermitType: "TPAF01",
            VehicleConfigurationSat: "T3S2",
            Trailer1Id: 2,
            Trailer1Code: "REM-502",
            Trailer1LicensePlate: "99-TY-3C",
            Trailer1SubtypeSat: "CTR001",
            Trailer2Id: null,
            Trailer2Code: null,
            Trailer2LicensePlate: null,
            Trailer2SubtypeSat: null,
            DriverEmployeeId: 2,
            DriverFullName: "Roberto Martínez",
            DriverRfc: "MARR800101XX1",
            DriverFederalLicense: "FED-1234567",
            CivilLiabilityInsurer: "Quálitas",
            CivilLiabilityPolicyNumber: "POL-RC-100",
            EnvironmentalInsurer: null,
            EnvironmentalPolicyNumber: null,
            CargoInsurer: null,
            CargoPolicyNumber: null,
            Subtotal: 0m,
            Currency: "MXN",
            Notes: "Movimiento interno de producto terminado",
            CreatedByUser: "OPERADOR_TEST"
        );

        var result = await _service.CreateComprobanteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.TipoComprobante.Should().Be("T");
        result.Value.Subtotal.Should().Be(0m);
        result.Value.VatAmount.Should().Be(0m);
        result.Value.VatRetentionAmount.Should().Be(0m);
        result.Value.TotalAmount.Should().Be(0m);
    }

    [Fact]
    public async Task AddLocations_ShouldPersistMultipleStopsAndEnforceChronologicalOrder()
    {
        var comp = await CreateBaseComprobanteAsync(1);

        var loc1 = await _service.CreateLocationAsync(new AddCartaPorteLocationDto(
            CartaPorteComprobanteId: comp.Id,
            LocationType: CartaPorteLocationType.Origen,
            SequenceNumber: 1,
            LocationIdSat: "OR000001",
            LocationName: "Planta Cervecería Monterrey",
            RfcRemitenteDestinatario: "GMA920814V42",
            NombreRemitenteDestinatario: "GRUPO MODELO",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(2),
            PostalCode: "64000",
            State: "NLE",
            City: "Monterrey",
            Municipality: "Monterrey",
            Colony: "Bella Vista",
            StreetAddress: "Av. Alfonso Reyes 2202",
            DistanceKmFromPrevious: 0,
            Latitude: 25.6866m,
            Longitude: -100.3161m
        ));

        var loc2 = await _service.CreateLocationAsync(new AddCartaPorteLocationDto(
            CartaPorteComprobanteId: comp.Id,
            LocationType: CartaPorteLocationType.DestinoIntermedio,
            SequenceNumber: 2,
            LocationIdSat: "DE000001",
            LocationName: "Cross-dock Saltillo",
            RfcRemitenteDestinatario: "GMA920814V42",
            NombreRemitenteDestinatario: "GRUPO MODELO",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(6),
            PostalCode: "25000",
            State: "COA",
            City: "Saltillo",
            Municipality: "Saltillo",
            Colony: "Centro",
            StreetAddress: "Carretera MTY-SLT Km 12",
            DistanceKmFromPrevious: 85.0m,
            Latitude: 25.4383m,
            Longitude: -100.9737m
        ));

        var loc3 = await _service.CreateLocationAsync(new AddCartaPorteLocationDto(
            CartaPorteComprobanteId: comp.Id,
            LocationType: CartaPorteLocationType.DestinoFinal,
            SequenceNumber: 3,
            LocationIdSat: "DE000002",
            LocationName: "CEDIS Guadalajara",
            RfcRemitenteDestinatario: "GMA920814V42",
            NombreRemitenteDestinatario: "GRUPO MODELO",
            ScheduledDateUtc: DateTime.UtcNow.AddHours(18),
            PostalCode: "44100",
            State: "JAL",
            City: "Guadalajara",
            Municipality: "Guadalajara",
            Colony: "Atlas",
            StreetAddress: "González Gallo 1800",
            DistanceKmFromPrevious: 700.0m,
            Latitude: 20.6597m,
            Longitude: -103.3496m
        ));

        loc1.IsSuccess.Should().BeTrue();
        loc2.IsSuccess.Should().BeTrue();
        loc3.IsSuccess.Should().BeTrue();

        var locations = await _service.GetLocationsByComprobanteIdAsync(comp.Id);
        locations.Value.Should().HaveCount(3);
        locations.Value[0].LocationType.Should().Be(CartaPorteLocationType.Origen);
        locations.Value[1].LocationType.Should().Be(CartaPorteLocationType.DestinoIntermedio);
        locations.Value[2].LocationType.Should().Be(CartaPorteLocationType.DestinoFinal);
    }

    [Fact]
    public async Task AddHighwayStretches_ShouldAccumulateDistanceAndAllowReordering()
    {
        var comp = await CreateBaseComprobanteAsync(1);

        var s1 = await _service.CreateStretchAsync(new AddCartaPorteStretchDto(
            CartaPorteComprobanteId: comp.Id,
            StretchOrder: 1,
            OriginLocationName: "Monterrey NL",
            DestinationLocationName: "Saltillo COAH",
            DistanceKm: 85.0m,
            IsFederalJurisdiction: true,
            HighwayCode: "MEX-040D",
            EstimatedTravelTimeMinutes: 70,
            IsHazardousMaterialRoute: false,
            IsCriticalSecurityRoute: false,
            HasTollBooths: true,
            TollsCount: 1,
            ExpectedTollCostMxn: 120.0m
        ));

        var s2 = await _service.CreateStretchAsync(new AddCartaPorteStretchDto(
            CartaPorteComprobanteId: comp.Id,
            StretchOrder: 2,
            OriginLocationName: "Saltillo COAH",
            DestinationLocationName: "Matehuala SLP",
            DistanceKm: 260.0m,
            IsFederalJurisdiction: true,
            HighwayCode: "MEX-057",
            EstimatedTravelTimeMinutes: 180,
            IsHazardousMaterialRoute: false,
            IsCriticalSecurityRoute: true,
            HasTollBooths: true,
            TollsCount: 2,
            ExpectedTollCostMxn: 310.0m
        ));

        s1.IsSuccess.Should().BeTrue();
        s2.IsSuccess.Should().BeTrue();

        var stretches = await _service.GetStretchesByComprobanteIdAsync(comp.Id);
        stretches.Value.Should().HaveCount(2);
        stretches.Value.Sum(s => s.DistanceKm).Should().Be(345.0m);

        var reorderResult = await _service.ReorderStretchesAsync(new ReorderCartaPorteStretchesDto(
            CartaPorteComprobanteId: comp.Id,
            StretchIdsInOrder: new List<int> { s2.Value.Id, s1.Value.Id }
        ));

        reorderResult.IsSuccess.Should().BeTrue();
        reorderResult.Value[0].Id.Should().Be(s2.Value.Id);
        reorderResult.Value[0].StretchOrder.Should().Be(1);
        reorderResult.Value[1].Id.Should().Be(s1.Value.Id);
        reorderResult.Value[1].StretchOrder.Should().Be(2);
    }
}
