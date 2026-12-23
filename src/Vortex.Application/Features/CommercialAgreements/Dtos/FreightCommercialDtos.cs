using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialAgreements.Dtos;

public record FreightCommercialKpisDto(
    int ActiveAgreementsCount,
    decimal TotalAvailableDepositsMxn,
    int PendingAuthorizationsCount,
    decimal TotalCreditNotesAvailableMxn,
    decimal TotalAppliedThisMonthMxn
);

public record CommercialAgreementProductDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string ProductCode,
    string ProductName,
    string SatProductCode,
    string CargoSector,
    string TemperatureControl,
    decimal AgreedUnitRateMxn,
    string BillingUnit,
    bool RequiresCofeprisPermit,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateCommercialAgreementProductRequest(
    int CommercialAgreementId,
    string ProductCode,
    string ProductName,
    string SatProductCode,
    string CargoSector,
    string TemperatureControl,
    decimal AgreedUnitRateMxn,
    string BillingUnit,
    bool RequiresCofeprisPermit,
    string Notes
);

public record CommercialAgreementAddendumFolioDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string FolioNumber,
    string AddendumDescription,
    int AddendumVersion,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal AdjustedFuelBasePriceMxn,
    decimal GeneralRateAdjustmentPercentage,
    string Status,
    string ApprovedBy,
    DateTime? ApprovedAtUtc,
    DateTime CreatedAtUtc
);

public record CreateCommercialAgreementAddendumFolioRequest(
    int CommercialAgreementId,
    string FolioNumber,
    string AddendumDescription,
    int AddendumVersion,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal AdjustedFuelBasePriceMxn,
    decimal GeneralRateAdjustmentPercentage,
    string Status
);

public record CommercialAgreementApprovalLogDto(
    int Id,
    int CompanyId,
    int CommercialAgreementId,
    string AgreementFolio,
    string CustomerName,
    decimal AgreedFreightRateMxn,
    decimal TargetProfitMarginPercentage,
    string ApprovalLevelRequired,
    string Decision,
    string ReviewerComments,
    string ReviewerUserName,
    DateTime? DecidedAtUtc,
    DateTime CreatedAtUtc
);

public record EvaluateAgreementApprovalRequest(
    int CommercialAgreementId,
    string AgreementFolio,
    string CustomerName,
    decimal AgreedFreightRateMxn,
    decimal TargetProfitMarginPercentage,
    string Decision,
    string ReviewerComments
);

