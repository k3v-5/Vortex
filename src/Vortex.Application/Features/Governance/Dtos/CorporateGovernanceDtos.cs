using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.Governance.Dtos;

public record CorporateGovernanceKpisDto(
    int TotalShareholders,
    decimal TotalShareholdingPercentageRepresented,
    int TotalCompanyGroups,
    int ConfiguredParametersCount,
    int ActiveOperatingBasesCount,
    int TotalDepartmentsCount,
    int TotalJobPositionsCount,
    int PendingRequisitionsCount,
    int ApprovedRequisitionsCount,
    int TotalActiveVacanciesRequested
);

public record CorporateShareholderDto(
    int Id,
    int CompanyId,
    string FullName,
    string Rfc,
    string PostalCode,
    string Nationality,
    decimal ShareholdingPercentage,
    int SharesCount,
    decimal VotingPowerPercentage,
    string Status,
    string BoardRole,
    DateTime CreatedAtUtc
);

public record CreateCorporateShareholderRequest(
    string FullName,
    string Rfc,
    string PostalCode,
    string Nationality,
    decimal ShareholdingPercentage,
    int SharesCount,
    decimal VotingPowerPercentage,
    string BoardRole
);

public record CorporateCompanyGroupDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string GroupName,
    string GroupType,
    string Description,
    bool ShareData,
    bool ShareCompanies,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCorporateCompanyGroupRequest(
    string GroupCode,
    string GroupName,
    string GroupType,
    string Description,
    bool ShareData,
    bool ShareCompanies
);

public record CompanyParameterSettingDto(
    int Id,
    int CompanyId,
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string DataType,
    string Category,
    string Description,
    bool IsEditable,
    DateTime CreatedAtUtc
);

public record SaveCompanyParameterSettingRequest(
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string DataType,
    string Category,
    string Description,
    bool IsEditable
);

public record OperatingBaseParameterDto(
    int Id,
    int CompanyId,
    int BaseId,
    string BaseName,
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string DataType,
    string Description,
    DateTime CreatedAtUtc
);

public record SaveOperatingBaseParameterRequest(
    int BaseId,
    string ParameterKey,
    string ParameterName,
    string ParameterValue,
    string DataType,
    string Description
);

public record OperatingBaseDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Address,
    string LocationCity,
    string State,
    decimal RadiusKm,
    bool IsRegionalHub,
    string AccountingPrefix,
    string Status,
    DateTime CreatedAtUtc,
    int Order = 0,
    int? LocalityId = null,
    int? StateId = null,
    int? ClientId = null,
    string? ClientName = null,
    decimal? Latitude = null,
    decimal? Longitude = null,
    int? CountryId = null,
    string? CountryName = null
);

public record CreateOperatingBaseRequest(
    string Code,
    string Name,
    string Address,
    string LocationCity,
    string State,
    decimal RadiusKm,
    bool IsRegionalHub,
    string AccountingPrefix,
    int Order = 0,
    int? LocalityId = null,
    int? StateId = null,
    int? ClientId = null,
    string? ClientName = null,
    decimal? Latitude = null,
    decimal? Longitude = null,
    int? CountryId = null,
    string? CountryName = null
);

public record UpdateOperatingBaseRequest(
    string Code,
    string Name,
    string Address,
    string LocationCity,
    string State,
    decimal RadiusKm,
    bool IsRegionalHub,
    string AccountingPrefix,
    string Status,
    int Order = 0,
    int? LocalityId = null,
    int? StateId = null,
    int? ClientId = null,
    string? ClientName = null,
    decimal? Latitude = null,
    decimal? Longitude = null,
    int? CountryId = null,
    string? CountryName = null
);

public record CorporateDepartmentDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    string ManagerName,
    string CostCenterCode,
    int Order,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCorporateDepartmentRequest(
    string Code,
    string Name,
    string Description,
    string ManagerName,
    string CostCenterCode,
    int Order
);

