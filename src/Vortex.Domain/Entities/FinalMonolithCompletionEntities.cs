using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class OperationalIncidentReport : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty;
    public string IncidentType { get; set; } = string.Empty; 
    public string SeverityLevel { get; set; } = "MEDIA"; 
    public string Description { get; set; } = string.Empty;
    public string ImmediateActionTaken { get; set; } = string.Empty;
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string LocationCorridor { get; set; } = string.Empty;
    public decimal EstimatedDamageCostMxn { get; set; }
    public string ReportedByUserId { get; set; } = string.Empty;
    public DateTime IncidentDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "REGISTRADA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleInspectionChecklist : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ChecklistFolio { get; set; } = string.Empty;
    public string InspectionType { get; set; } = "PRE_VIAJE"; 
    public string TractorEconomicNumber { get; set; } = string.Empty;
    public string InspectorName { get; set; } = string.Empty;
    public decimal CurrentOdometerKm { get; set; }
    public bool AllTiresApproved { get; set; } = true;
    public bool BrakesSystemApproved { get; set; } = true;
    public bool LightsElectricalApproved { get; set; } = true;
    public bool DocumentationCompleteApproved { get; set; } = true;
    public int CriticalDefectsCount { get; set; }
    public string OverallAssessment { get; set; } = "APROBADO"; 
    public string Observations { get; set; } = string.Empty;
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "CONCLUIDO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class InspectionChecklistItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ChecklistId { get; set; }
    public string SectionName { get; set; } = string.Empty; 
    public string ItemDescription { get; set; } = string.Empty;
    public bool IsPassed { get; set; } = true;
    public bool IsCriticalItem { get; set; }
    public string DefectNotes { get; set; } = string.Empty;
    public string PhotoEvidenceUrl { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DigitalEvidenceAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ModuleName { get; set; } = string.Empty; 
    public string AssociatedRecordFolio { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string MimeType { get; set; } = "application/octet-stream";
    public string StorageRelativePath { get; set; } = string.Empty;
    public string Sha256Hash { get; set; } = string.Empty;
    public string DocumentCategory { get; set; } = "EVIDENCIA_OPERATIVA";
    public string UploadedByUserId { get; set; } = string.Empty;
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class UnitOfMeasurementSat : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SatCode { get; set; } = string.Empty; 
    public string UnitName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public bool IsActiveForCartaPorte { get; set; } = true;
    public DateTime? EffectiveStartDateUtc { get; set; }
    public DateTime? EffectiveEndDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class HazmatPackagingSatCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SatHazmatCode { get; set; } = string.Empty; 
    public string HazmatName { get; set; } = string.Empty;
    public string HazardClassNumber { get; set; } = string.Empty; 
    public string PackagingGroupCode { get; set; } = string.Empty; 
    public string PackagingTypeCode { get; set; } = string.Empty; 
    public bool RequiresSpecialAuthorizationSct { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SavingsFundPeriodEnrollment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SavingsPeriodYear { get; set; } = DateTime.UtcNow.Year;
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string EmployeeTaxIdRfc { get; set; } = string.Empty;
    public decimal BiweeklyContributionAmountMxn { get; set; }
    public decimal CompanyMatchingPercentage { get; set; }
    public decimal TotalAccumulatedBalanceMxn { get; set; }
    public DateTime EnrollmentDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelAdvanceConsolidation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConsolidationFolio { get; set; } = string.Empty;
    public int OperatorId { get; set; }
    public string OperatorFullName { get; set; } = string.Empty;
    public int UnifiedRequestsCount { get; set; }
    public decimal TotalUnifiedAmountMxn { get; set; }
    public string DisbursementBankClabe { get; set; } = string.Empty;
    public string AuthorizedByUserId { get; set; } = string.Empty;
    public DateTime ConsolidatedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "CONSOLIDADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CommercialAgreementSupplement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BaseAgreementId { get; set; }
    public string SupplementFolio { get; set; } = string.Empty;
    public string ClientBusinessName { get; set; } = string.Empty;
    public string SupplementType { get; set; } = "ADENDA_TARIFA"; 
    public decimal AdjustedRateMxn { get; set; }
    public DateTime ValidFromUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidToUtc { get; set; } = DateTime.UtcNow.AddYears(1);
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "VIGENTE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SystemChangelogAndHelpArticle : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ArticleCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ModuleSection { get; set; } = string.Empty; 
    public string ContentHtml { get; set; } = string.Empty;
    public string ReleaseVersion { get; set; } = "2.0.0";
    public bool IsReleaseChangelog { get; set; }
    public string TargetUserRole { get; set; } = "TODOS";
    public string Status { get; set; } = "PUBLICADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
