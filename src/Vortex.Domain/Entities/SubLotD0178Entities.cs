using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Employee benefit percentage/fixed assignment per payroll catalog (abcNominaPrestaciones.aspx).
/// </summary>
public class PayrollBenefitAssignmentLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdNominaCatalogo { get; set; }
    public string CodigoNomina { get; set; } = string.Empty;
    public string ConceptoNombre { get; set; } = string.Empty;
    public decimal PorcentajeDeSueldo { get; set; }
    public int IdTrabajador { get; set; }
    public string TrabajadorNombre { get; set; } = string.Empty;
    public bool MontoFijo { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Payroll accounting provision rule definition (abcNominaProvisiones.aspx).
/// </summary>
public class PayrollProvisionLegacyDefinitionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public string CodigoNomina { get; set; } = string.Empty;
    public int IdCuentaContable { get; set; }
    public string Cuenta { get; set; } = string.Empty;
    public string PeriodicidadPagoSAT { get; set; } = string.Empty;
    public string FormaDePago { get; set; } = "PORCENTAJE";
    public string TipoPorcentaje { get; set; } = "SUELDO";
    public decimal SueldoPorcentaje { get; set; }
    public string CodigoConceptoNomina { get; set; } = string.Empty;
    public decimal MontoFijo { get; set; }
    public string CodigoConceptoNominaPercepcion { get; set; } = string.Empty;
    public string Estatus { get; set; } = "ACTIVO";
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Per-company default period preference for receipt workspaces (abcNominaReciboAdministrativo.aspx).
/// </summary>
public class PayrollDefaultPeriodPreferenceRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string ModuleKey { get; set; } = "ADMINISTRATIVO";
    public int IdPeriodo { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Unified legacy payroll receipt header for Administrative and Aguinaldo receipts
/// (abcNominaReciboAdministrativo.aspx, abcNominaReciboAguinaldo.aspx, abcNominaReciboEditar*.aspx).
/// </summary>
public class PayrollReceiptLegacyHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string ReceiptKind { get; set; } = "ADMINISTRATIVO";
    public int IdPeriodo { get; set; }
    public string NoNomina { get; set; } = string.Empty;
    public int IdTrabajador { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public string TrabajadorRfc { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public DateTime? FechaIngreso { get; set; }
    public string Contrato { get; set; } = string.Empty;
    public string TipoJornada { get; set; } = "DIURNA";
    public int IdNomina { get; set; }
    public int IdCategoria { get; set; }
    public int IdBase { get; set; }
    public int IdDepartamento { get; set; }
    public decimal Sdi { get; set; }
    public decimal SalarioBaseCotApar { get; set; }
    public int DiasPeriodo { get; set; }
    public int DiasTrabajados { get; set; }
    public bool IsAutorizado { get; set; }
    public string? MotivoEliminacion { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Receipt line items for Perceptions ("P"), Deductions ("D"), and Employer Obligations ("OP").
/// </summary>
public class PayrollReceiptLegacyConceptLineRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int ReceiptId { get; set; }
    public string LineType { get; set; } = "P";
    public int IdConcepto { get; set; }
    public string ConceptoNombre { get; set; } = string.Empty;
    public decimal Importe { get; set; }
    public decimal ImporteGravado { get; set; }
    public decimal ImporteExento { get; set; }
    public string? Color { get; set; }
    public string? ColorLetra { get; set; }
    public bool IsEditable { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catalog of daily fixed bonuses per company (stp_BonosFijosxDia_List).
/// </summary>
public class PayrollFixedDailyBonusCatalogRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal ImporteDiario { get; set; }
    public bool IsActive { get; set; } = true;
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Daily receipt incidence ("INCIDENCIA") and fixed daily bonus ("BONO_DIA") entries.
/// </summary>
public class PayrollReceiptLegacyDayEntryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string EntryKind { get; set; } = "INCIDENCIA";
    public int IdTrabajador { get; set; }
    public int IdPeriodo { get; set; }
    public DateTime Fecha { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int Horas { get; set; }
    public decimal Importe { get; set; }
    public int CompanyId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
