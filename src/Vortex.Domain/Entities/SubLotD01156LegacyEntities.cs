using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwDocumentarViajesPagoPropietario.aspx (L818) - Pedidos y validaciones de despacho para viajes pago propietario.
/// </summary>
public class OwnerPayTripDispatchOrderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int? TeamId { get; set; }
    public int? OperatorId { get; set; }
    public string UnitNumber { get; set; } = string.Empty;
    public bool UnitInWorkshop { get; set; }
    public bool OperatorInTransit { get; set; }
    public bool UnitInTransit { get; set; }
    public bool TrailerInTransit { get; set; }
    public bool ValidateLicenseExpiration { get; set; }
    public DateTime? DriverLicenseExpirationUtc { get; set; }
    public bool HasExpiredDocuments { get; set; }
    public string OrderStatus { get; set; } = "ACTIVO";
    public int? AssignmentId { get; set; }
    public string? CartaPorteFolio { get; set; }
    public string? AssignmentFolio { get; set; }
    public DateTime? TripStartDateUtc { get; set; }
    public DateTime? TripEndDateUtc { get; set; }
    public string? LinkedBaseError { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDocumentosAdjuntos.aspx (L819) - Expediente de documentos adjuntos de viaje y trabajador.
/// </summary>
public class TripAttachmentDossierLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DossierFolio { get; set; } = string.Empty;
    public string TripFolio { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string TractorNumber { get; set; } = string.Empty;
    public string AttachmentTypeCode { get; set; } = string.Empty;
    public string AttachmentTypeName { get; set; } = string.Empty;
    public string? EmployeeSubType { get; set; }
    public int UploadedDocumentsCount { get; set; }
    public int ValidatedDocumentsCount { get; set; }
    public bool IsReleasedForBilling { get; set; }
    public string Status { get; set; } = "EN_REVISION";
    public string? DocumentNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwDocumentosDespacho.aspx (L820) - Paquete de documentos de despacho, VINes y PDF de Carta Porte.
/// </summary>
public class TripDispatchDocumentPacketRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string DispatchFolio { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public int? CartaPorteId { get; set; }
    public string DocumentCode { get; set; } = string.Empty;
    public string DocumentName { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "CARTAPORTE";
    public string? ClientGroupName { get; set; }
    public string? VehicleVin { get; set; }
    public bool IsMandatory { get; set; }
    public bool IsApproved { get; set; }
    public string? VerifiedByUser { get; set; }
    public DateTime? VerificationDateUtc { get; set; }
    public string? ApiFilesToken { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwdotacionesoperadores.aspx (L821) - Reporte y asignación de dotaciones/uniformes entregados a operadores.
/// </summary>
public class OperatorUniformEndowmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EndowmentFolio { get; set; } = string.Empty;
    public string OperatorEmployeeNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public string SizeCode { get; set; } = string.Empty;
    public int QuantityDelivered { get; set; }
    public decimal UnitCostAmount { get; set; }
    public decimal TotalCostAmount { get; set; }
    public DateTime DeliveredAtUtc { get; set; } = DateTime.UtcNow;
    public string EndowmentStatus { get; set; } = "ENTREGADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// BrwECMHistorial.aspx (L822) y BrwECMHistorial_V2.aspx (L823) - Historial telemetría ECM, odómetro y diésel AVL.
/// </summary>
public class EcmPositionHistoryLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string HistoryVersion { get; set; } = "V2";
    public string UnitCode { get; set; } = string.Empty;
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;
    public bool IgnitionOn { get; set; }
    public decimal SpeedKmh { get; set; }
    public bool IsStopped { get; set; }
    public decimal OdometerKm { get; set; }
    public decimal CumulativeDieselLiters { get; set; }
    public decimal LoadedEfficiencyKmpl { get; set; }
    public decimal EmptyEfficiencyKmpl { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
