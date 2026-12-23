using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.CommercialPortal.DTOs;

public record CommercialAccountDto(
    int Id,
    int CompanyId,
    string AccountCode,
    string LegalBusinessName,
    string CommercialTradeName,
    string TaxIdRfc,
    string FiscalRegimeCode,
    string PostalCode,
    string FiscalAddress,
    CommercialAccountType AccountType,
    CommercialHomologationStatus HomologationStatus,
    decimal CreditLimitAmount,
    int CreditDaysAllowed,
    decimal CurrentBalanceDue,
    bool IsCreditBlocked,
    string? CreditBlockReason,
    bool HasPortalAccessEnabled,
    string PrimaryContactName,
    string PrimaryEmail,
    string PrimaryPhone,
    string? DefaultCurrency,
    string? Notes,
    DateTime CreatedAtUtc
);

public record PortalUserAccessDto(
    int Id,
    int CompanyId,
    int CommercialAccountId,
    string CommercialAccountName,
    string Username,
    string FullName,
    string Email,
    PortalUserRole UserRole,
    bool IsActive,
    bool IsMfaRequired,
    DateTime? LastLoginAtUtc,
    string? AssignedExecutiveEmployeeName,
    string? PhoneNumber,
    DateTime CreatedAtUtc
);

public record DeliveryEvidenceDto(
    int Id,
    int CompanyId,
    int CommercialAccountId,
    string CommercialAccountName,
    string EvidenceFolio,
    string ShippingOrderFolio,
    string? InvoiceFolio,
    EvidenceType EvidenceType,
    string FileName,
    string StorageUrl,
    string FileSha256Hash,
    DateTime DeliveryTimestampUtc,
    string ReceiverPersonName,
    string? DeliveryLocationAddress,
    decimal? Latitude,
    decimal? Longitude,
    bool IsVerified,
    string? VerifiedBy,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CommercialIncidentDto(
    int Id,
    int CompanyId,
    int CommercialAccountId,
    string CommercialAccountName,
    string Folio,
    string Title,
    string IncidentCategory,
    IncidentSeverity Severity,
    CommercialIncidentStatus Status,
    string? AssociatedOrderOrInvoiceFolio,
    string ReportedBy,
    string IncidentDescription,
    string? AssignedRepresentativeName,
    string? ResolutionNotes,
    DateTime? ResolvedAtUtc,
    decimal? FinancialImpactAmount,
    DateTime CreatedAtUtc
);

public record ClientBillingRequirementDto(
    int Id,
    int CompanyId,
    int CommercialAccountId,
    string CommercialAccountName,
    bool RequiresPurchaseOrderRef,
    bool RequiresDeliveryProofPod,
    bool RequiresXmlAddenda,
    string? AddendaIdentifier,
    string DefaultCfdiUsageCode,
    string DefaultPaymentMethodCode,
    string DefaultPaymentTypeCode,
    bool RequiresAdvanceCopyByEmail,
    string NotificationEmails,
    string? SpecificBillingInstructions,
    DateTime CreatedAtUtc
);

public record CommercialStatementItemDto(
    int Id,
    int CompanyId,
    int CommercialAccountId,
    string CommercialAccountName,
    string DocumentFolio,
    string DocumentType,
    DateTime IssueDateUtc,
    DateTime DueDateUtc,
    decimal TotalAmount,
    decimal OutstandingBalance,
    string Currency,
    int DaysOverdue,
    string Status,
    string? UuidFiscal
);

public record CommercialPortalSummaryKpisDto(
    int TotalActiveAccountsCount,
    int TotalPortalUsersCount,
    int TotalEvidencesRegisteredCount,
    int OpenIncidentsCount,
    decimal TotalReceivablesBalance,
    decimal TotalOverdueBalance,
    int OverdueAccountsCount
);

public record CreateCommercialAccountRequest(
    string AccountCode,
    string LegalBusinessName,
    string CommercialTradeName,
    string TaxIdRfc,
    string FiscalRegimeCode,
    string PostalCode,
    string FiscalAddress,
    CommercialAccountType AccountType,
    decimal CreditLimitAmount,
    int CreditDaysAllowed,
    string PrimaryContactName,
    string PrimaryEmail,
    string PrimaryPhone,
    string? DefaultCurrency,
    string? Notes
);

public record UpdateCommercialAccountCreditRequest(
    int AccountId,
    decimal CreditLimitAmount,
    int CreditDaysAllowed,
    bool IsCreditBlocked,
    string? CreditBlockReason
);

public record RegisterPortalUserAccessRequest(
    int CommercialAccountId,
    string Username,
    string FullName,
    string Email,
    string InitialPassword,
    PortalUserRole UserRole,
    bool IsMfaRequired,
    string? AssignedExecutiveEmployeeName,
    string? PhoneNumber
);

public record UploadDeliveryEvidenceRequest(
    int CommercialAccountId,
    string ShippingOrderFolio,
    string? InvoiceFolio,
    EvidenceType EvidenceType,
    string FileName,
    string StorageUrl,
    string ReceiverPersonName,
    string? DeliveryLocationAddress,
    decimal? Latitude,
    decimal? Longitude,
    string? Notes
);

public record ReportCommercialIncidentRequest(
    int CommercialAccountId,
    string Title,
    string IncidentCategory,
    IncidentSeverity Severity,
    string? AssociatedOrderOrInvoiceFolio,
    string ReportedBy,
    string IncidentDescription,
    decimal? FinancialImpactAmount
);

public record ResolveCommercialIncidentRequest(
    int IncidentId,
    string ResolutionNotes,
    CommercialIncidentStatus FinalStatus
);

public record SetClientBillingRequirementRequest(
    int CommercialAccountId,
    bool RequiresPurchaseOrderRef,
    bool RequiresDeliveryProofPod,
    bool RequiresXmlAddenda,
    string? AddendaIdentifier,
    string DefaultCfdiUsageCode,
    string DefaultPaymentMethodCode,
    string DefaultPaymentTypeCode,
    bool RequiresAdvanceCopyByEmail,
    string NotificationEmails,
    string? SpecificBillingInstructions
);
