using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo de tipos y configuraciones de ejes de unidades permitidas para intercambio (abcUnidadesParaIntercambio / e_UnidadesParaIntercambios).
/// </summary>
public class TrailerExchangeUnitCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string UnitTypeName { get; set; } = string.Empty;
    public int AxleCount { get; set; } = 2;
    public string ExchangeCategory { get; set; } = "TRACTO";
    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Perfil maestro de circulación, tenencia, transponder, puerto y equipo técnico de unidad con motor (abcunidadesmaster).
/// </summary>
public class UnitMasterCirculationAndPortProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string? StructureCode { get; set; }
    public string? MeasurementEquipment { get; set; }
    public decimal ReserveDieselLiters { get; set; }
    public bool IsProductionUnit { get; set; }
    public string? TenenciaNumber { get; set; }
    public int? TenenciaYear { get; set; }
    public decimal TenenciaAmount { get; set; }
    public string? CirculationCardNumber { get; set; }
    public DateTime? CirculationCardIssueDateUtc { get; set; }
    public string? TransponderNumber { get; set; }
    public DateTime? TransponderDateUtc { get; set; }
    public string? TransponderPlace { get; set; }
    public string? ManzanilloPortRegNumber { get; set; }
    public DateTime? ManzanilloPortRegDateUtc { get; set; }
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
/// Perfil maestro de facturación de unidad, cobertura de póliza y deducibles (abcunidadesmaster).
/// </summary>
public class UnitMasterFinancialAndInsuranceProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDateUtc { get; set; }
    public decimal InvoiceAmount { get; set; }
    public string? InsuranceCoverage { get; set; }
    public string? PolicyEndorsement { get; set; }
    public decimal DeductibleRcAmount { get; set; }
    public decimal DeductibleTruckAmount { get; set; }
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
/// Periodos de verificación vehicular ambiental (VER1/VER2) y revisión físico-mecánica (FMS1/FMS2) (abcunidadesmaster).
/// </summary>
public class UnitPeriodicVerificationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string VerificationCategory { get; set; } = "ENVIRONMENTAL";
    public int PeriodNumber { get; set; } = 1;
    public string? PeriodLabel { get; set; }
    public string? CertificateOrFolioNumber { get; set; }
    public DateTime? VerificationDateUtc { get; set; }
    public DateTime? InstallationDateUtc { get; set; }
    public bool HasDocument { get; set; }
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
/// Extensión de unidad para relleno sanitario, rendimientos generales (cargado/vacío) y validación CFDI Carta Porte.
/// </summary>
public class UnitLandfillAndFuelProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public bool IsLandfillUnit { get; set; }
    public int? BusinessLineId { get; set; }
    public bool UsesFleetCategory { get; set; }
    public string? LandfillPermitCode { get; set; }
    public string? BajaType { get; set; }
    public DateTime? BajaDateUtc { get; set; }
    public DateTime? LastBajaDateUtc { get; set; }
    public string? BajaComment { get; set; }
    public int TrailerAxleCount { get; set; }
    public DateTime? PurchaseDateUtc { get; set; }
    public decimal LoadedFuelEfficiencyKmL { get; set; }
    public decimal EmptyFuelEfficiencyKmL { get; set; }
    public string? ModelName { get; set; }
    public string? ColorName { get; set; }
    public string? Observations { get; set; }
    public int TankCount { get; set; }
    public bool IsCfdiStampingCompliant { get; set; }
    public DateTime? SctConfigValidatedAtUtc { get; set; }
    public int? EnvironmentalInsurerId { get; set; }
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
/// Catálogo parametrizado por empresa de tallas válidas por tipo de prenda (abcuniformestallasconfig).
/// </summary>
public class UniformSizeConfigurationCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string GarmentCategory { get; set; } = "CAMISA";
    public string SizeCode { get; set; } = string.Empty;
    public string SizeLabel { get; set; } = string.Empty;
    public int SortOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Adjuntos y archivos documentales de unidad (stp_TipoAdjunto_Documentos_* / stp_ArchivoUnidadesSelect).
/// </summary>
public class UnitDocumentAttachmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UnitId { get; set; }
    public string DocumentCategory { get; set; } = "UNIT_ARCHIVE";
    public string FileName { get; set; } = string.Empty;
    public string? FileExtension { get; set; }
    public string? FileUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
