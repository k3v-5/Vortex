using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class DataSeederService
{
    private async Task SeedDemoPart32Async(CancellationToken cancellationToken)
    {

        var cpDoc1 = new CartaPorteDocument
        {
            Id = 1,
            CompanyId = 1,
            AssignmentOrderId = 1,
            Series = "CP",
            Folio = "CP-2026-0001",
            CfdiType = CartaPorteCfdiType.Ingreso,
            VersionCpp = "3.1",
            IdCCP = "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
            IssuedAtUtc = DateTime.UtcNow.AddDays(-2),
            StampedAtUtc = DateTime.UtcNow.AddDays(-2),
            SatUuid = "F47AC10B-58CC-4372-A567-0E02B2C3D479",
            PacProvider = "EDICOM / SAT PAC",
            SatCertificateNumber = "30001000000500003416",
            DigitalSeal = "MEYCIQDx9821AbCdEfGhIjKlMnOpQrStUvWxYz0123456789==",
            OriginalChain = "||1.1|F47AC10B-58CC-4372-A567-0E02B2C3D479|2026-10-12T10:00:00|EDICOM|30001000000500003416||",
            IsInternationalTransport = false,
            TotalDistanceCoveredKm = 945.50m,
            GrossWeightTotalKg = 36000.00m,
            TotalCargoItemsCount = 2,
            VehicleConfigurationCode = "T3S2",
            VehicleLicensePlate = "88-AA-1B",
            TrailerLicensePlate = "99-TY-2C",
            DriverFullName = "Juan Pérez González",
            DriverRfc = "PEGJ800101AB1",
            DriverLicenseNumber = "FED-8899211",
            CustomerBusinessName = "TERNIUM MEXICO SA DE CV",
            CustomerRfc = "TME8805051K2",
            TotalFreightAmount = 48000.00m,
            TotalVatAmount = 7680.00m,
            TotalRetentionAmount = 1920.00m, 
            Notes = "Embarque de rollos de acero industrial Monterrey - Puebla.",
            Status = CartaPorteStatus.Timbrada
        };

        var cargo1 = new CartaPorteCargoItem
        {
            Id = 1,
            CartaPorteDocumentId = 1,
            SatProductServiceCode = "30101704", 
            StccCode = "3714720",
            Description = "Rollos de acero laminado en caliente rolado en frío",
            Quantity = 24.0000m,
            SatUnitCode = "TNE",
            UnitMeasurementDescription = "Toneladas Métricas",
            WeightInKg = 24000.0000m,
            IsHazardousMaterial = false,
            Currency = "MXN",
            EstimatedCommercialValue = 480000.00m,
            LogisticsBatchNumber = "LOT-TRN-2026-001"
        };

        var cargo2 = new CartaPorteCargoItem
        {
            Id = 2,
            CartaPorteDocumentId = 1,
            SatProductServiceCode = "30101704",
            StccCode = "3714720",
            Description = "Planchón de acero estructural",
            Quantity = 12.0000m,
            SatUnitCode = "TNE",
            UnitMeasurementDescription = "Toneladas Métricas",
            WeightInKg = 12000.0000m,
            IsHazardousMaterial = false,
            Currency = "MXN",
            EstimatedCommercialValue = 240000.00m,
            LogisticsBatchNumber = "LOT-TRN-2026-002"
        };

        var stop1 = new CartaPorteLocationStop
        {
            Id = 1,
            CartaPorteDocumentId = 1,
            LocationType = "Origen",
            SequenceOrder = 1,
            LocationIdSat = "OR000001",
            SenderReceiverRfc = "TME8805051K2",
            SenderReceiverName = "TERNIUM MEXICO SA DE CV - PLANTA CHURUBUSCO",
            EstimatedDepartureArrivalUtc = DateTime.UtcNow.AddDays(-2),
            DistanceCoveredKm = 0.00m,
            StreetAddress = "Av. Churubusco",
            ExteriorNumber = "1000",
            NeighborhoodColonia = "La Fe",
            PostalCode = "66477",
            MunicipalityCity = "San Nicolás de los Garza",
            StateCodeSat = "NLE",
            CountryCodeSat = "MEX"
        };

        var stop2 = new CartaPorteLocationStop
        {
            Id = 2,
            CartaPorteDocumentId = 1,
            LocationType = "Destino",
            SequenceOrder = 2,
            LocationIdSat = "DE000001",
            SenderReceiverRfc = "TME8805051K2",
            SenderReceiverName = "TERNIUM CENTRO DE DISTRIBUCION PUEBLA",
            EstimatedDepartureArrivalUtc = DateTime.UtcNow.AddDays(-1),
            DistanceCoveredKm = 945.50m,
            StreetAddress = "Corredor Industrial Puebla 2000",
            ExteriorNumber = "500",
            NeighborhoodColonia = "Parque Industrial",
            PostalCode = "72220",
            MunicipalityCity = "Puebla",
            StateCodeSat = "PUE",
            CountryCodeSat = "MEX"
        };

        var addenda1 = new CustomerCorporateAddenda
        {
            Id = 1,
            CartaPorteDocumentId = 1,
            CompanyId = 1,
            AddendaType = CorporateAddendaType.TerniumSteel,
            CustomerIdentifier = "TME8805051K2",
            VendorNumber = "PROV-TNORTE-001",
            PurchaseOrderNumber = "PO-TERNIUM-88992",
            DeliveryRemisionNumber = "REM-99120",
            DistributionCenterCedis = "CEDIS-PUEBLA-01",
            DestinationStoreCode = "PLANT-04",
            RawAddendaXml = "<ternium:recepcionMaterial xmlns:ternium=\"http://www.ternium.com/b2b\"><ternium:proveedorFlete>PROV-TNORTE-001</ternium:proveedorFlete><ternium:pedido>PO-TERNIUM-88992</ternium:pedido><ternium:pesoBascula>36000.00</ternium:pesoBascula></ternium:recepcionMaterial>",
            IsValidatedAgainstSchema = true,
            ValidationMessage = "Addenda validada y certificada contra esquema B2B Ternium."
        };

        var layoutConfig1 = new CorporateAddendaLayoutConfig
        {
            Id = 1,
            CompanyId = 1,
            CustomerRfc = "TME8805051K2",
            CustomerName = "TERNIUM MEXICO SA DE CV",
            AddendaType = CorporateAddendaType.TerniumSteel,
            XmlSchemaNamespace = "http://www.ternium.com/b2b",
            DefaultVendorCode = "PROV-TNORTE-001",
            RequiresPurchaseOrderValidation = true,
            RequiresCedisValidation = true,
            CustomFieldsJsonMapping = "{\"pesoMinimo\": 10000, \"tipoTransporte\": \"Full T3S2\"}",
            IsActive = true
        };

        var thirdPartyVal1 = new ThirdPartyCartaPorteValidation
        {
            Id = 1,
            CompanyId = 1,
            ThirdPartyCarrierId = 1,
            ProviderRfc = "TFR980414AB2",
            ProviderBusinessName = "TRANSPORTES FORANEOS Y REGIONALES SA DE CV",
            SatUuid = "D1234567-89AB-CDEF-0123-456789ABCDEF",
            IdCCP = "c3d4e5f6-a7b8-9012-cdef-123456789012",
            StampedDate = DateTime.UtcNow.AddDays(-1),
            SubtotalFreight = 32000.00m,
            VatTransferred16 = 5120.00m,
            VatRetained4 = 1280.00m, 
            TotalAmount = 35840.00m,
            HasValidCartaPorteComplement = true,
            IsRetention4PercentCompliant = true,
            SatStatus = "Vigente",
            ValidationSummary = "Complemento Carta Porte 3.1 validado ante el SAT con retención correcta de $1,280.00.",
            IsApprovedForPayment = true,
            ApprovedAtUtc = DateTime.UtcNow.AddHours(-12),
            ApprovedBy = "Lic. Fernando Garza (CxP)"
        };

        cpDoc1.CargoItems.Add(cargo1);
        cpDoc1.CargoItems.Add(cargo2);
        cpDoc1.LocationStops.Add(stop1);
        cpDoc1.LocationStops.Add(stop2);
        cpDoc1.CorporateAddenda = addenda1;

        _context.CartaPorteDocuments.Add(cpDoc1);
        _context.CorporateAddendaLayoutConfigs.Add(layoutConfig1);
        _context.ThirdPartyCartaPorteValidations.Add(thirdPartyVal1);
    }
}
