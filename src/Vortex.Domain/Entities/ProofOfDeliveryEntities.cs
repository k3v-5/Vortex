using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum PodDocumentType
{
    RemisionSelladaCliente = 1,
    CartaPorteOriginalSellada = 2,
    TicketBasculaDescarga = 3,
    HojaInspeccionDescarga = 4,
    FotoRampaManiobras = 5,
    CertificadoCalidadTemperatura = 6,
    ActaDiscrepanciaOMerma = 7
}

public enum PodAuditStatus
{
    PendienteRecepcion = 1,
    RecibidoDigital = 2,
    EnAuditoriaCalidad = 3,
    AprobadoParaFacturacion = 4,
    RechazadoPorIlegible = 5,
    EnAclaracionDiscrepancia = 6
}

public enum DeliveryDiscrepancyType
{
    SinDiscrepancia = 0,
    FaltanteMercancia = 1,
    DanoOMercanciaRota = 2,
    SobranteNoEspecificado = 3,
    RechazoTotalCarga = 4,
    SelloSeguridadViolado = 5
}

public class PodTripMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string TripTrackingFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string DeliveryDestinationCity { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime PlannedDeliveryUtc { get; set; }
    public DateTime? ActualDeliveryUtc { get; set; }
    public PodAuditStatus Status { get; set; } = PodAuditStatus.PendienteRecepcion;
    public bool HasDiscrepancy { get; set; }
    public bool IsLiberatedForBilling { get; set; }
    public DateTime? LiberatedForBillingAtUtc { get; set; }
    public string LiberatedByUsername { get; set; } = string.Empty;
    public string DualSupervisorApprover { get; set; } = string.Empty;
    public DateTime? DualApprovedAtUtc { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<PodDocumentFile> Files { get; set; } = new List<PodDocumentFile>();
    public virtual ICollection<PodDeliveryDiscrepancy> Discrepancies { get; set; } = new List<PodDeliveryDiscrepancy>();
}

public class PodDocumentFile : Entity<int>, IAuditableEntity
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PodTripMasterId { get; set; }
    public virtual PodTripMaster? PodTripMaster { get; set; }
    public PodDocumentType DocumentType { get; set; }
    public string DocumentTypeName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty; 
    public string FileStorageUri { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileHashSha256 { get; set; } = string.Empty;
    public bool IsLegible { get; set; }
    public bool HasOfficialStamp { get; set; }
    public bool HasRecipientSignature { get; set; }
    public string RecipientFullName { get; set; } = string.Empty;
    public string RecipientIdNumber { get; set; } = string.Empty;
    public PodAuditStatus AuditStatus { get; set; } = PodAuditStatus.RecibidoDigital;
    public string AuditNotes { get; set; } = string.Empty;
    public string AuditedByUsername { get; set; } = string.Empty;
    public DateTime? AuditedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}

public class PodDeliveryDiscrepancy : Entity<int>, IAuditableEntity
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int PodTripMasterId { get; set; }
    public virtual PodTripMaster? PodTripMaster { get; set; }
    public DeliveryDiscrepancyType DiscrepancyType { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public string ProductDescription { get; set; } = string.Empty;
    public decimal ExpectedQuantity { get; set; }
    public decimal DeliveredQuantity { get; set; }
    public decimal ShortageQuantity { get; set; }
    public decimal EstimatedLossAmount { get; set; }
    public string UnitOfMeasure { get; set; } = "PZA";
    public string DiscrepancyNotes { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public string ResolutionNotes { get; set; } = string.Empty;
    public string ResolvedByUsername { get; set; } = string.Empty;
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}
