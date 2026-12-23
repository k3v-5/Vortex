using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum SocialSecurityWorkerType
{
    Permanente = 1,
    EventualCiudad = 2,
    EventualConstruccion = 3
}

public enum SocialSecurityWorkingDayType
{
    Completa8h = 1,
    Reducida = 2,
    SemanaReducida = 3
}

public enum SocialSecurityEmployeeStatus
{
    Activo = 1,
    Baja = 2,
    Incapacitado = 3,
    Pensionado = 4
}

public enum SocialSecurityMovementType
{
    AltaReingreso = 1,
    BajaDefinitiva = 2,
    ModificacionSalarioSbc = 3
}

public enum SocialSecurityMovementTransmissionStatus
{
    PendienteEnvio = 1,
    TransmitidoIdse = 2,
    AceptadoImss = 3,
    RechazadoConError = 4
}

public enum ImssDisabilityBranchType
{
    RiesgoDeTrabajoRT = 1,
    EnfermedadGeneralEG = 2,
    MaternidadPrenatal = 3,
    MaternidadPostnatal = 4,
    AccidenteEnTrayecto = 5
}

public enum InfonavitDiscountType
{
    PorcentajeSalario = 1,
    CuotaFijaPesos = 2,
    FactorDescuentoVsmUma = 3
}

public enum LoanRetentionStatus
{
    Activo = 1,
    Suspendido = 2,
    Concluido = 3,
    Cancelado = 4
}

public class EmployeeSocialSecurityProfile
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty; 
    public string EmployerRegistrationNumber { get; set; } = string.Empty; 
    public string Department { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public SocialSecurityWorkerType WorkerType { get; set; } = SocialSecurityWorkerType.Permanente;
    public SocialSecurityWorkingDayType WorkingDayType { get; set; } = SocialSecurityWorkingDayType.Completa8h;
    public decimal DailySalary { get; set; }
    public decimal IntegrationFactor { get; set; } 
    public decimal BaseContributionSalarySbc { get; set; } 
    public DateTime AffiliationDateUtc { get; set; }
    public DateTime? LastSbcModificationDateUtc { get; set; }
    public SocialSecurityEmployeeStatus Status { get; set; } = SocialSecurityEmployeeStatus.Activo;
    public string MedicalClinicUmf { get; set; } = string.Empty; 
    public string StateCodeImss { get; set; } = string.Empty; 
    public bool HasInfonavitCredit { get; set; }
    public bool HasFonacotCredit { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class SocialSecurityMovement
{
    public int Id { get; set; }
    public string MovementFolio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string EmployerRegistrationNumber { get; set; } = string.Empty;
    public SocialSecurityMovementType MovementType { get; set; }
    public DateTime MovementDateUtc { get; set; }
    public decimal PreviousBaseContributionSalarySbc { get; set; }
    public decimal NewBaseContributionSalarySbc { get; set; }
    public string? SeparationCauseCode { get; set; } 
    public string? SeparationCauseDescription { get; set; }
    public string? IdseBatchLotFolio { get; set; } 
    public string? IdseAcknowledgmentReceiptHash { get; set; } 
    public SocialSecurityMovementTransmissionStatus TransmissionStatus { get; set; } = SocialSecurityMovementTransmissionStatus.PendienteEnvio;
    public DateTime? TransmissionDateUtc { get; set; }
    public DateTime? ImssApprovalDateUtc { get; set; }
    public string? TransmissionErrorMessage { get; set; }
    public string TransmittedByUserId { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class ImssMedicalDisability
{
    public int Id { get; set; }
    public string CertificateFolio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public ImssDisabilityBranchType DisabilityBranch { get; set; }
    public int AuthorizedDaysCount { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public decimal SubsidizedPercentageByImss { get; set; } 
    public bool IsInitialDisability { get; set; } 
    public bool CompanySubsidizesFirstThreeDays { get; set; } 
    public decimal CompanyAbsorbedAmount { get; set; }
    public bool HasPermanentSequelaeDischarge { get; set; } 
    public string? StFormatNumber { get; set; } 
    public string AttendingDoctorName { get; set; } = string.Empty;
    public string MedicalClinicUmf { get; set; } = string.Empty;
    public string Status { get; set; } = "Vigente"; 
    public string? DiagnosisSummary { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class InfonavitLoanRetention
{
    public int Id { get; set; }
    public string LoanCreditNumber { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string NoticeRetentionFolio { get; set; } = string.Empty; 
    public DateTime NoticeDateUtc { get; set; }
    public InfonavitDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; } 
    public decimal MonthlyHousingInsuranceDeduction { get; set; } 
    public decimal AccumulatedBimonthlyRetainedAmount { get; set; }
    public LoanRetentionStatus Status { get; set; } = LoanRetentionStatus.Activo;
    public DateTime? SuspensionNoticeDateUtc { get; set; }
    public string? SuspensionNoticeFolio { get; set; }
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class FonacotRetentionCredit
{
    public int Id { get; set; }
    public string CreditNumber { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public int TotalInstallmentsCount { get; set; }
    public int CurrentInstallmentNumber { get; set; }
    public decimal MonthlyRetentionAmount { get; set; }
    public decimal TotalCreditAmount { get; set; }
    public decimal TotalRetainedSoFar { get; set; }
    public decimal OutstandingBalance { get; set; }
    public LoanRetentionStatus Status { get; set; } = LoanRetentionStatus.Activo;
    public string? ConfrontaDiscrepancyNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}

public class SocialSecurityTaxReport
{
    public int Id { get; set; }
    public string ReportFolio { get; set; } = string.Empty; 
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public int? FiscalBimonth { get; set; } 
    public string EmployerRegistrationNumber { get; set; } = string.Empty;
    public decimal WorkRiskPremiumRate { get; set; } 
    public int ActiveWorkersCount { get; set; }
    public decimal TotalBaseContributionSalarySbc { get; set; }
    public decimal TotalEmployerImssQuota { get; set; }
    public decimal TotalWorkerImssQuota { get; set; }
    public decimal TotalRcvQuota { get; set; } 
    public decimal TotalInfonavitHousingContribution { get; set; } 
    public decimal TotalInfonavitLoanAmortization { get; set; } 
    public decimal TotalFonacotRetention { get; set; }
    public decimal TotalIsrWithholdingAmount { get; set; } 
    public decimal GrandTotalSettlementAmount { get; set; }
    public string SettlementStatus { get; set; } = "Generada"; 
    public string? BankPaymentReferenceSipare { get; set; } 
    public DateTime? PaymentDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
    public int CompanyId { get; set; }
}
