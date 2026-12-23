using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record IsoQualityDocumentDto(
    int Id,
    int CompanyId,
    string DocumentCode,
    string Title,
    string HierarchyLevel,
    int DocumentTypeId,
    string DocumentTypeName,
    int ResponsibleDepartmentId,
    string DepartmentName,
    string ResponsibleAuthor,
    string ResponsibleReviewer,
    string ResponsibleApprover,
    int RevisionNumber,
    DateTime? ReleaseDate,
    DateTime? EffectiveDate,
    DateTime? ExpirationDate,
    DateTime? NextReviewDate,
    string LocationArea,
    int? RetentionPolicyId,
    string RetentionPolicyName,
    string FileName,
    string FileExtension,
    string FilePath,
    long FileSizeBytes,
    string FileHashSha256,
    string Status
);

public record CreateIsoQualityDocumentRequest(
    string DocumentCode,
    string Title,
    string HierarchyLevel,
    int DocumentTypeId,
    string DocumentTypeName,
    int ResponsibleDepartmentId,
    string DepartmentName,
    string ResponsibleAuthor,
    string ResponsibleReviewer,
    string ResponsibleApprover,
    DateTime? ReleaseDate,
    string LocationArea,
    int? RetentionPolicyId,
    string RetentionPolicyName,
    string FileName,
    string FileExtension
);

public record IsoRetentionPolicyDto(
    int Id,
    int CompanyId,
    string PolicyCode,
    string PolicyName,
    string Description,
    int ActiveArchiveYears,
    int InactiveArchiveYears,
    string FinalDispositionMethod,
    string LegalBasis,
    string Status
);

public record CreateRetentionPolicyRequest(
    string PolicyCode,
    string PolicyName,
    string Description,
    int ActiveArchiveYears,
    int InactiveArchiveYears,
    string FinalDispositionMethod,
    string LegalBasis
);

public record IsoDocumentTypeDto(
    int Id,
    int CompanyId,
    string TypeCode,
    string TypeName,
    string Description,
    int HierarchyRank,
    bool MandatoryApprovalFlow,
    string Status
);

public record CreateIsoDocumentTypeRequest(
    string TypeCode,
    string TypeName,
    string Description,
    int HierarchyRank,
    bool MandatoryApprovalFlow
);

public record IsoHierarchyDto(
    int Id,
    int CompanyId,
    string HierarchyCode,
    string LevelName,
    string Description,
    string ProcessArea,
    string Status
);

public record CreateHierarchyRequest(
    string HierarchyCode,
    string LevelName,
    string Description,
    string ProcessArea
);

public record IsoUncontrolledCopyDto(
    int Id,
    int CompanyId,
    int IsoDocumentId,
    string DocumentCode,
    string DocumentTitle,
    string RequesterName,
    string DepartmentName,
    string PurposeReason,
    DateTime IssueDate,
    string WatermarkText,
    int CopiesIssued,
    string AuthorizedBy,
    string DigitalSignatureHash,
    string Status
);

public record IssueUncontrolledCopyRequest(
    int IsoDocumentId,
    string RequesterName,
    string DepartmentName,
    string PurposeReason,
    int CopiesIssued,
    string AuthorizedBy
);

public record PersonnelChecklistDto(
    int Id,
    int CompanyId,
    string ChecklistCode,
    string ChecklistName,
    string TargetJobRole,
    string Description,
    bool IsMandatoryForHire,
    bool IsMandatoryForDispatch,
    string Status,
    int SectionCount,
    int ItemCount
);

public record CreatePersonnelChecklistRequest(
    string ChecklistCode,
    string ChecklistName,
    string TargetJobRole,
    string Description,
    bool IsMandatoryForHire,
    bool IsMandatoryForDispatch
);

public record PersonnelChecklistSectionDto(
    int Id,
    int CompanyId,
    int ChecklistId,
    string SectionCode,
    string SectionName,
    int DisplayOrder,
    string Description,
    string Status
);

public record CreatePersonnelSectionRequest(
    int ChecklistId,
    string SectionCode,
    string SectionName,
    int DisplayOrder,
    string Description
);

public record PersonnelChecklistItemDto(
    int Id,
    int CompanyId,
    int SectionId,
    string SectionName,
    string ItemCode,
    string RequirementName,
    bool IsMandatory,
    bool RequiresExpirationDate,
    int ValidityPeriodMonths,
    int AlertThresholdDays,
    string AppliesToCategory,
    string Status
);

public record CreatePersonnelItemRequest(
    int SectionId,
    string ItemCode,
    string RequirementName,
    bool IsMandatory,
    bool RequiresExpirationDate,
    int ValidityPeriodMonths,
    int AlertThresholdDays,
    string AppliesToCategory
);

