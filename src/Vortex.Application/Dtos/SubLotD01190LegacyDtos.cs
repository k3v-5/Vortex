using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L1022: brwRelacionarCargasBitacoras.aspx
public record FuelLoadBitacoraBrowseItemLegacyDto(
    int LoadId,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    string FuelVoucherFolio,
    string GasStationName,
    DateTime FuelDateUtc,
    decimal Liters,
    decimal TotalAmount,
    bool IsConciliated,
    string Status);

public record BatchAssignFuelLoadsBitacoraLegacyRequest(
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    IReadOnlyList<int> LoadIds,
    string? User = null);

public record BatchFuelLoadsActionLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> LoadIds,
    bool HideOnly = false,
    string? User = null);

// L1023: brwRelacionarFacturaOC.aspx
public record InboundReceiptPoMatchCandidateLegacyDto(
    long InboundReceiptId,
    long? PurchaseOrderId,
    string ReceiptFolio,
    string PurchaseOrderFolio,
    long? SupplierId,
    string SupplierName,
    DateTime ReceiptDateUtc,
    decimal SubtotalAmount,
    decimal TotalAmount,
    string Status);

public record InvoiceMatchedReceiptItemLegacyDto(
    int MatchId,
    int VendorPayableInvoiceId,
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int? WarehouseReceptionId,
    string? WarehouseReceptionFolio,
    decimal MatchedAmount,
    decimal VarianceAmount,
    string MatchStatus);

public record BatchMatchInboundReceiptsLegacyRequest(
    int CompanyId,
    int InvoiceId,
    IReadOnlyList<long> InboundReceiptIds,
    bool SkipAmountValidation = false,
    string? Notes = null,
    string? User = null);

// L1025: brwRelacionFacturasViajesProveedoresE.aspx
public record CarrierTripInvoiceCandidateLegacyDto(
    int AssignmentId,
    int CarrierId,
    string AssignmentFolio,
    string OriginCity,
    string DestinationCity,
    decimal AgreedFreightRate,
    string Status);

public record CarrierInvoiceTripAssociationReportLegacyDto(
    int InvoiceId,
    int LinkedTripsCount,
    decimal TotalAgreedFreightRate,
    bool CanSendToCxp,
    string InvoiceStatus,
    IReadOnlyList<CarrierTripInvoiceCandidateLegacyDto> AvailableTrips,
    IReadOnlyList<VendorPayableTripAssociationSummaryLegacyDto> LinkedTrips);

public record VendorPayableTripAssociationSummaryLegacyDto(
    int AssociationId,
    int TripId,
    string TripFolio,
    decimal AllocatedAmount,
    string Status);

public record BatchLinkCarrierTripsInvoiceLegacyRequest(
    int CompanyId,
    int InvoiceId,
    int CarrierId,
    IReadOnlyList<int> AssignmentIds,
    string? User = null);

public record SubmitExternalVendorInvoiceLegacyRequest(
    int CompanyId,
    int InvoiceId,
    bool SendToAuthorization = false,
    string? User = null);

// L1026: brwRelacionMotivoConcepto.aspx
public record ConceptReasonOptionLegacyDto(
    int ReasonId,
    string ReasonCode,
    string ReasonName,
    string ModuleCategory);

public record ConceptLinkedReasonMappingLegacyDto(
    int MappingId,
    int ExpenseConceptId,
    int CancellationReasonId,
    string ReasonCode,
    string ReasonName,
    string ConceptCode,
    string ConceptName,
    bool IsDeductible);

public record ReasonConceptUniverseResultLegacyDto(
    int ExpenseConceptId,
    IReadOnlyList<ConceptReasonOptionLegacyDto> UnassignedReasons,
    IReadOnlyList<ConceptLinkedReasonMappingLegacyDto> LinkedReasons);

public record BatchAssignReasonsConceptLegacyRequest(
    int CompanyId,
    int ExpenseConceptId,
    string ConceptCode,
    string ConceptName,
    IReadOnlyList<int> CancellationReasonIds,
    string? User = null);

public record BatchRemoveReasonMappingsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> MappingIds,
    string? User = null);

// L1027: brwRelacionPedidoBitacora.aspx
public record CustomerOrderTripCandidateLegacyDto(
    int OrderLinkId,
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    int CustomerOrderId,
    string CustomerName,
    string DistributorCode,
    string DeliveryStatus,
    bool ShowUnlinkButton);

public record BatchLinkCustomerOrdersTripLegacyRequest(
    int CompanyId,
    int TripMasterLogId,
    int AssignmentOrderId,
    IReadOnlyList<int> OrderLinkIds,
    string? User = null);
