using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Perfil satélite extendido 1:1 para trabajadores/operadores (<c>abcTrabajadores.aspx</c>)
/// evitando inflar <c>EmployeeMasters</c> conforme a reglas anti-mega-tabla.
/// </summary>
[Table("EmployeeLegacyProfiles", Schema = "Workforce")]
public class EmployeeLegacyProfileRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    public int? SubWorkerTypeId { get; set; }
    public int? CanacarPositionId { get; set; }
    public int? OperatorTripCostCategoryId { get; set; }
    public int? FleetOwnerId { get; set; }
    public int? WorkAreaId { get; set; }
    public int? BusinessLineId { get; set; }
    public int? AssociatedPayrollId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal WeeklyGuaranteedWage { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NfWeeklySalary { get; set; }

    public bool IsNominaNf { get; set; }
    public bool UseInverseWeeklySalaryCalc { get; set; }
    public bool ExcludeFromImssIsrSettlement { get; set; }
    public bool PayPerKilometer { get; set; }
    public bool PayCash { get; set; }
    public int SettlementDays { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal LoadedPrimaryMileRate { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal EmptyPrimaryMileRate { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal LoadedTeamMileRate { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal EmptyTeamMileRate { get; set; }

    [MaxLength(10)]
    public string SalaryCurrency { get; set; } = "MXN";

    [MaxLength(10)]
    public string SdiCurrency { get; set; } = "MXN";

    public int ImssWorkerType { get; set; }
    public int ImssSalaryType { get; set; }
    public bool ManualSbcEntry { get; set; }

    [MaxLength(30)]
    public string SbcType { get; set; } = "FIJO";

    [MaxLength(20)]
    public string TransportFigureCode { get; set; } = "01";

    [Column(TypeName = "decimal(8, 4)")]
    public decimal SavingsBoxPercentage { get; set; }

    [MaxLength(32)]
    public string? CardNumberMasked { get; set; }

    [MaxLength(8)]
    public string? CardLast4 { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal UnionFee { get; set; }

    public bool IsRehireable { get; set; } = true;
    public DateTime? VacationSeniorityDate { get; set; }
    public bool UseIndependentSeniorityTable { get; set; }
    public int IndependentYearEndBonusDays { get; set; }
    public int IndependentVacationBonusPercentage { get; set; }

    public bool HasPhoto { get; set; }
    public bool HasPersonalPhoto { get; set; }
    public bool HasIdentificationPdf { get; set; }
    public bool HasLicensePhoto { get; set; }
    public bool HasLicensePdf { get; set; }

    [MaxLength(100)]
    public string? IdentificationPdfName { get; set; }

    [MaxLength(100)]
    public string? LicensePdfName { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Contactos telefónicos y de emergencia del trabajador (<c>stp_TrabajadorTelefonosGuarda_2_v1</c>).
/// </summary>
[Table("EmployeePhoneContacts", Schema = "Workforce")]
public class EmployeePhoneContactRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    public int RelationshipId { get; set; }
    [MaxLength(60)]
    public string RelationshipName { get; set; } = string.Empty;

    public int PhoneTypeId { get; set; }
    [MaxLength(60)]
    public string PhoneTypeName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    public int ClassificationId { get; set; }
    [MaxLength(60)]
    public string ClassificationName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Comments { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Vínculo de cuentas contables del trabajador (<c>stp_Trabajador_CtaContable_Guarda_v1</c>).
/// </summary>
[Table("EmployeeAccountingAccountLinks", Schema = "Workforce")]
public class EmployeeAccountingAccountLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    public int AccountingAccountId { get; set; }
    [Required]
    [MaxLength(60)]
    public string AccountCode { get; set; } = string.Empty;

    [MaxLength(150)]
    public string AccountName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AccountType { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Calendario programado de retenciones INFONAVIT por trabajador (<c>stp_AgregaDeduccionInfonavit_v2</c>).
/// </summary>
[Table("EmployeeInfonavitSchedules", Schema = "Workforce")]
public class EmployeeInfonavitScheduleRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(40)]
    public string RetentionType { get; set; } = "CUOTA FIJA";

    [Column(TypeName = "decimal(18, 4)")]
    public decimal RetentionValue { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal UmaUmiValue { get; set; }

    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ComputedPeriodAmount { get; set; }

    [Required]
    [MaxLength(20)]
    public string GenerationMode { get; set; } = "AUTOMATIC";

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Documentos digitales adjuntos al expediente del trabajador (<c>stp_TipoAdjunto_Documentos_*</c>).
/// </summary>
[Table("EmployeeDocumentAttachments", Schema = "Workforce")]
public class EmployeeDocumentAttachmentRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    public int AttachmentTypeId { get; set; }

    [Required]
    [MaxLength(150)]
    public string DocumentName { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string FileToken { get; set; } = string.Empty;

    public DateTime? ExpirationDateUtc { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
