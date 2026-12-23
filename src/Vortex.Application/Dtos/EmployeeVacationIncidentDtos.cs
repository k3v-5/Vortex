using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record VacationLeaveBalanceDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? JobPosition,
    DateTime HireDate,
    int SeniorityYears,
    DateTime AnniversaryDate,
    int TotalEarnedDays,
    int DaysTaken,
    int DaysPending,
    int RemainingDaysBalance,
    decimal DailySalary,
    decimal VacationBonusRate,
    decimal VacationBonusAmount,
    bool IsActive
);

public record CreateOrUpdateVacationLeaveBalanceRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? JobPosition,
    DateTime HireDate,
    int SeniorityYears,
    decimal DailySalary
);

public record VacationLeaveRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? EmployeePosition,
    DateTime RequestDate,
    DateTime StartDate,
    DateTime EndDate,
    DateTime ReturnToWorkDate,
    int RequestedDays,
    VacationLeaveStatus Status,
    string StatusName,
    int? ImmediateSupervisorId,
    string? ImmediateSupervisorName,
    DateTime? ApprovedBySupervisorDate,
    int? HrApproverId,
    string? HrApproverName,
    DateTime? ApprovedByHrDate,
    string? RejectionReason,
    bool IncludeVacationBonusPayment,
    decimal VacationBonusPaymentAmount,
    string? DigitalSignatureHash,
    string? Notes
);

public record CreateVacationLeaveRequestDto(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? EmployeePosition,
    DateTime StartDate,
    DateTime EndDate,
    DateTime ReturnToWorkDate,
    int RequestedDays,
    bool IncludeVacationBonusPayment,
    string? Notes
);

public record ApproveVacationLeaveRequestDto(
    int RequestId,
    int CompanyId,
    string ApproverRole, 
    int ApproverId,
    string ApproverName
);

public record RejectVacationLeaveRequestDto(
    int RequestId,
    int CompanyId,
    int ApproverId,
    string ApproverName,
    string RejectionReason
);

public record VacationNonTakenSettlementDto(
    int Id,
    int CompanyId,
    string SettlementFolio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    int DaysSettledCount,
    decimal DailySalaryRate,
    decimal TotalCompensationAmount,
    decimal VacationBonusCompensationAmount,
    decimal GrandTotalSettlement,
    DateTime SettlementDate,
    string Reason,
    string PaymentStatus,
    string? Notes
);

public record CreateVacationNonTakenSettlementRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    int DaysSettledCount,
    decimal DailySalaryRate,
    string Reason,
    string? Notes
);

public record WorkIncidentTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    IncidentCategory Category,
    string CategoryName,
    bool AffectsPayrollAttendance,
    bool RequiresJustificationFile,
    bool IsActive
);

public record CreateWorkIncidentTypeRequest(
    int CompanyId,
    string Code,
    string Name,
    string? Description,
    IncidentCategory Category,
    bool AffectsPayrollAttendance,
    bool RequiresJustificationFile
);

public record UpdateWorkIncidentTypeRequest(
    int Id,
    int CompanyId,
    string Name,
    string? Description,
    IncidentCategory Category,
    bool AffectsPayrollAttendance,
    bool RequiresJustificationFile,
    bool IsActive
);

public record EmployeeWorkIncidentDto(
    int Id,
    int CompanyId,
    string Folio,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? EmployeePosition,
    int IncidentTypeId,
    string IncidentTypeCode,
    string IncidentTypeName,
    DateTime IncidentDate,
    DateTime? IncidentEndDate,
    int DaysCount,
    string? SupervisorNotes,
    string? JustificationEvidenceUrl,
    IncidentStatus Status,
    string StatusName,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc
);

public record CreateEmployeeWorkIncidentRequest(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string? EmployeePosition,
    int IncidentTypeId,
    DateTime IncidentDate,
    DateTime? IncidentEndDate,
    int DaysCount,
    string? SupervisorNotes,
    string? JustificationEvidenceUrl
);

public record ApproveEmployeeWorkIncidentRequest(
    int IncidentId,
    int CompanyId,
    string AuthorizedBy
);

public record OfficialHolidayCalendarDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    DateTime HolidayDate,
    string Name,
    string? Description,
    bool IsMandatoryLftArt74,
    bool IsContractualUnionDay,
    decimal OvertimePremiumMultiplier
);

public record CreateOfficialHolidayRequest(
    int CompanyId,
    int FiscalYear,
    DateTime HolidayDate,
    string Name,
    string? Description,
    bool IsMandatoryLftArt74,
    bool IsContractualUnionDay,
    decimal OvertimePremiumMultiplier
);

public record VacationIncidentSummaryKpisDto(
    int TotalActiveWorkersWithVacation,
    int PendingApprovalVacationRequests,
    int TotalDaysTakenThisYear,
    decimal TotalVacationBonusPaidYear,
    int ActiveWorkIncidentsMonth,
    int UpcomingHolidaysCount
);
