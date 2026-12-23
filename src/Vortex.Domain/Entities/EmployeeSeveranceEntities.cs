using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TerminationType
{
    RenunciaVoluntaria = 1,
    SeparacionJustificadaArt47 = 2,
    DespidoInjustificadoArt48 = 3,
    MutuoConsentimiento = 4,
    IncapacidadPermanente = 5,
    JubilacionRetiro = 6
}

public enum SeveranceSettlementStatus
{
    Borrador = 1,
    Calculado = 2,
    AprobadoRRHH = 3,
    AutorizadoLegal = 4,
    DispersadoTesoreria = 5,
    RatificadoCFCRL = 6,
    Rechazado = 7,
    Cancelado = 8
}

public enum RatificationStatus
{
    PendienteAudiencia = 1,
    Ratificado = 2,
    EnMediacion = 3,
    Improcedente = 4
}

public class EmployeeSeveranceSettlement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public string SettlementFolio { get; set; } = string.Empty;

    public DateTime HireDateUtc { get; set; }
    public DateTime TerminationDateUtc { get; set; }
    public int SeniorityYears { get; set; }
    public int SeniorityDaysInLastYear { get; set; }

    public TerminationType TerminationType { get; set; }
    public SeveranceSettlementStatus Status { get; set; } = SeveranceSettlementStatus.Borrador;

    public decimal DailyBaseSalary { get; set; }
    public decimal IntegratedDailySalarySdi { get; set; }

    public decimal ProportionalVacationDays { get; set; }
    public decimal ProportionalVacationAmount { get; set; }
    public decimal ProportionalVacationBonusAmount { get; set; }
    public decimal ProportionalAnnualBonusDays { get; set; }
    public decimal ProportionalAnnualBonusAmount { get; set; }
    public decimal WorkedDaysPendingAmount { get; set; }

    public int ConstitutionalIndemnityDays { get; set; } 
    public decimal ConstitutionalIndemnityAmount { get; set; }
    public decimal SeniorityIndemnityDaysPerYear { get; set; } 
    public decimal SeniorityIndemnityAmount { get; set; }
    public decimal SeniorityPremiumDays { get; set; } 
    public decimal SeniorityPremiumAmount { get; set; }
    public decimal AdditionalGratificationAmount { get; set; }

    public decimal GrossSeveranceAmount { get; set; }
    public decimal ExemptSeveranceAmount { get; set; }
    public decimal TaxableSeveranceAmount { get; set; }
    public decimal IsrWithholdingAmount { get; set; }
    public decimal TotalDeductionsAmount { get; set; }
    public decimal NetSeveranceAmountToPay { get; set; }

    public string? ApprovedByHR { get; set; }
    public DateTime? ApprovedByHRAtUtc { get; set; }
    public string? AuthorizedByLegal { get; set; }
    public DateTime? AuthorizedByLegalAtUtc { get; set; }
    public string? DisbursedByTreasury { get; set; }
    public DateTime? DisbursedAtUtc { get; set; }
    public string? BankDisbursementReference { get; set; }

    public string? CfcrlRatificationFolio { get; set; }
    public DateTime? CfcrlRatificationDateUtc { get; set; }

    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<EmployeeSeverancePerceptionItem> Perceptions { get; set; } = new List<EmployeeSeverancePerceptionItem>();
    public virtual ICollection<EmployeeSeveranceDeductionItem> Deductions { get; set; } = new List<EmployeeSeveranceDeductionItem>();
    public virtual ICollection<SeveranceConciliationAgreement> Agreements { get; set; } = new List<SeveranceConciliationAgreement>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeSeverancePerceptionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int SeveranceSettlementId { get; set; }
    public virtual EmployeeSeveranceSettlement SeveranceSettlement { get; set; } = null!;

    public string PerceptionConceptCode { get; set; } = string.Empty;
    public string ConceptDescription { get; set; } = string.Empty;
    public string SatPerceptionCode { get; set; } = string.Empty;

    public decimal FactorDays { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal ExemptAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EmployeeSeveranceDeductionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int SeveranceSettlementId { get; set; }
    public virtual EmployeeSeveranceSettlement SeveranceSettlement { get; set; } = null!;

    public string DeductionConceptCode { get; set; } = string.Empty;
    public string ConceptDescription { get; set; } = string.Empty;
    public string SatDeductionCode { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public string? ReferenceDocumentNumber { get; set; }
    public bool IsInfonavitOrLoan { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceConciliationAgreement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int SeveranceSettlementId { get; set; }
    public virtual EmployeeSeveranceSettlement SeveranceSettlement { get; set; } = null!;

    public string AgreementFolio { get; set; } = string.Empty;
    public string CfcrlBranchOffice { get; set; } = string.Empty;
    public string ConciliatorOfficialName { get; set; } = string.Empty;
    public DateTime ScheduledAudienciaUtc { get; set; }
    public RatificationStatus RatificationStatus { get; set; } = RatificationStatus.PendienteAudiencia;

    public string? DigitalSignatureToken { get; set; }
    public string? SignedSettlementLetterPdfToken { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SeveranceSeparationCauseCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string CauseCode { get; set; } = string.Empty;
    public string CauseName { get; set; } = string.Empty;
    public string LegalArticleReference { get; set; } = string.Empty;
    public bool RequiresConstitutionalIndemnity { get; set; }
    public bool Requires20DaysPerYear { get; set; }
    public bool RequiresSeniorityPremium { get; set; }
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
