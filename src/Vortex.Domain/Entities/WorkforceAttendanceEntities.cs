using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class OvertimeWorkRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime ShiftDate { get; set; }
    public decimal HoursRequested { get; set; }
    public string OvertimeType { get; set; } = "DOUBLE"; 
    public decimal HourlyRateMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = "PENDING"; 
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }
    public string RejectionReason { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TeleworkHomeOfficeRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string ApprovalStatus { get; set; } = "PENDING"; 
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public bool HasSignedAgreement { get; set; } = true;
    public string DeliverablesSummary { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TimeOffRequestRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string LeaveType { get; set; } = "VACATION"; 
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    public bool IsPaid { get; set; } = true;
    public string ApprovalStatus { get; set; } = "PENDING"; 
    public string ApprovedBy { get; set; } = string.Empty;
    public DateTime? ApprovedAtUtc { get; set; }
    public string Reason { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BiometricAttendanceLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public DateTime CheckTimestampUtc { get; set; }
    public string CheckType { get; set; } = "IN"; 
    public decimal? LocationLatitude { get; set; }
    public decimal? LocationLongitude { get; set; }
    public string VerificationMethod { get; set; } = "FINGERPRINT"; 
    public bool IsManualOverride { get; set; }
    public string OverrideJustification { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollCalendarWeek : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int WeekNumber { get; set; }
    public int FiscalYear { get; set; }
    public int CalendarMonth { get; set; }
    public DateTime PeriodStartDate { get; set; }
    public DateTime PeriodEndDate { get; set; }
    public string WeekType { get; set; } = "OPERATIVE_DRIVER"; 
    public bool IsClosedForPayroll { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollDeductionDefinition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public bool IsFixed { get; set; }
    public bool IsGlobal { get; set; }
    public bool IsPercentage { get; set; }
    public decimal DefaultAmountMxn { get; set; }
    public decimal DefaultPercentage { get; set; }
    public bool AppliesToOperatorsOnly { get; set; }
    public string SatDeductionCode { get; set; } = "001"; 
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkforceGroupDeductionRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DeductionId { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public string DeductionConcept { get; set; } = string.Empty;
    public string TargetGroupType { get; set; } = "DRIVERS"; 
    public decimal Percentage { get; set; }
    public decimal MaximumCapMxn { get; set; }
    public int CalculationPriority { get; set; } = 1;
    public bool ApplyOnlyToTripPay { get; set; }
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MinimumWageTabulator : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime EffectiveDate { get; set; }
    public decimal GeneralMinimumWageMxn { get; set; }
    public decimal NorthernBorderMinimumWageMxn { get; set; }
    public decimal DailyUmaMxn { get; set; }
    public decimal DailyUmiMxn { get; set; }
    public decimal ProfessionalWageBenchmarkMxn { get; set; }
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeSeparationReason : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SeveranceCategory { get; set; } = "VOLUNTARY_RESIGNATION"; 
    public bool RequiresBoardApproval { get; set; }
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalIncidentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public string Folio { get; set; } = string.Empty;
    public int CompanyId { get; set; }
    public string IncidentType { get; set; } = "TRAFFIC_DELAY"; 
    public string Severity { get; set; } = "MEDIUM"; 
    public string ReportedBy { get; set; } = string.Empty;
    public DateTime IncidentDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string ResolutionNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "OPEN"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
