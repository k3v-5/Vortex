using System;

namespace Vortex.Application.Dtos;

public record EmployeeMedicalHistoryTypeDto(
    int Id,
    int CompanyId,
    string Name,
    string Description,
    string Status,
    string Message,
    DateTime CreatedAtUtc
);

public record SaveEmployeeMedicalHistoryTypeRequest(
    int? Id,
    int CompanyId,
    string Name,
    string? Description,
    string? User
);

public record EmployeeMedicalHistorySubTypeDto(
    int Id,
    int CompanyId,
    int MedicalHistoryTypeId,
    string TypeName,
    string Name,
    bool IsRevision,
    string Status,
    string Message,
    DateTime CreatedAtUtc
);

public record SaveEmployeeMedicalHistorySubTypeRequest(
    int? Id,
    int CompanyId,
    int MedicalHistoryTypeId,
    string Name,
    bool IsRevision,
    string? User
);

public record HomeOfficeLegacyRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string PositionTitle,
    string Department,
    DateTime WorkDateUtc,
    int StartHour,
    int EndHour,
    int TotalHours,
    string Reason,
    string Activities,
    string ContactPhone,
    string ContactEmail,
    string ComputerAssetTag,
    int? AuthorizerEmailId,
    string AuthorizerEmails,
    string AuthorizerCopyEmails,
    string ApprovalStatus,
    int AuthorizationSentCount,
    DateTime? LastNotificationSentAtUtc
);

public record SaveHomeOfficeLegacyRequest(
    int? Id,
    int CompanyId,
    int EmployeeId,
    string? EmployeeNumber,
    string? EmployeeFullName,
    string? PositionTitle,
    string? Department,
    DateTime? WorkDateUtc,
    int StartHour,
    int EndHour,
    string? Reason,
    string? Activities,
    string? ContactPhone,
    string? ContactEmail,
    string? ComputerAssetTag,
    int? AuthorizerEmailId,
    string? AuthorizerEmails,
    string? AuthorizerCopyEmails,
    string? User
);

public record OvertimeLegacyRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime? HireDateUtc,
    string PositionTitle,
    string AbsenceTypeCode,
    string OvertimeType,
    DateTime ShiftDateUtc,
    int StartHour,
    int EndHour,
    int TotalHours,
    decimal HourlyRateMxn,
    decimal TotalAmountMxn,
    string Reason,
    int? AuthorizerEmailId,
    string AuthorizerEmails,
    string AuthorizerCopyEmails,
    string ApprovalStatus,
    int AuthorizationSentCount,
    DateTime? LastNotificationSentAtUtc
);

public record SaveOvertimeLegacyRequest(
    int? Id,
    int CompanyId,
    int EmployeeId,
    string? EmployeeNumber,
    string? EmployeeFullName,
    DateTime? HireDateUtc,
    string? PositionTitle,
    string? Department,
    string AbsenceTypeCode,
    string? OvertimeType,
    DateTime? ShiftDateUtc,
    int StartHour,
    int EndHour,
    decimal HourlyRateMxn,
    string? Reason,
    int? AuthorizerEmailId,
    string? AuthorizerEmails,
    string? AuthorizerCopyEmails,
    string? User
);

public record SendWorkforceAuthorizationEmailResultDto(
    int RecordId,
    string Subject,
    string Recipients,
    string CopyRecipients,
    int SentCount,
    string Message
);

public record TaxCatalogLegacyDto(
    int Id,
    int CompanyId,
    string TaxKey,
    string LongName,
    int TaxDirection,
    string TaxDirectionLabel,
    string FactorType,
    string SatTaxCode,
    decimal Percentage,
    string RateOrFee,
    int ScopeId,
    string ScopeName,
    bool DoNotCancelOnPayment,
    int? PassiveAccountId,
    string PassiveAccountNumber,
    int? PaymentAccountId,
    string PaymentAccountNumber,
    int? ActiveAccountId,
    string ActiveAccountNumber,
    int? CollectionAccountId,
    string CollectionAccountNumber,
    string Status,
    string Message
);

public record SaveTaxCatalogLegacyRequest(
    int? Id,
    int CompanyId,
    string? TaxKey,
    string LongName,
    int TaxDirection,
    string FactorType,
    string SatTaxCode,
    decimal? Percentage,
    int ScopeId,
    string? ScopeName,
    bool DoNotCancelOnPayment,
    int? PassiveAccountId,
    string? PassiveAccountNumber,
    int? PaymentAccountId,
    string? PaymentAccountNumber,
    int? ActiveAccountId,
    string? ActiveAccountNumber,
    int? CollectionAccountId,
    string? CollectionAccountNumber,
    string? User
);

public record TaxScopeCatalogItemDto(
    int Id,
    string Name
);

public record TaxAccountingLookupDto(
    int AccountId,
    string AccountNumber,
    string AccountName
);
