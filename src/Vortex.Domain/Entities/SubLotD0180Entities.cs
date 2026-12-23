using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Zone-based historical minimum wage schedule (abcNominaSalarioMinimo.aspx).
/// Canonical schema: Payroll."PayrollMinimumWageZoneLegacies" (13 columns).
/// </summary>
public class PayrollMinimumWageZoneLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public DateTime FechaInicio { get; set; }
    public decimal ZonaA { get; set; }
    public decimal ZonaB { get; set; }
    public decimal ZonaC { get; set; }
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
/// CANACAR IMSS integrated daily salary factor reference (abcNominaSBCIMSSCANACAR.aspx).
/// Canonical schema: Payroll."PayrollCanacarImssFactors" (15 columns).
/// </summary>
public class PayrollCanacarImssFactorLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string CategoriaConductor { get; set; } = string.Empty;
    public decimal FactorCotizacion { get; set; }
    public decimal Uma { get; set; }
    public DateTime FechaInicioVigencia { get; set; }
    public decimal SbcCalculado { get; set; }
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
/// Unified IMSS contribution branch fee schedule discriminated by ContributorRole ("PATRON" / "TRABAJADOR")
/// (abcNominaTablaImssPatron.aspx, abcNominaTablaImssTrabajador.aspx).
/// Canonical schema: Payroll."PayrollImssFeeSchedules" (19 columns).
/// </summary>
public class PayrollImssFeeScheduleLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string ContributorRole { get; set; } = "PATRON";
    public DateTime Vigencia { get; set; }
    public decimal EgEspecieGastosMedicos1 { get; set; }
    public decimal EgEspecieFija2 { get; set; }
    public decimal EgEspecieMas3Smdf3 { get; set; }
    public decimal EgPrestacionesDinero4 { get; set; }
    public decimal InvalidezYVida5 { get; set; }
    public decimal CesantiaYVejez6 { get; set; }
    public decimal Guarderias7 { get; set; }
    public decimal Retiro8 { get; set; }
    public int CompanyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
