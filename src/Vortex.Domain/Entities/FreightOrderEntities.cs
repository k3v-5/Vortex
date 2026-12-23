using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FreightOrderStatus
{
    Borrador = 1,
    ConfirmadoPendienteAsignar = 2,
    AsignadoEnDespacho = 3,
    EnTransito = 4,
    EntregadoPendienteFacturar = 5,
    Facturado = 6,
    Cancelado = 7
}

public enum FreightCargoType
{
    GeneralSeca = 1,
    RefrigeradaPerecedera = 2,
    PeligrosaHazMat = 3,
    ContenedorMaritimo = 4,
    GranelAgricolaOIndustrial = 5,
    AutomotrizPartes = 6
}

public enum FreightOrderPackagingType
{
    TarimaPallet = 1,
    CajaCarton = 2,
    TamboBarril = 3,
    SacoBolsa = 4,
    ContenedorIbc = 5,
    AtadoFardo = 6,
    GranelSinEmbalaje = 7
}

public class CustomerFreightOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public string BookingReference { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPurchaseOrder { get; set; } = string.Empty;
    public string CommercialAgreementCode { get; set; } = string.Empty;
    public string CommercialAgreementName { get; set; } = string.Empty;
    public FreightOrderStatus Status { get; set; } = FreightOrderStatus.Borrador;
    public FreightCargoType CargoType { get; set; } = FreightCargoType.GeneralSeca;

    public DateTime OrderDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime ScheduledLoadingDateUtc { get; set; }
    public DateTime EstimatedDeliveryDateUtc { get; set; }
    public DateTime? ActualDeliveryDateUtc { get; set; }

    public string OriginLocationName { get; set; } = string.Empty;
    public string OriginAddress { get; set; } = string.Empty;
    public string DestinationLocationName { get; set; } = string.Empty;
    public string DestinationAddress { get; set; } = string.Empty;

    public decimal TotalWeightKg { get; set; }
    public int TotalPieces { get; set; }
    public decimal EstimatedKm { get; set; }
    public bool IsFullTrip { get; set; } = false;
    public string ContainerNumber { get; set; } = string.Empty;
    public string ContainerType { get; set; } = string.Empty;

    public decimal FreightRateAmount { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionPercentage { get; set; } = 4.0m;
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN"; 

    public int? AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string AssignedTractorCode { get; set; } = string.Empty;
    public string AssignedTrailerCode { get; set; } = string.Empty;
    public string AssignedDriverFullName { get; set; } = string.Empty;

    public string InvoiceUuid { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public DateTime? InvoiceDateUtc { get; set; }

    public int? OriginalClonedOrderId { get; set; }
    public string CloningToken { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
    public string ConfirmationDigitalSealSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<FreightOrderItemProduct> Products { get; set; } = new List<FreightOrderItemProduct>();
    public ICollection<FreightOrderCommercialCharge> Charges { get; set; } = new List<FreightOrderCommercialCharge>();
    public ICollection<FreightOrderAttachment> Attachments { get; set; } = new List<FreightOrderAttachment>();
}

public class FreightOrderItemProduct : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int FreightOrderId { get; set; }
    public CustomerFreightOrder? FreightOrder { get; set; }

    public string SatProductServiceCode { get; set; } = "78101800"; 
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string UnitOfMeasure { get; set; } = "PIEZA";
    public string SatUnitCode { get; set; } = "H87"; 
    public decimal WeightKg { get; set; }
    public decimal VolumeM3 { get; set; }
    public FreightOrderPackagingType PackagingType { get; set; } = FreightOrderPackagingType.TarimaPallet;
    public string SatPackagingCode { get; set; } = "4G";

    public bool IsHazardousMaterial { get; set; } = false;
    public string HazMatCode { get; set; } = string.Empty; 
    public string CustomsPedimentoNumber { get; set; } = string.Empty;
    public decimal EstimatedValueMxn { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderCommercialCharge : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int FreightOrderId { get; set; }
    public CustomerFreightOrder? FreightOrder { get; set; }

    public string ConceptCode { get; set; } = "FLETE_BASE";
    public string ConceptDescription { get; set; } = "Servicio Principal de Flete Terrestre";
    public decimal Subtotal { get; set; }
    public decimal VatPercentage { get; set; } = 16.0m;
    public decimal VatAmount { get; set; }
    public decimal VatRetentionPercentage { get; set; } = 4.0m;
    public decimal VatRetentionAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool BillableToCustomer { get; set; } = true;
    public bool IsInvoiced { get; set; } = false;
    public string InvoiceUuid { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int FreightOrderId { get; set; }
    public CustomerFreightOrder? FreightOrder { get; set; }

    public string DocumentTypeName { get; set; } = string.Empty; 
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string StorageUrl { get; set; } = string.Empty;
    public string MimeType { get; set; } = "application/pdf";
    public string UploadedByUser { get; set; } = string.Empty;
    public string HashSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightOrderCloningLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SourceFreightOrderId { get; set; }
    public string SourceFolio { get; set; } = string.Empty;
    public int TargetFreightOrderId { get; set; }
    public string TargetFolio { get; set; } = string.Empty;
    public string ClonedByUser { get; set; } = string.Empty;
    public DateTime ClonedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime TargetScheduledLoadingDateUtc { get; set; }
    public string Status { get; set; } = "Exitoso"; 
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