public record CorporateJobPositionDto(
    int Id,
    int CompanyId,
    int DepartmentId,
    string DepartmentName,
    string Code,
    string Title,
    string Description,
    string Responsibilities,
    string RequiredSkills,
    string RiskLevel,
    string WorkerCategory,
    decimal MinSalaryMxn,
    decimal MaxSalaryMxn,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCorporateJobPositionRequest(
    int DepartmentId,
    string Code,
    string Title,
    string Description,
    string Responsibilities,
    string RequiredSkills,
    string RiskLevel,
    string WorkerCategory,
    decimal MinSalaryMxn,
    decimal MaxSalaryMxn
);

public record PersonnelRequisitionDto(
    int Id,
    int CompanyId,
    string Folio,
    int DepartmentId,
    string DepartmentName,
    int JobPositionId,
    string JobPositionTitle,
    int BaseId,
    string BaseName,
    string DirectBossName,
    int PositionsRequestedCount,
    string ContractType,
    string RequisitionReason,
    decimal MinOfferedSalaryMxn,
    decimal MaxOfferedSalaryMxn,
    string RequestedByName,
    string? HrApproverName,
    DateTime? HrApprovalDateUtc,
    string? DirectorApproverName,
    DateTime? DirectorApprovalDateUtc,
    string Status,
    string? RejectionReason,
    bool InternalCandidatePreferred,
    string Notes,
    DateTime CreatedAtUtc,
    List<PersonnelRequisitionDocumentEvidenceDto> Evidences
);

public record CreatePersonnelRequisitionRequest(
    int DepartmentId,
    int JobPositionId,
    int BaseId,
    string DirectBossName,
    int PositionsRequestedCount,
    string ContractType,
    string RequisitionReason,
    decimal MinOfferedSalaryMxn,
    decimal MaxOfferedSalaryMxn,
    string RequestedByName,
    bool InternalCandidatePreferred,
    string Notes
);

public record ApproveRequisitionByHrRequest(
    string ApproverName
);

public record ApproveRequisitionByDirectorRequest(
    string ApproverName
);

public record RejectRequisitionRequest(
    string ApproverName,
    string RejectionReason
);

public record PersonnelChecklistSectionDto(
    int Id,
    int CompanyId,
    string SectionCode,
    string SectionName,
    int Order,
    string TargetWorkerCategory,
    bool IsMandatory,
    string Status,
    DateTime CreatedAtUtc,
    List<PersonnelChecklistItemDto> Items
);

public record CreatePersonnelChecklistSectionRequest(
    string SectionCode,
    string SectionName,
    int Order,
    string TargetWorkerCategory,
    bool IsMandatory
);

public record PersonnelChecklistItemDto(
    int Id,
    int CompanyId,
    int SectionId,
    string ItemCode,
    string ItemDescription,
    string DocumentType,
    bool IsMandatory,
    bool RequiresFileAttachment,
    bool ExpiryValidationRequired,
    int Order,
    string Status,
    DateTime CreatedAtUtc
);

public record CreatePersonnelChecklistItemRequest(
    int SectionId,
    string ItemCode,
    string ItemDescription,
    string DocumentType,
    bool IsMandatory,
    bool RequiresFileAttachment,
    bool ExpiryValidationRequired,
    int Order
);

public record PersonnelRequisitionDocumentEvidenceDto(
    int Id,
    int CompanyId,
    int RequisitionId,
    int ChecklistItemId,
    string ChecklistItemDescription,
    string CandidateName,
    string FileName,
    string FileUrl,
    DateTime? DocumentExpiryDateUtc,
    string VerificationStatus,
    string? VerifiedByName,
    string? VerificationNotes,
    DateTime CreatedAtUtc
);

public record AttachRequisitionEvidenceRequest(
    int ChecklistItemId,
    string CandidateName,
    string FileName,
    string FileUrl,
    DateTime? DocumentExpiryDateUtc,
    string? Notes
);


public record RequisitionChecklistDetailStateDto(
    int SectionId,
    int ChecklistItemId,
    bool IsCompleted
);

public record SaveRequisitionDocumentationChecklistRequest(
    int RequisitionId,
    int EmployeeId,
    string EmployeeFullName,
    decimal? ProgressPercent,
    List<RequisitionChecklistDetailStateDto> Items
);

public record RequisitionDocumentationChecklistDto(
    int RequisitionId,
    int EmployeeId,
    string EmployeeFullName,
    decimal ProgressPercent,
    IReadOnlyList<RequisitionChecklistDetailStateDto> Items,
    string Message
);
