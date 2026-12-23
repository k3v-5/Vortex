using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class OccupationalDisabilityLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OccupationalDisabilityRecordId { get; set; }
    public virtual OccupationalDisabilityRecord? OccupationalDisabilityRecord { get; set; }

    public string IncidentCategory { get; set; } = "INCAPACIDAD";
    public string CauseCode { get; set; } = string.Empty;
    public string CauseName { get; set; } = string.Empty;
    public string DisabilityTypeSubCode { get; set; } = string.Empty;
    public string ImssInsuranceBranch { get; set; } = string.Empty;
    public bool IsWorkRisk { get; set; }
    public int AccumulatedDays { get; set; }
    public DateTime? DisabilityStartDateUtc { get; set; }
    public DateTime? DisabilityEndDateUtc { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string LegacyStatus { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkerDisabilityLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkerMedicalDisabilityId { get; set; }
    public virtual WorkerMedicalDisability? WorkerMedicalDisability { get; set; }

    public string CauseCode { get; set; } = string.Empty;
    public string CauseName { get; set; } = string.Empty;
    public string RamoSeguroSat { get; set; } = string.Empty;
    public string TipoIncapacidadSat { get; set; } = string.Empty;
    public string MotivoCode { get; set; } = string.Empty;
    public string TipoIncapacidadStage { get; set; } = string.Empty;
    public bool IsWorkRisk { get; set; }
    public bool IsMaternityControl { get; set; }
    public int AccumulatedDays { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string AuthorizationStatus { get; set; } = "PENDIENTE";
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationsIncidentCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkshopNoticeOfFaultLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WorkshopNoticeOfFaultId { get; set; }
    public virtual WorkshopNoticeOfFault? WorkshopNoticeOfFault { get; set; }

    public DateTime IncidentDateTimeUtc { get; set; } = DateTime.UtcNow;
    public string AssetType { get; set; } = string.Empty;
    public int? ReportedByWorkerId { get; set; }
    public string ReportedByWorkerName { get; set; } = string.Empty;
    public int? OperationsIncidentId { get; set; }
    public string OperationsIncidentName { get; set; } = string.Empty;
    public string OriginBase { get; set; } = string.Empty;
    public string DispatchBase { get; set; } = string.Empty;
    public string TripLogFolio { get; set; } = string.Empty;
    public int? DollyId { get; set; }
    public string DollyEconomicNumber { get; set; } = string.Empty;
    public int? Trailer1Id { get; set; }
    public string Trailer1EconomicNumber { get; set; } = string.Empty;
    public int? Trailer2Id { get; set; }
    public string Trailer2EconomicNumber { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public string InsurerReportNumber { get; set; } = string.Empty;
    public string ClaimType1 { get; set; } = string.Empty;
    public string ClaimType2 { get; set; } = string.Empty;
    public bool IsResponsible { get; set; }
    public bool HasInjured { get; set; }
    public bool HasFatalities { get; set; }
    public string SiniestroType { get; set; } = string.Empty;
    public string InsurerName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string ConclusionTractor { get; set; } = string.Empty;
    public string ConclusionTrailer1 { get; set; } = string.Empty;
    public string ConclusionTrailer2 { get; set; } = string.Empty;
    public string ConclusionDolly { get; set; } = string.Empty;
    public string DetailedObservation { get; set; } = string.Empty;
    public decimal MaintenanceCost { get; set; }
    public decimal GratuityCost { get; set; }
    public decimal InsuranceCost { get; set; }
    public decimal TowingCost { get; set; }
    public decimal InfractionCost { get; set; }
    public decimal CompanyTotalCost { get; set; }
    public bool ChargeToOperator { get; set; }
    public int EmailSentCount { get; set; }
    public DateTime? LastEmailSentAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverAbsenceTypeCatalogItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DisabilityKind { get; set; } = string.Empty;
    public string DiscountMode { get; set; } = "SIN_DESCUENTO";
    public int PaidDayPercentage { get; set; }
    public decimal FixedAmountMxn { get; set; }
    public bool AppliesToAdministrative { get; set; }
    public bool AppliesToOperational { get; set; }
    public bool AllowOverlap { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
