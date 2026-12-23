using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class CustomerShippingOrder
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? CommercialAgreementId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;

    public int? OriginLocationId { get; set; }
    public string OriginLocationName { get; set; } = string.Empty;
    public int? DestinationLocationId { get; set; }
    public string DestinationLocationName { get; set; } = string.Empty;
    public int? RouteId { get; set; }
    public string RouteDescription { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime ScheduledLoadingDate { get; set; }
    public DateTime ScheduledDeliveryDate { get; set; }
    public DateTime? ActualLoadingDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }

    public decimal TotalWeightKg { get; set; }
    public decimal TotalVolumeM3 { get; set; }
    public decimal TotalDeclaredValue { get; set; }
    public string Currency { get; set; } = "MXN";
    public string CargoClassification { get; set; } = "General"; 
    public bool IsFullLoad { get; set; } = true;
    public int PalletCount { get; set; }
    public int BoxCount { get; set; }

    public string BookingReference { get; set; } = string.Empty;
    public string ContainerNumber { get; set; } = string.Empty;
    public string SealNumbers { get; set; } = string.Empty;
    public string ClientInternalFolio { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string SpecialTransportConditions { get; set; } = string.Empty;

    public string Status { get; set; } = "PendingAssignment"; 
    public bool IsBillable { get; set; } = true;
    public bool IsBilled { get; set; }
    public string? InvoiceSeriesFolio { get; set; }
    public decimal FreightRateAmount { get; set; }
    public decimal ManeuversAmount { get; set; }
    public decimal OtherChargesAmount { get; set; }
    public decimal FreightRateUsd { get; set; }
    public decimal ManeuversUsd { get; set; }
    public decimal OtherChargesUsd { get; set; }
    public decimal TaxRateVat { get; set; } = 0.16m;
    public decimal RetentionRateVat { get; set; } = 0.04m;

    public bool RequiresUsaCommercialInvoice { get; set; }
    public string? UsaCommercialInvoiceFolio { get; set; }
    public DateTime? UsaCommercialInvoiceDate { get; set; }

    public bool IsExternalEdi { get; set; }
    public string? EdiTransactionType { get; set; } 
    public string? ExternalPartnerEdiId { get; set; }
    public string? ExternalSystemFolio { get; set; }

    public bool IsHeavyMachinery { get; set; }

    public string? DispatchDigitalSealSha256 { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<ShippingOrderCargoItem> CargoItems { get; set; } = new List<ShippingOrderCargoItem>();
    public virtual ICollection<ShippingOrderVehicleAssignment> VehicleAssignments { get; set; } = new List<ShippingOrderVehicleAssignment>();
    public virtual ICollection<ShippingOrderDocumentAttachment> DocumentAttachments { get; set; } = new List<ShippingOrderDocumentAttachment>();
    public virtual ICollection<ShippingOrderEdiIntegration> EdiTransactions { get; set; } = new List<ShippingOrderEdiIntegration>();
    public virtual ShippingOrderMachinerySpec? MachinerySpec { get; set; }
}

public class ShippingOrderCargoItem
{
    public int Id { get; set; }
    public int ShippingOrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = "KGM";
    public decimal WeightKg { get; set; }
    public decimal DeclaredValue { get; set; }

    public string SatProductServiceCode { get; set; } = "78101802"; 
    public string SatPackagingCode { get; set; } = "4A"; 
    public string SatUnitCode { get; set; } = "KGM";
    public string PackagingDescription { get; set; } = string.Empty;

    public bool IsHazardousMaterial { get; set; }
    public string? HazardousMaterialCode { get; set; }
    public string? PackagingMaterialDescription { get; set; }

    public string? TariffFraction { get; set; } 
    public string? CustomsPedimento { get; set; }
    public string? ForeignTradeUuid { get; set; }
    public string? TrackingGuideNumber { get; set; }

    public bool IsCofeprisRegulated { get; set; }
    public string? CofeprisSector { get; set; }
    public string? ActiveIngredientName { get; set; }
    public string? ChemicalName { get; set; }
    public string? GenericProductName { get; set; }
    public string? DistinctiveBrandName { get; set; }
    public string? ManufacturerName { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? DrugBatchNumber { get; set; }
    public string? PharmaceuticalForm { get; set; }
    public string? SanitaryRegistrationNumber { get; set; }
    public string? ImportPermitNumber { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerShippingOrder? ShippingOrder { get; set; }
}

public class ShippingOrderVehicleAssignment
{
    public int Id { get; set; }
    public int ShippingOrderId { get; set; }

    public int? AssignmentOrderId { get; set; } 
    public string AssignmentFolio { get; set; } = string.Empty;

    public int? TractorUnitId { get; set; }
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TractorPlateNumber { get; set; } = string.Empty;
    public bool TractorHasActiveGps { get; set; }
    public bool TractorIsCtpatCertified { get; set; }

    public int? TrailerUnitId { get; set; }
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string TrailerPlateNumber { get; set; } = string.Empty;
    public string TrailerType { get; set; } = "Caja Seca"; 
    public bool TrailerIsCtpatCertified { get; set; }

    public int? SecondaryTrailerUnitId { get; set; }
    public string SecondaryTrailerEconomicNumber { get; set; } = string.Empty;
    public int? DollyUnitId { get; set; }
    public string DollyEconomicNumber { get; set; } = string.Empty;

    public int? DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public bool DriverIsCtpatCertified { get; set; }

    public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
    public string AssignedBy { get; set; } = "SYSTEM";
    public string Status { get; set; } = "Assigned"; 
    public string? ReleaseNotes { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerShippingOrder? ShippingOrder { get; set; }
}

public class ShippingOrderEdiIntegration
{
    public int Id { get; set; }
    public int ShippingOrderId { get; set; }
    public string TransactionSetId { get; set; } = "204"; 
    public string Direction { get; set; } = "Inbound"; 
    public string PartnerCode { get; set; } = string.Empty;
    public string ControlNumber { get; set; } = string.Empty;
    public DateTime TransmissionTimestampUtc { get; set; } = DateTime.UtcNow;
    public string RawEdiPayload { get; set; } = string.Empty;
    public string Status { get; set; } = "Processed"; 
    public string? AcknowledgementCode { get; set; } 
    public string? ErrorMessage { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerShippingOrder? ShippingOrder { get; set; }
}

public class ShippingOrderDocumentAttachment
{
    public int Id { get; set; }
    public int ShippingOrderId { get; set; }
    public string DocumentCategory { get; set; } = "General"; 
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StoragePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public string? DigitalSignatureSha256 { get; set; }
    public string? Description { get; set; }

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerShippingOrder? ShippingOrder { get; set; }
}

public class ShippingOrderMachinerySpec
{
    public int Id { get; set; }
    public int ShippingOrderId { get; set; }
    public string MachineryType { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public decimal OperatingWeightTons { get; set; }
    public decimal LengthMeters { get; set; }
    public decimal WidthMeters { get; set; }
    public decimal HeightMeters { get; set; }
    public bool RequiresOverweightPermit { get; set; }
    public string? OverweightPermitFolio { get; set; }
    public bool RequiresEscortVehicle { get; set; }
    public string? EscortFolio { get; set; }
    public string SpecialTiedownRequirements { get; set; } = string.Empty;

    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CustomerShippingOrder? ShippingOrder { get; set; }
}
