using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Conceptos de nómina y deducciones de la escuela de capacitación / aprendices (e_EscuelitaConceptos).
/// Paridad 1:1 con abcEscuelitaConceptos.aspx y stp_Escuelita_conceptos_insert / stp_Escuelita_conceptos_Elimina.
/// </summary>
public class TraineeSchoolPayrollConceptRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public bool IsPerception { get; set; }
    public bool IsExpense { get; set; }
    public bool IsAdvance { get; set; }
    public bool IsDeduction { get; set; }
    public bool IsPromissoryNoteRelated { get; set; }
    public bool RequiresVoucher { get; set; }
    public bool BreakdownTax { get; set; }
    public bool Diot { get; set; }
    public bool IvaExempt { get; set; }
    public bool IvaZero { get; set; }
    public bool Iva11 { get; set; }
    public bool Iva16 { get; set; }
    public decimal IsrPercentage { get; set; }
    public decimal RetIvaPercentage { get; set; }
    public bool Ieps { get; set; }
    public bool Bitacora { get; set; }
    public bool Viaje { get; set; }
    public bool Liquidacion { get; set; }
    public bool GastoExt { get; set; }
    public string? ClaveReporteCfdi { get; set; }
    public bool IsTaxable { get; set; }
    public bool IsIncome { get; set; }
    public int? RelatedAccountId { get; set; }
    public string? AccountNumber { get; set; }
    public string? AccountName { get; set; }
    public string? Code { get; set; }
    public int? AnnualDeductionId { get; set; }
    public int? GroupDeductionId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de estaciones de servicio y carga de diésel (e_EstacionesCargasDiesel).
/// Paridad 1:1 con abcEstacionesCargasDiesel.aspx y stp_estaciones_cargas_diesel_set / stp_estaciones_cargas_diesel_del.
/// </summary>
public class DieselDispensingStationRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? WarehouseStoreId { get; set; }
    public string? WarehouseStoreName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Catálogo de cuentas mayor del Estado de Resultados (CatalogodeCuentasEstadoResultadosMayor).
/// Paridad 1:1 con abcEstadoDeResultadosMayor.aspx y stp_CatalogodeCuentasEstadoResultadosMayor_Insert / Delete.
/// </summary>
public class IncomeStatementMajorCategoryCatalogItem : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryType { get; set; } = "INGRESO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Configuración de estructura y plantilla del Estado de Resultados (ConfiguracionEstadoResultados).
/// Paridad 1:1 con abcEstadoResultados.aspx y stp_EstadoResultados_Configuracion_Guarda_v4 / Elimina.
/// </summary>
public class IncomeStatementLayoutConfiguration : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConfigurationName { get; set; } = string.Empty;
    public string? ReportLegend { get; set; }
    public bool CompareAgainstBudget { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
