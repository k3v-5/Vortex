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
    private async Task SeedDemoPart60Async(CancellationToken cancellationToken)
    {
        if (_context.CartaPorteComprobantes.Local.Count >= 1 || !await _context.CartaPorteComprobantes.AnyAsync(cancellationToken))
        {
            var cp31_2 = new CartaPorte31Comprobante
            {
                CompanyId = 2,
                Folio = "CP-2026-00002",
                Serie = "CP",
                Version = "3.1",
                IdCCP = Guid.Parse("87654321-4321-4321-4321-210987654321"),
                TipoComprobante = "I",
                AssignmentOrderId = 202,
                AssignmentOrderFolio = "OA-2026-00202",
                CustomerId = 201,
                CustomerRfc = "PET9201018R2",
                CustomerLegalName = "PETROQUIMICA INTERNACIONAL S.A. DE C.V.",
                OriginLocationCode = "LOC-RAM-01",
                OriginLocationName = "Planta Ramos Arizpe COAH",
                DestinationLocationCode = "LOC-LAR-03",
                DestinationLocationName = "Terminal Fronteriza Laredo TX",
                TotalDistanceKm = 340.0m,
                TotalWeightKg = 46000.0m,
                TotalGrossVehicleWeightKg = 68500.0m,
                IsInternationalTransport = true,
                CustomsRegimeSat = "EXP",
                HasReverseLogistics = false,
                TractorUnitId = 2,
                TractorUnitCode = "TR-202",
                TractorLicensePlate = "12-BB-3B",
                SctPermitNumber = "SCT-HAZMAT-09921",
                SctPermitType = "TPAF01",
                VehicleConfigurationSat = "T3S2R4",
                Trailer1Id = 2,
                Trailer1Code = "PIP-801",
                Trailer1LicensePlate = "44-CC-1C",
                Trailer1SubtypeSat = "CTR002",
                Trailer2Id = 3,
                Trailer2Code = "PIP-802",
                Trailer2LicensePlate = "55-DD-2D",
                Trailer2SubtypeSat = "CTR002",
                DriverEmployeeId = 2,
                DriverFullName = "Armando Vega Villalobos",
                DriverRfc = "VEVA750910XX1",
                DriverFederalLicense = "FAST-USA-9921",
                CivilLiabilityInsurer = "AXA Seguros S.A. de C.V.",
                CivilLiabilityPolicyNumber = "POL-AXA-88201",
                EnvironmentalInsurer = "Grupo Nacional Provincial S.A.B.",
                EnvironmentalPolicyNumber = "POL-ECO-HAZMAT-101",
                CargoInsurer = "Zurich Santander Seguros México",
                CargoPolicyNumber = "POL-ZUR-HAZMAT-502",
                Subtotal = 54000.0m,
                VatPercentage = 16.0m,
                VatAmount = 8640.0m,
                VatRetentionPercentage = 4.0m,
                VatRetentionAmount = 2160.0m,
                TotalAmount = 60480.0m,
                Currency = "MXN",
                Status = CartaPorte31Status.TimbradoSat,
                PacUuid = "B2C3D4E5-F6A7-8B9C-0D1E-2F3A4B5C6D7E",
                PacCertificateNumber = "30001000000500003416",
                PacStampedAtUtc = DateTime.UtcNow.AddDays(-1),
                SatDigitalSeal = "9f8e7d6c5b4a3f2e1d0c9b8a7f6e5d4c3b2a1f0e9d8c7b6a5f4e3d2c1b0a9f8e",
                QrCodeData = "https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id=B2C3D4E5-F6A7-8B9C-0D1E-2F3A4B5C6D7E",
                StampingAttempts = 1,
                Notes = "Transporte de Hidrocarburos HazMat doble articulado certificado Seguridad",
                CreatedBy = "DATA_SEEDER"
            };

            cp31_2.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.Origen,
                SequenceNumber = 1,
                LocationIdSat = "OR000001",
                LocationName = "Planta Ramos Arizpe COAH",
                RfcRemitenteDestinatario = "PET9201018R2",
                NombreRemitenteDestinatario = "PETROQUIMICA INTERNACIONAL S.A. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddDays(-1),
                PostalCode = "25900",
                State = "COA",
                City = "Ramos Arizpe",
                StreetAddress = "Parque Industrial PIDECO Km 12.5",
                DistanceKmFromPrevious = 0,
                Latitude = 25.5412m,
                Longitude = -100.9521m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_2.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.DestinoIntermedio,
                SequenceNumber = 2,
                LocationIdSat = "DE000001",
                LocationName = "Garita Aduanal Colombia NL",
                RfcRemitenteDestinatario = "PET9201018R2",
                NombreRemitenteDestinatario = "PETROQUIMICA INTERNACIONAL S.A. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddHours(-18),
                PostalCode = "65000",
                State = "NLE",
                City = "Anáhuac",
                StreetAddress = "Puente Solidaridad Colombia",
                DistanceKmFromPrevious = 290.0m,
                Latitude = 27.7012m,
                Longitude = -99.7541m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_2.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.DestinoFinal,
                SequenceNumber = 3,
                LocationIdSat = "DE000002",
                LocationName = "Terminal Fronteriza Laredo TX",
                RfcRemitenteDestinatario = "PET9201018R2",
                NombreRemitenteDestinatario = "PETROQUIMICA INTERNACIONAL S.A. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddHours(-12),
                PostalCode = "78045",
                State = "TX",
                City = "Laredo",
                StreetAddress = "Mines Road 8800, Laredo TX",
                DistanceKmFromPrevious = 50.0m,
                Latitude = 27.5812m,
                Longitude = -99.5211m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_2.HighwayStretches.Add(new CartaPorteHighwayStretch
            {
                StretchOrder = 1,
                OriginLocationName = "Ramos Arizpe COAH",
                DestinationLocationName = "Puente Colombia NL",
                DistanceKm = 290.0m,
                IsFederalJurisdiction = true,
                HighwayCode = "MEX-057D",
                EstimatedTravelTimeMinutes = 240,
                IsHazardousMaterialRoute = true,
                IsCriticalSecurityRoute = true,
                HasTollBooths = true,
                TollsCount = 2,
                ExpectedTollCostMxn = 450.0m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_2.HighwayStretches.Add(new CartaPorteHighwayStretch
            {
                StretchOrder = 2,
                OriginLocationName = "Puente Colombia NL",
                DestinationLocationName = "Laredo TX",
                DistanceKm = 50.0m,
                IsFederalJurisdiction = true,
                HighwayCode = "CROSS-BORDER-SOLIDARIDAD",
                EstimatedTravelTimeMinutes = 60,
                IsHazardousMaterialRoute = true,
                IsCriticalSecurityRoute = true,
                HasTollBooths = true,
                TollsCount = 1,
                ExpectedTollCostMxn = 280.0m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_2.Goods.Add(new CartaPorteGoodItem
            {
                SatProductServiceCode = "15101506",
                Description = "Gasolina regular sin plomo",
                Quantity = 62000,
                SatUnitCode = "LTR",
                UnitOfMeasure = "Litro",
                WeightKg = 46000.0m,
                VolumeM3 = 62.0m,
                PackagingTypeSat = "CTR002",
                IsHazardousMaterial = true,
                HazMatCode = "UN1203",
                HazMatPackagingGroup = "II",
                EstimatedValueMxn = 1250000.0m,
                CustomsPedimentoNumber = "26 24 3991 6001201",
                SectorCofepris = "SectorHidrocarburos",
                OriginLocationIdSat = "OR000001",
                DestinationLocationIdSat = "DE000002",
                CreatedBy = "DATA_SEEDER"
            });

            var cp31_3 = new CartaPorte31Comprobante
            {
                CompanyId = 1,
                Folio = "CP-2026-00003",
                Serie = "CP",
                Version = "3.1",
                IdCCP = Guid.NewGuid(),
                TipoComprobante = "T", 
                AssignmentOrderId = 103,
                AssignmentOrderFolio = "OA-2026-00103",
                CustomerId = 102,
                CustomerRfc = "STE901103NL2",
                CustomerLegalName = "SIDERURGICA Y TUBERIAS ESPECIALES S.A. DE C.V.",
                OriginLocationCode = "LOC-APO-01",
                OriginLocationName = "Planta Apodaca NL",
                DestinationLocationCode = "LOC-SIL-01",
                DestinationLocationName = "Planta Ensamble Silao GTO",
                TotalDistanceKm = 620.0m,
                TotalWeightKg = 18000.0m,
                TotalGrossVehicleWeightKg = 34000.0m,
                IsInternationalTransport = false,
                HasReverseLogistics = false,
                TractorUnitId = 3,
                TractorUnitCode = "TR-103",
                TractorLicensePlate = "33-FF-5F",
                SctPermitNumber = "SCT-TPAF-001928",
                SctPermitType = "TPAF01",
                VehicleConfigurationSat = "T3S2",
                Trailer1Id = 4,
                Trailer1Code = "PLAT-301",
                Trailer1LicensePlate = "77-GG-8G",
                Trailer1SubtypeSat = "CTR003",
                DriverEmployeeId = 3,
                DriverFullName = "Carlos Eduardo Treviño Garza",
                DriverRfc = "TEGC850410NN2",
                DriverFederalLicense = "FED-3991024",
                CivilLiabilityInsurer = "GNP Seguros",
                CivilLiabilityPolicyNumber = "POL-GNP-7721",
                Subtotal = 0m,
                VatPercentage = 0m,
                VatAmount = 0m,
                VatRetentionPercentage = 0m,
                VatRetentionAmount = 0m,
                TotalAmount = 0m,
                Currency = "MXN",
                Status = CartaPorte31Status.Borrador,
                Notes = "Traslado de producto terminado inter-plantas",
                CreatedBy = "DATA_SEEDER"
            };

            cp31_3.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.Origen,
                SequenceNumber = 1,
                LocationIdSat = "OR000001",
                LocationName = "Planta Apodaca NL",
                RfcRemitenteDestinatario = "STE901103NL2",
                NombreRemitenteDestinatario = "SIDERURGICA Y TUBERIAS ESPECIALES S.A. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddDays(1),
                PostalCode = "66600",
                State = "NLE",
                City = "Apodaca",
                StreetAddress = "Parque Industrial Huinalá Km 5",
                DistanceKmFromPrevious = 0,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_3.Locations.Add(new CartaPorteLocationDetail
            {
                LocationType = CartaPorteLocationType.DestinoFinal,
                SequenceNumber = 2,
                LocationIdSat = "DE000001",
                LocationName = "Planta Ensamble Silao GTO",
                RfcRemitenteDestinatario = "STE901103NL2",
                NombreRemitenteDestinatario = "SIDERURGICA Y TUBERIAS ESPECIALES S.A. DE C.V.",
                ScheduledDateUtc = DateTime.UtcNow.AddDays(2),
                PostalCode = "36275",
                State = "GUA",
                City = "Silao",
                StreetAddress = "Parque Fipasi Lote 12",
                DistanceKmFromPrevious = 620.0m,
                CreatedBy = "DATA_SEEDER"
            });

            cp31_3.Goods.Add(new CartaPorteGoodItem
            {
                SatProductServiceCode = "30101804",
                Description = "Tubos y perfiles huecos de acero sin soldadura",
                Quantity = 450,
                SatUnitCode = "H87",
                UnitOfMeasure = "Pieza",
                WeightKg = 18000.0m,
                VolumeM3 = 35.0m,
                PackagingTypeSat = "PX",
                IsHazardousMaterial = false,
                EstimatedValueMxn = 620000.0m,
                OriginLocationIdSat = "OR000001",
                DestinationLocationIdSat = "DE000001",
                CreatedBy = "DATA_SEEDER"
            });

            _context.CartaPorteComprobantes.AddRange(cp31_2, cp31_3);
        }
    }
}
