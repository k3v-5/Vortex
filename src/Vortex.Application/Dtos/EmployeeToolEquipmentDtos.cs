using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record ToolEquipmentCategoryDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    ToolEquipmentCategoryType CategoryType,
    string CategoryTypeName,
    bool RequiresSerialNumber,
    bool RequiresNom068Inspection,
    int InspectionFrequencyDays,
    bool IsActive
);

public record CreateToolEquipmentCategoryRequest(
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    ToolEquipmentCategoryType CategoryType,
    bool RequiresSerialNumber,
    bool RequiresNom068Inspection,
    int InspectionFrequencyDays
);

public record UpdateToolEquipmentCategoryRequest(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    ToolEquipmentCategoryType CategoryType,
    bool RequiresSerialNumber,
    bool RequiresNom068Inspection,
    int InspectionFrequencyDays,
    bool IsActive
);

public record ToolEquipmentItemDto(
    int Id,
    int CompanyId,
    int CategoryId,
    string CategoryName,
    ToolEquipmentCategoryType CategoryType,
    string ItemCode,
    string Name,
    string? SerialNumber,
    string? Brand,
    string? Model,
    string? Description,
    string? ImeiNumber,
    string? SimCardNumber,
    string? PhoneNumber,
    string? MacAddress,
    decimal CommercialValue,
    decimal ReplacementCost,
    ToolItemStatus Status,
    string StatusName,
    ItemCondition CurrentCondition,
    string ConditionName,
    int? WarehouseId,
    string? WarehouseLocation,
    DateTime? PurchaseDate,
    DateTime? WarrantyExpirationDate
);

public record CreateToolEquipmentItemRequest(
    int CompanyId,
    int CategoryId,
    string ItemCode,
    string Name,
    string? SerialNumber,
    string? Brand,
    string? Model,
    string? Description,
    string? ImeiNumber,
    string? SimCardNumber,
    string? PhoneNumber,
    string? MacAddress,
    decimal CommercialValue,
    decimal ReplacementCost,
    ToolItemStatus Status,
    ItemCondition CurrentCondition,
    int? WarehouseId,
    string? WarehouseLocation,
    DateTime? PurchaseDate,
    DateTime? WarrantyExpirationDate
);

public record UpdateToolEquipmentItemRequest(
    int Id,
    int CompanyId,
    int CategoryId,
    string Name,
    string? SerialNumber,
    string? Brand,
    string? Model,
    string? Description,
    string? ImeiNumber,
    string? SimCardNumber,
    string? PhoneNumber,
    string? MacAddress,
    decimal CommercialValue,
    decimal ReplacementCost,
    ToolItemStatus Status,
    ItemCondition CurrentCondition,
    int? WarehouseId,
    string? WarehouseLocation
);

public record ToolEquipmentAssignmentItemDto(
    int Id,
    int AssignmentId,
    int ToolEquipmentItemId,
    string ItemCode,
    string ItemName,
    string? SerialNumber,
    string? Brand,
    string? Model,
    decimal QuantityAssigned,
    decimal QuantityReturned,
    decimal UnitCost,
    ItemCondition ConditionAtDelivery,
    ItemCondition? ConditionAtReturn,
    bool IsChargeableToEmployee,
    decimal PenaltyChargeAmount,
    string? ChargePayrollNotes,
    string? Observations,
    string Status
);

public record ToolEquipmentAssignmentDto(
    int Id,
    int CompanyId,
    string Folio,
    AssignmentType AssignmentType,
    string AssignmentTypeName,
    int? EmployeeId,
    string? EmployeeFullName,
    string? EmployeePosition,
    int? UnitId,
    string? UnitPlateOrEco,
    DateTime AssignmentDate,
    DateTime? ExpectedReturnDate,
    DateTime? ActualReturnDate,
    AssignmentStatus Status,
    string StatusName,
    string? Notes,
    string? DigitalSignatureHash,
    string? ResponsibleSignerName,
    DateTime? SignedAtUtc,
    int ItemsCount,
    decimal TotalAssignedCost,
    IReadOnlyList<ToolEquipmentAssignmentItemDto> Details
);

