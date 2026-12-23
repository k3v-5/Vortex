using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum VacationLeaveStatus
{
    PendienteJefe = 1,
    AprobadoJefe = 2,
    AprobadoRH = 3,
    Rechazado = 4,
    Disfrutado = 5,
    Cancelado = 6
}

public enum IncidentCategory
{
    PermisoConGoce = 1,
    PermisoSinGoce = 2,
    FaltaInjustificada = 3,
    SuspensionDisciplinaria = 4,
    IncapacidadInterna = 5
}

public enum IncidentStatus
{
    Registrada = 1,
    Aprobada = 2,
    Rechazada = 3
}

public class VacationLeaveBalance
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string? JobPosition { get; set; }
    public DateTime HireDate { get; set; }
    public int SeniorityYears { get; set; }
    public DateTime AnniversaryDate { get; set; }

    public int TotalEarnedDays { get; set; } 
    public int DaysTaken { get; set; }       
    public int DaysPending { get; set; }     
    public int RemainingDaysBalance { get; set; } 

    public decimal DailySalary { get; set; }
    public decimal VacationBonusRate { get; set; } = 0.25m; 
    public decimal VacationBonusAmount { get; set; }        
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VacationLeaveRequest
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string? EmployeePosition { get; set; }

    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime ReturnToWorkDate { get; set; }
    public int RequestedDays { get; set; }

    public VacationLeaveStatus Status { get; set; } = VacationLeaveStatus.PendienteJefe;

    public int? ImmediateSupervisorId { get; set; }
    public string? ImmediateSupervisorName { get; set; }
    public DateTime? ApprovedBySupervisorDate { get; set; }

    public int? HrApproverId { get; set; }
    public string? HrApproverName { get; set; }
    public DateTime? ApprovedByHrDate { get; set; }

    public string? RejectionReason { get; set; }

    public bool IncludeVacationBonusPayment { get; set; }
    public decimal VacationBonusPaymentAmount { get; set; }

    public string? DigitalSignatureHash { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VacationNonTakenSettlement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string SettlementFolio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;

    public int DaysSettledCount { get; set; }
    public decimal DailySalaryRate { get; set; }
    public decimal TotalCompensationAmount { get; set; }
    public decimal VacationBonusCompensationAmount { get; set; }
    public decimal GrandTotalSettlement { get; set; }

    public DateTime SettlementDate { get; set; } = DateTime.UtcNow;
    public string Reason { get; set; } = "Finiquito Laboral";
    public string PaymentStatus { get; set; } = "PAGADO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class WorkIncidentType
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public IncidentCategory Category { get; set; } = IncidentCategory.PermisoConGoce;
    public bool AffectsPayrollAttendance { get; set; }
    public bool RequiresJustificationFile { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<EmployeeWorkIncident> Incidents { get; set; } = new List<EmployeeWorkIncident>();
}

public class EmployeeWorkIncident
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string? EmployeePosition { get; set; }

    public int IncidentTypeId { get; set; }
    public WorkIncidentType? IncidentType { get; set; }
    public string IncidentTypeCode { get; set; } = string.Empty;
    public string IncidentTypeName { get; set; } = string.Empty;

    public DateTime IncidentDate { get; set; } = DateTime.UtcNow;
    public DateTime? IncidentEndDate { get; set; }
    public int DaysCount { get; set; } = 1;

    public string? SupervisorNotes { get; set; }
    public string? JustificationEvidenceUrl { get; set; }

    public IncidentStatus Status { get; set; } = IncidentStatus.Registrada;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OfficialHolidayCalendar
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public DateTime HolidayDate { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public bool IsMandatoryLftArt74 { get; set; } = true;
    public bool IsContractualUnionDay { get; set; }
    public decimal OvertimePremiumMultiplier { get; set; } = 2.0m; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
