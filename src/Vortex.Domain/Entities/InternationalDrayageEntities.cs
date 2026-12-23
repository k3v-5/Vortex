using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class DrayageTransferTrip : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string TransferType { get; set; } = "EXPORTACION"; 
    public string Requestor { get; set; } = string.Empty; 
    public DateTime TransferDateUtc { get; set; }
    public string CargoType { get; set; } = "CARGADA"; 

    public int? TrailerId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string TrailerLine { get; set; } = string.Empty; 
    public int? TractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public bool IsCompanyOwnedUnit { get; set; } = true; 

    public int? DrayageCarrierSupplierId { get; set; }
    public string? DrayageCarrierSupplierName { get; set; }

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? ServiceOrderId { get; set; } 

    public int? OriginFacilityId { get; set; }
    public string OriginFacilityName { get; set; } = string.Empty;
    public int? DestinationFacilityId { get; set; }
    public string DestinationFacilityName { get; set; } = string.Empty;

    public int? CustomsBrokerId { get; set; }
    public string CustomsBrokerName { get; set; } = string.Empty;
    public string CustomsBrokerPatent { get; set; } = string.Empty; 
    public string CustomsPort { get; set; } = "240 - NUEVO LAREDO"; 
    public string InternationalBridgeName { get; set; } = "WORLD_TRADE_BRIDGE"; 

    public decimal RateAmount { get; set; }
    public string Currency { get; set; } = "USD"; 
    public decimal ExchangeRate { get; set; } = 18.50m;
    public decimal CrossBorderBridgeTollAmountUsd { get; set; }

    public string TripStatus { get; set; } = "PENDIENTE"; 
    public bool IsFalseFreight { get; set; } 
    public string? FalseFreightReason { get; set; }
    public DateTime? FalseFreightRecordedAtUtc { get; set; }

    public string? DodaBarcodeSat { get; set; } 
    public string? CbpAceManifestNumber { get; set; } 
    public string? InBondNumber { get; set; } 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<CrossBorderRouteLeg> RouteLegs { get; set; } = new List<CrossBorderRouteLeg>();
    public virtual ICollection<InterchangeContractTir> Interchanges { get; set; } = new List<InterchangeContractTir>();
    public virtual ICollection<CustomsPedimentoRegistration> Pedimentos { get; set; } = new List<CustomsPedimentoRegistration>();
    public virtual ICollection<CrossBorderBridgeTollRecord> BridgeTolls { get; set; } = new List<CrossBorderBridgeTollRecord>();
    public virtual ICollection<InternationalFreightInvoice> Invoices { get; set; } = new List<InternationalFreightInvoice>();
}

public class CrossBorderRouteLeg : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int DrayageTransferTripId { get; set; }
    public int LegSequenceNumber { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public decimal DistanceMilesOrKm { get; set; }
    public bool IsInternationalCrossingLeg { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public DateTime? ActualDepartureUtc { get; set; }
    public DateTime? ActualArrivalUtc { get; set; }
    public string LegStatus { get; set; } = "PENDIENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DrayageTransferTrip? DrayageTransferTrip { get; set; }
}

public class InterchangeContractTir : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ContractFolio { get; set; } = string.Empty; 
    public int? DrayageTransferTripId { get; set; }
    public string InterchangeType { get; set; } = "RECEPCION"; 
    public string BoxOwnerName { get; set; } = string.Empty; 
    public int? TrailerId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string BoxType { get; set; } = "SECA_53"; 
    public int? TractorId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public int? DriverId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;

    public DateTime InterchangeDateTimeUtc { get; set; }
    public string InterchangeYardLocation { get; set; } = string.Empty; 

    public string CtpatSecuritySealNumber1 { get; set; } = string.Empty;
    public string? CtpatSecuritySealNumber2 { get; set; }

    public string PhysicalConditionAssessment { get; set; } = "BUENO"; 
    public bool HasDamagesReported { get; set; }
    public string DamagesDescription { get; set; } = string.Empty;
    public decimal DamagesEstimatedRepairCostUsd { get; set; }
    public string TiresWearCondition { get; set; } = "GOOD"; 

    public int FreeDaysAllowed { get; set; } = 3;
    public decimal DailyDemurrageChargeUsd { get; set; } = 35.00m;
    public int DemurrageDaysIncurred { get; set; }
    public decimal DemurrageTotalChargedUsd { get; set; }

    public string InspectorFullName { get; set; } = string.Empty;
    public string ReceiverSignatureName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DrayageTransferTrip? DrayageTransferTrip { get; set; }
}

public class CustomsPedimentoRegistration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? DrayageTransferTripId { get; set; }
    public string PedimentoNumber { get; set; } = string.Empty; 
    public string CustomsKey { get; set; } = "A1"; 
    public string CustomsPortCode { get; set; } = "240"; 
    public string CustomsBrokerPatent { get; set; } = "3450";
    public string CommercialInvoiceNumber { get; set; } = string.Empty; 
    public decimal CommercialValueUsd { get; set; }
    public decimal CommercialValueMxn { get; set; }
    public decimal ExchangeRate { get; set; } = 18.50m;
    public string ImporterExporterRfcOrTaxId { get; set; } = string.Empty;
    public string ImporterExporterName { get; set; } = string.Empty;
    public string TariffFractionCode { get; set; } = string.Empty; 
    public decimal TotalGrossWeightKg { get; set; }
    public bool DodaGenerated { get; set; }
    public string ValidationStatus { get; set; } = "VALIDADO_SAT"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DrayageTransferTrip? DrayageTransferTrip { get; set; }
}

public class CrossBorderBridgeTollRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int? DrayageTransferTripId { get; set; }
    public string TollFolio { get; set; } = string.Empty; 
    public string BridgeName { get; set; } = "WORLD_TRADE_BRIDGE"; 
    public string CrossingDirection { get; set; } = "NORTHBOUND_MEX_TO_USA"; 
    public DateTime CrossingDateTimeUtc { get; set; }
    public string TransponderTagNumber { get; set; } = string.Empty; 
    public int AxlesCount { get; set; } = 5; 
    public decimal TollCostUsd { get; set; }
    public decimal TollCostMxn { get; set; }
    public string PaymentMethod { get; set; } = "TAG_PREPAGO"; 
    public string TicketReceiptNumber { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DrayageTransferTrip? DrayageTransferTrip { get; set; }
}

public class InternationalFreightInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty; 
    public int? DrayageTransferTripId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfcOrTaxId { get; set; } = string.Empty;
    public string Currency { get; set; } = "USD"; 
    public decimal ExchangeRate { get; set; } = 18.50m;
    public decimal SubtotalUsd { get; set; }
    public decimal SubtotalMxn { get; set; }
    public decimal VatRatePercent { get; set; } 
    public decimal VatAmount { get; set; }
    public decimal VatWithholdingRatePercent { get; set; } 
    public decimal VatWithholdingAmount { get; set; }
    public decimal TotalUsd { get; set; }
    public decimal TotalMxn { get; set; }

    public string CfdiVersion { get; set; } = "4.0";
    public string CartaPorteVersion { get; set; } = "3.1";
    public string ComercioExteriorVersion { get; set; } = "2.0";
    public string FiscalStampUuid { get; set; } = string.Empty;
    public DateTime? FiscalStampDateTimeUtc { get; set; }
    public string PaymentStatus { get; set; } = "PENDIENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual DrayageTransferTrip? DrayageTransferTrip { get; set; }
}