public record CustomerFreightDepositDto(
    int Id,
    int CompanyId,
    string DepositFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string DepositType,
    string BankAccountName,
    string BankReferenceTrackingCode,
    string PaymentMethod,
    string Currency,
    decimal TotalDepositAmountMxn,
    decimal AppliedAmountMxn,
    decimal RefundedAmountMxn,
    decimal AvailableBalanceMxn,
    DateTime DepositDateUtc,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateCustomerFreightDepositRequest(
    string DepositFolio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string DepositType,
    string BankAccountName,
    string BankReferenceTrackingCode,
    string PaymentMethod,
    string Currency,
    decimal TotalDepositAmountMxn,
    DateTime DepositDateUtc,
    string Notes
);

public record CustomerFreightDepositRefundDto(
    int Id,
    int CompanyId,
    int CustomerFreightDepositId,
    string RefundFolio,
    int CustomerId,
    string CustomerName,
    decimal RefundAmountMxn,
    string SourceBankAccountName,
    string CustomerDestinationAccountClabe,
    string SpeiTrackingKey,
    string RefundReason,
    string Status,
    string AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc
);

public record CreateCustomerFreightDepositRefundRequest(
    int CustomerFreightDepositId,
    string RefundFolio,
    int CustomerId,
    string CustomerName,
    decimal RefundAmountMxn,
    string SourceBankAccountName,
    string CustomerDestinationAccountClabe,
    string SpeiTrackingKey,
    string RefundReason
);

public record CommercialCreditNoteReasonDto(
    int Id,
    int CompanyId,
    string ReasonCode,
    string ReasonDescription,
    string SatConceptCode,
    string Category,
    bool RequiresOperationalClaimReport,
    decimal MaxAllowedPercentageWithoutDualApproval,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateCommercialCreditNoteReasonRequest(
    string ReasonCode,
    string ReasonDescription,
    string SatConceptCode,
    string Category,
    bool RequiresOperationalClaimReport,
    decimal MaxAllowedPercentageWithoutDualApproval
);

public record CommercialFreightCreditNoteDto(
    int Id,
    int CompanyId,
    string CreditNoteFolio,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    int ReasonId,
    string ReasonCode,
    string ReasonDescription,
    int? RelatedInvoiceId,
    string RelatedInvoiceFolio,
    string FiscalUuid,
    decimal SubtotalMxn,
    decimal VatAmountMxn,
    decimal RetentionVatAmountMxn,
    decimal TotalAmountMxn,
    decimal AppliedAmountMxn,
    decimal AvailableBalanceMxn,
    string Status,
    bool RequiresDualApproval,
    string ApprovedBy,
    DateTime? ApprovedAtUtc,
    DateTime CreatedAtUtc
);

public record CreateCommercialFreightCreditNoteRequest(
    string CreditNoteFolio,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    int ReasonId,
    string ReasonCode,
    string ReasonDescription,
    int? RelatedInvoiceId,
    string RelatedInvoiceFolio,
    decimal SubtotalMxn,
    decimal VatAmountMxn,
    decimal RetentionVatAmountMxn,
    decimal TotalAmountMxn
);

public record FreightInvoicePaymentApplicationDto(
    int Id,
    int CompanyId,
    string ApplicationFolio,
    int CustomerId,
    string CustomerName,
    string SourceType,
    int? SourceDepositId,
    int? SourceCreditNoteId,
    string SourceFolio,
    decimal TotalAppliedAmountMxn,
    DateTime ApplicationDateUtc,
    string BankReferenceTrackingCode,
    string Status,
    string Notes,
    IReadOnlyList<FreightInvoicePaymentApplicationDetailDto> Details,
    DateTime CreatedAtUtc
);

public record FreightInvoicePaymentApplicationDetailDto(
    int Id,
    int CompanyId,
    int FreightInvoicePaymentApplicationId,
    int FreightInvoiceId,
    string InvoiceFolio,
    string InvoiceFiscalUuid,
    decimal PreviousInvoiceBalanceMxn,
    decimal AppliedAmountMxn,
    decimal RemainingInvoiceBalanceMxn,
    int InstallmentNumber,
    DateTime ApplicationDateUtc
);

public record CreateFreightInvoicePaymentApplicationRequest(
    string ApplicationFolio,
    int CustomerId,
    string CustomerName,
    string SourceType,
    int? SourceDepositId,
    int? SourceCreditNoteId,
    string SourceFolio,
    decimal TotalAppliedAmountMxn,
    DateTime ApplicationDateUtc,
    string BankReferenceTrackingCode,
    string Notes,
    List<CreateFreightInvoicePaymentApplicationDetailRequest> Details
);

public record CreateFreightInvoicePaymentApplicationDetailRequest(
    int FreightInvoiceId,
    string InvoiceFolio,
    string InvoiceFiscalUuid,
    decimal PreviousInvoiceBalanceMxn,
    decimal AppliedAmountMxn,
    int InstallmentNumber
);

public record OrderClassificationDto(
    int Id,
    int CompanyId,
    string Name,
    bool IsTransfer,
    bool IsActive,
    string Message
);

public record SaveOrderClassificationRequest(
    int Id,
    string Nombre,
    bool IsTransfer,
    string? User
);

public record CustomerTransferClientDto(
    int Id,
    int CompanyId,
    string Codigo,
    string Nombre,
    string? Rfc,
    int? IdFabricante,
    string? Fabricante,
    bool IsActive,
    string Message
);

public record SaveCustomerTransferClientRequest(
    int Id,
    string Codigo,
    string Nombre,
    int? Fabricante,
    string? Rfc,
    string? User
);

public record ProductCodeSequenceConfigDto(
    int Id,
    int CompanyId,
    string Tipo,
    string SerieCapturada,
    bool Rellena,
    int CantidadDigitos,
    int ValorInicial,
    string? IdPalabraDinamica,
    string Message
);

public record SaveProductCodeConfigRequest(
    int Id,
    string Tipo,
    string? SerieCapturada,
    bool Rellena,
    string? CantidadDigitos,
    string? ValorInicial,
    string? IdPalabraDinamica,
    string? User
);

public record CreditNoteConceptLegacyDto(
    int Id,
    int CompanyId,
    string NombreConcepto,
    string CodigoSat,
    string Message
);

public record SaveCreditNoteConceptLegacyRequest(
    int Id,
    string NombreConcepto,
    string? CodigoSat,
    string? User
);
