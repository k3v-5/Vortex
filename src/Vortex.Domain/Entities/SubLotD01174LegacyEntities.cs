using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Registro de Lista de Raya de Finiquitos (brwNominaFiniquitoListaRaya.aspx / stp_NominaFiniquitoListaRaya_List_v1).
/// </summary>
public class PayrollSeveranceRayaLineRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public DateTime PeriodStartUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime PeriodEndUtc { get; set; } = DateTime.UtcNow.Date;
    public int FiscalScheme { get; set; } = 1;
    public decimal OrdinaryPerceptions { get; set; }
    public decimal IndemnityPerceptions { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal OrdinaryIsrRetained { get; set; }
    public decimal IndemnityIsrRetained { get; set; }
    public decimal OtherDeductions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSettlementAmount { get; set; }
    public string ReceiptReportCode { get; set; } = "ReciboFiniquito.rpt";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Obligaciones patronales en Lista de Raya de Finiquitos (brwNominaFiniquitoListaRayaObligacionPatronal.aspx).
/// </summary>
public class PayrollSeveranceEmployerObligationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public DateTime PeriodStartUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime PeriodEndUtc { get; set; } = DateTime.UtcNow.Date;
    public int FiscalScheme { get; set; } = 1;
    public decimal ImssEmployerAmount { get; set; }
    public decimal InfonavitEmployerAmount { get; set; }
    public decimal StatePayrollTaxAmount { get; set; }
    public decimal SarRetirementAmount { get; set; }
    public decimal OtherEmployerObligations { get; set; }
    public decimal TotalEmployerObligation { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Totales de finiquito por concepto, trabajador y departamento por rango de periodos (brwNominaFiniquitosTotalesxTrabajadorxDepartamento.aspx).
/// </summary>
public class PayrollSeveranceConceptSummaryByDeptPeriodRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PeriodTypeId { get; set; }
    public string PeriodTypeName { get; set; } = string.Empty;
    public int PeriodId { get; set; }
    public string PeriodLabel { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal? PerceptionsAmount { get; set; }
    public decimal TaxablePerceptionsAmount { get; set; }
    public decimal ExemptPerceptionsAmount { get; set; }
    public decimal DeductionsAmount { get; set; }
    public decimal ObligationsAmount { get; set; }
    public int FiscalYear { get; set; } = DateTime.UtcNow.Year;
    public int SortOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Totales de finiquito por concepto, trabajador y departamento por ejercicio y mes (brwNominaFiniquitosTotalesxTrabajadorxDepartamentoxFechas.aspx).
/// </summary>
public class PayrollSeveranceConceptSummaryByDateRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } = DateTime.UtcNow.Year;
    public int MonthNumber { get; set; } = 1;
    public string DepartmentName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public decimal? PerceptionsAmount { get; set; }
    public decimal TaxablePerceptionsAmount { get; set; }
    public decimal ExemptPerceptionsAmount { get; set; }
    public decimal DeductionsAmount { get; set; }
    public decimal ObligationsAmount { get; set; }
    public DateTime TerminationDateUtc { get; set; } = DateTime.UtcNow.Date;
    public int SortOrder { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Registro detallado de Lista de Raya ordinaria por periodo y departamento (brwNominaListaRaya.aspx).
/// </summary>
public class PayrollRegularListaRayaLineRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int WorkAreaId { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public int FiscalScheme { get; set; } = 1;
    public decimal RegularSalaryPerceptions { get; set; }
    public decimal OtherPerceptions { get; set; }
    public decimal TotalPerceptions { get; set; }
    public decimal WithheldIsrAmount { get; set; }
    public decimal ImssEmployeeAmount { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPayAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Reporte detallado de Provisiones Contables de Nómina por periodo (brwNominaReporteProvisiones.aspx).
/// </summary>
public class PayrollProvisionReportLineRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PeriodId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public int FiscalScheme { get; set; } = 3;
    public decimal ChristmasBonusProvision { get; set; }
    public decimal VacationProvision { get; set; }
    public decimal VacationBonusProvision { get; set; }
    public decimal SeniorityPremiumProvision { get; set; }
    public decimal EmployerImssProvision { get; set; }
    public decimal InfonavitAndIsnProvision { get; set; }
    public decimal TotalProvisionAmount { get; set; }
    public string ProvisionStatus { get; set; } = "PROVISIONADO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
