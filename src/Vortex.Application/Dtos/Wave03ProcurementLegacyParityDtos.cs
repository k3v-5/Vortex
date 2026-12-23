using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record RequisitionToPoItemWave03Dto(
    int RequisitionId,
    string Folio,
    string SourceType,
    string RequestedBy,
    string DepartmentOrUnit,
    decimal EstimatedTotal,
    string Status,
    DateTime RequestDateUtc);

public sealed record RequisitionsToPoReportWave03Dto(
    int CompanyId,
    string SourceType,
    int TotalCount,
    decimal TotalEstimatedAmount,
    IReadOnlyList<RequisitionToPoItemWave03Dto> Items);

public sealed record GeneratePoFromRequisitionsWave03Request(
    List<int> RequisitionIds,
    int SupplierId,
    string SupplierName,
    string Currency = "MXN",
    bool SingleOrderMode = false,
    string Source = "REQUISICION",
    string? PerformedBy = null);

public sealed record GeneratePoFromRequisitionsWave03Response(
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int ConvertedCount,
    decimal TotalAmount,
    string Message);

public sealed record PartsRequisitionItemWave03Dto(
    int RequisitionId,
    string RequisitionFolio,
    string? WorkOrderFolio,
    string? UnitEconomicNumber,
    string RequestedBy,
    string Priority,
    string RequisitionStatus,
    decimal TotalEstimatedCost,
    int ItemCount);

public sealed record PartsRequisitionsReportWave03Dto(
    int CompanyId,
    string Mode,
    int TotalCount,
    decimal TotalEstimatedCost,
    IReadOnlyList<PartsRequisitionItemWave03Dto> Items);

public sealed record DecidePartsRequisitionWave03Request(
    string Action,
    string? Reason = null,
    string? PerformedBy = null);

public sealed record DecidePartsRequisitionWave03Response(
    int RequisitionId,
    string Folio,
    string Status,
    string Message);

public sealed record AddRequisitionItemsToPoWave03Request(
    int PurchaseOrderId,
    List<int> RequisitionIds,
    string? PerformedBy = null);

public sealed record AddRequisitionItemsToPoWave03Response(
    int PurchaseOrderId,
    string PurchaseOrderFolio,
    int LinkedCount,
    string Message);

public sealed record WarehouseReqToPoHistoryItemWave03Dto(
    int RequisitionId,
    string RequisitionFolio,
    string? WorkOrderFolio,
    string RequestedBy,
    decimal TotalEstimatedCost,
    string Status,
    DateTime? AuthorizedAtUtc);

public sealed record WarehouseReqToPoHistoryReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalEstimatedCost,
    IReadOnlyList<WarehouseReqToPoHistoryItemWave03Dto> Items);