public record CreateAssignmentItemRow(
    int ToolEquipmentItemId,
    decimal QuantityAssigned,
    decimal UnitCost,
    ItemCondition ConditionAtDelivery,
    string? Observations
);

public record CreateToolEquipmentAssignmentRequest(
    int CompanyId,
    AssignmentType AssignmentType,
    int? EmployeeId,
    string? EmployeeFullName,
    string? EmployeePosition,
    int? UnitId,
    string? UnitPlateOrEco,
    DateTime AssignmentDate,
    DateTime? ExpectedReturnDate,
    string? Notes,
    string? ResponsibleSignerName,
    List<CreateAssignmentItemRow> Items
);

public record ReturnAssignmentItemRow(
    int AssignmentItemId,
    decimal QuantityReturned,
    ItemCondition ConditionAtReturn,
    bool IsChargeableToEmployee,
    decimal PenaltyChargeAmount,
    string? ChargePayrollNotes
);

public record ReturnToolEquipmentAssignmentRequest(
    int AssignmentId,
    int CompanyId,
    DateTime ActualReturnDate,
    List<ReturnAssignmentItemRow> ReturnedItems,
    string? GeneralNotes
);

public record TransferCustodyRequest(
    int AssignmentId,
    int CompanyId,
    int? NewEmployeeId,
    string? NewEmployeeName,
    int? NewUnitId,
    string? NewUnitEco,
    string Reason,
    string? AuthorizedBy
);

public record CustodyTransferHistoryDto(
    int Id,
    int CompanyId,
    int AssignmentId,
    int? PreviousEmployeeId,
    string? PreviousEmployeeName,
    int? NewEmployeeId,
    string? NewEmployeeName,
    int? UnitId,
    string? UnitEco,
    DateTime TransferDate,
    string Reason,
    string? AuthorizedBy,
    string Status
);

public record VehicleAccessoryAuditRecordDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEco,
    int? OperatorEmployeeId,
    string? OperatorFullName,
    int InspectorEmployeeId,
    string InspectorFullName,
    DateTime AuditDate,
    bool HasExtinguisherValid,
    DateTime? ExtinguisherExpirationDate,
    bool HasReflectiveTriangles,
    int ReflectiveTrianglesCount,
    bool HasJumperCables,
    bool HasHydraulicJack,
    bool HasSatellitePadlockGps,
    bool HasHazmatSpillKit,
    int MissingItemsCount,
    decimal TotalMissingCost,
    decimal CalculatedPayrollDeduction,
    AuditResultStatus ResultStatus,
    string ResultStatusName,
    string? CorrectiveActionNotes
);

public record CreateVehicleAccessoryAuditRequest(
    int CompanyId,
    int UnitId,
    string UnitEco,
    int? OperatorEmployeeId,
    string? OperatorFullName,
    int InspectorEmployeeId,
    string InspectorFullName,
    DateTime AuditDate,
    bool HasExtinguisherValid,
    DateTime? ExtinguisherExpirationDate,
    bool HasReflectiveTriangles,
    int ReflectiveTrianglesCount,
    bool HasJumperCables,
    bool HasHydraulicJack,
    bool HasSatellitePadlockGps,
    bool HasHazmatSpillKit,
    int MissingItemsCount,
    decimal TotalMissingCost,
    bool IsGrossNegligence,
    string? CorrectiveActionNotes
);

public record ToolEquipmentSummaryKpisDto(
    int TotalCategories,
    int TotalRegisteredItems,
    int TotalAvailableItems,
    int TotalActiveAssignments,
    int TotalMissingItems,
    int TotalPendingAudits,
    decimal TotalPayrollDeductionsAmount
);
