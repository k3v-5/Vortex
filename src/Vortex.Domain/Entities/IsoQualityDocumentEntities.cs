using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class IsoQualityDocument : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DocumentCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string HierarchyLevel { get; set; } = "Nivel 2 - Procedimiento";
    public int DocumentTypeId { get; set; }
    public string DocumentTypeName { get; set; } = "Procedimiento";
    public int ResponsibleDepartmentId { get; set; }
    public string DepartmentName { get; set; } = "Calidad y SGC";
    public string ResponsibleAuthor { get; set; } = string.Empty;
    public string ResponsibleReviewer { get; set; } = string.Empty;
    public string ResponsibleApprover { get; set; } = string.Empty;
    public int RevisionNumber { get; set; } = 1;
    public DateTime? ReleaseDate { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public DateTime? NextReviewDate { get; set; }
    public string LocationArea { get; set; } = "Bóveda Central SGC";
    public int? RetentionPolicyId { get; set; }
    public string RetentionPolicyName { get; set; } = "5 Años - Destrucción Segura";
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = ".pdf";
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileHashSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "Vigente"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoDocumentRetentionPolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PolicyCode { get; set; } = string.Empty;
    public string PolicyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ActiveArchiveYears { get; set; } = 5;
    public int InactiveArchiveYears { get; set; } = 5;
    public string FinalDispositionMethod { get; set; } = "DestruccionSegura"; 
    public string LegalBasis { get; set; } = "ISO 9001:2015 Cláusula 7.5.3 / Código de Comercio Art. 46";
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoDocumentTypeCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int HierarchyRank { get; set; } = 1;
    public bool MandatoryApprovalFlow { get; set; } = true;
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoDocumentHierarchy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string HierarchyCode { get; set; } = string.Empty;
    public string LevelName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ProcessArea { get; set; } = string.Empty;
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoUncontrolledCopyLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int IsoDocumentId { get; set; }
    public string DocumentCode { get; set; } = string.Empty;
    public string DocumentTitle { get; set; } = string.Empty;
    public string RequesterName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string PurposeReason { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public string WatermarkText { get; set; } = "COPIA NO CONTROLADA - PROHIBIDA SU REPRODUCCIÓN";
    public int CopiesIssued { get; set; } = 1;
    public string AuthorizedBy { get; set; } = string.Empty;
    public string DigitalSignatureHash { get; set; } = string.Empty;
    public string Status { get; set; } = "Emitida";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonnelDocumentChecklist : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ChecklistCode { get; set; } = string.Empty;
    public string ChecklistName { get; set; } = string.Empty;
    public string TargetJobRole { get; set; } = "OperadorTracto"; 
    public string Description { get; set; } = string.Empty;
    public bool IsMandatoryForHire { get; set; } = true;
    public bool IsMandatoryForDispatch { get; set; } = true;
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonnelChecklistSection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ChecklistId { get; set; }
    public string SectionCode { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonnelChecklistItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SectionId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string RequirementName { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public bool RequiresExpirationDate { get; set; } = true;
    public int ValidityPeriodMonths { get; set; } = 12;
    public int AlertThresholdDays { get; set; } = 30;
    public string AppliesToCategory { get; set; } = "Todos";
    public string Status { get; set; } = "Activo";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DigitalAttachmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = "UNIDAD"; 
    public string EntityId { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string DocumentCategory { get; set; } = "PolizaSeguro";
    public string DocumentTypeName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = ".pdf";
    public string FilePath { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string CoverageType { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal InsuranceAmount { get; set; }
    public string ValidationStatus { get; set; } = "Pendiente"; 
    public string ValidatedBy { get; set; } = string.Empty;
    public DateTime? ValidationDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string FileHashSha256 { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripDocumentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string DocumentCode { get; set; } = string.Empty;
    public string DocumentName { get; set; } = "CartaPorte";
    public string DocumentFolio { get; set; } = string.Empty;
    public bool IsRequiredForDispatch { get; set; } = true;
    public bool IsSubmitted { get; set; }
    public DateTime? SubmissionDate { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public bool IsValidated { get; set; }
    public string ValidatedBy { get; set; } = string.Empty;
    public DateTime? ValidationDate { get; set; }
    public string ValidationNotes { get; set; } = string.Empty;
    public string FileHashSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "Pendiente"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoQualityAuditLog : Entity<int>
{
    public int CompanyId { get; set; }
    public DateTime EventUtc { get; set; } = DateTime.UtcNow;
    public string ActionType { get; set; } = string.Empty; 
    public string EntityName { get; set; } = string.Empty;
    public string EntityKey { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public string DetailsJson { get; set; } = string.Empty;
    public string IntegrityHash { get; set; } = string.Empty;
}

public class IsoDocumentArchiveLocation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhysicalBuilding { get; set; } = "Oficinas Centrales";
    public string RackOrVaultShelf { get; set; } = string.Empty;
    public bool IsCloudStorage { get; set; } = true;
    public string StorageBucketUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class IsoDocumentUserPermission : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int? DocumentId { get; set; }
    public string? DocumentCode { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int UserId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public string UserFullName { get; set; } = string.Empty;
    public bool CanRead { get; set; } = true;
    public bool CanDownloadPdf { get; set; }
    public bool CanRequestPrintedCopy { get; set; }
    public bool CanApproveOrReview { get; set; }
    public bool HasPricingAccess { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class QualityDeliveryDateEstimate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public string OrderFolio { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public DateTime ContractualScheduledDate { get; set; }
    public DateTime EstimatedDeliveryDateUtc { get; set; }
    public string CalculationMethod { get; set; } = "GPS_AND_TRANSIT_ALGORITHM";
    public decimal ConfidencePercentage { get; set; } = 95.0m;
    public bool IsSlaCompliant { get; set; } = true;
    public string RiskLevel { get; set; } = "BAJO"; 
    public string QualityAssuranceNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VolumetricControlParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public string TankEquipmentType { get; set; } = "Autotanque Cilíndrico Diésel";
    public string FluidType { get; set; } = "Diésel UBA";
    public decimal MaxGrossCapacityLiters { get; set; } = 42000.00m;
    public decimal ExpansionTolerancePercentage { get; set; } = 0.50m;
    public bool VaporRecoverySystemRequired { get; set; } = true;
    public int CalibrationFrequencyMonths { get; set; } = 12;
    public DateTime? LastCalibrationDate { get; set; }
    public DateTime? NextCalibrationDueDate { get; set; }
    public string CalibrationCertificateFolio { get; set; } = string.Empty;
    public string AccreditedLabName { get; set; } = "Laboratorio Metrológico Certificado EMA";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UserDynamicControlConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string UserLogin { get; set; } = string.Empty;
    public string ScreenKey { get; set; } = string.Empty;
    public string ControlOrColumnId { get; set; } = string.Empty;
    public string CustomDisplayName { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
    public bool IsReadOnly { get; set; }
    public bool IsMandatory { get; set; }
    public int DisplayOrder { get; set; } = 1;
    public string CustomSettingsJson { get; set; } = "{}";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OrderDeliveryLocationQuality : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LocationCode { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public int GeofenceRadiusMeters { get; set; } = 250;
    public int StandardUnloadingTimeMinutesSla { get; set; } = 120;
    public bool RequiresSafetyPpeGear { get; set; } = true;
    public string SpecialEntryProtocols { get; set; } = "Calzado dieléctrico, chaleco antirreflejante y casco Seguridad";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
