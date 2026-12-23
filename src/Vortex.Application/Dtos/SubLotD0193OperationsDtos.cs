using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record WarrantyProviderLegacyDto(
    int Id,
    int CompanyId,
    string VendorName,
    string ContactName,
    string ContactPhone,
    string Address,
    string ContactEmail,
    string Status);

public record SaveWarrantyProviderLegacyRequest(
    int Id,
    int CompanyId,
    string VendorName,
    string ContactName,
    string ContactPhone,
    string Address,
    string ContactEmail,
    string User = "SYSTEM");

public record LogisticsProjectLegacyDto(
    int Id,
    int CompanyId,
    int ClientBeneficiaryId,
    string ClientName,
    string ProjectName,
    string ProjectCode,
    string Status);

public record SaveLogisticsProjectLegacyRequest(
    int Id,
    int CompanyId,
    int ClientBeneficiaryId,
    string ClientName,
    string ProjectName,
    string User = "SYSTEM");

public record JobPositionLegacyDto(
    int Id,
    int CompanyId,
    int DepartmentId,
    string Title,
    int MinimumRequiredCount,
    int DisplayOrder,
    string RiskLevel,
    string Description,
    string Responsibilities,
    string RequiredSkills,
    string Status);

public record SaveJobPositionLegacyRequest(
    int Id,
    int CompanyId,
    int DepartmentId,
    string Title,
    int MinimumRequiredCount,
    int DisplayOrder,
    string RiskLevel,
    string Description,
    string Responsibilities,
    string RequiredSkills,
    string User = "SYSTEM");

public record ExtraordinaryExpenseReceiptLegacyHeaderDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    DateTime ReceiptDateUtc,
    int DriverEmployeeId,
    string DriverFullName,
    DateTime PaymentStartDateUtc,
    DateTime? PaymentEndDateUtc,
    int PaidDaysCount,
    bool IsModifiable,
    bool HasAppliedDeposit,
    bool IsMarkedForPaymentSignature,
    string Status,
    decimal TotalPerceptionsMxn,
    decimal TotalDeductionsMxn,
    decimal NetTotalMxn,
    DateTime? LastLiquidationDateUtc,
    IReadOnlyList<ExtraordinaryExpenseReceiptItemLegacyDto> Perceptions,
    IReadOnlyList<ExtraordinaryExpenseReceiptItemLegacyDto> Deductions);

public record ExtraordinaryExpenseReceiptItemLegacyDto(
    int Id,
    int ConceptId,
    string ConceptName,
    decimal AmountMxn,
    int ExpenseType,
    DateTime ExpenseDateUtc,
    string Notes);

public record SavePendingExtraordinaryReceiptLegacyRequest(
    int Id,
    int CompanyId,
    int DriverEmployeeId,
    string DriverFullName,
    DateTime PaymentStartDateUtc,
    DateTime? PaymentEndDateUtc,
    int PaidDaysCount,
    IReadOnlyList<int> ExcludedExpenseIds,
    string User = "SYSTEM");

public record WorkshopPartRecoveryRequisitionLegacyDto(
    int Id,
    int CompanyId,
    string WorkOrderFolio,
    int MaintenanceOrderId,
    int WarehouseId,
    string WarehouseName,
    int ArticleId,
    string ArticleName,
    string DestinationArea,
    DateTime RequestDateUtc,
    string RequestedBy,
    string Comments,
    decimal SuppliedQuantity,
    decimal RecoveredTotalQuantity,
    decimal RemainingDifference,
    string UnitOfMeasure,
    string Status,
    string? AuthorizationUser,
    DateTime? AuthorizationDateUtc,
    IReadOnlyList<WorkshopPartRecoveryEntryLegacyDto> Recoveries);

public record WorkshopPartRecoveryEntryLegacyDto(
    int Id,
    int RecoveryRequisitionId,
    int MaintenanceOrderId,
    int WarehouseId,
    int ArticleId,
    string DeliveredBy,
    string ReceivedBy,
    decimal RecoveredQuantity,
    string Status);

public record CreateWorkshopPartRecoveryRequisitionRequest(
    int CompanyId,
    string WorkOrderFolio,
    int MaintenanceOrderId,
    int WarehouseId,
    string WarehouseName,
    int ArticleId,
    string ArticleName,
    string DestinationArea,
    string RequestedBy,
    string Comments,
    decimal SuppliedQuantity,
    string UnitOfMeasure = "PZA");

public record SaveWorkshopPartRecoveryEntryRequest(
    int CompanyId,
    int RecoveryRequisitionId,
    int MaintenanceOrderId,
    int WarehouseId,
    int ArticleId,
    string DeliveredBy,
    string ReceivedBy,
    decimal RecoveredQuantity,
    string User = "SYSTEM");