public record DigitalAttachmentDto(
    int Id,
    int CompanyId,
    string EntityType,
    string EntityId,
    string Folio,
    string DocumentCategory,
    string DocumentTypeName,
    string FileName,
    string FileExtension,
    string FilePath,
    long FileSizeBytes,
    DateTime? EffectiveDate,
    DateTime? ExpirationDate,
    string CoverageType,
    string PolicyNumber,
    decimal InsuranceAmount,
    string ValidationStatus,
    string ValidatedBy,
    DateTime? ValidationDate,
    string Notes,
    string FileHashSha256
);

public record CreateDigitalAttachmentRequest(
    string EntityType,
    string EntityId,
    string Folio,
    string DocumentCategory,
    string DocumentTypeName,
    string FileName,
    string FileExtension,
    DateTime? EffectiveDate,
    DateTime? ExpirationDate,
    string CoverageType,
    string PolicyNumber,
    decimal InsuranceAmount,
    string Notes
);

public record TripDocumentDto(
    int Id,
    int CompanyId,
    int TripId,
    string TripFolio,
    string DocumentCode,
    string DocumentName,
    string DocumentFolio,
    bool IsRequiredForDispatch,
    bool IsSubmitted,
    DateTime? SubmissionDate,
    string FilePath,
    bool IsValidated,
    string ValidatedBy,
    DateTime? ValidationDate,
    string ValidationNotes,
    string FileHashSha256,
    string Status
);

public record CreateTripDocumentRequest(
    int TripId,
    string TripFolio,
    string DocumentCode,
    string DocumentName,
    string DocumentFolio,
    bool IsRequiredForDispatch
);

public record ValidateTripDocumentRequest(
    int TripDocumentId,
    bool IsValidated,
    string ValidatedBy,
    string Notes
);

public record DispatchAuditEvaluationDto(
    int TripId,
    string TripFolio,
    bool IsAllowed,
    string Reason,
    IReadOnlyList<string> MissingMandatoryDocuments,
    int TotalDocuments,
    int ValidatedDocuments,
    string EvaluatedPolicy
);

public record IsoQualityKpisDto(
    int TotalActiveDocuments,
    int PendingReviewsCount,
    int ObsoleteDocumentsCount,
    int UncontrolledCopiesIssued,
    int ValidatedTripDocumentsToday,
    int BlockedDispatchCount,
    decimal DocumentComplianceRatePercentage
);

public class CreateIsoQualityDocumentValidator : AbstractValidator<CreateIsoQualityDocumentRequest>
{
    public CreateIsoQualityDocumentValidator()
    {
        RuleFor(x => x.DocumentCode)
            .NotEmpty().WithMessage("La clave de documento ISO es obligatoria.")
            .MaximumLength(30).WithMessage("La clave ISO no puede exceder 30 caracteres.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título del documento es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres.");

        RuleFor(x => x.DocumentTypeName)
            .NotEmpty().WithMessage("El tipo de documento es obligatorio.");

        RuleFor(x => x.ResponsibleAuthor)
            .NotEmpty().WithMessage("El responsable de elaboración es obligatorio.");
    }
}

public class CreateRetentionPolicyValidator : AbstractValidator<CreateRetentionPolicyRequest>
{
    public CreateRetentionPolicyValidator()
    {
        RuleFor(x => x.PolicyCode)
            .NotEmpty().WithMessage("El código de política de retención es obligatorio.");

        RuleFor(x => x.PolicyName)
            .NotEmpty().WithMessage("El nombre de la política es obligatorio.");

        RuleFor(x => x.ActiveArchiveYears)
            .GreaterThan(0).WithMessage("Los años de archivo activo deben ser mayores a cero.");
    }
}

public class IssueUncontrolledCopyValidator : AbstractValidator<IssueUncontrolledCopyRequest>
{
    public IssueUncontrolledCopyValidator()
    {
        RuleFor(x => x.IsoDocumentId)
            .GreaterThan(0).WithMessage("Debe especificar un documento ISO válido.");

        RuleFor(x => x.RequesterName)
            .NotEmpty().WithMessage("El nombre del solicitante es obligatorio.");

        RuleFor(x => x.PurposeReason)
            .NotEmpty().WithMessage("El motivo de emisión de copia no controlada es obligatorio.");

        RuleFor(x => x.CopiesIssued)
            .InclusiveBetween(1, 10).WithMessage("Las copias no controladas emitidas deben estar entre 1 y 10.");
    }
}

public class CreateDigitalAttachmentValidator : AbstractValidator<CreateDigitalAttachmentRequest>
{
    public CreateDigitalAttachmentValidator()
    {
        RuleFor(x => x.EntityType)
            .NotEmpty().WithMessage("El tipo de entidad vinculada es obligatorio.");

        RuleFor(x => x.EntityId)
            .NotEmpty().WithMessage("El identificador de la entidad es obligatorio.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("El nombre de archivo adjunto es obligatorio.");
    }
}
