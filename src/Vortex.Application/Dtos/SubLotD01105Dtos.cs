using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record LegacyTiAssigneeUserDto(
    int Id,
    string UserName,
    string FullName,
    string Email
);

public record LegacyTiTicketAttachmentDto(
    int AttachmentId,
    int TicketId,
    string FileName,
    string FileExtension,
    string DocumentType,
    long FileSizeBytes,
    string ContentBase64,
    string CreatedBy,
    DateTime CreatedAtUtc
);

public record LegacyTiTicketDetailDto(
    int TicketId,
    int CompanyId,
    string TicketFolio,
    string Title,
    string Description,
    string Priority,
    string Status,
    string RequesterUserName,
    string AssignedToUserName,
    int EstimatedHours,
    string ServiceLevelCode,
    DateTime? CommitmentDateUtc,
    DateTime? ScheduledDateUtc,
    IReadOnlyList<LegacyTiTicketAttachmentDto> Attachments,
    DateTime CreatedAtUtc
);

public record SaveLegacyTiTicketDetailRequest(
    int TicketId,
    int CompanyId,
    string Title,
    string Description,
    DateTime? ScheduledDateUtc,
    DateTime? CommitmentDateUtc,
    string? AssignedToUserName,
    int EstimatedHours,
    string ServiceLevelCode,
    string? User = null
);

public record UploadLegacyTiTicketAttachmentRequest(
    int TicketId,
    int CompanyId,
    string FileName,
    string? DocumentType,
    string ContentBase64,
    string? User = null
);

public record TimeOffEmployeeInfoDto(
    int EmployeeId,
    string EmployeeNumber,
    string FullName,
    DateTime? HireDateUtc,
    string PositionTitle,
    string Department,
    bool IsEligibleForTimeOff,
    bool ShowHrGrid,
    string Message
);

public record IncidentAuthorizationEmailOptionDto(
    int Id,
    string PositionTitle,
    string EmailsCsv,
    bool CopyOnAutomatic
);

public record SaveIncidentAuthorizationEmailRequest(
    int? Id,
    int CompanyId,
    string PositionTitle,
    string EmailsCsv,
    bool CopyOnAutomatic,
    string? User = null
);

public record TimeOffLegacyRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string PositionTitle,
    string Department,
    DateTime? HireDateUtc,
    DateTime PermissionDateUtc,
    string SubType,
    string Reason,
    int StartHour,
    int EndHour,
    int TotalHours,
    int? AuthorizerEmailId,
    string AuthorizerEmails,
    string AuthorizerCopyEmails,
    string ApprovalStatus,
    bool ChiefAuthorized,
    bool HrAuthorized,
    int AuthorizationSentCount,
    DateTime? LastNotificationSentAtUtc
);

public record SaveTimeOffLegacyRequest(
    int? Id,
    int CompanyId,
    int EmployeeId,
    string? EmployeeNumber,
    string? EmployeeFullName,
    string? PositionTitle,
    string? Department,
    DateTime? HireDateUtc,
    DateTime? PermissionDateUtc,
    int StartHour,
    int EndHour,
    string? Reason,
    int? AuthorizerEmailId,
    string? AuthorizerEmails,
    string? AuthorizerCopyEmails,
    string? User = null
);

public record DeauthorizeTimeOffLegacyRequest(
    int CompanyId,
    int Id,
    string? AuthorizationLevel,
    string? User = null
);

public record UnitAssetTypeCatalogDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string SubType,
    string Description,
    string Status
);

public record SaveUnitAssetTypeCatalogRequest(
    int? Id,
    int CompanyId,
    string Code,
    string Name,
    string SubType,
    string? Description,
    string? User = null
);

public record SettlementSupportTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string ConceptDescription,
    int? ExpenseConceptId,
    string Status
);

public record SaveSettlementSupportTypeRequest(
    int? Id,
    int CompanyId,
    string Code,
    string ConceptDescription,
    int? ExpenseConceptId,
    string? User = null
);

public record DailyCurrencyRateLegacyDto(
    int Id,
    int CompanyId,
    DateTime RateDateUtc,
    decimal PesosPerDollar,
    decimal SaleRate,
    decimal PurchaseRate,
    decimal OperatorPayRate,
    decimal FixRate,
    decimal FlRate,
    string Status
);

public record SaveDailyCurrencyRateLegacyRequest(
    int? Id,
    int CompanyId,
    DateTime RateDateUtc,
    decimal PesosPerDollar,
    decimal SaleRate,
    decimal PurchaseRate,
    decimal OperatorPayRate,
    decimal FixRate,
    decimal FlRate,
    string? User = null
);

public record ExchangeHouseAverageRateDto(
    int Id,
    int AverageExchangeRateHeaderId,
    DateTime RateDateUtc,
    string ExchangeHouseName,
    decimal ExchangeRate,
    string Status
);

public record AverageExchangeRateHeaderDto(
    int Id,
    int CompanyId,
    DateTime RateDateUtc,
    string Code,
    decimal AverageExchangeRate,
    string Status,
    IReadOnlyList<ExchangeHouseAverageRateDto> ExchangeHouses
);

public record SaveAverageExchangeRateHeaderRequest(
    int? Id,
    int CompanyId,
    DateTime RateDateUtc,
    string Code,
    decimal? InitialAverageRate,
    string? User = null
);

public record SaveExchangeHouseRateItemRequest(
    int? Id,
    int CompanyId,
    int AverageExchangeRateHeaderId,
    DateTime RateDateUtc,
    string ExchangeHouseName,
    decimal ExchangeRate,
    string? User = null
);
