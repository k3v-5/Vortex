using System;
using System.Collections.Generic;
using Vortex.Application.Dtos;

namespace Vortex.Application.Dtos;

// L968: brwPedidosPendientesFacturar.aspx
public record ConsolidatedOrderInvoiceConceptLegacyDto(
    int Id,
    string LineType,
    string ProductServiceKey,
    string UnitMeasureCode,
    string Description,
    string TaxObjectCode,
    decimal Quantity,
    decimal UnitPrice,
    decimal IvaRatePct,
    decimal RetIvaRatePct,
    decimal RetIsrRatePct,
    decimal DiscountAmount,
    decimal BaseAmount,
    decimal IvaAmount,
    decimal RetIvaAmount,
    decimal RetIsrAmount,
    decimal LineTotalAmount,
    bool IsLocalTransferredTax,
    string LocalTaxName);

public record ConsolidatedOrderInvoiceDraftLegacyDto(
    int Id,
    int CompanyId,
    string ShippingOrderIdsCsv,
    int PrimaryShippingOrderId,
    int ClientId,
    string ClientName,
    string BookingRef,
    string Series,
    bool RequireSeriesSelection,
    decimal SubtotalAmount,
    decimal IvaAmount,
    decimal RetIvaAmount,
    decimal RetIsrAmount,
    decimal DiscountAmount,
    decimal LocalTransferredTaxAmount,
    decimal LocalRetainedTaxAmount,
    decimal TotalAmount,
    string Status,
    string GeneratedInvoiceFolio,
    IReadOnlyList<ConsolidatedOrderInvoiceConceptLegacyDto> Lines);

public record SaveConsolidatedOrderInvoiceDraftLegacyRequest(
    int? Id,
    int CompanyId,
    string ShippingOrderIdsCsv,
    int PrimaryShippingOrderId,
    int ClientId,
    string ClientName,
    string? BookingRef,
    string? Series,
    bool RequireSeriesSelection,
    string? PerformedBy);

public record AddConsolidatedInvoiceConceptLegacyRequest(
    int CompanyId,
    int DraftId,
    int? ConceptRecordId,
    string ProductServiceKey,
    string UnitMeasureCode,
    string Description,
    string TaxObjectCode,
    decimal Quantity,
    decimal UnitPrice,
    decimal IvaRatePct,
    decimal RetIvaRatePct,
    decimal RetIsrRatePct,
    decimal DiscountAmount,
    string? PerformedBy);

public record AddConsolidatedInvoiceLocalTaxLegacyRequest(
    int CompanyId,
    int DraftId,
    int? LocalTaxRecordId,
    string LocalTaxName,
    decimal Amount,
    bool IsTransferred,
    string? PerformedBy);

public record UpdateConsolidatedOrdersBookingRefLegacyRequest(
    int CompanyId,
    int DraftId,
    IReadOnlyList<int> ShippingOrderIds,
    string BookingRef,
    string? PerformedBy);

public record GenerateConsolidatedOrderInvoiceLegacyRequest(
    int CompanyId,
    int DraftId,
    IReadOnlyList<int> SelectedShippingOrderIds,
    string? Series,
    bool RequireSeriesSelection,
    string? PerformedBy);

// L969: brwPedidosPendientesFacturarB1.aspx
public record PendingBillingB1OrderLegacyDto(
    int Id,
    int CompanyId,
    bool CompanyIsLlc,
    int ShippingOrderId,
    string OrderFolio,
    int ClientId,
    string ClientName,
    string ClientType,
    string OrderKind,
    DateTime OrderDateUtc,
    string Status,
    bool AlreadyInvoicedUsa,
    string UsaInvoiceFolio,
    bool UsaInvoicePdfStored,
    bool HasPodDocument,
    string PodFileName,
    decimal TotalAmount);

public record PendingBillingB1QueryResultLegacyDto(
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    bool ShowGenerateUsaInvoiceButton,
    IReadOnlyList<PendingBillingB1OrderLegacyDto> Orders);

