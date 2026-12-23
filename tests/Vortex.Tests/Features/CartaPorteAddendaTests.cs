using System;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Tests.Features;

public class CartaPorteAddendaTests : CartaPorteAddendaTestBase
{
    [Fact]
    public async Task CreateCartaPorteAsync_WithValidData_ReturnsSuccessAndGeneratesIdCcp()
    {
        var dto = new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 101,
            Series: "CP",
            Folio: "CP-2026-0001",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 850.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "88-AA-1B",
            TrailerLicensePlate: "99-TY-2C",
            DriverFullName: "Juan Pérez González",
            DriverRfc: "PEGJ800101AB1",
            DriverLicenseNumber: "FED-8899211",
            CustomerBusinessName: "TERNIUM MEXICO SA DE CV",
            CustomerRfc: "TME8805051K2",
            TotalFreightAmount: 45000.00m,
            Notes: "Transporte de rollos de acero"
        );

        var result = await _service.CreateCartaPorteAsync(dto);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Folio.Should().Be("CP-2026-0001");
        result.Value.IdCCP.Should().NotBeNullOrWhiteSpace();
        result.Value.IdCCP.Length.Should().Be(36);
        result.Value.Status.Should().Be(CartaPorteStatus.Borrador);
        result.Value.TotalVatAmount.Should().Be(7200.00m);
        result.Value.TotalRetentionAmount.Should().Be(1800.00m);
    }

    [Fact]
    public async Task AddCargoItemAsync_CalculatesAccumulatedGrossWeight()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 102,
            Series: "CP",
            Folio: "CP-2026-0002",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 500.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "77-BB-2C",
            TrailerLicensePlate: "66-UU-3D",
            DriverFullName: "Carlos Ramos",
            DriverRfc: "RAMC850202CD2",
            DriverLicenseNumber: "FED-771122",
            CustomerBusinessName: "GENERAL MOTORS DE MEXICO",
            CustomerRfc: "GMM800101AB2",
            TotalFreightAmount: 35000.00m,
            Notes: "Partes automotrices"
        ));

        var docId = createResult.Value.Id;

        var item1 = await _service.CreateCargoItemAsync(new AddCargoItemDto(
            CartaPorteDocumentId: docId,
            SatProductServiceCode: "25172600",
            StccCode: "3714720",
            Description: "Transmisiones automotrices",
            Quantity: 10.0m,
            SatUnitCode: "H87",
            UnitMeasurementDescription: "Piezas",
            WeightInKg: 8500.0m,
            IsHazardousMaterial: false,
            HazardousMaterialKey: null,
            PackagingTypeKey: null,
            CustomsTariffFraction: null,
            ForeignTradeUuid: null,
            Currency: "MXN",
            EstimatedCommercialValue: 250000.0m,
            DimensionsDimensionsCm: "120/80/100",
            LogisticsBatchNumber: "LOT-001"
        ));

        var item2 = await _service.CreateCargoItemAsync(new AddCargoItemDto(
            CartaPorteDocumentId: docId,
            SatProductServiceCode: "25172600",
            StccCode: "3714720",
            Description: "Motores ensayados",
            Quantity: 5.0m,
            SatUnitCode: "H87",
            UnitMeasurementDescription: "Piezas",
            WeightInKg: 6500.0m,
            IsHazardousMaterial: false,
            HazardousMaterialKey: null,
            PackagingTypeKey: null,
            CustomsTariffFraction: null,
            ForeignTradeUuid: null,
            Currency: "MXN",
            EstimatedCommercialValue: 350000.0m,
            DimensionsDimensionsCm: "150/100/120",
            LogisticsBatchNumber: "LOT-002"
        ));

        var updatedDoc = await _service.GetCartaPorteByIdAsync(docId);

        item1.IsSuccess.Should().BeTrue();
        item2.IsSuccess.Should().BeTrue();
        updatedDoc.IsSuccess.Should().BeTrue();
        updatedDoc.Value.GrossWeightTotalKg.Should().Be(15000.0m);
        updatedDoc.Value.TotalCargoItemsCount.Should().Be(2);
    }

    [Fact]
    public async Task AddCargoItemAsync_Company2_RequiresStrictHazMatUNKey()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 2,
            AssignmentOrderId: 201,
            Series: "RA",
            Folio: "RA-2026-0001",
            CfdiType: CartaPorteCfdiType.Traslado,
            IsInternationalTransport: true,
            CustomsPortCode: "240",
            TotalDistanceCoveredKm: 250.0m,
            VehicleConfigurationCode: "T3S3",
            VehicleLicensePlate: "55-HH-9J",
            TrailerLicensePlate: "44-KL-8M",
            DriverFullName: "Roberto Garza",
            DriverRfc: "GARR750303EF3",
            DriverLicenseNumber: "FED-554433",
            CustomerBusinessName: "PEMEX REFINACION",
            CustomerRfc: "PRE9205051K3",
            TotalFreightAmount: 28000.00m,
            Notes: "Gasolina / Combustibles HazMat"
        ));

        var docId = createResult.Value.Id;

        var invalidItemResult = await _service.CreateCargoItemAsync(new AddCargoItemDto(
            CartaPorteDocumentId: docId,
            SatProductServiceCode: "15101506",
            StccCode: null,
            Description: "Gasolina Premium",
            Quantity: 30000.0m,
            SatUnitCode: "LTR",
            UnitMeasurementDescription: "Litros",
            WeightInKg: 22500.0m,
            IsHazardousMaterial: true,
            HazardousMaterialKey: "12",
            PackagingTypeKey: null,
            CustomsTariffFraction: null,
            ForeignTradeUuid: null,
            Currency: "MXN",
            EstimatedCommercialValue: 650000.0m,
            DimensionsDimensionsCm: null,
            LogisticsBatchNumber: "BATCH-PUL-01"
        ));

        invalidItemResult.IsSuccess.Should().BeFalse();
        invalidItemResult.Error.Should().Contain("clave ONU de 4 dígitos");
    }

    [Fact]
    public async Task AttachCorporateAddendaAsync_TerniumSteel_GeneratesValidXml()
    {
        var createResult = await _service.CreateCartaPorteAsync(new CreateCartaPorteDocumentDto(
            CompanyId: 1,
            AssignmentOrderId: 103,
            Series: "CP",
            Folio: "CP-2026-0003",
            CfdiType: CartaPorteCfdiType.Ingreso,
            IsInternationalTransport: false,
            CustomsPortCode: null,
            TotalDistanceCoveredKm: 700.0m,
            VehicleConfigurationCode: "T3S2",
            VehicleLicensePlate: "11-XY-3Z",
            TrailerLicensePlate: "22-AB-4C",
            DriverFullName: "Mario Mendoza",
            DriverRfc: "MEMM820404GH4",
            DriverLicenseNumber: "FED-112233",
            CustomerBusinessName: "TERNIUM MEXICO SA DE CV",
            CustomerRfc: "TME8805051K2",
            TotalFreightAmount: 52000.00m,
            Notes: "Flete de acero pesado"
        ));

        var docId = createResult.Value.Id;

        var addendaResult = await _service.AttachCorporateAddendaAsync(new AttachCorporateAddendaDto(
            CartaPorteDocumentId: docId,
            AddendaType: CorporateAddendaType.TerniumSteel,
            CustomerIdentifier: "TME8805051K2",
            VendorNumber: "PROV-TNORTE-001",
            PurchaseOrderNumber: "PO-TERNIUM-88992",
            DeliveryRemisionNumber: "REM-88210",
            DistributionCenterCedis: "CEDIS-MONTERREY",
            DestinationStoreCode: "PLANTA-GUERRERO",
            CustomXmlPayload: null
        ));

        addendaResult.IsSuccess.Should().BeTrue();
        addendaResult.Value.RawAddendaXml.Should().Contain("<ternium:recepcionMaterial");
        addendaResult.Value.RawAddendaXml.Should().Contain("PROV-TNORTE-001");
        addendaResult.Value.RawAddendaXml.Should().Contain("PO-TERNIUM-88992");
        addendaResult.Value.IsValidatedAgainstSchema.Should().BeTrue();
    }
}
