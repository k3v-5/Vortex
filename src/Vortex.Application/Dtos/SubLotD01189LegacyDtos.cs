using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L1016: brwRefaccionesAsociadasAFactura.aspx
public record InvoiceSparePartCatalogItemLegacyDto(
    long StockItemId,
    long ProductId,
    string ProductCode,
    string Description,
    long WarehouseStoreId,
    string WarehouseCode,
    decimal AvailableStock,
    decimal AverageUnitCost);

public record InvoiceAssociatedPartItemLegacyDto(
    int InvoiceItemId,
    int InvoiceMasterId,
    string SatProductCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal TotalAmount);

public record AddInvoiceAssociatedPartLegacyRequest(
    int CompanyId,
    int InvoiceMasterId,
    long StockItemId,
    decimal Quantity,
    string? ReservationToken = null,
    string? User = null);

public record RemoveInvoiceAssociatedPartLegacyRequest(
    int CompanyId,
    int InvoiceMasterId,
    int InvoiceItemId,
    long? StockItemId = null,
    string? User = null);

// L1017: brwRegeneraPoliza.aspx
public record PolicyRegenerationOriginLegacyDto(
    int VoucherId,
    int CompanyId,
    string Folio,
    string VoucherType,
    DateTime AccountingDateUtc,
    string SourceModule,
    int? ReferenceId,
    int? AccountingFiscalPeriodId,
    int FiscalYear,
    int FiscalMonth,
    string PeriodStatus,
    bool IsPeriodOpen,
    decimal TotalDebit,
    decimal TotalCredit,
    string SuggestedOperation,
    IReadOnlyList<string> ParameterNames);

public record PolicyPeriodOpenStatusLegacyDto(
    int VoucherId,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string PeriodStatus,
    bool IsPeriodOpen);

public record ExecutePolicyRegenerationLegacyRequest(
    int CompanyId,
    int VoucherId,
    string? SourceModule = null,
    string? ExecutionNotes = null,
    string? User = null);

public record ExecutePolicyRegenerationResultLegacyDto(
    int BatchId,
    int VoucherId,
    string BatchFolio,
    string SourceModule,
    bool IsPeriodOpen,
    decimal TotalDebitsAmount,
    decimal TotalCreditsAmount,
    bool IsBalanced,
    string Status,
    string Message);

// L1018: brwRegistrarConvenioOperadorMasivo.aspx
public record BatchOperatorAgreementRowLegacyInput(
    int OperatorId,
    string OperatorName,
    int ConceptTypeId,
    string ConceptTypeName,
    decimal TotalAmount,
    int InstallmentsCount,
    string Frequency = "SEMANAL",
    DateTime? StartDateUtc = null,
    string? Comments = null,
    string? UnitEconomicNumber = null);

public record BatchCreateOperatorAgreementsLegacyRequest(
    int CompanyId,
    IReadOnlyList<BatchOperatorAgreementRowLegacyInput> Items,
    string? User = null);

public record OperatorAgreementBatchSummaryLegacyDto(
    int Id,
    int AgreementFolio,
    int OperatorId,
    string OperatorName,
    decimal TotalAmount,
    int InstallmentsCount,
    bool IsAuthorized,
    string Status);

public record BatchCreateOperatorAgreementsResultLegacyDto(
    int CreatedCount,
    IReadOnlyList<OperatorAgreementBatchSummaryLegacyDto> Agreements,
    string Message);

public record BatchAuthorizeOperatorAgreementsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> AgreementIds,
    string? User = null);

public record BatchAuthorizeOperatorAgreementsResultLegacyDto(
    int AuthorizedCount,
    IReadOnlyList<int> AuthorizedIds,
    string Message);

// L1019: brwRegistroDanos.aspx
public record VinDamageBrowseItemLegacyDto(
    int Id,
    int CompanyId,
    int BitacoraId,
    int? DispatchOrderId,
    string Vin,
    string DamageCode,
    string DamageOrigin,
    string Declaration,
    decimal RepairCost,
    decimal ChargeAmount,
    string Status,
    DateTime CreatedAtUtc);

public record ConfirmVinNoDamageLegacyRequest(
    int CompanyId,
    int BitacoraId,
    int? DispatchOrderId,
    int? VehicleVinMasterId,
    string Vin,
    string ConfirmationType,
    string? User = null);

// L1020: brwRegistroHerramienta.aspx
public record WarehouseAvailableToolLegacyDto(
    int ToolId,
    string ToolCode,
    string Name,
    string SerialNumber,
    string ToolType,
    string Status,
    string LocationOrBay);

public record WorkerAssignedToolLegacyDto(
    int AssignmentId,
    int ToolId,
    string ToolCode,
    string ToolName,
    string AssignedToTechnician,
    DateTime HandoverDateUtc,
    DateTime ExpectedReturnDateUtc,
    string Status,
    string HandoverCondition);

public record BatchToolTransferLineLegacyInput(
    int ToolId,
    string? Notes = null);

public record BatchToolTransferLegacyRequest(
    int CompanyId,
    string WorkerName,
    bool AssignToBitacora = false,
    string? Bitacora = null,
    int? DispatchOrderId = null,
    int? UnitId = null,
    IReadOnlyList<BatchToolTransferLineLegacyInput>? Items = null,
    string? User = null);

public record BatchToolTransferResultLegacyDto(
    int TransferredCount,
    IReadOnlyList<WorkerAssignedToolLegacyDto> Assignments,
    string Message);

// L1021: brwRelacionaPedidoPropietario.aspx
public record OwnerOrderCandidateLegacyDto(
    int OrderId,
    string Folio,
    string PurchaseOrderRef,
    string OrderType,
    string Status,
    string Origin,
    string Destination,
    bool IsLinkedToSelectedOwner);

public record OwnerLinkedOrderLegacyDto(
    int LinkId,
    int OrderId,
    int OwnerId,
    string Folio,
    string PurchaseOrderRef,
    string ClientName,
    string OriginCity,
    string DestinationCity,
    string Status);

public record RelateOrderOwnerLegacyRequest(
    int CompanyId,
    int OrderId,
    int OwnerId,
    string? PurchaseOrderRef = null,
    string? User = null);
