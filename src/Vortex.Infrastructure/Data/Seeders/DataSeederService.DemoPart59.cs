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
    private async Task SeedDemoPart59Async(CancellationToken cancellationToken)
    {
if (!await _context.CartaPorteComprobantes.AnyAsync(cancellationToken))
        {
            var cp31_1 = new CartaPorte31Comprobante
            {
                CompanyId = 1,
                Folio = "CP-2026-00001",
                Serie = "CP",
                Version = "3.1",
                IdCCP = Guid.Parse("12345678-1234-1234-1234-123456789012"),
                TipoComprobante = "I",
                AssignmentOrderId = 101,
                AssignmentOrderFolio = "OA-2026-00101",
                CustomerId = 101,
                CustomerRfc = "GMA920814V42",
                CustomerLegalName = "GRUPO MODELO S. DE R.L. DE C.V.",
                OriginLocationCode = "LOC-MTY-01",
                OriginLocationName = "Planta Cervecería Monterrey NL",
                DestinationLocationCode = "LOC-GDL-02",
                DestinationLocationName = "CEDIS Central Guadalajara JAL",
                TotalDistanceKm = 785.5m,
                TotalWeightKg = 24500.0m,
                TotalGrossVehicleWeightKg = 41500.0m,
                IsInternationalTransport = false,
                HasReverseLogistics = false,
                TractorUnitId = 1,
                TractorUnitCode = "TR-101",
                TractorLicensePlate = "88-AA-1A",
                SctPermitNumber = "SCT-TPAF-001928",
                SctPermitType = "TPAF01",
                VehicleConfigurationSat = "T3S2",
                Trailer1Id = 1,
                Trailer1Code = "REM-501",
                Trailer1LicensePlate = "99-TY-2B",
                Trailer1SubtypeSat = "CTR001",
                DriverEmployeeId = 1,
                DriverFullName = "Juan Manuel Pérez Delgado",
                DriverRfc = "PEDJ820512AB3",
                DriverFederalLicense = "FED-8829104",
                CivilLiabilityInsurer = "Quálitas Compañía de Seguros S.A. de C.V.",
                CivilLiabilityPolicyNumber = "POL-RC-99201",
                CargoInsurer = "Chubb Seguros México",
                CargoPolicyNumber = "POL-CRG-44012",
                Subtotal = 38500.0m,
                VatPercentage = 16.0m,
                VatAmount = 6160.0m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 1540.0m,
                TotalAmount = 43120.0m,
                Currency = "MXN",
                Status = CartaPorte31Status.TimbradoSat,
                PacUuid = "A1B2C3D4-E5F6-7A8B-9C0D-1E2F3A4B5C6D",
                PacCertificateNumber = "30001000000500003416",
                PacStampedAtUtc = DateTime.UtcNow.AddDays(-3),
                SatDigitalSeal = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855",
                QrCodeData = "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=A1B2C3D4-E5F6-7A8B-9C0D-1E2F3A4B5C6D",
                StampingAttempts = 1,
                Notes = "Viaje FTL directo con operador de base Monterrey",
                CreatedBy = "DATA_SEEDER"
            };

            cp31_1.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.Origen,
                SequenceNumber = 1,
                LocationIdSat = "OR000001",
                LocationName = "Planta Cervecería Monterrey NL",
                RfcRemitenteDestinatario = "GMA920814V42",
                NombreRemitenteDestinatario = "GRUPO MODELO S. DE R.L. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddDays(-3),
                PostalCode = "64000",
                State = "NLE",
                City = "Monterrey",
                StreetAddress = "Av. Alfonso Reyes 2202, Bella Vista",
                DistanceKmFromPrevious = 0,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_1.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.DestinoFinal,
                SequenceNumber = 2,
                LocationIdSat = "DE000001",
                LocationName = "CEDIS Central Guadalajara JAL",
                RfcRemitenteDestinatario = "GMA920814V42",
                NombreRemitenteDestinatario = "GRUPO MODELO S. DE R.L. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddDays(-2),
                PostalCode = "44100",
                State = "JAL",
                City = "Guadalajara",
                StreetAddress = "Calzada González Gallo 1800, Atlas",
                DistanceKmFromPrevious = 785.5m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_1.HighwayStretches.Add(new CartaPorteHighwayStretch
            {
                StretchOrder = 1,
                OriginLocationName = "Monterrey NL",
                DestinationLocationName = "Saltillo COAH",
                DistanceKm = 85.0m,
                IsFederalJurisdiction = true,
                HighwayCode = "MEX-040D",
                EstimatedTravelTimeMinutes = 75,
                HasTollBooths = true,
                TollsCount = 1,
                ExpectedTollCostMxn = 120.0m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_1.HighwayStretches.Add(new CartaPorteHighwayStretch
            {
                StretchOrder = 2,
                OriginLocationName = "Saltillo COAH",
                DestinationLocationName = "Guadalajara JAL",
                DistanceKm = 700.5m,
                IsFederalJurisdiction = true,
                HighwayCode = "MEX-054D",
                EstimatedTravelTimeMinutes = 540,
                HasTollBooths = true,
                TollsCount = 4,
                ExpectedTollCostMxn = 680.0m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_1.Goods.Add(new CartaPorteGoodItem
            {
                SatProductServiceCode = "50202200",
                Description = "Bebidas alcohólicas fermentadas - Cerveza en botella",
                Quantity = 1200,
                SatUnitCode = "H87",
                UnitOfMeasure = "Pieza",
                WeightKg = 24500.0m,
                VolumeM3 = 55.0m,
                PackagingTypeSat = "PX",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 750000.0m,
                OriginLocationIdSat = "OR000001",
                DestinationLocationIdSat = "DE000001",
                CreatedBy = "DATA_SEEDER"
            });
            _context.CartaPorteComprobantes.Add(cp31_1);
        }
    }
}
