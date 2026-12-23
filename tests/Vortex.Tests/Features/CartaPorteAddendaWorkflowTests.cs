using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class CartaPorteAddendaWorkflowTests : CartaPorteAddendaTestBase
{
    [Fact]
    public async Task StampCartaPorteAsync_ValidDraftDocument_GeneratesSatUuidAndSeals()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 104,
            Series: "CP",
            Folio: "CP-2026-0004",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 620.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "33-JK-5L",
            TrailerLicensePlate: "44-MN-6P",
            DriverFullName: "Armando Garza",
            DriverRfc: "GARA790505IJ5",
            DriverLicenseNumber: "FED-334455",
            CustomerBusinessName: "WAL MART DE MEXICO",
            CustomerRfc: "WMM930101KL6",
            TotalFreightAmount: 41000.00m,
            Notes: "Distribución retail CEDIS"
        ));

        var docId = createResult.Value.Id;

        await _service.CreateCargoItemAsync(new AddCargoItemDto(
            CartaPorteDocumentId: docId,
            SatProductServiceCode: "50202300",
            StccCode: null,
            Description: "Bebidas embotelladas y alimentos procesados",
            Quantity: 1200.0m,
            SatUnitCode: "XBX",
            UnitMeasurementDescription: "Cajas",
            WeightInKg: 18000.0m,
            IsHazardousMaterial: false,
            HazardousMaterialKey: null,
            PackagingTypeKey: null,
            CustomsTariffFraction: null,
            ForeignTradeUuid: null,
            Currency: "MXN",
            EstimatedCommercialValue: 420000.0m,
            DimensionsDimensionsCm: null,
            LogisticsBatchNumber: "LOT-WALMART-01"
        ));

        await _service.CreateLocationStopAsync(new AddLocationStopDto(
            CartaPorteDocumentId: docId,
            LocationType: "Origen",
            SequenceOrder: 1,
            LocationIdSat: "OR000001",
            SenderReceiverRfc: "WMM930101KL6",
            SenderReceiverName: "WAL MART CEDIS GUADALAJARA",
            EstimatedDepartureArrivalUtc: DateTime.UtcNow.AddHours(-5),
            DistanceCoveredKm: 0.0m,
            StreetAddress: "Carretera a Chapala",
            ExteriorNumber: "1200",
            NeighborhoodColonia: "El Salto",
            PostalCode: "45680",
            MunicipalityCity: "El Salto",
            StateCodeSat: "JAL",
            CountryCodeSat: "MEX"
        ));

        await _service.CreateLocationStopAsync(new AddLocationStopDto(
            CartaPorteDocumentId: docId,
            LocationType: "Destino",
            SequenceOrder: 2,
            LocationIdSat: "DE000001",
            SenderReceiverRfc: "WMM930101KL6",
            SenderReceiverName: "WAL MART SUPERCENTER MONTERREY",
            EstimatedDepartureArrivalUtc: DateTime.UtcNow.AddHours(5),
            DistanceCoveredKm: 620.0m,
            StreetAddress: "Av. Universidad",
            ExteriorNumber: "100",
            NeighborhoodColonia: "San Nicolás",
            PostalCode: "66450",
            MunicipalityCity: "San Nicolás de los Garza",
            StateCodeSat: "NLE",
            CountryCodeSat: "MEX"
        ));

        var stampResult = await _service.StampCartaPorteAsync(new StampCartaPorteDto(
            CartaPorteDocumentId: docId,
            PacProvider: "EDICOM / SAT PAC"
        ));

        stampResult.IsSuccess.Should().BeTrue();
        stampResult.Value.Status.Should().Be(CartaPorteStatus.Timbrada);
        stampResult.Value.SatUuid.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.SatUuid.Length.Should().Be(36);
        stampResult.Value.DigitalSeal.Should().NotBeNullOrWhiteSpace();
        stampResult.Value.OriginalChain.Should().Contain(stampResult.Value.SatUuid);
    }

    [Fact]
    public async Task StampCartaPorteAsync_WithoutCargoItems_ReturnsFailure()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 105,
            Series: "CP",
            Folio: "CP-2026-0005",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 400.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "55-MN-7P",
            TrailerLicensePlate: "66-QR-8S",
            DriverFullName: "Esteban Morales",
            DriverRfc: "MORE780606MN6",
            DriverLicenseNumber: "FED-556677",
            CustomerBusinessName: "SORIANA SA DE CV",
            CustomerRfc: "TSO990505OP7",
            TotalFreightAmount: 32000.00m,
            Notes: "Carta Porte sin partidas"
        ));

        var docId = createResult.Value.Id;

        var stampResult = await _service.StampCartaPorteAsync(new StampCartaPorteDto(
            CartaPorteDocumentId: docId,
            PacProvider: "EDICOM / SAT PAC"
        ));

        stampResult.IsSuccess.Should().BeFalse();
        stampResult.Error.Should().Contain("sin al menos una mercancía");
    }

    [Fact]
    public async Task CancelCartaPorteAsync_WithReason01_StoresReplacementUuid()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 106,
            Series: "CP",
            Folio: "CP-2026-0006",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 300.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "77-TU-9V",
            TrailerLicensePlate: "88-WX-0Y",
            DriverFullName: "Raúl Sánchez",
            DriverRfc: "SARR830707QR7",
            DriverLicenseNumber: "FED-778899",
            CustomerBusinessName: "LIVERPOOL SA DE CV",
            CustomerRfc: "DLI931201ST8",
            TotalFreightAmount: 29000.00m,
            Notes: "Embarque por cancelar"
        ));

        var docId = createResult.Value.Id;
        var replacementGuid = Guid.NewGuid().ToString("D").ToUpperInvariant();

        var cancelResult = await _service.CancelCartaPorteAsync(new CancelCartaPorteDto(
            CartaPorteDocumentId: docId,
            CancellationReasonCode: "01",
            ReplacementUuid: replacementGuid,
            CancelledBy: "Lic. Andrea Garza (Facturación)"
        ));

        cancelResult.IsSuccess.Should().BeTrue();
        cancelResult.Value.Status.Should().Be(CartaPorteStatus.Cancelada);
        cancelResult.Value.CancellationReasonCode.Should().Be("01");
        cancelResult.Value.ReplacementUuid.Should().Be(replacementGuid);
        cancelResult.Value.CancellationUser.Should().Be("Lic. Andrea Garza (Facturación)");
    }

    [Fact]
    public async Task ValidateThirdPartyCartaPorteAsync_ValidatesWithholding4PercentLiva()
    {
        var dto = new ValidateThirdPartyCartaPorteDto(
            CompanyId: 1,
            ThirdPartyCarrierId: 1,
            ProviderRfc: "TFR980414AB2",
            ProviderBusinessName: "TRANSPORTES FORANEOS Y REGIONALES SA DE CV",
            SatUuid: "A1B2C3D4-E5F6-7890-ABCD-EF1234567890",
            IdCCP: "c3d4e5f6-a7b8-9012-cdef-123456789012",
            StampedDate: DateTime.UtcNow.AddDays(-1),
            SubtotalFreight: 50000.00m,
            VatTransferred16: 8000.00m,
            VatRetained4: 2000.00m
        );

        var result = await _service.ValidateThirdPartyCartaPorteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsRetention4PercentCompliant.Should().BeTrue();
        result.Value.TotalAmount.Should().Be(56000.00m);
        result.Value.ValidationSummary.Should().Contain("cumple a cabalidad con Art. 1-A");

        var approveResult = await _service.ApproveThirdPartyCartaPorteAsync(new ApproveThirdPartyCartaPorteDto(
            ValidationId: result.Value.Id,
            ApprovedBy: "Lic. Fernando Garza (CxP)"
        ));

        approveResult.IsSuccess.Should().BeTrue();
        approveResult.Value.IsApprovedForPayment.Should().BeTrue();
    }
}
