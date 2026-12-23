using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AccountingCxpApplicationRowDto(
    int Id,
    int CompanyId,
    int? PolicyId,
    string PolicyFolio,
    int VendorInvoiceId,
    string InvoiceFolio,
    int ApplicationGroupId,
    int? BeneficiaryId,
    string BeneficiaryName,
    decimal AppliedAmount,
    string ApplicationType,
    string Reference,
    string Concept,
    DateTime ApplicationDateUtc,
    decimal ExchangeRate,
    string CurrencyCode,
    int? CreditNoteId,
    int? CreditNoteXmlId,
    int? CreditNotePdfId,
    string Status);

public record SaveAccountingCxpApplicationRequest(
    int CompanyId,
    int Id,
    int? PolicyId,
    string? PolicyFolio,
    int VendorInvoiceId,
    string? InvoiceFolio,
    int ApplicationGroupId,
    int? BeneficiaryId,
    string? BeneficiaryName,
    decimal AppliedAmount,
    string ApplicationType,
    string? Reference,
    string? Concept,
    DateTime? ApplicationDateUtc,
    decimal? ExchangeRate,
    string? CurrencyCode,
    string? User);

public record BatchApplyCxpAccountingRequest(
    int CompanyId,
    bool IsSubBrowser,
    IReadOnlyList<int> ApplicationIds,
    string? User);

public record BatchApplyCxpAccountingResponseDto(
    int AppliedCount,
    int ClosedPeriodCount,
    string Message,
    IReadOnlyList<AccountingCxpApplicationRowDto> UpdatedItems);

public record CxpOrderHeaderSummaryDto(
    int VendorInvoiceId,
    string VendorName,
    string FiscalUuid,
    string InvoiceFolio,
    decimal TotalAmount,
    decimal AppliedToOrdersAmount,
    decimal AvailableOrderBalance);

public record CxpOrderApplicationRowDto(
    int Id,
    int CompanyId,
    int VendorInvoiceId,
    int ServiceOrderId,
    string ServiceOrderFolio,
    decimal AppliedAmount,
    string SourceScreen,
    DateTime AppliedAtUtc,
    string Status);

public record CxpOrderApplicationsGridDto(
    CxpOrderHeaderSummaryDto? Header,
    IReadOnlyList<CxpOrderApplicationRowDto> Rows);

public record ApplyCxpToOrderRequest(
    int CompanyId,
    int VendorInvoiceId,
    int ServiceOrderId,
    decimal AppliedAmount,
    string? Notes,
    string? User);

public record ApplyCxpToOrderResponseDto(
    string Message,
    CxpOrderApplicationRowDto Application,
    CxpOrderHeaderSummaryDto UpdatedHeader);

public record RemoveCxpOrderApplicationRequest(
    int CompanyId,
    int ApplicationId,
    string? User);

public record InvoicePaymentApplicationRowDto(
    int ItemId,
    int ApplicationId,
    string ApplicationFolio,
    string DepositFolio,
    string SpeiReference,
    DateTime ApplicationDateUtc,
    int InvoiceId,
    string Series,
    string Folio,
    string FiscalUuid,
    string ClientName,
    string CurrencyCode,
    decimal EquivalenceRate,
    int InstallmentNumber,
    decimal PreviousBalance,
    decimal PaidAmount,
    decimal RemainingBalance,
    decimal BaseIva16,
    decimal Iva16Amount,
    decimal RetentionIva4Amount,
    string Status);

public record InvoicePaymentApplicationsTotalsDto(
    int TotalRows,
    decimal TotalPreviousBalance,
    decimal TotalPaidAmount,
    decimal TotalRemainingBalance,
    decimal TotalBaseIva16,
    decimal TotalIva16Amount,
    decimal TotalRetentionIva4Amount,
    string TotalPaidFormattedEsMx);

public record InvoicePaymentApplicationsReportDto(
    IReadOnlyList<InvoicePaymentApplicationRowDto> Rows,
    InvoicePaymentApplicationsTotalsDto Totals);

public record InvoicePaymentApplicationsExportDto(
    string FileName,
    string ContentType,
    string HtmlExcelPayload,
    InvoicePaymentApplicationsTotalsDto Totals);

public record ToolAccessoryCatalogItemDto(
    int Id,
    int? TypeId,
    string Code,
    string Name,
    string Status);

public record SaveToolAccessoryTypeRequest(
    int CompanyId,
    int Id,
    int? TypeId,
    string? Code,
    string Name,
    string? User);

public record SaveToolAccessoryHeaderRequest(
    int CompanyId,
    int Id,
    int TypeId,
    int SubTypeId,
    string? DestinationText,
    string? Observations,
    string? User);

public record ToolAccessoryHeaderDto(
    int Id,
    int CompanyId,
    int TypeId,
    string TypeName,
    int SubTypeId,
    string SubTypeName,
    string DestinationText,
    string Observations,
    string Status,
    string Message);

public record AddToolAccessoryDetailRequest(
    int CompanyId,
    int HeaderId,
    int WorkerId,
    int UnitId,
    string? Observations,
    string? User);

public record ToolAccessoryDetailDto(
    int Id,
    int CompanyId,
    int HeaderId,
    int WorkerId,
    string WorkerName,
    int UnitId,
    string UnitEconomicNumber,
    DateTime? ResponsibleChangedAtUtc,
    string Observations,
    string Status);

public record DeleteToolAccessoryDetailRequest(
    int CompanyId,
    int DetailId,
    string? DeletionComment,
    string? User);

public record SetToolAccessoryProductQuantityRequest(
    int CompanyId,
    int DetailId,
    int ProductId,
    int WarehouseId,
    decimal Quantity,
    bool ChargeOperator,
    string? User);

public record ToolAccessoryProductItemDto(
    int Id,
    int DetailId,
    int ProductId,
    string ProductCode,
    string ProductDescription,
    int WarehouseId,
    decimal AvailableStockSnapshot,
    decimal RequestedQuantity,
    decimal ReservedQuantity,
    decimal AssignedQuantity,
    decimal ConfirmedQuantity,
    decimal ReturnedQuantity,
    bool ChargeOperator,
    string Status);

public record ApplyToolAccessoryDetailRequest(
    int CompanyId,
    int DetailId,
    string? User);

public record ReturnToolAccessoryProductRequest(
    int CompanyId,
    int DetailId,
    int? ProductItemId,
    decimal? ReturnQuantity,
    string? User);

public record ToolAccessoryReportRowDto(
    int DetailId,
    int HeaderId,
    int TypeId,
    string TypeName,
    int SubTypeId,
    string SubTypeName,
    int WorkerId,
    string WorkerName,
    int UnitId,
    string UnitEconomicNumber,
    string DestinationText,
    decimal AssignedUnitsTotal,
    decimal ReturnedUnitsTotal,
    DateTime? ResponsibleChangedAtUtc,
    string Status);

public record GroupToolAccessoriesRequest(
    int CompanyId,
    IReadOnlyList<int> DetailIds,
    int TargetWorkerId,
    string? Observations,
    string? User);

public record ChangeToolAccessoryResponsibleRequest(
    int CompanyId,
    int DetailId,
    int NewWorkerId,
    string? Observations,
    string? User);
