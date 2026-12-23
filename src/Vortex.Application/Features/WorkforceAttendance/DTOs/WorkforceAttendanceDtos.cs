using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.WorkforceAttendance.DTOs;

public record OvertimeWorkDto(
    int Id,
    string Folio,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    DateTime ShiftDate,
    decimal HoursRequested,
    string OvertimeType,
    decimal HourlyRateMxn,
    decimal TotalAmountMxn,
    string Reason,
    string ApprovalStatus,
    string ApprovedBy,
    DateTime? ApprovedAtUtc,
    string RejectionReason
);

public record CreateOvertimeRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    DateTime ShiftDate,
    decimal HoursRequested,
    string OvertimeType,
    decimal HourlyRateMxn,
    string Reason
);

public record AuthorizeOvertimeRequest(
    int Id,
    string ApprovedBy,
    bool Approved,
    string? RejectionReason = null
);

public record TeleworkHomeOfficeDto(
    int Id,
    string Folio,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    DateTime WorkDate,
    string Reason,
    string ApprovalStatus,
    string ApprovedBy,
    DateTime? ApprovedAtUtc,
    string IpAddress,
    bool HasSignedAgreement,
    string DeliverablesSummary
);

public record CreateHomeOfficeRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Department,
    DateTime WorkDate,
    string Reason,
    string IpAddress,
    bool HasSignedAgreement,
    string DeliverablesSummary
);

public record AuthorizeHomeOfficeRequest(
    int Id,
    string ApprovedBy,
    bool Approved
);

public record TimeOffRequestDto(
    int Id,
    string Folio,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    int TotalDays,
    bool IsPaid,
    string ApprovalStatus,
    string ApprovedBy,
    DateTime? ApprovedAtUtc,
    string Reason
);

public record CreateTimeOffRequest(
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    int TotalDays,
    bool IsPaid,
    string Reason
);

public record AuthorizeTimeOffRequest(
    int Id,
    string ApprovedBy,
    bool Approved
);

public record BiometricAttendanceLogDto(
    int Id,
    int CompanyId,
    string DeviceId,
    string DeviceName,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    DateTime CheckTimestampUtc,
    string CheckType,
    decimal? LocationLatitude,
    decimal? LocationLongitude,
    string VerificationMethod,
    bool IsManualOverride,
    string OverrideJustification
);

public record RegisterBiometricPunchRequest(
    string DeviceId,
    string DeviceName,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string CheckType,
    decimal? LocationLatitude,
    decimal? LocationLongitude,
    string VerificationMethod,
    bool IsManualOverride = false,
    string OverrideJustification = ""
);

public record PayrollCalendarWeekDto(
    int Id,
    int CompanyId,
    int WeekNumber,
    int FiscalYear,
    int CalendarMonth,
    DateTime PeriodStartDate,
    DateTime PeriodEndDate,
    string WeekType,
    bool IsClosedForPayroll,
    string Notes
);

public record CreatePayrollWeekRequest(
    int WeekNumber,
    int FiscalYear,
    int CalendarMonth,
    DateTime PeriodStartDate,
    DateTime PeriodEndDate,
    string WeekType,
    string Notes
);

public record PayrollDeductionDto(
    int Id,
    int CompanyId,
    string Code,
    string ConceptName,
    bool IsFixed,
    bool IsGlobal,
    bool IsPercentage,
    decimal DefaultAmountMxn,
    decimal DefaultPercentage,
    bool AppliesToOperatorsOnly,
    string SatDeductionCode,
    string Status
);

public record CreateDeductionRequest(
    string Code,
    string ConceptName,
    bool IsFixed,
    bool IsGlobal,
    bool IsPercentage,
    decimal DefaultAmountMxn,
    decimal DefaultPercentage,
    bool AppliesToOperatorsOnly,
    string SatDeductionCode
);

public record WorkforceGroupDeductionDto(
    int Id,
    int CompanyId,
    int DeductionId,
    string DeductionCode,
    string DeductionConcept,
    string TargetGroupType,
    decimal Percentage,
    decimal MaximumCapMxn,
    int CalculationPriority,
    bool ApplyOnlyToTripPay,
    string Status
);

public record CreateWorkforceGroupDeductionRequest(
    int DeductionId,
    string DeductionCode,
    string DeductionConcept,
    string TargetGroupType,
    decimal Percentage,
    decimal MaximumCapMxn,
    int CalculationPriority,
    bool ApplyOnlyToTripPay
);

public record MinimumWageTabulatorDto(
    int Id,
    int CompanyId,
    DateTime EffectiveDate,
    decimal GeneralMinimumWageMxn,
    decimal NorthernBorderMinimumWageMxn,
    decimal DailyUmaMxn,
    decimal DailyUmiMxn,
    decimal ProfessionalWageBenchmarkMxn,
    string Status
);

public record CreateMinimumWageTabulatorRequest(
    DateTime EffectiveDate,
    decimal GeneralMinimumWageMxn,
    decimal NorthernBorderMinimumWageMxn,
    decimal DailyUmaMxn,
    decimal DailyUmiMxn,
    decimal ProfessionalWageBenchmarkMxn
);

public record EmployeeSeparationReasonDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string SeveranceCategory,
    bool RequiresBoardApproval,
    string Status
);

public record CreateSeparationReasonRequest(
    string Code,
    string Description,
    string SeveranceCategory,
    bool RequiresBoardApproval
);

public record OperationalIncidentDto(
    int Id,
    string Folio,
    int CompanyId,
    string IncidentType,
    string Severity,
    string ReportedBy,
    DateTime IncidentDate,
    string Description,
    string ResolutionNotes,
    string Status
);

public record CreateOperationalIncidentRequest(
    string IncidentType,
    string Severity,
    string ReportedBy,
    DateTime IncidentDate,
    string Description,
    string ResolutionNotes
);

public record WorkforceAttendanceKpisDto(
    int TotalPendingOvertimeRequests,
    decimal TotalPendingOvertimeHours,
    int ActiveHomeOfficeWorkersToday,
    int WorkersOnTimeOffToday,
    int TotalBiometricPunchesToday,
    int OpenOperationalIncidents,
    decimal CurrentGeneralMinimumWageMxn,
    decimal CurrentNorthernBorderWageMxn
);


public record SaveLegacySeparationReasonRequest(
    int Id,
    string Code,
    string Description,
    string? SeveranceCategory,
    bool RequiresBoardApproval,
    string? User
);

public record LegacySeparationReasonSaveResultDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    string SeveranceCategory,
    bool RequiresBoardApproval,
    string Status,
    string Message
);
