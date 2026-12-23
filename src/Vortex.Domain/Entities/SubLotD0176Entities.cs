using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Legacy entity for severance/finiquito treasury payment deposits (fiscal and non-fiscal).
/// Corresponds to abcNominaFiniquitoTesoreria.aspx and abcNominaFiniquitoTesoreria2.aspx.
/// </summary>
public class PayrollFiniquitoTreasuryDepositLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdRecibo { get; set; }
    public int IdCategoria { get; set; }
    public string Trabajador { get; set; } = string.Empty;
    public int IdBanco { get; set; }
    public string BancoNombre { get; set; } = string.Empty;
    public int IdCuentaRetiro { get; set; }
    public string TipoDeposito { get; set; } = "03";
    public int NoCheque { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public int NoNomina { get; set; }
    public decimal ImporteNeto { get; set; }
    public DateTime FechaAplicacion { get; set; }
    public DateTime? FechaDeposito { get; set; }
    public string? Consecutivo { get; set; }
    public string? Referencia { get; set; }
    public int? IdPoliza { get; set; }
    public bool EsFiniquito { get; set; } = true;
    public bool EsTimbrado { get; set; }
    public bool EsFiscal { get; set; } = true;
    public bool IsClosedPeriod { get; set; }
    public string Estatus { get; set; } = "PENDIENTE";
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
/// Company-scoped state payroll tax rate and effective date (abcNominaImpuestoEstatal.aspx).
/// </summary>
public class PayrollCompanyStateTaxLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public decimal Porcentaje { get; set; }
    public DateTime? Vigencia { get; set; }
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
