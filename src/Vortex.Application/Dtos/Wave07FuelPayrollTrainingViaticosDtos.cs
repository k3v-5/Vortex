using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AgreementPreFuelVoucherWave07Request(
    int? VoucherId,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    decimal AuthorizedLiters,
    string Notes,
    bool Delete = false);

public record ReactivateWorkerWave07Request(
    int EmployeeId,
    string? JobPosition = null);

public record EnrollSavingsWorkerWave07Request(
    int EmployeeId,
    int SavingsCycleId,
    decimal ScheduledDeductionAmount,
    string SavingsDeductionType = "FIJO");

public record TripAdvanceMovementRowWave07Dto(
    int ExpenseId,
    int AdvanceRequestId,
    string AdvanceFolio,
    string ExpenseCategory,
    string? InvoiceFolio,
    decimal TotalAmount,
    string ReviewStatus,
    string? AttachmentFileName);

public record ManageAdvanceMovementFileWave07Request(
    int? ExpenseId,
    int AdvanceRequestId,
    string Action,
    string? ExpenseCategory = null,
    decimal Amount = 0m,
    string? FileName = null,
    string? Notes = null);

public record CourseAttendeeRowWave07Dto(
    int EnrollmentId,
    int TrainingCourseId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Status);

public record AddCourseAttendeeWave07Request(
    int TrainingCourseId,
    int EmployeeId);

public record PendingAgreementAuthRowWave07Dto(
    int AgreementId,
    string AgreementFolio,
    string CustomerName,
    string CustomerRfc,
    string Currency,
    string Status);
