using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Payroll catalog definition configuration (abcNominaCatalogo.aspx).
/// </summary>
public class PayrollCatalogDefinitionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool TieneCategorias { get; set; }
    public string TipoIsr { get; set; } = "Tablas";
    public decimal Porcentaje { get; set; }
    public bool PeriodoIndependiente { get; set; }
    public bool Timbrar { get; set; } = true;
    public bool EsAsimilado { get; set; }
    public bool IntegraLiquidaciones { get; set; }
    public bool IntegraBitacoras { get; set; }
    public string TipoAjusteComplemento { get; set; } = string.Empty;
    public bool SoloNomina2 { get; set; }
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
/// Global payroll deduction or perception concept catalog (abcNominaDeduccionGlobal.aspx).
/// </summary>
public class PayrollGlobalConceptDefinitionRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int TipoConcepto { get; set; } = 1; // 1 = Deduccion, 2 = Percepcion
    public string CodigoNomina { get; set; } = string.Empty;
    public string Concepto { get; set; } = string.Empty;
    public string? CuentaContable { get; set; }
    public int IdCuenta { get; set; }
    public bool EsFiscal { get; set; }
    public string? CodigoSat { get; set; }
    public int IdCodigoSat { get; set; }
    public string Estatus { get; set; } = "ACTIVO";
    public bool ManipularEnRecibo { get; set; }
    public bool ConceptoDefault { get; set; }
    public string? Observaciones { get; set; }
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
/// Company-scoped assignment of global payroll deductions and perceptions (abcNominaDeduccionEmpresa.aspx).
/// </summary>
public class PayrollCompanyConceptAssignmentRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdConceptoGlobal { get; set; }
    public int Tipo { get; set; } = 1; // 1 = Deduccion, 2 = Percepcion
    public string? CuentaContable { get; set; }
    public int IdCuentaContable { get; set; }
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
