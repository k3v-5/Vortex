using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L938 brwnotificaciones.aspx ──

public sealed record PendingTaskNotificationRowLegacyDto(
    int Id,
    int CompanyId,
    string UserLogin,
    int PendingCount,
    string Description,
    string LinkUrl,
    string ScreenCode,
    string PriorityLevel);

public sealed record PendingTaskNotificationsSummaryLegacyDto(
    string UserLogin,
    int TotalPendingCount,
    List<PendingTaskNotificationRowLegacyDto> Items);

public sealed record SavePendingTaskNotificationLegacyRequest(
    int CompanyId,
    string UserLogin,
    int PendingCount,
    string Description,
    string LinkUrl,
    string ScreenCode,
    string PriorityLevel = "MEDIA",
    int SortOrder = 0,
    string? User = null);

// ── L939 brwObtencionInformacionMyScania.aspx ──

public sealed record MyScaniaInfoFetchQueueRowLegacyDto(
    int Id,
    int CompanyId,
    string ScaniaUnitId,
    string UnitEconomicNumber,
    string Vin,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    string QueueStatus,
    string RequestedByUser,
    DateTime? RequestedAtUtc,
    string? BatchToken,
    int TotalRecordsFetched,
    string? RejectionReason);

public sealed record SaveMyScaniaUnitQueueLegacyRequest(
    int CompanyId,
    string ScaniaUnitId,
    string UnitEconomicNumber,
    string Vin,
    string? User = null);

public sealed record SubmitMyScaniaFetchLegacyRequest(
    int CompanyId,
    List<int> RecordIds,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    string? User = null);

public sealed record SubmitMyScaniaFetchResultLegacyDto(
    int InsertedCount,
    int RejectedCount,
    string InsertedVinsCsv,
    string RejectedVinsCsv,
    string BatchToken,
    List<MyScaniaInfoFetchQueueRowLegacyDto> UpdatedRecords);

// ── L941 brwOrdenCompraAutorizar.aspx ──

public sealed record PurchaseOrderStaggeredApprovalRowLegacyDto(
    int Id,
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    string BaseCode,
    string ProductCode,
    string ProductName,
    string SupplierName,
    string RequesterName,
    string GeneratedByUser,
    string AssignedAuthorizerUser,
    DateTime OrderDateUtc,
    DateTime? SentAtUtc,
    DateTime? AuthorizedAtUtc,
    string Status,
    decimal UnitImportAmount,
    decimal TotalAmount,
    bool ShowBaseAndAuthCols,
    bool ShowAuthDates,
    bool ShowAuthorizeButton,
    bool ShowDeauthorizeButton,
    bool ShowPdfAndEmail,
    bool ShowDeleteButton);

public sealed record PurchaseOrderStaggeredApprovalSummaryLegacyDto(
    DateTime DefaultWindowStartUtc,
    DateTime DefaultWindowEndUtc,
    int TotalRows,
    decimal TotalUnitImport,
    decimal GrandTotalAmount,
    List<PurchaseOrderStaggeredApprovalRowLegacyDto> Items);

public sealed record SavePurchaseOrderStaggeredApprovalLegacyRequest(
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    string BaseCode,
    string ProductCode,
    string ProductName,
    string SupplierName,
    string RequesterName,
    string GeneratedByUser,
    string AssignedAuthorizerUser,
    DateTime OrderDateUtc,
    decimal UnitImportAmount,
    decimal TotalAmount,
    string Status = "REGISTRADA",
    bool RequiresAmountPreAuth = false,
    bool CanRegisterStaggeredAuth = true,
    bool CanDeauthorizeStaggered = false,
    bool ShowBaseAndAuthCols = false,
    bool ShowAuthDates = false,
    string? User = null);

public sealed record BatchAuthorizePurchaseOrderFoliosLegacyRequest(
    int CompanyId,
    List<string> OrderFolios,
    string? User = null);

// ── L942 brwOrdenCompraAutorizar2.aspx & L943 brwOrdenCompraAutorizarUsuario.aspx ──

public sealed record PurchaseOrderPartidaMonitorLegacyDto(
    int Id,
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    int LineNumber,
    string ProductCode,
    string ProductName,
    int SupplierId,
    string SupplierName,
    string SupplierEmail,
    string? AdditionalEmail,
    string RequesterName,
    string AssignedUser,
    DateTime OrderDateUtc,
    string Status,
    decimal OrderedQuantity,
    decimal DeliveredQuantity,
    decimal TotalAmount,
    bool ExceedsUserPurchaseLimit);

public sealed record PurchaseOrderPartidaConsolidatedSummaryLegacyDto(
    decimal UserMaxPurchaseLimit,
    int DistinctOrdersCount,
    decimal GrandTotalAmount,
    List<PurchaseOrderPartidaMonitorLegacyDto> Orders);

public sealed record SavePurchaseOrderPartidaMonitorLegacyRequest(
    int CompanyId,
    int PurchaseOrderId,
    string OrderFolio,
    int LineNumber,
    string ProductCode,
    string ProductName,
    int SupplierId,
    string SupplierName,
    string SupplierEmail,
    string? AdditionalEmail,
    string RequesterName,
    string AssignedUser,
    DateTime OrderDateUtc,
    decimal OrderedQuantity,
    decimal DeliveredQuantity,
    decimal TotalAmount,
    string Status = "REGISTRADA",
    string? User = null);

public sealed record BatchPurchaseOrderCommunicationLegacyRequest(
    int CompanyId,
    List<string> OrderFolios,
    string ActionType,
    string? User = null);

public sealed record BatchPurchaseOrderCommunicationResultLegacyDto(
    int SelectedOrdersCount,
    string JoinedOrderFolios,
    string JoinedRecipientEmails,
    string JoinedSupplierIds,
    List<string> PdfDocumentNames);
