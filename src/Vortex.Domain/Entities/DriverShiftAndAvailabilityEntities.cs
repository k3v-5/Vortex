using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public class DriverDailyAvailabilityRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime AvailabilityDateUtc { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string DriverEmployeeNumber { get; set; } = string.Empty;
    public int? AssignedTractorId { get; set; }
    public string? TractorEconomicNumber { get; set; }
    public int? AssignedTrailerId { get; set; }
    public string? TrailerEconomicNumber { get; set; }
    public int? OperationalCellId { get; set; }
    public string? OperationalCellName { get; set; }
    public string AvailabilityStatus { get; set; } = "DISPONIBLE"; 
    public decimal DrivingHoursAccumulated { get; set; }
    public decimal RestHoursAccumulated { get; set; }
    public bool IsOnCallGuard { get; set; } 
    public bool IsTeamDrivingEligible { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverRestCycleNom087
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public DateTime ShiftDateUtc { get; set; }
    public decimal DrivingHoursAccumulated { get; set; }
    public decimal RestHoursAccumulated { get; set; }
    public DateTime? LastBreakStartUtc { get; set; }
    public int LastBreakDurationMinutes { get; set; }
    public decimal ContinuousDrivingHoursWithoutBreak { get; set; }
    public bool IsNom087Compliant { get; set; }
    public string ViolationCode { get; set; } = string.Empty; 
    public string ViolationNotes { get; set; } = string.Empty;
    public string DigitalAuditSealSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "VERIFIED";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SAFETY_AUDITOR";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverAbsenceIncident
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string IncidentFolio { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string AbsenceTypeCode { get; set; } = "PERMISO_GOCE"; 
    public string AbsenceTypeName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int TotalDaysCount { get; set; }
    public bool IsPreNotified { get; set; }
    public DateTime? NoticeDateUtc { get; set; }
    public int NoticeAdvanceHours { get; set; }
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByUserName { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string SupportingDocumentFolio { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string ResolutionNotes { get; set; } = string.Empty;
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "HR_OFFICER";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperationalWorkCell
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CellCode { get; set; } = string.Empty;
    public string CellName { get; set; } = string.Empty;
    public int SupervisorUserId { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public string PrimaryOperatingZone { get; set; } = string.Empty;
    public int TargetDriversCapacity { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<DriverCellAssignment> Assignments { get; set; } = new List<DriverCellAssignment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "OPERATIONS_DIRECTOR";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverCellAssignment
{
    public int Id { get; set; }
    public int OperationalWorkCellId { get; set; }
    public OperationalWorkCell? OperationalWorkCell { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public string DriverCategory { get; set; } = "SENIOR_FORANEO"; 
    public bool IsPostureroGuard { get; set; } 
    public int? DesignatedTractorId { get; set; }
    public string? DesignatedTractorEconomicNumber { get; set; }
    public int? DesignatedTrailerId { get; set; }
    public string? DesignatedTrailerEconomicNumber { get; set; }
    public bool IsTeamDrivingEligible { get; set; }
    public int? TeamPartnerDriverId { get; set; }
    public string? TeamPartnerDriverName { get; set; }
    public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "ACTIVE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "TRAFFIC_SUPERVISOR";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DriverWeeklyShiftSchedule
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public int WeekNumber { get; set; }
    public int Year { get; set; }
    public string ShiftPatternName { get; set; } = "Standard-Foraneo"; 

    public bool MondayActive { get; set; } = true;
    public TimeSpan? MondayStartTime { get; set; }
    public TimeSpan? MondayEndTime { get; set; }

    public bool TuesdayActive { get; set; } = true;
    public TimeSpan? TuesdayStartTime { get; set; }
    public TimeSpan? TuesdayEndTime { get; set; }

    public bool WednesdayActive { get; set; } = true;
    public TimeSpan? WednesdayStartTime { get; set; }
    public TimeSpan? WednesdayEndTime { get; set; }

    public bool ThursdayActive { get; set; } = true;
    public TimeSpan? ThursdayStartTime { get; set; }
    public TimeSpan? ThursdayEndTime { get; set; }

    public bool FridayActive { get; set; } = true;
    public TimeSpan? FridayStartTime { get; set; }
    public TimeSpan? FridayEndTime { get; set; }

    public bool SaturdayActive { get; set; } = false;
    public TimeSpan? SaturdayStartTime { get; set; }
    public TimeSpan? SaturdayEndTime { get; set; }

    public bool SundayActive { get; set; } = false;
    public TimeSpan? SundayStartTime { get; set; }
    public TimeSpan? SundayEndTime { get; set; }

    public decimal TotalScheduledHours { get; set; }
    public bool IsApproved { get; set; } = true;
    public string ApprovedByUserName { get; set; } = string.Empty;
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVE";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "DISPATCH_CHIEF";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
