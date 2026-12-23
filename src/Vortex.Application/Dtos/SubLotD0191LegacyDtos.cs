using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TirePositionLegacyDto(
    int Id,
    int CompanyId,
    string PositionCode,
    int OrderIndex,
    int AxleNumber,
    string Side,
    string Location,
    string Description,
    bool IsActive);

public record SaveTirePositionLegacyRequest(
    int Id,
    string PositionCode,
    int OrderIndex,
    int AxleNumber,
    string? Side = null,
    string? Location = null,
    string? Description = null);

public record TirePositionLegacyOperationResult(
    int StatusCode,
    string Message,
    TirePositionLegacyDto? Position);

public record SubmitVendorPreInvoiceLegacyResult(
    VendorPreInvoiceSubmissionDto Submission,
    string Message);

public record PurchasePreOrderLegacyItemDto(
    int Id,
    int PurchasePreOrderId,
    int ProductId,
    string ProductCode,
    string Description,
    int PurchaseUnitId,
    string PurchaseUnitName,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxPercentage,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    DateTime? QuotationValidUntilUtc,
    bool HasValidityDaysCaptured,
    bool IsAuthorized,
    bool IsCancelled,
    decimal WarehouseEntryQuantity);

public record PurchasePreOrderLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int SupplierId,
    string SupplierName,
    int BaseId,
    int WarehouseId,
    string WarehouseName,
    string Currency,
    decimal ExchangeRate,
    string Notes,
    string Status,
    bool IsAuthorized,
    int WarehouseEntryCount,
    int AuthorizedDetailCount,
    int? ConvertedPurchaseOrderId,
    string? ConvertedPurchaseOrderFolio,
    bool IsLockedByAuthorization,
    bool IsLockedByWarehouseEntries,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    IReadOnlyList<PurchasePreOrderLegacyItemDto> Items);

public record SavePurchasePreOrderHeaderLegacyRequest(
    int Id,
    string Folio,
    int SupplierId,
    string SupplierName,
    int BaseId,
    int WarehouseId,
    string WarehouseName,
    string Currency = "MXN",
    decimal ExchangeRate = 1m,
    string Notes = "");

public record SavePurchasePreOrderItemLegacyRequest(
    int PurchasePreOrderId,
    int ItemId,
    int ProductId,
    string ProductCode,
    string Description,
    int PurchaseUnitId,
    string PurchaseUnitName,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxPercentage,
    DateTime? QuotationValidUntilUtc,
    bool HasValidityDaysCaptured);

public record ConvertPurchasePreOrderToOrderLegacyRequest(
    int BaseId,
    int RequesterId,
    string RequesterName,
    string Destination,
    bool RequiresBaseAuthorization = false,
    DateTime? PromisedDeliveryDate = null,
    string? Notes = null);

public record PurchasePreOrderOperationResultDto(
    int Code,
    string Message,
    PurchasePreOrderLegacyDto? PreOrder,
    int? PurchaseOrderId = null,
    string? PurchaseOrderFolio = null);

public record FreightPreOrderLayoutRowInput(
    string ClaveOperacion,
    string ClaveConvenio,
    string Oracle,
    string Origen,
    string Destino,
    string Folio,
    string Proveedor,
    int Tarimas,
    int Cajas,
    DateTime FechaHoraCarga,
    DateTime FechaHoraEntrega,
    string FolioEntrega,
    string OrdenCompra);

public record ImportFreightPreOrdersLegacyRequest(
    string? Token,
    IReadOnlyList<FreightPreOrderLayoutRowInput> Rows);

public record SearchFreightPreOrdersLegacyRequest(
    string? ClaveOperacion = null,
    string? ClaveConvenio = null,
    string? Folio = null,
    string? FolioEntrega = null,
    DateTime? FechaIni = null,
    DateTime? FechaFin = null,
    string? Token = null);

