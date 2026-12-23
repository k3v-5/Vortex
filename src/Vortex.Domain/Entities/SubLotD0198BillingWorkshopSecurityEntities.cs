using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Serie documental CFDI / cobranza / nómina / carta porte (<c>abcSeries.aspx</c>, tabla <c>e_Series</c>).
/// </summary>
public class DocumentFolioSeries : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SeriesType { get; set; } = "FACTURA";
    public string SeriesCode { get; set; } = string.Empty;
    public int InitialNumber { get; set; }
    public int CurrentNumber { get; set; }
    public int FilterType { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool OmitInCollectionReports { get; set; }
    public bool HideInPdf { get; set; }
    public bool DisableFiscalStamp { get; set; }
    public bool ExcludeFromCfdi { get; set; }
    public int SkipFiscalPolicy { get; set; }
    public bool RelateSeries { get; set; }
    public string RelatedSeriesCsv { get; set; } = string.Empty;
    public bool ExternalMaintenanceService { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Logotipo binario asociado a una serie documental (<c>stp_Serie_Logo_Set</c>, tabla <c>e_Serie_Logo</c>).
/// </summary>
public class DocumentFolioSeriesLogo : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DocumentFolioSeriesId { get; set; }
    public string FileName { get; set; } = "logo.jpg";
    public string ContentType { get; set; } = "image/jpeg";
    public byte[] LogoBytes { get; set; } = Array.Empty<byte>();
    public long FileSizeBytes { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de tipos de servicio externo de mantenimiento (<c>abcServicioExterno.aspx</c>, tabla <c>e_ServicioExterno</c>).
/// </summary>
public class ExternalMaintenanceServiceCatalog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public string SystemComments { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Bitácora maestra de cambio de estatus de viaje a siniestrado/cancelado/finalizado (<c>abcsiniestrodetalle.aspx</c> / <c>stp_ModRutaViaje_EstatusSiniestro_Guarda</c>).
/// </summary>
public class TripRouteSiniestroStatusLog : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? AccidentClaimRecordId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string TargetAssignmentStatus { get; set; } = "SINIESTRADO";
    public int GeneralLocalityId { get; set; }
    public decimal TotalKm { get; set; }
    public decimal TotalDiesel { get; set; }
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string GeneralObservations { get; set; } = string.Empty;
    public int OrdersUpdatedCount { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Detalle normalizado por recurso (unidad, dolly, remolques, operadores, pedidos) afectado en <c>stp_ModRutaViaje_EstatusSiniestro_Guarda</c>.
/// </summary>
public class TripRouteSiniestroResourceStatus : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripRouteSiniestroStatusLogId { get; set; }
    public string ResourceRole { get; set; } = string.Empty;
    public int ResourceId { get; set; }
    public string ResourceStatus { get; set; } = string.Empty;
    public int LocalityId { get; set; }
    public string Observations { get; set; } = string.Empty;
    public bool IsUpdated { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Vínculo transaccional de reclamación de seguro de carga (<c>abcsiniestrosreclamacionesseguro.aspx</c> / <c>stp_SiniestrosReclamaciones_Guarda_v1</c>).
/// </summary>
public class CargoInsuranceClaimLegacySubmission : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CargoDamageClaimRecordId { get; set; }
    public int? VehicleCargoInsurancePolicyId { get; set; }
    public int? AccidentSiniestroRecordId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public string DamageOrigin { get; set; } = string.Empty;
    public bool IsOperatorNegligent { get; set; }
    public string PolicyAppliedCode { get; set; } = string.Empty;
    public string ClaimStatus { get; set; } = "ABIERTO";
    public string ResolutionNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
