using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for individual scheduled bonuses and deductions (e_NominaBonosDescuentosIndividuales).
/// Corresponds to legacy screen abcNominaBonosDescuentosIndividuales.aspx.
/// </summary>
public class PayrollIndividualBonusDeductionLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdTrabajador { get; set; }
    public int IdPeriodo { get; set; }
    public int IdNominaDeduccionEmpresa { get; set; }
    public string? ConceptoNomina { get; set; }
    public int Tipo { get; set; }
    public int? TipoOriginal { get; set; }
    public string TipoAgregado { get; set; } = "MANUAL";
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public decimal Importe { get; set; }
    public decimal ImporteTotal { get; set; }
    public int? IdCuentaContable { get; set; }
    public string? Observaciones { get; set; }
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
/// Legacy entity for payroll concept/extraordinary/FONACOT upload headers (e_NominaCargaLayout_Encabezado).
/// Corresponds to legacy screens abcNominaCargaLayoutConceptos.aspx, abcNominaCargaLayoutExtraOrdinario.aspx, abcNominaCargaLayoutFonacot.aspx.
/// </summary>
public class PayrollLegacyLayoutHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string LayoutCategory { get; set; } = "ORDINARY";
    public string TipoSeleccion { get; set; } = "PERIODO";
    public int IdPeriodo { get; set; }
    public int? NoNomina { get; set; }
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public decimal? TipoCambio { get; set; }
    public string UsuarioCarga { get; set; } = "SYSTEM";
    public int TotalInsertado { get; set; }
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
/// Legacy entity for payroll layout detail rows (e_NominaCargaLayout_Detalle).
/// </summary>
public class PayrollLegacyLayoutDetailRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdLayout { get; set; }
    public int RowNumber { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public int? NoNomina { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public string TipoConcepto { get; set; } = "PERCEPCION";
    public decimal Importe { get; set; }
    public string? Referencia { get; set; }
    public bool IsEnabled { get; set; } = true;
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
