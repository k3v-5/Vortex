using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record AccountsReceivableInvoiceDto(
    int Id,
    int CompanyId,
    string InvoiceFolio,
    string FiscalUuid,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    string AssignmentOrderFolio,
    string PodFolio,
    DateTime IssuedAtUtc,
    DateTime DueDateUtc,
    int CreditDaysAllowed,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal OutstandingBalance,
    string CurrencyCode,
    AgingBucketRange CurrentBucket,
    int OverdueDays,
    bool IsCreditBlocked,
    bool HasRetailAddenda,
    string Notes,
    DateTime CreatedAtUtc,
    List<RetailInvoiceAddendaDto> Addendas
);

public record CashFlowCollectionForecastDto(
    int Id,
    int CompanyId,
    string ForecastFolio,
    string PeriodDescription,
    DateTime CutoffDateUtc,
    DateTime ProjectedPaymentDateUtc,
    decimal TotalProjectedAmount,
    decimal TotalCollectedAmount,
    decimal VarianceAmount,
    decimal ComplianceRatePercentage,
    bool IsClosed,
    DateTime? ClosedAtUtc,
    string ClosedByUsername,
    string DigitalSealSha256,
    string Notes,
    DateTime CreatedAtUtc,
    List<CashFlowForecastDetailDto> Details
);

public record CashFlowForecastDetailDto(
    int Id,
    int CompanyId,
    int CashFlowCollectionForecastId,
    int AccountsReceivableInvoiceId,
    string InvoiceFolio,
    int CustomerId,
    string CustomerName,
    decimal ProjectedAmount,
    decimal ActualCollectedAmount,
    ForecastCollectionProbability Probability,
    CollectionChannel ExpectedChannel,
    ForecastStatus Status,
    string BankReferenceTrackingKey,
    DateTime? ReconciledAtUtc,
    string ReconciledByUsername,
    string Notes
);

public record RetailInvoiceAddendaDto(
    int Id,
    int CompanyId,
    int AccountsReceivableInvoiceId,
    string InvoiceFolio,
    RetailAddendaType AddendaType,
    string CustomerCode,
    string CustomerName,
    string PurchaseOrderNumber,
    string VendorGlnNumber,
    string DeliveryStoreOrCedisCode,
    string DockAppointmentNumber,
    bool IsSchemaValid,
    DateTime? ValidatedAtUtc,
    string ValidationNotes,
    bool IsInjectedToXml,
    DateTime? InjectedAtUtc,
    string InjectedXmlSnippet,
    List<RetailInvoiceAddendaFieldDto> Fields
);

public record RetailInvoiceAddendaFieldDto(
    int Id,
    int CompanyId,
    int RetailInvoiceAddendaId,
    string FieldKey,
    string FieldValue,
    string DataType,
    bool IsMandatory,
    string FieldDescription
);

public record BillingFrequencyRuleDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    BillingFrequency Frequency,
    int CutoffDayOfWeek,
    bool RequiresSignedPodBeforeBilling,
    bool ConsolidateMultipleTripsInSingleInvoice,
    decimal MaxConsolidatedAmountPerInvoice,
    bool IsActive,
    string Notes
);

public record AgingReportSummaryDto(
    decimal TotalCurrent0To15Days,
    decimal TotalCurrent16To30Days,
    decimal TotalOverdue1To30Days,
    decimal TotalOverdue31To60Days,
    decimal TotalOverdue61To90Days,
    decimal TotalOverdueMoreThan90Days,
    decimal TotalPortfolioBalance,
    decimal TotalOverdueBalance,
    decimal OverdueRatioPercentage,
    int TotalInvoicesCount,
    int BlockedInvoicesCount
);

public record CreateAccountsReceivableInvoiceRequest(
    int CompanyId,
    string InvoiceFolio,
    string FiscalUuid,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    string AssignmentOrderFolio,
    string PodFolio,
    DateTime IssuedAtUtc,
    int CreditDaysAllowed,
    decimal TotalAmount,
    string CurrencyCode,
    string Notes
);

public record CreateCollectionForecastRequest(
    int CompanyId,
    string PeriodDescription,
    DateTime CutoffDateUtc,
    DateTime ProjectedPaymentDateUtc,
    string Notes,
    string CreatedByUsername,
    List<int> InitialInvoiceIds
);

public record ReconcileForecastCollectionRequest(
    int ForecastDetailId,
    decimal ActualCollectedAmount,
    string BankReferenceTrackingKey,
    string ReconciledByUsername,
    string Notes
);

public record CloseCollectionForecastRequest(
    int ForecastId,
    string ClosedByUsername,
    string ClosingNotes
);

public record AttachRetailAddendaRequest(
    int AccountsReceivableInvoiceId,
    RetailAddendaType AddendaType,
    string PurchaseOrderNumber,
    string VendorGlnNumber,
    string DeliveryStoreOrCedisCode,
    string DockAppointmentNumber,
    string InjectedXmlSnippet,
    Dictionary<string, string> CustomFields
);

public record SaveBillingFrequencyRuleRequest(
    int CompanyId,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    BillingFrequency Frequency,
    int CutoffDayOfWeek,
    bool RequiresSignedPodBeforeBilling,
    bool ConsolidateMultipleTripsInSingleInvoice,
    decimal MaxConsolidatedAmountPerInvoice,
    string Notes
);

public record CollectionsDashboardSummaryDto(
    decimal TotalPortfolioBalance,
    decimal TotalOverdueBalance,
    decimal WeeklyProjectedCollectionAmount,
    decimal WeeklyActualCollectedAmount,
    decimal ForecastCompliancePercentage,
    int TotalPendingAddendasCount,
    int TotalBlockedCustomersCount,
    AgingReportSummaryDto AgingSummary
);
