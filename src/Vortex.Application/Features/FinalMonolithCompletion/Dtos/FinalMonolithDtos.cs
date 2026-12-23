using System;

namespace Vortex.Application.Features.FinalMonolithCompletion.Dtos;

public record OperationalIncidentReportDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    string IncidentType,
    string SeverityLevel,
    string Description,
    string ImmediateActionTaken,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string LocationCorridor,
    decimal EstimatedDamageCostMxn,
    string ReportedByUserId,
    DateTime IncidentDateUtc,
    string Status
);

public record CreateIncidentReportRequest(
    string IncidentFolio,
    string IncidentType,
    string SeverityLevel,
    string Description,
    string ImmediateActionTaken,
    string TractorEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string LocationCorridor,
    decimal EstimatedDamageCostMxn
);

public record VehicleInspectionChecklistDto(
    int Id,
    int CompanyId,
    string ChecklistFolio,
    string InspectionType,
    string TractorEconomicNumber,
    string InspectorName,
    decimal CurrentOdometerKm,
    bool AllTiresApproved,
    bool BrakesSystemApproved,
    bool LightsElectricalApproved,
    bool DocumentationCompleteApproved,
    int CriticalDefectsCount,
    string OverallAssessment,
    string Observations,
    DateTime InspectionDateUtc,
    string Status
);

public record CreateInspectionChecklistRequest(
    string ChecklistFolio,
    string InspectionType,
    string TractorEconomicNumber,
    string InspectorName,
    decimal CurrentOdometerKm,
    bool AllTiresApproved,
    bool BrakesSystemApproved,
    bool LightsElectricalApproved,
    bool DocumentationCompleteApproved,
    int CriticalDefectsCount,
    string OverallAssessment,
    string Observations
);

public record DigitalEvidenceAttachmentDto(
    int Id,
    int CompanyId,
    string ModuleName,
    string AssociatedRecordFolio,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string MimeType,
    string StorageRelativePath,
    string Sha256Hash,
    string DocumentCategory,
    string UploadedByUserId,
    string Status,
    DateTime CreatedAtUtc
);

public record UploadEvidenceAttachmentRequest(
    string ModuleName,
    string AssociatedRecordFolio,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string MimeType,
    string StorageRelativePath,
    string Sha256Hash,
    string DocumentCategory
);

public record UnitOfMeasurementSatDto(
    int Id,
    int CompanyId,
    string SatCode,
    string UnitName,
    string Description,
    string Symbol,
    bool IsActiveForCartaPorte
);

public record HazmatPackagingSatCatalogDto(
    int Id,
    int CompanyId,
    string SatHazmatCode,
    string HazmatName,
    string HazardClassNumber,
    string PackagingGroupCode,
    string PackagingTypeCode,
    bool RequiresSpecialAuthorizationSct,
    string Status
);

public record SavingsFundPeriodEnrollmentDto(
    int Id,
    int CompanyId,
    int SavingsPeriodYear,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeTaxIdRfc,
    decimal BiweeklyContributionAmountMxn,
    decimal CompanyMatchingPercentage,
    decimal TotalAccumulatedBalanceMxn,
    DateTime EnrollmentDateUtc,
    string Status
);

public record EnrollEmployeeSavingsFundRequest(
    int SavingsPeriodYear,
    int EmployeeId,
    string EmployeeFullName,
    string EmployeeTaxIdRfc,
    decimal BiweeklyContributionAmountMxn,
    decimal CompanyMatchingPercentage
);

public record TravelAdvanceConsolidationDto(
    int Id,
    int CompanyId,
    string ConsolidationFolio,
    int OperatorId,
    string OperatorFullName,
    int UnifiedRequestsCount,
    decimal TotalUnifiedAmountMxn,
    string DisbursementBankClabe,
    string AuthorizedByUserId,
    DateTime ConsolidatedAtUtc,
    string Status
);

public record ConsolidateTravelAdvancesRequest(
    string ConsolidationFolio,
    int OperatorId,
    string OperatorFullName,
    int UnifiedRequestsCount,
    decimal TotalUnifiedAmountMxn,
    string DisbursementBankClabe
);

public record CommercialAgreementSupplementDto(
    int Id,
    int CompanyId,
    int BaseAgreementId,
    string SupplementFolio,
    string ClientBusinessName,
    string SupplementType,
    decimal AdjustedRateMxn,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    string Notes,
    string Status
);

public record CreateAgreementSupplementRequest(
    int BaseAgreementId,
    string SupplementFolio,
    string ClientBusinessName,
    string SupplementType,
    decimal AdjustedRateMxn,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    string Notes
);

public record SystemChangelogAndHelpArticleDto(
    int Id,
    int CompanyId,
    string ArticleCode,
    string Title,
    string ModuleSection,
    string ContentHtml,
    string ReleaseVersion,
    bool IsReleaseChangelog,
    string TargetUserRole,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateHelpArticleRequest(
    string ArticleCode,
    string Title,
    string ModuleSection,
    string ContentHtml,
    string ReleaseVersion,
    bool IsReleaseChangelog,
    string TargetUserRole
);

public record FinalMonolithKpiSummaryDto(
    int OpenIncidentsCount,
    int ChecklistsConcludedTodayCount,
    int DigitalEvidencesStoredCount,
    int SavingsFundEnrolledWorkersCount,
    decimal TotalConsolidatedAdvancesMxn,
    int ActiveAgreementSupplementsCount,
    int PublishedHelpArticlesCount
);

public record UnitOfMeasurementSatLegacyDto(
    int Id,
    int CompanyId,
    string Clave,
    string Nombre,
    string NombreCorto,
    string Descripcion,
    DateTime? FechaInicioDeVigencia,
    DateTime? FechaFinDeVigencia,
    string Message
);

public record SaveUnitOfMeasurementSatRequest(
    int Id,
    string Clave,
    string Nombre,
    string? NombreCorto,
    string? Descripcion,
    DateTime? FechaInicioDeVigencia,
    DateTime? FechaFinDeVigencia,
    string? User
);
