using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum VacationRequestStatus
{
    Borrador = 1,
    Solicitada = 2,
    AprobadaJefe = 3,
    AutorizadaRH = 4,
    EnGoce = 5,
    Completada = 6,
    Rechazada = 7,
    Cancelada = 8
}

public enum LaborIncidentType
{
    FaltaInjustificada = 1,
    PermisoConGoce = 2,
    PermisoSinGoce = 3,
    Retardo = 4,
    SuspensionDisciplinaria = 5,
    TiempoExtraordinario = 6,
    PrimaDominical = 7,
    DiaFestivoTrabajado = 8,
    DescansoLaborado = 9,
    ComisionEspecial = 10
}

public enum IncidentApprovalStatus
{
    Pendiente = 1,
    Autorizada = 2,
    Rechazada = 3,
    AplicadaNomina = 4
}

public enum MedicalDisabilityType
{
    RiesgoTrabajo = 1,
    EnfermedadGeneral = 2,
    Maternidad = 3,
    TrayectoAccidente = 4
}

public enum MedicalDisabilityStatus
{
    Registrada = 1,
    ValidadaIMSS = 2,
    EnSubsidio = 3,
    AltaMedica = 4,
    Rechazada = 5
}

public class EmployeeVacationBalance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime HireDateUtc { get; set; }
    public int SeniorityYears { get; set; }
    public int EntitledVacationDays { get; set; }
    public int DaysEnjoyed { get; set; }
    public int DaysPendingEnjoyment { get; set; }
    public decimal DailyBaseSalary { get; set; }
    public decimal VacationBonusPercentage { get; set; } = 25.0m;
    public decimal VacationBonusAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<EmployeeVacationRequest> VacationRequests { get; set; } = new List<EmployeeVacationRequest>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeVacationRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int VacationBalanceId { get; set; }
    public virtual EmployeeVacationBalance? VacationBalance { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string RequestFolio { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public DateTime ReturnToWorkDateUtc { get; set; }
    public int DaysRequested { get; set; }
    public decimal VacationSalaryAmount { get; set; }
    public decimal VacationBonusCalculated { get; set; }
    public int? SubstituteEmployeeId { get; set; }
    public string SubstituteEmployeeName { get; set; } = string.Empty;
    public VacationRequestStatus Status { get; set; } = VacationRequestStatus.Solicitada;
    public string? ApprovedByManager { get; set; }
    public DateTime? ApprovedByManagerAtUtc { get; set; }
    public string? AuthorizedByHR { get; set; }
    public DateTime? AuthorizedByHRAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeLaborIncident : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string IncidentFolio { get; set; } = string.Empty;
    public LaborIncidentType IncidentType { get; set; } = LaborIncidentType.PermisoConGoce;
    public DateTime IncidentDateUtc { get; set; }
    public int TotalDays { get; set; } = 1;
    public decimal TotalHours { get; set; }
    public string ReasonOrCause { get; set; } = string.Empty;
    public string SatAbsenceCode { get; set; } = string.Empty; 
    public string ImssAbsenceCode { get; set; } = string.Empty; 
    public decimal DeductionOrBonusAmount { get; set; }
    public IncidentApprovalStatus Status { get; set; } = IncidentApprovalStatus.Pendiente;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public int? PayrollPeriodId { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeMedicalDisability : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string NssNumber { get; set; } = string.Empty; 
    public string ImssCertificateFolio { get; set; } = string.Empty; 
    public MedicalDisabilityType DisabilityType { get; set; } = MedicalDisabilityType.EnfermedadGeneral;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int DaysAuthorized { get; set; }
    public decimal SubsidizedPercentage { get; set; } = 60.0m;
    public string MedicalDiagnostic { get; set; } = string.Empty;
    public string ClinicOrHospital { get; set; } = string.Empty;
    public MedicalDisabilityStatus Status { get; set; } = MedicalDisabilityStatus.Registrada;
    public bool IsExtendedCertificate { get; set; } 
    public string? ValidatedByHR { get; set; }
    public DateTime? ValidatedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AnnualBonusCalculation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public DateTime HireDateUtc { get; set; }
    public int DaysWorkedInYear { get; set; }
    public decimal DailyBaseSalary { get; set; }
    public int EntitledBonusDays { get; set; } = 15;
    public decimal GrossBonusAmount { get; set; }
    public decimal ExemptBonusAmount { get; set; } 
    public decimal TaxableBonusAmount { get; set; }
    public decimal IsrWithholdingAmount { get; set; } 
    public decimal NetBonusAmountToPay { get; set; }
    public string Status { get; set; } = "CALCULADO"; 
    public string? BankDisbursementReference { get; set; }
    public DateTime? DisbursedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProfitSharingDistribution : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public int DaysWorkedInYear { get; set; }
    public decimal AnnualWagesEarned { get; set; }
    public decimal AmountByDaysWorked { get; set; } 
    public decimal AmountByWagesEarned { get; set; } 
    public decimal TotalPtuGrossAmount { get; set; }
    public decimal PtuCappedAmount { get; set; } 
    public decimal ExemptPtuAmount { get; set; } 
    public decimal TaxablePtuAmount { get; set; }
    public decimal IsrWithholdingAmount { get; set; }
    public decimal NetPtuAmountToPay { get; set; }
    public string Status { get; set; } = "CALCULADO";
    public string? BankDisbursementReference { get; set; }
    public DateTime? DisbursedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
