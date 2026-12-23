using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// abcNominaTablaISR.aspx (L368) - Tabulador de retención de ISR por periodicidad.
/// </summary>
public class PayrollTaxIsrBracketLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime VigenteDesde { get; set; }
    public string Periodicidad { get; set; } = "MENSUAL";
    public decimal LimiteInferior { get; set; }
    public decimal CuotaFija { get; set; }
    public decimal Porcentaje { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// abcNominaTablaSubsidioEmpleo.aspx (L369) - Tabulador de subsidio para el empleo por periodicidad.
/// </summary>
public class PayrollEmploymentSubsidyBracketLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime VigenteDesde { get; set; }
    public string Periodicidad { get; set; } = "MENSUAL";
    public decimal LimiteInferior { get; set; }
    public decimal Subsidio { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// abcNominaTesoreriaNoFiscalCXP.aspx (L372) - Integración de cuentas por pagar para nómina tesorería no fiscal.
/// </summary>
public class PayrollTreasuryNoFiscalCxpRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public DateTime FechaCxp { get; set; }
    public decimal MontoRecibos { get; set; }
    public string IdRecibos { get; set; } = string.Empty;
    public decimal Iva { get; set; }
    public decimal Comision { get; set; }
    public int IdProveedor { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public int IdCxpGenerado { get; set; }
    public bool IsPeriodClosed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
