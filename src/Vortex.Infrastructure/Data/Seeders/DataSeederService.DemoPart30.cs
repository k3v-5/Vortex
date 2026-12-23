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
    private async Task SeedDemoPart30Async(CancellationToken cancellationToken)
    {

        var trip1 = new DrayageTransferTrip
        {
            Id = 1,
            CompanyId = 1,
            Folio = "TRF-2026-0001",
            TransferType = "EXPORTACION",
            Requestor = "LOGISTICA TERNIUM",
            TransferDateUtc = DateTime.UtcNow.AddHours(-4),
            CargoType = "CARGADA",
            TrailerId = 1,
            TrailerEconomicNumber = "R-5301",
            TrailerLine = "SWIFT",
            TractorId = 1,
            TractorEconomicNumber = "T-101",
            DriverId = 1,
            DriverFullName = "JUAN PEREZ GONZALEZ",
            IsCompanyOwnedUnit = true,
            CustomerId = 1,
            CustomerName = "TERNIUM MEXICO SA DE CV",
            ServiceOrderId = 1,
            OriginFacilityId = 1,
            OriginFacilityName = "Patio Nuevo Laredo Tamps",
            DestinationFacilityId = 2,
            DestinationFacilityName = "Terminal Laredo Texas",
            CustomsBrokerId = 1,
            CustomsBrokerName = "Agencia Aduanal González & Asociados SC",
            CustomsBrokerPatent = "3450",
            CustomsPort = "240 - NUEVO LAREDO",
            InternationalBridgeName = "WORLD_TRADE_BRIDGE",
            RateAmount = 220.00m,
            Currency = "USD",
            ExchangeRate = 18.50m,
            CrossBorderBridgeTollAmountUsd = 28.50m,
            TripStatus = "CRUCE_EXITOSO",
            DodaBarcodeSat = "DODA-SAT-240-2026-99381",
            CbpAceManifestNumber = "ACE-TRF-2026-881920",
            InBondNumber = "IT-99281920",
            Notes = "Cruce de exportación de perfiles de acero concluido sin contratiempos.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-5),
            CreatedBy = "SISTEMAS"
        };

        var trip2 = new DrayageTransferTrip
        {
            Id = 2,
            CompanyId = 2,
            Folio = "TRF-2026-0002",
            TransferType = "IMPORTACION",
            Requestor = "CARRIER FAST LANE",
            TransferDateUtc = DateTime.UtcNow.AddHours(-2),
            CargoType = "CARGADA",
            TrailerId = 2,
            TrailerEconomicNumber = "R-5302",
            TrailerLine = "JB HUNT",
            TractorId = 2,
            TractorEconomicNumber = "T-202",
            DriverId = 2,
            DriverFullName = "ROBERTO DIAZ SOTO",
            IsCompanyOwnedUnit = true,
            CustomerId = 2,
            CustomerName = "GENERAL MOTORS DE MEXICO S DE RL",
            ServiceOrderId = 2,
            OriginFacilityId = 2,
            OriginFacilityName = "Terminal Laredo Texas",
            DestinationFacilityId = 1,
            DestinationFacilityName = "Patio Colombia NL",
            CustomsBrokerId = 2,
            CustomsBrokerName = "Grupo Aduanal Transfronterizo SC",
            CustomsBrokerPatent = "3820",
            CustomsPort = "800 - COLOMBIA NL",
            InternationalBridgeName = "COLOMBIA_SOLIDARIDAD",
            RateAmount = 280.00m,
            Currency = "USD",
            ExchangeRate = 18.50m,
            CrossBorderBridgeTollAmountUsd = 30.00m,
            TripStatus = "EN_MODULO_ADUANAL",
            DodaBarcodeSat = "DODA-SAT-800-2026-11492",
            CbpAceManifestNumber = "ACE-TRF-2026-773910",
            InBondNumber = "TE-44910294",
            Notes = "Cruce expedito carril FAST Lane Seguridad.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-3),
            CreatedBy = "SISTEMAS"
        };

        var leg1 = new CrossBorderRouteLeg
        {
            Id = 1,
            CompanyId = 1,
            DrayageTransferTripId = 1,
            LegSequenceNumber = 1,
            OriginLocationName = "Patio Nuevo Laredo Tamps",
            DestinationLocationName = "World Trade Bridge Módulo Aduanal",
            DistanceMilesOrKm = 8.5m,
            IsInternationalCrossingLeg = true,
            EstimatedDurationMinutes = 45,
            ActualDepartureUtc = DateTime.UtcNow.AddHours(-4),
            ActualArrivalUtc = DateTime.UtcNow.AddHours(-3),
            LegStatus = "COMPLETADO",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-5),
            CreatedBy = "SISTEMAS"
        };

        var tir1 = new InterchangeContractTir
        {
            Id = 1,
            CompanyId = 1,
            ContractFolio = "TIR-2026-0001",
            DrayageTransferTripId = 1,
            InterchangeType = "RECEPCION",
            BoxOwnerName = "SWIFT",
            TrailerId = 1,
            TrailerEconomicNumber = "R-5301",
            BoxType = "SECA_53",
            TractorId = 1,
            TractorEconomicNumber = "T-101",
            DriverId = 1,
            DriverFullName = "JUAN PEREZ GONZALEZ",
            InterchangeDateTimeUtc = DateTime.UtcNow.AddHours(-4),
            InterchangeYardLocation = "Patio Nuevo Laredo Tamps",
            CtpatSecuritySealNumber1 = "ISO17712-SWIFT-991823",
            PhysicalConditionAssessment = "BUENO",
            HasDamagesReported = false,
            DamagesDescription = "Sin novedades ni deformaciones estructurales.",
            TiresWearCondition = "GOOD",
            FreeDaysAllowed = 3,
            DailyDemurrageChargeUsd = 35.00m,
            DemurrageDaysIncurred = 0,
            DemurrageTotalChargedUsd = 0m,
            InspectorFullName = "INSP. HECTOR MARTINEZ",
            ReceiverSignatureName = "JUAN PEREZ GONZALEZ",
            Notes = "Inspección TIR satisfactoria y sellos verificados.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-5),
            CreatedBy = "SISTEMAS"
        };

        var ped1 = new CustomsPedimentoRegistration
        {
            Id = 1,
            CompanyId = 1,
            DrayageTransferTripId = 1,
            PedimentoNumber = "26 24 3450 6001234",
            CustomsKey = "A1",
            CustomsPortCode = "240",
            CustomsBrokerPatent = "3450",
            CommercialInvoiceNumber = "INV-EXP-2026-881",
            CommercialValueUsd = 125000.00m,
            CommercialValueMxn = 2312500.00m,
            ExchangeRate = 18.50m,
            ImporterExporterRfcOrTaxId = "TME901201AAA",
            ImporterExporterName = "TERNIUM MEXICO SA DE CV",
            TariffFractionCode = "7208.38.01",
            TotalGrossWeightKg = 24500.00m,
            DodaGenerated = true,
            ValidationStatus = "VALIDADO_SAT",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-5),
            CreatedBy = "SISTEMAS"
        };

        var toll1 = new CrossBorderBridgeTollRecord
        {
            Id = 1,
            CompanyId = 1,
            DrayageTransferTripId = 1,
            TollFolio = "TOLL-2026-0001",
            BridgeName = "WORLD_TRADE_BRIDGE",
            CrossingDirection = "NORTHBOUND_MEX_TO_USA",
            CrossingDateTimeUtc = DateTime.UtcNow.AddHours(-3),
            TransponderTagNumber = "TAG-AVI-994821",
            AxlesCount = 5,
            TollCostUsd = 28.50m,
            TollCostMxn = 527.25m,
            PaymentMethod = "TAG_PREPAGO",
            TicketReceiptNumber = "WTB-2026-199283",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-3),
            CreatedBy = "SISTEMAS"
        };

        var intlInv1 = new InternationalFreightInvoice
        {
            Id = 1,
            CompanyId = 1,
            InvoiceFolio = "FINT-2026-0001",
            DrayageTransferTripId = 1,
            CustomerId = 1,
            CustomerName = "TERNIUM MEXICO SA DE CV",
            CustomerRfcOrTaxId = "TME901201AAA",
            Currency = "USD",
            ExchangeRate = 18.50m,
            SubtotalUsd = 220.00m,
            SubtotalMxn = 4070.00m,
            VatRatePercent = 0.00m,
            VatAmount = 0.00m,
            VatWithholdingRatePercent = 0.00m,
            VatWithholdingAmount = 0.00m,
            TotalUsd = 220.00m,
            TotalMxn = 4070.00m,
            CfdiVersion = "4.0",
            CartaPorteVersion = "3.1",
            ComercioExteriorVersion = "2.0",
            FiscalStampUuid = Guid.NewGuid().ToString().ToUpperInvariant(),
            FiscalStampDateTimeUtc = DateTime.UtcNow.AddHours(-2),
            PaymentStatus = "PAGADA",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-2),
            CreatedBy = "SISTEMAS"
        };

        _context.DrayageTransferTrips.AddRange(trip1, trip2);
        _context.CrossBorderRouteLegs.Add(leg1);
        _context.InterchangeContractTirs.Add(tir1);
        _context.CustomsPedimentoRegistrations.Add(ped1);
        _context.CrossBorderBridgeTollRecords.Add(toll1);
        _context.InternationalFreightInvoices.Add(intlInv1);
    }
}
