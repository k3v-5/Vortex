using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L998: brwProductoCodigoBarras.aspx
public record ProductFamilyOptionLegacyDto(int Id, string Code, string Name);

public record ProductBarcodeSearchItemLegacyDto(
    int ProductId,
    string Code,
    string PartNo,
    string Description,
    string FamilyName,
    string UnitOfMeasure,
    string PrimaryWarehouseName,
    string LocationBin);

public record ProductBarcodeLabelItemLegacyDto(
    int RowNumber,
    int ProductId,
    string BarcodeValue,
    string ProductCode,
    string ProductDescription,
    string WarehouseName,
    string LocationBin);

// L999: brwProductosAlmacenesGeneral.aspx
public record GeneralWarehouseStockItemLegacyDto(
    int Id,
    int CompanyId,
    int ProductId,
    string ProductCode,
    string ProductDescription,
    int WarehouseId,
    string WarehouseName,
    string LocationBin,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal MaximumStock);

// L1001-L1003: brwProgramacionPagos.aspx / brwProgramacionPagos1.aspx / brwprogramacionpagoscxp.aspx
public record PaymentScheduleCandidateInvoiceLegacyDto(
    int VendorInvoiceId,
    int CompanyId,
    int VendorId,
    string VendorRfc,
    string VendorLegalName,
    string PurchaseOrderFolio,
    string Series,
    string Folio,
    string Uuid,
    DateTime DueDateUtc,
    string VigencyStatus,
    int AgingDays,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal CurrentBalance,
    bool HasContraRecibo,
    string Status);

public record PaymentScheduleQueryResultLegacyDto(
    IReadOnlyList<PaymentScheduleCandidateInvoiceLegacyDto> Items,
    int VigentesCount,
    int VencidasCount,
    decimal TotalAmountSum,
    decimal PaidAmountSum,
    decimal BalanceSum,
    bool RequiresApprovalRule,
    bool UserCanAuthorize);

public record PaymentScheduleBatchItemInputLegacy(
    int VendorInvoiceId,
    decimal PaymentAmount);

public record ExecutePaymentScheduleBatchLegacyRequest(
    int CompanyId,
    string Action,
    IReadOnlyList<PaymentScheduleBatchItemInputLegacy> Items,
    string? User = null);

public record ExecutePaymentScheduleBatchResultLegacyDto(
    int BatchId,
    string BatchFolio,
    string Action,
    int ProcessedCount,
    decimal TotalScheduledMxn,
    string Message);