public record SavePendingBillingB1OrderLegacyRequest(
    int? Id,
    int CompanyId,
    bool CompanyIsLlc,
    int ShippingOrderId,
    string OrderFolio,
    int ClientId,
    string ClientName,
    string ClientType,
    string OrderKind,
    DateTime OrderDateUtc,
    string Status,
    bool AlreadyInvoicedUsa,
    bool HasPodDocument,
    string? PodFileName,
    decimal TotalAmount,
    string? PerformedBy);

public record GenerateUsaInvoicesB1LegacyRequest(
    int CompanyId,
    IReadOnlyList<int> RecordIds,
    string? PerformedBy);

public record GenerateUsaInvoicesB1ResultLegacyDto(
    int GeneratedCount,
    IReadOnlyList<string> GeneratedInvoiceFolios,
    IReadOnlyList<PendingBillingB1OrderLegacyDto> UpdatedOrders);

// L970: brwPermisoCuentasBancoPorUsuario.aspx
public record UserBankAccountItemLegacyDto(
    int CorporateBankAccountId,
    string AccountNumber,
    string BankName,
    string Currency,
    bool IsActive,
    bool IsAssigned);

public record UserBankAccountPermissionSummaryLegacyDto(
    string UserLogin,
    IReadOnlyList<UserBankAccountItemLegacyDto> UniverseAccounts,
    IReadOnlyList<UserBankAccountItemLegacyDto> AssignedAccounts);

public record ModifyUserBankAccountPermissionsLegacyRequest(
    int CompanyId,
    string UserLogin,
    IReadOnlyList<int> BankAccountIds,
    bool ApplyAll,
    string? PerformedBy);

public record ModifyUserBankAccountPermissionsResultLegacyDto(
    string UserLogin,
    int ProcessedCount,
    int SkippedCount,
    IReadOnlyList<UserBankAccountItemLegacyDto> UniverseAccounts,
    IReadOnlyList<UserBankAccountItemLegacyDto> AssignedAccounts);

// L971: brwPermisosGruposUsuarios.aspx
public record SecurityGroupDirectoryLegacyDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string GroupName,
    string Description,
    bool IsActive);

public record CreateSecurityGroupDirectoryLegacyRequest(
    int CompanyId,
    string GroupCode,
    string GroupName,
    string? Description,
    string? PerformedBy);

public record UserGroupPermissionSummaryLegacyDto(
    string UserLogin,
    IReadOnlyList<SecurityGroupDirectoryLegacyDto> UniverseGroups,
    IReadOnlyList<SecurityGroupDirectoryLegacyDto> PermittedGroups);

public record ModifyUserGroupPermissionsLegacyRequest(
    int CompanyId,
    string UserLogin,
    IReadOnlyList<int> SecurityGroupIds,
    bool ApplyAll,
    bool RejectIfAlreadyAssigned,
    string? PerformedBy);

public record CloneUserGroupPermissionsLegacyRequest(
    int CompanyId,
    string SourceUserLogin,
    string TargetUserLogin,
    string CloneMode,
    string? PerformedBy);

public record ModifyUserGroupPermissionsResultLegacyDto(
    string UserLogin,
    int ProcessedCount,
    int SkippedDuplicateCount,
    IReadOnlyList<SecurityGroupDirectoryLegacyDto> UniverseGroups,
    IReadOnlyList<SecurityGroupDirectoryLegacyDto> PermittedGroups);

// L972: brwpermisossct.aspx
public record SctPermitsLegacyBrowseResultDto(
    int TotalCount,
    int ActiveCount,
    int ExpiredCount,
    IReadOnlyList<SctRegulatoryPermitDto> Permits);

// L973: brwPickVinEncontrados.aspx
public record DeletedUnitVinLegacyDto(
    int Id,
    int CompanyId,
    int LegacyUnitId,
    string Vin,
    string EconomicNumber,
    int ModelYear,
    string ModelName,
    string BrandName,
    DateTime DeletedOnLegacyUtc,
    string DeletionReason);

public record SaveDeletedUnitVinLegacyRequest(
    int? Id,
    int CompanyId,
    int LegacyUnitId,
    string Vin,
    string EconomicNumber,
    int ModelYear,
    string ModelName,
    string? BrandName,
    string? DeletionReason,
    string? PerformedBy);
