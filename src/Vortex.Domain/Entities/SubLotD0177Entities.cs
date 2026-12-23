using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Payroll global perception fiscal cap and integration flags (abcNominaPercepcionGlobal.aspx).
/// Satellite 1:1 with PayrollGlobalConceptDefinitionRecord (TipoConcepto = 2).
/// </summary>
public class PayrollGlobalPerceptionConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int GlobalConceptId { get; set; }
    public decimal Tope { get; set; }
    public string TipoTope { get; set; } = "UMA";
    public decimal Excento { get; set; }
    public string TipoExcento { get; set; } = "UMA";
    public bool PrevisionSocial { get; set; }
    public bool NoIntegraVariabilidad { get; set; }
    public bool IntegraCompletoVariabilidad { get; set; }
    public bool EsBonoFijo { get; set; }
    public decimal ImporteFijo { get; set; }
    public bool EsOtrosPagos { get; set; }
    public bool NoIntegraISN { get; set; }
    public bool IntegraCompletoISN { get; set; }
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
/// Payroll periodicity catalog (abcNominaPeriodicidad.aspx).
/// </summary>
public class PayrollPeriodicityLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime? InicioVigencia { get; set; }
    public DateTime? FinVigencia { get; set; }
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
/// Company payroll period header (abcNominaPeriodosEmpresa.aspx / abcNominaPeriodosEmpresaMasivo.aspx).
/// </summary>
public class PayrollCompanyPeriodLegacyRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int IdNominaTipoPeriodo { get; set; }
    public string TipoPeriodoNombre { get; set; } = string.Empty;
    public int Ejercicio { get; set; }
    public int Mes { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime FechaPago { get; set; }
    public bool EsInicioMes { get; set; }
    public bool EsFinMes { get; set; }
    public bool EsInicioBimestre { get; set; }
    public bool EsFinBimestre { get; set; }
    public bool EsInicioEjercicio { get; set; }
    public bool EsFinEjercicio { get; set; }
    public int Bimestre { get; set; }
    public string? BatchToken { get; set; }
    public bool HasActiveReceipts { get; set; }
    public bool HasAuthorizedOrPaidReceipts { get; set; }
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
/// Fiscal, PTU, ISR, and periodicity configuration 1:1 satellite for PayrollCompanyPeriodLegacyRecord.
/// </summary>
public class PayrollCompanyPeriodConfigRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyPeriodId { get; set; }
    public int DiasAnio { get; set; }
    public int DiasBimestre { get; set; }
    public bool EsAguinaldo { get; set; }
    public bool Asimilado { get; set; }
    public bool Ptu { get; set; }
    public bool CalculaImpuestos { get; set; }
    public bool TablaMensual { get; set; }
    public bool TablaSemanal { get; set; }
    public bool NoFiscal { get; set; }
    public string? PeriodicidadPago { get; set; }
    public int IdTipoPeriocidadPagoSat { get; set; }
    public string? TipoCalculoIsr { get; set; }
    public decimal RentaNetaPtu { get; set; }
    public decimal PorcentajeParticipacionPtu { get; set; }
    public int IdTipoNomina { get; set; }
    public bool NoGeneraProvision { get; set; }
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
