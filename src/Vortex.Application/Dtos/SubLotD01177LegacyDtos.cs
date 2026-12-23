using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L944 brwOrdenCompraProveedor.aspx ──

public sealed record VendorPurchaseOrderBrowseLegacyDto(
    int Id,
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    string SupplierName,
    string RequesterName,
    string AssignedUser,
    DateTime OrderDateUtc,
    string Status,
    int ItemCount,
    decimal SubtotalAmount,
    decimal TotalAmount,
    bool EmailSent);

public sealed record SaveVendorPurchaseOrderBrowseLegacyRequest(
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    string SupplierName,
    string RequesterName,
    string AssignedUser,
    DateTime OrderDateUtc,
    int ItemCount,
    decimal SubtotalAmount,
    decimal TotalAmount,
    string Status = "REGISTRADA",
    bool EmailSent = false,
    string? User = null);

// ── L945 & L946 brwOrdenesMttoPendienteFacturar[_v2].aspx ──

public sealed record BillableMaintenanceOrderLegacyDto(
    int Id,
    int CompanyId,
    int MaintenanceOrderId,
    string EconomicNumber,
    string WorkshopName,
    int ClientId,
    string ClientName,
    bool IsExternalClient,
    DateTime OrderDateUtc,
    decimal QuotedHours,
    decimal LaborAndPartsTotal,
    string BillingStatus,
    int? GeneratedInvoiceId,
    string? GeneratedInvoiceFolio,
    string? BillingMode);

public sealed record BillableMaintenanceExcelExportRowDto(
    int MaintenanceOrderId,
    string EconomicNumber,
    string WorkshopName,
    DateTime OrderDateUtc,
    decimal LaborAndPartsTotal,
    string BillingStatus);

public sealed record SaveBillableMaintenanceOrderLegacyRequest(
    int CompanyId,
    int MaintenanceOrderId,
    string EconomicNumber,
    string WorkshopName,
    int ClientId,
    string ClientName,
    bool IsExternalClient,
    DateTime OrderDateUtc,
    decimal QuotedHours,
    decimal LaborAndPartsTotal,
    string? User = null);

public sealed record UpdateMaintenanceOrderQuotedHoursLegacyRequest(
    int CompanyId,
    int RecordId,
    decimal QuotedHours,
    string? User = null);

public sealed record SendMaintenanceOrdersToBillingLegacyRequest(
    int CompanyId,
    List<int> RecordIds,
    string BillingMode,
    int? ClientId = null,
    string? User = null);

public sealed record SendMaintenanceOrdersToBillingResultLegacyDto(
    int BilledOrdersCount,
    List<int> GeneratedInvoiceIds,
    List<BillableMaintenanceOrderLegacyDto> UpdatedOrders);

// ── L947 brwPagosMasivos.aspx ──

public sealed record MassPaymentCandidateInvoiceLegacyDto(
    int Id,
    int CompanyId,
    int InvoiceId,
    string InvoiceFolio,
    int ClientId,
    string ClientName,
    string CurrencyCode,
    decimal TotalAmount,
    decimal PendingBalance,
    int? BankAccountId,
    string? SatPaymentForm,
    DateTime? DepositTimestampUtc,
    string? PaymentBatchFolio,
    string PaymentStatus);

public sealed record SaveMassPaymentCandidateInvoiceLegacyRequest(
    int CompanyId,
    int InvoiceId,
    string InvoiceFolio,
    int ClientId,
    string ClientName,
    decimal TotalAmount,
    decimal PendingBalance,
    string CurrencyCode = "MXN",
    string? User = null);

public sealed record GenerateMassPaymentsLegacyRequest(
    int CompanyId,
    int ClientId,
    int BankAccountId,
    string SatPaymentForm,
    DateTime DepositTimestampUtc,
    List<int> InvoiceRecordIds,
    string? User = null);

public sealed record GenerateMassPaymentsResultLegacyDto(
    string Message,
    string PaymentBatchFolio,
    int PaidInvoicesCount,
    decimal TotalPaidAmount,
    List<MassPaymentCandidateInvoiceLegacyDto> UpdatedInvoices);

// ── L948 brwPagosPendientesConPoliza.aspx ──

public sealed record DirectDepositPendingPolicyLegacyDto(
    int Id,
    int CompanyId,
    int DepositId,
    DateTime DepositDateUtc,
    string Status,
    string BeneficiaryName,
    string BeneficiaryAccount,
    string OwnAccount,
    decimal Amount,
    string RequesterName,
    string BankReference,
    int? AccountingPolicyId,
    DateTime? PolicyGeneratedAtUtc,
    bool ShowPayButton,
    bool ShowPolicyColumn);

public sealed record DirectDepositPendingPolicySummaryLegacyDto(
    DateTime DefaultWindowStartUtc,
    DateTime DefaultWindowEndUtc,
    int TotalRows,
    decimal TotalAmount,
    List<DirectDepositPendingPolicyLegacyDto> Items);

public sealed record SaveDirectDepositPendingPolicyLegacyRequest(
    int CompanyId,
    int DepositId,
    DateTime DepositDateUtc,
    string BeneficiaryName,
    string BeneficiaryAccount,
    string OwnAccount,
    decimal Amount,
    string RequesterName,
    string BankReference,
    string Status = "PENDIENTE",
    string? User = null);

// ── L949 brwPanelMonitoreo.aspx ──

public sealed record MonitoringPanelCardRowLegacyDto(
    int Id,
    string SlotTitle1,
    string SlotValue1,
    bool Slot1Visible,
    string SlotTitle2,
    string SlotValue2,
    bool Slot2Visible,
    string SlotTitle3,
    string SlotValue3,
    bool Slot3Visible,
    string SlotTitle4,
    string SlotValue4,
    bool Slot4Visible,
    int SortOrder);

public sealed record MonitoringPanelSummaryRowLegacyDto(
    int Id,
    string SummaryCategory,
    int SummaryCount,
    int SortOrder);

public sealed record MonitoringPanelDashboardLegacyDto(
    List<MonitoringPanelCardRowLegacyDto> PanelCards,
    List<MonitoringPanelSummaryRowLegacyDto> SummaryRows);

public sealed record SaveMonitoringPanelIndicatorLegacyRequest(
    int CompanyId,
    string SectionType,
    string SlotTitle1,
    string SlotValue1,
    string SlotTitle2 = "",
    string SlotValue2 = "",
    string SlotTitle3 = "",
    string SlotValue3 = "",
    string SlotTitle4 = "",
    string SlotValue4 = "",
    string SummaryCategory = "",
    int SummaryCount = 0,
    int SortOrder = 0,
    string? User = null);

public sealed record MonitoringPanelIndicatorRecordDto(
    int Id,
    int CompanyId,
    string SectionType,
    string SlotTitle1,
    string SlotValue1,
    string SlotTitle2,
    string SlotValue2,
    string SlotTitle3,
    string SlotValue3,
    string SlotTitle4,
    string SlotValue4,
    string SummaryCategory,
    int SummaryCount,
    int SortOrder);