public record UpdateFreightPreOrderLegacyRequest(
    string ClaveOperacion,
    string ClaveConvenio,
    string Oracle,
    string Origen,
    string Destino,
    string Folio,
    string Proveedor,
    int Tarimas,
    int Cajas,
    DateTime FechaHoraCarga,
    DateTime FechaHoraEntrega,
    string FolioEntrega,
    string OrdenCompra);

public record FreightPreOrderLegacyDto(
    int Id,
    int CompanyId,
    string UploadToken,
    string ClaveOperacion,
    string ClaveConvenio,
    string Oracle,
    string Origen,
    string Destino,
    string Folio,
    string Proveedor,
    int Tarimas,
    int Cajas,
    DateTime FechaHoraCarga,
    DateTime FechaHoraEntrega,
    string FolioEntrega,
    string OrdenCompra);

public record ImportFreightPreOrdersLegacyResult(
    string BatchToken,
    int InsertedCount,
    string Message,
    IReadOnlyList<FreightPreOrderLegacyDto> Items);

public record BatchMixPrepDetailLegacyDto(
    int Id,
    int MixId,
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal PlannedQuantity,
    decimal FinalActualQuantity,
    decimal UnitPrice,
    decimal TotalPrice,
    int MeasurementUnitId,
    string MeasurementUnitName,
    string Status);

public record BatchMixPrepLegacyDto(
    int Id,
    int Folio,
    int FormulaId,
    string FormulaFolio,
    int TargetProductId,
    string TargetProductName,
    int WarehouseId,
    string WarehouseName,
    decimal ScheduledQuantity,
    decimal ConfirmedQuantity,
    int MeasurementUnitId,
    string MeasurementUnitName,
    DateTime PreparationDate,
    string Status,
    string PreparationStatus,
    bool IsLocked,
    IReadOnlyList<BatchMixPrepDetailLegacyDto> Details);

public record BatchMixPrepDetailSaveInput(
    int Id,
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal PlannedQuantity,
    decimal WarehouseEntryQuantity,
    int ArticleUnitId,
    int RequestedUnitId,
    string RequestedUnitName,
    decimal UnitPrice);

public record SaveBatchMixPrepLegacyRequest(
    int Id,
    int Folio,
    int FormulaId,
    string FormulaFolio,
    int TargetProductId,
    string TargetProductName,
    int WarehouseId,
    string WarehouseName,
    decimal ScheduledQuantity,
    int MeasurementUnitId,
    string MeasurementUnitName,
    DateTime PreparationDate,
    IReadOnlyList<BatchMixPrepDetailSaveInput> Details);

public record BatchMixPrepOperationResultDto(
    int Id,
    string Message,
    BatchMixPrepLegacyDto? Mix);

public record BatchMixUnitConversionResultDto(
    int ArticleUnitId,
    int RequestedUnitId,
    decimal ConversionFactor,
    string Message);

public record PrestamoTypeCatalogLegacyDto(
    int Id,
    string Code,
    string ConceptName,
    string? Description,
    decimal MaxAmount,
    int MaxInstallments,
    string Frequency);

public record PrestamoLegacyDto(
    int Id,
    int CompanyId,
    int AgreementFolio,
    int ConceptTypeId,
    string ConceptTypeName,
    int OperatorId,
    string OperatorName,
    int? UnitId,
    string UnitEconomicNumber,
    DateTime AgreementDateUtc,
    decimal TotalAmount,
    decimal PaidOrBackedAmount,
    int InstallmentsCount,
    string Frequency,
    DateTime StartDateUtc,
    string Comments,
    string Status);

public record SavePrestamoLegacyRequest(
    int Id,
    int OperatorId,
    string OperatorName,
    int ConceptTypeId,
    int? UnitId,
    string? UnitEconomicNumber,
    DateTime AgreementDateUtc,
    decimal TotalAmount,
    int InstallmentsCount,
    string Frequency,
    DateTime StartDateUtc,
    string? Comments);

public record PrestamoLegacyOperationResultDto(
    int Id,
    string Message,
    PrestamoLegacyDto? Agreement);
