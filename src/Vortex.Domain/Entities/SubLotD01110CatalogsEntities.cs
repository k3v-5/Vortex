using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Catálogo normalizado de tipos de trabajador (legacy <c>e_TipoTrabajador</c>, pantalla <c>abcTipoTrabajador.aspx</c>).
/// </summary>
[Table("EmployeeTypeCatalogs", Schema = "Payroll")]
public class EmployeeTypeCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int? CompanyId { get; set; }
    public int? LegacySystemCode { get; set; }
    public bool IsSystemRecord { get; set; }

    [Required]
    [MaxLength(50)]
    public string Description { get; set; } = string.Empty;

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
/// Catálogo de plantillas PDF dinámicas (legacy <c>e_PlantillaPDFSharp</c>).
/// </summary>
[Table("PdfTemplateCatalogs", Schema = "Master")]
public class PdfTemplateCatalogRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int? CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TemplateType { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string OriginModule { get; set; } = string.Empty;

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
/// Relación de plantillas PDF por registro de negocio (legacy <c>e_PlantillaPDFSharp_RegistroConfiguracion</c>).
/// Reutilizable para <c>TIPO TRABAJADOR</c> y <c>TRABAJADORES</c>.
/// </summary>
[Table("PdfTemplateAssignmentLinks", Schema = "Master")]
public class PdfTemplateAssignmentLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TemplateId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TemplateType { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string TemplateCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string OriginModule { get; set; } = string.Empty;

    public int OriginRecordId { get; set; }

    [Required]
    [MaxLength(50)]
    public string OriginTableName { get; set; } = string.Empty;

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
/// Personal externo autorizado para recepción de materiales o acceso a taller (legacy <c>e_TrabajadorExterno</c>, <c>abcTrabajadoreExterno.aspx</c>).
/// </summary>
[Table("ExternalWorkers", Schema = "Workforce")]
public class ExternalWorkerRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string ExternalCompanyName { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? AccessKeyHash { get; set; }

    public bool HasAccessKey { get; set; }
    public bool CanReceiveMaterial { get; set; }
    public bool HasWorkshopPortalAccess { get; set; }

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
/// Política de viáticos y elegibilidad de cuentas por trabajador/operador
/// (paridad con <c>stp_MuestraPoliticaDeGastos</c> y <c>PickTrabajadorViaticos.aspx</c>).
/// </summary>
[Table("WorkerExpensePolicies", Schema = "DriverTravelExpenses")]
public class WorkerTravelExpensePolicyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string EmployeeName { get; set; } = string.Empty;

    public bool HasBankAccountReady { get; set; }
    public bool HasAccountingAccountReady { get; set; }
    public bool IsPolicyActive { get; set; } = true;

    [MaxLength(500)]
    public string? PolicySummary { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxDailyFoodAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxDailyLodgingAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxDailyTollAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxDailyFuelAmount { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MaxDailyOtherAmount { get; set; }

    public bool AllowCompanionAssignment { get; set; }

    [MaxLength(60)]
    public string AllowedCompanionScope { get; set; } = "TODOS";

    [MaxLength(100)]
    public string? AuthorizedBy { get; set; }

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
