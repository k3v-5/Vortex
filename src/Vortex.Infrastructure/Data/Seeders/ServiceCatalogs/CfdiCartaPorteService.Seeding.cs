using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CfdiCartaPorteService
{
    private async Task SeedInitialDataAsync(int companyId, CancellationToken ct)
    {
        var doc1 = new CfdiCartaPorteDocument
        {
            CompanyId = companyId,
            Folio = "CP-2026-0001",
            Series = "CP",
            CcpVersion = "3.1",
            DocumentType = "Ingreso",
            RelatedTripOrderId = 101,
            TripReferenceFolio = "TRIP-2026-0891",
            EconomicNumber = "TRK-108",
            VehiclePlates = "67-AB-8C",
            OperatorName = "José Roberto Sánchez Morales",
            OperatorTaxId = "SAMJ8204128N2",
            ClientName = "Cemex México S.A. de C.V.",
            ClientTaxId = "CME881214AB1",
            TotalDistanceKm = 480.00m,
            TotalGrossWeightKg = 28500.00m,
            SubtotalAmount = 24500.00m,
            TaxIvaAmount = 3920.00m,
            TaxRetainedAmount = 980.00m,
            TotalAmount = 27440.00m,
            StampingStatus = "TIMBRADO",
            SatFiscalUuid = "A192B48C-9012-4C18-8F22-B8E5F9012345",
            StampedAtUtc = DateTime.UtcNow.AddDays(-2),
            PacProviderName = "Vortex PAC Emulator (SAT Certified)",
            DigitalStampSat = "SEAL_SAT_EXAMPLE_9876543210",
            DigitalStampEmisor = "SEAL_EMISOR_EXAMPLE_1234567890",
            OriginalString = "||4.0|CP-2026-0001|2026-10-14T10:00:00|A192B48C-9012-4C18-8F22-B8E5F9012345|27440.00||",
            QrCodeUrl = "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=A192B48C-9012-4C18-8F22-B8E5F9012345",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
        };

        doc1.Locations.Add(new CartaPorteLocation
        {
            LocationType = "ORIGEN",
            SequenceOrder = 1,
            LocationCodeIdSat = "OR000001",
            TaxIdRfc = "CME881214AB1",
            NameOrBusinessName = "Cemex Planta Barrientos",
            EstimatedDateTimeUtc = DateTime.UtcNow.AddDays(-2),
            DistanceTraveledKm = 0,
            Street = "Av. Prolongación Hidalgo",
            ExteriorNumber = "100",
            ColonyName = "San Pedro Barrientos",
            MunicipalityName = "Tlalnepantla",
            StateCode = "MEX",
            CountryCode = "MEX",
            PostalCode = "54010"
        });

        doc1.Locations.Add(new CartaPorteLocation
        {
            LocationType = "DESTINO",
            SequenceOrder = 2,
            LocationCodeIdSat = "DE000001",
            TaxIdRfc = "CME881214AB1",
            NameOrBusinessName = "Cemex Centro Monterrey",
            EstimatedDateTimeUtc = DateTime.UtcNow.AddDays(-1),
            DistanceTraveledKm = 480.00m,
            Street = "Av. Constitución",
            ExteriorNumber = "444",
            ColonyName = "Centro",
            MunicipalityName = "Monterrey",
            StateCode = "NLE",
            CountryCode = "MEX",
            PostalCode = "64000"
        });

        doc1.Merchandises.Add(new CartaPorteMerchandise
        {
            SatProductCode = "30111601",
            Description = "Cemento Portland Gris Extra saco 50kg",
            Quantity = 570.00m,
            SatUnitCode = "H87",
            WeightInKg = 28500.00m,
            DeclaredValueAmount = 145000.00m,
            CurrencyCode = "MXN",
            IsHazardousMaterial = false
        });

        doc1.FederalTransport = new CartaPorteFederalTransport
        {
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-MEX-884920",
            VehicleConfigurationSat = "T3S2",
            LicensePlates = "67-AB-8C",
            ModelYear = 2024,
            GrossVehicleWeightTons = 42.50m,
            Trailer1SubtypeSat = "CTR001",
            Trailer1Plates = "99-TR-1A"
        };

        doc1.Insurance = new CartaPorteInsurance
        {
            CivilLiabilityInsurer = "Quálitas Compañía de Seguros S.A.B. de C.V.",
            CivilLiabilityPolicyNumber = "POL-RC-998822",
            InsuranceCoverageAmount = 5000000.00m
        };

        var doc2 = new CfdiCartaPorteDocument
        {
            CompanyId = companyId,
            Folio = "CP-2026-0002",
            Series = "CP",
            CcpVersion = "3.1",
            DocumentType = "Traslado",
            RelatedTripOrderId = 102,
            TripReferenceFolio = "TRIP-2026-0895",
            EconomicNumber = "TRK-205",
            VehiclePlates = "45-BC-9D",
            OperatorName = "Mario Alberto Garza Treviño",
            OperatorTaxId = "GATM7905187P3",
            ClientName = "Vortex Logística Interna (Traslado Propio)",
            ClientTaxId = "XAXX010101000",
            TotalDistanceKm = 210.00m,
            TotalGrossWeightKg = 14200.00m,
            SubtotalAmount = 0.00m,
            TaxIvaAmount = 0.00m,
            TaxRetainedAmount = 0.00m,
            TotalAmount = 0.00m,
            StampingStatus = "BORRADOR",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-5)
        };

        doc2.Locations.Add(new CartaPorteLocation
        {
            LocationType = "ORIGEN",
            SequenceOrder = 1,
            LocationCodeIdSat = "OR000001",
            TaxIdRfc = "XAXX010101000",
            NameOrBusinessName = "Patio Central Querétaro",
            EstimatedDateTimeUtc = DateTime.UtcNow.AddHours(-5),
            DistanceTraveledKm = 0,
            Street = "Parque Industrial Benito Juárez",
            ExteriorNumber = "12",
            ColonyName = "Industrial",
            MunicipalityName = "Querétaro",
            StateCode = "QUE",
            CountryCode = "MEX",
            PostalCode = "76120"
        });

        doc2.Locations.Add(new CartaPorteLocation
        {
            LocationType = "DESTINO",
            SequenceOrder = 2,
            LocationCodeIdSat = "DE000001",
            TaxIdRfc = "XAXX010101000",
            NameOrBusinessName = "CEDIS San Luis Potosí",
            EstimatedDateTimeUtc = DateTime.UtcNow.AddHours(2),
            DistanceTraveledKm = 210.00m,
            Street = "Eje 120",
            ExteriorNumber = "305",
            ColonyName = "Zona Industrial",
            MunicipalityName = "San Luis Potosí",
            StateCode = "SLP",
            CountryCode = "MEX",
            PostalCode = "78395"
        });

        doc2.Merchandises.Add(new CartaPorteMerchandise
        {
            SatProductCode = "24102100",
            Description = "Piezas y Componentes para Mantenimiento de Remolques",
            Quantity = 120.00m,
            SatUnitCode = "H87",
            WeightInKg = 14200.00m,
            DeclaredValueAmount = 380000.00m,
            CurrencyCode = "MXN",
            IsHazardousMaterial = false
        });

        doc2.FederalTransport = new CartaPorteFederalTransport
        {
            SctPermitType = "TPAF01",
            SctPermitNumber = "SCT-MEX-884920",
            VehicleConfigurationSat = "T3S2",
            LicensePlates = "45-BC-9D",
            ModelYear = 2023,
            GrossVehicleWeightTons = 28.00m,
            Trailer1SubtypeSat = "CTR001",
            Trailer1Plates = "77-TR-4X"
        };

        _context.CfdiCartaPorteDocuments.AddRange(doc1, doc2);
        await _context.SaveChangesAsync(ct);
    }
}
