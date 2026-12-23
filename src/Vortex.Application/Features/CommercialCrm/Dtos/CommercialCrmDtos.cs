using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialCrm.Dtos;

public record CommercialCrmDashboardKpis(
    int TotalActiveAccounts,
    int OpenQuotationsCount,
    decimal PipelineQuotationVolumeMxn,
    int ActiveSalesAgreementsCount,
    int PendingAgreementsApprovalCount,
    int ScheduledActivitiesCount
);

public record CrmCompanyAccountDto(
    int Id,
    int CompanyId,
    string AccountCode,
    string TaxIdRfc,
    string LegalName,
    string TradeName,
    string IndustryGiro,
    string Website,
    string MainPhoneNumber,
    string MainEmail,
    int? AssignedExecutiveId,
    string? AssignedExecutiveName,
    string AccountStatus,
    int CreditTermsDays,
    decimal CreditLimitAmount,
    string OperationalNotes,
    DateTime CreatedAtUtc
);

public record CreateCrmCompanyAccountRequest(
    string AccountCode,
    string TaxIdRfc,
    string LegalName,
    string TradeName,
    string IndustryGiro,
    string? Website,
    string MainPhoneNumber,
    string MainEmail,
    int? AssignedExecutiveId,
    int CreditTermsDays,
    decimal CreditLimitAmount,
    string? OperationalNotes
);

public record UpdateCrmCompanyAccountRequest(
    int Id,
    string LegalName,
    string TradeName,
    string IndustryGiro,
    string? Website,
    string MainPhoneNumber,
    string MainEmail,
    int? AssignedExecutiveId,
    string AccountStatus,
    int CreditTermsDays,
    decimal CreditLimitAmount,
    string? OperationalNotes
);

public record CrmContactPersonDto(
    int Id,
    int CompanyId,
    int CrmCompanyAccountId,
    string FirstName,
    string LastName,
    string JobTitle,
    string Department,
    string EmailAddress,
    string PhoneNumber,
    string MobileNumber,
    string DecisionLevel,
    bool IsPrimaryContact
);

public record RegisterCrmContactRequest(
    int CrmCompanyAccountId,
    string FirstName,
    string LastName,
    string JobTitle,
    string Department,
    string EmailAddress,
    string PhoneNumber,
    string MobileNumber,
    string DecisionLevel,
    bool IsPrimaryContact
);

public record CrmExecutiveAccountDto(
    int Id,
    int CompanyId,
    string EmployeeNumber,
    string FullName,
    string CorporateEmail,
    string PhoneNumber,
    decimal MonthlySalesQuota,
    decimal CommissionPercentage,
    bool IsActive
);

public record RegisterCrmExecutiveRequest(
    string EmployeeNumber,
    string FullName,
    string CorporateEmail,
    string PhoneNumber,
    decimal MonthlySalesQuota,
    decimal CommissionPercentage
);

public record CommercialFreightQuotationDto(
    int Id,
    int CompanyId,
    string FolioNumber,
    int CrmCompanyAccountId,
    string AccountName,
    int? ExecutiveId,
    string? ExecutiveName,
    DateTime QuotationDate,
    DateTime ExpirationDate,
    string OriginCity,
    string DestinationCity,
    decimal DistanceKm,
    string VehicleConfiguration,
    bool IsHazMat,
    bool IsRefrigerated,
    bool RequiresCofepris,
    decimal BaseFreightCharge,
    decimal EstimatedDieselCost,
    decimal EstimatedTollsCost,
    decimal SpecialChargesAmount,
    decimal MarginPercentage,
    decimal SubtotalAmount,
    decimal VatTaxAmount,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    string CurrencyCode,
    string QuotationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? LegalTermsConditions,
    string? AuditTokenHash,
    List<CommercialQuotationItemDto> Items
);

public record CommercialQuotationItemDto(
    int Id,
    int CommercialFreightQuotationId,
    string ItemCode,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    decimal TotalLineAmount,
    bool IsTaxable
);

public record CreateFreightQuotationRequest(
    int CrmCompanyAccountId,
    int? ExecutiveId,
    string OriginCity,
    string DestinationCity,
    decimal DistanceKm,
    string VehicleConfiguration,
    bool IsHazMat,
    bool IsRefrigerated,
    bool RequiresCofepris,
    decimal BaseFreightCharge,
    decimal EstimatedDieselCost,
    decimal EstimatedTollsCost,
    decimal SpecialChargesAmount,
    decimal MarginPercentage,
    string? LegalTermsConditions,
    List<CreateQuotationItemRequest>? Items
);

public record CreateQuotationItemRequest(
    string ItemCode,
    string Description,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitPrice,
    bool IsTaxable
);

public record AuthorizeQuotationRequest(
    int QuotationId,
    string AuthorizedBy,
    string? Comments
);

public record SimulateFreightPricingRequest(
    decimal DistanceKm,
    string VehicleConfiguration,
    bool IsHazMat,
    bool IsRefrigerated,
    bool RequiresCofepris,
    decimal TargetMarginPercentage
);

public record SimulatedPricingResult(
    decimal RecommendedFreightCharge,
    decimal EstimatedDieselCost,
    decimal EstimatedTollsCost,
    decimal MinimumAcceptableMarginPercentage,
    decimal ProjectedMarginAmount,
    decimal Subtotal,
    decimal VatTax,
    decimal VatRetention,
    decimal TotalMxn,
    bool RequiresExecutiveApproval
);

public record CommercialSalesAgreementDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int CrmCompanyAccountId,
    string AccountName,
    string AgreementTitle,
    DateTime ValidFrom,
    DateTime ValidTo,
    decimal AgreedFreightRate,
    string RateType,
    bool RequiresCofeprisValidation,
    string? CofeprisSector,
    string? SanitaryRegistrationNumber,
    string AgreementStatus,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    string? ApprovalComments,
    string? SecurityTokenSha256
);

public record CreateSalesAgreementRequest(
    int CrmCompanyAccountId,
    string AgreementTitle,
    DateTime ValidFrom,
    DateTime ValidTo,
    decimal AgreedFreightRate,
    string RateType,
    bool RequiresCofeprisValidation,
    string? CofeprisSector,
    string? SanitaryRegistrationNumber
);

public record AuthorizeSalesAgreementRequest(
    int AgreementId,
    string ApprovedBy,
    string? Comments
);

public record CrmActivityScheduleDto(
    int Id,
    int CompanyId,
    int CrmCompanyAccountId,
    string AccountName,
    int? ExecutiveId,
    string? ExecutiveName,
    string ActivityType,
    string Subject,
    string Description,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string ActivityStatus,
    string? OutcomeNotes
);

public record ScheduleCrmActivityRequest(
    int CrmCompanyAccountId,
    int? ExecutiveId,
    string ActivityType,
    string Subject,
    string Description,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc
);

public record CompleteCrmActivityRequest(
    int ActivityId,
    string OutcomeNotes
);
