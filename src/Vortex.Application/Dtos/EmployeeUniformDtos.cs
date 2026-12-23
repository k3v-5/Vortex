using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record UniformPpeItemDto(
    int Id,
    string ItemCode,
    string Name,
    UniformItemCategory Category,
    string StandardNorm,
    decimal UnitCost,
    int ReplacementCycleMonths,
    bool IsMandatoryReturnOnSeparation,
    int StockQuantity,
    int ReorderPoint,
    string YardLocation,
    bool IsActive,
    int CompanyId
);

public record CreateUniformPpeItemRequest(
    string ItemCode,
    string Name,
    UniformItemCategory Category,
    string StandardNorm,
    decimal UnitCost,
    int ReplacementCycleMonths,
    bool IsMandatoryReturnOnSeparation,
    int StockQuantity,
    int ReorderPoint,
    string YardLocation,
    int CompanyId
);

public record UpdateUniformPpeItemRequest(
    int Id,
    string Name,
    UniformItemCategory Category,
    string StandardNorm,
    decimal UnitCost,
    int ReplacementCycleMonths,
    bool IsMandatoryReturnOnSeparation,
    int StockQuantity,
    int ReorderPoint,
    string YardLocation,
    bool IsActive
);

public record EmployeeUniformProfileDto(
    int Id,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string ShirtSize,
    string PantsSize,
    string ShoeSize,
    string ReflectiveVestSize,
    string JacketSize,
    DateTime? LastIssuanceDate,
    DateTime? NextScheduledIssuanceDate,
    string? Remarks,
    bool IsActive,
    int CompanyId
);

public record SaveEmployeeUniformProfileRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Department,
    string ShirtSize,
    string PantsSize,
    string ShoeSize,
    string ReflectiveVestSize,
    string JacketSize,
    string? Remarks,
    int CompanyId
);

public record UniformIssuanceItemDto(
    int Id,
    int IssuanceOrderId,
    int UniformPpeItemId,
    string ItemCode,
    string ItemName,
    UniformItemCategory Category,
    string StandardNorm,
    string Size,
    int Quantity,
    decimal UnitCost,
    decimal TotalCost,
    string? SerialOrLotNumber,
    DateTime LifecycleExpiryDate,
    bool IsReturned,
    UniformItemStatus Status
);

public record CreateUniformIssuanceItemRequest(
    int UniformPpeItemId,
    string Size,
    int Quantity,
    string? SerialOrLotNumber
);

public record UniformIssuanceOrderDto(
    int Id,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime IssuanceDate,
    UniformIssuanceType IssuanceType,
    string DeliveryYard,
    UniformOrderStatus Status,
    int TotalPieces,
    decimal TotalValue,
    string EmployeeSignatureAcuse,
    string DeliveredByUserId,
    string? Remarks,
    IReadOnlyList<UniformIssuanceItemDto> Items,
    int CompanyId
);

public record CreateUniformIssuanceOrderRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    UniformIssuanceType IssuanceType,
    string DeliveryYard,
    string DeliveredByUserId,
    string? Remarks,
    IReadOnlyList<CreateUniformIssuanceItemRequest> Items,
    int CompanyId
);

public record UniformReturnRecordDto(
    int Id,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime ReturnDate,
    UniformReturnReason Reason,
    int TotalItemsExpected,
    int TotalItemsReturned,
    int TotalItemsMissingOrDamaged,
    decimal PenaltyDeductionAmount,
    bool IsPayrollDeductionAuthorized,
    string InspectorUserId,
    UniformSecurityDisposition SecurityDisposition,
    string? Remarks,
    int CompanyId
);

public record CreateUniformReturnRecordRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    UniformReturnReason Reason,
    int TotalItemsExpected,
    int TotalItemsReturned,
    int TotalItemsMissingOrDamaged,
    decimal MissingItemsCost,
    bool IsPayrollDeductionAuthorized,
    string InspectorUserId,
    UniformSecurityDisposition SecurityDisposition,
    string? Remarks,
    int CompanyId
);

public record UniformInventoryItemDto(
    int UniformPpeItemId,
    string ItemCode,
    string Name,
    UniformItemCategory Category,
    string StandardNorm,
    int StockQuantity,
    int ReorderPoint,
    string YardLocation,
    bool NeedsReorder,
    decimal UnitCost,
    decimal TotalValuation
);

public record UniformPayrollChargeReportDto(
    int Id,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    DateTime ReturnDate,
    int MissingItemsCount,
    decimal PenaltyDeductionAmount,
    bool IsPayrollDeductionAuthorized,
    string InspectorUserId,
    string Remarks
);

public record UniformMetricsSummaryDto(
    int TotalCatalogItems,
    int TotalActiveProfiles,
    int TotalIssuancesThisMonth,
    int TotalPiecesDelivered,
    int LowStockAlertCount,
    decimal TotalPayrollDeductionPending
);
