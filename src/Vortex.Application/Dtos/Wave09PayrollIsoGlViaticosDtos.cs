using System;

namespace Vortex.Application.Dtos;

public record WorkerSalaryLayoutItemWave09Dto(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string JobTitle,
    decimal DailySalary,
    string PayrollFolio);

public record CourseAttachmentWave09Request(
    int CompanyId,
    int TrainingCourseId,
    string AttachmentName,
    string DocumentType,
    string StoragePathOrBlobToken,
    string PerformedBy = "SYSTEM");

public record IsoDispositionLocationWave09Dto(
    int Id,
    string LocationCode,
    string LocationName,
    string PhysicalBuilding,
    bool IsCloudStorage,
    string Status);

public record GlCostCenterMappingWave09Request(
    int CompanyId,
    int JournalEntryItemId,
    string CostCenterCode,
    string? PropertyTaxAccount = null,
    string PerformedBy = "SYSTEM");

public record GlBulkDeactivateAccountsWave09Request(
    int CompanyId,
    System.Collections.Generic.IReadOnlyList<int> AccountIds,
    string PerformedBy = "SYSTEM");

public record UpsertPnlGlAccountWave09Request(
    int CompanyId,
    int? AccountId,
    string AccountCode,
    string AccountName,
    string? SatGroupCode = null,
    string PerformedBy = "SYSTEM");

public record ClientUncollectibleBalanceWave09Request(
    int CompanyId,
    int CollectionForecastId,
    string UncollectibleReason,
    string PerformedBy = "SYSTEM");

public record EditTripAdvanceExpenseWave09Request(
    int CompanyId,
    int ExpenseId,
    decimal SubtotalAmount,
    decimal VatAmount,
    bool IsDelete = false,
    string PerformedBy = "SYSTEM");

public record TripSettlementDetailWave09Dto(
    int ExpenseId,
    int TripAdvanceRequestId,
    string ExpenseCategory,
    decimal SubtotalAmount,
    decimal VatAmount,
    decimal TotalAmount);
