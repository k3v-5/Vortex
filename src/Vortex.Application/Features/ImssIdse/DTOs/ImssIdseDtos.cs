namespace Vortex.Application.Features.ImssIdse.DTOs;

public record ImssIdseSummaryKpiDto(
    int TotalAltasPendientes,
    int TotalBajasPendientes,
    int TotalModificacionesPendientes,
    int TotalLotesGenerados,
    int TotalUsuariosActivos,
    int TotalReportesProgramados
);

public record ImssAfiliatoryMovementDto(
    int Id,
    int CompanyId,
    int WorkerId,
    string WorkerFullName,
    string EmployerRegistrationNumber,
    string EmployerRegistrationCheckDigit,
    string SocialSecurityNumber,
    string NssCheckDigit,
    string Curp,
    string Rfc,
    string MovementType,
    decimal IntegratedDailySalary,
    DateTime MovementDate,
    string MedicalUnitClinic,
    string SubdelegationGuide,
    int WorkerTypeCode,
    int SalaryTypeCode,
    int WorkingDayTypeCode,
    string Status,
    int? BatchHeaderId,
    string DispmagFormattedLine,
    string DigitalSignatureHash,
    string? IdseReceiptFolio,
    DateTime CreatedAtUtc
);

public record RegisterAfiliatoryMovementRequest(
    int CompanyId,
    int WorkerId,
    string WorkerFullName,
    string EmployerRegistrationNumber,
    string SocialSecurityNumber,
    string Curp,
    string Rfc,
    string MovementType,
    decimal IntegratedDailySalary,
    DateTime MovementDate,
    string MedicalUnitClinic,
    string SubdelegationGuide,
    int WorkerTypeCode = 0,
    int SalaryTypeCode = 1,
    int WorkingDayTypeCode = 0
);

public record GenerateDispmagBatchRequest(
    int CompanyId,
    List<int> MovementIds,
    string MovementType
);

public record ImssIdseBatchResultDto(
    int Id,
    string BatchFolio,
    string BatchMovementType,
    int TotalRecords,
    decimal TotalSdiSum,
    string DispmagFileName,
    string FileSha256Checksum,
    string RawFileContent,
    string Status,
    DateTime CreatedAtUtc
);

public record AppUserDto(
    int Id,
    int CompanyId,
    string Username,
    string Email,
    string FullName,
    string ProfileRole,
    bool IsActive,
    DateTime PasswordExpiresAtUtc,
    bool MustChangePassword,
    bool RequiresTwoFactor,
    DateTime? LastLoginUtc,
    string DepartmentName,
    string? LinkedWorkerId
);

public record CreateOrUpdateAppUserRequest(
    int? Id,
    int CompanyId,
    string Username,
    string Email,
    string FullName,
    string ProfileRole,
    string? Password,
    string DepartmentName,
    string? LinkedWorkerId,
    bool RequiresTwoFactor = false,
    bool IsActive = true
);

public record UserAutomaticReportScheduleDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string ReportKey,
    string ReportTitle,
    string CronExpression,
    string CronDescription,
    string OutputFormat,
    string RecipientEmails,
    DateTime? LastRunAtUtc,
    DateTime? NextRunAtUtc,
    bool IsActive,
    string EventTriggerType
);

public record CreateReportScheduleRequest(
    int CompanyId,
    int UserId,
    string Username,
    string ReportKey,
    string ReportTitle,
    string CronExpression,
    string CronDescription,
    string OutputFormat,
    string RecipientEmails,
    string EventTriggerType = "CRON"
);

public record UserOperationalKpiMetricDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string MetricCategory,
    int OperationsHandledCount,
    decimal AverageProcessingTimeMinutes,
    decimal SlaComplianceRatePercentage,
    string EvaluationPeriod
);

public record GenericReportExecutionDto(
    int Id,
    int CompanyId,
    string ReportKey,
    string ReportName,
    string ExecutedBy,
    DateTime ExecutedAtUtc,
    string OutputFormat,
    string DocumentSha256Hash,
    long FileSizeBytes,
    int ExecutionDurationMs,
    string Status
);

public record MonthlyCollectionCutoffDto(
    int ExecutiveUserId,
    string ExecutiveName,
    string Period,
    int TotalAssignedInvoices,
    decimal TotalAmountReceivable,
    decimal CollectedAmount,
    decimal OutstandingBalance,
    decimal CollectionEfficiencyRate
);
