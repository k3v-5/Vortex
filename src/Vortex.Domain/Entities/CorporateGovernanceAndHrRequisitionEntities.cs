using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class CorporateShareholder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Nationality { get; set; } = "MEXICANA";
    public decimal ShareholdingPercentage { get; set; }
    public int SharesCount { get; set; }
    public decimal VotingPowerPercentage { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string BoardRole { get; set; } = "ACCIONISTA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateCompanyGroup : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string GroupType { get; set; } = "HOLDING"; 
    public string Description { get; set; } = string.Empty;
    public bool ShareData { get; set; } = true;
    public bool ShareCompanies { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CompanyParameterSetting : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string ParameterValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "STRING"; 
    public string Category { get; set; } = "OPERACIONES"; 
    public string Description { get; set; } = string.Empty;
    public bool IsEditable { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatingBaseParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BaseId { get; set; }
    public string ParameterKey { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string ParameterValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "STRING"; 
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatingBase : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string LocationCity { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public decimal RadiusKm { get; set; }
    public bool IsRegionalHub { get; set; }
    public string AccountingPrefix { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public int Order { get; set; }
    public int? LocalityId { get; set; }
    public int? StateId { get; set; }
    public int? ClientId { get; set; }
    public string? ClientName { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? CountryId { get; set; }
    public string? CountryName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateDepartment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ManagerName { get; set; } = string.Empty;
    public string CostCenterCode { get; set; } = string.Empty;
    public int Order { get; set; } = 1;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CorporateJobPosition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DepartmentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Responsibilities { get; set; } = string.Empty;
    public string RequiredSkills { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "CLASE_I"; 
    public string WorkerCategory { get; set; } = "OPERATIVO"; 
    public decimal MinSalaryMxn { get; set; }
    public decimal MaxSalaryMxn { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonnelRequisition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int JobPositionId { get; set; }
    public int BaseId { get; set; }
    public string DirectBossName { get; set; } = string.Empty;
    public int PositionsRequestedCount { get; set; } = 1;
    public string ContractType { get; set; } = "PERMANENTE"; 
    public string RequisitionReason { get; set; } = "NUEVA_CREACION"; 
    public decimal MinOfferedSalaryMxn { get; set; }
    public decimal MaxOfferedSalaryMxn { get; set; }
    public string RequestedByName { get; set; } = string.Empty;
    public string? HrApproverName { get; set; }
    public DateTime? HrApprovalDateUtc { get; set; }
    public string? DirectorApproverName { get; set; }
    public DateTime? DirectorApprovalDateUtc { get; set; }
    public string Status { get; set; } = "PENDIENTE"; 
    public string? RejectionReason { get; set; }
    public bool InternalCandidatePreferred { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RequisitionChecklistSection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string SectionCode { get; set; } = string.Empty;
    public string SectionName { get; set; } = string.Empty;
    public int Order { get; set; } = 1;
    public string TargetWorkerCategory { get; set; } = "TODOS"; 
    public bool IsMandatory { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class RequisitionChecklistItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SectionId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemDescription { get; set; } = string.Empty;
    public string DocumentType { get; set; } = "IDENTIFICACION_OFICIAL"; 
    public bool IsMandatory { get; set; } = true;
    public bool RequiresFileAttachment { get; set; } = true;
    public bool ExpiryValidationRequired { get; set; }
    public int Order { get; set; } = 1;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PersonnelRequisitionDocumentEvidence : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RequisitionId { get; set; }
    public int ChecklistItemId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public DateTime? DocumentExpiryDateUtc { get; set; }
    public string VerificationStatus { get; set; } = "PENDIENTE_REVISION"; 
    public string? VerifiedByName { get; set; }
    public string? VerificationNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
