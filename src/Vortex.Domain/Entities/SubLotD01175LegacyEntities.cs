using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Acumulado anual por ejercicio de provisiones laborales (brwNominaReporteProvisionesEjercicio.aspx).
/// </summary>
public class PayrollAnnualProvisionReportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } = DateTime.UtcNow.Year;
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public int FiscalScheme { get; set; } = 3;
    public decimal ChristmasBonusAnnualTotal { get; set; }
    public decimal VacationAnnualTotal { get; set; }
    public decimal VacationBonusAnnualTotal { get; set; }
    public decimal SeniorityPremiumAnnualTotal { get; set; }
    public decimal EmployerImssAnnualTotal { get; set; }
    public decimal InfonavitIsnAnnualTotal { get; set; }
    public decimal GrandTotalProvision { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Recibo de nómina ordinaria para control de timbrado CFDI 3.3/4.0 y cancelación (brwNominaReporteTimbrado.aspx).
/// </summary>
public class PayrollOrdinaryStampReportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LiquidationId { get; set; }
    public int EmployeeId { get; set; }
    public int PeriodId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public int CategoryId { get; set; }
    public int PeriodTypeId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string StampStatus { get; set; } = "PENDIENTE";
    public DateTime PeriodDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? StampedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public int DepositBatchId { get; set; }
    public string BankReference { get; set; } = string.Empty;
    public decimal NetTotalAmount { get; set; }
    public string? CfdiUuid { get; set; }
    public string? LastErrorMessage { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Recibo de nómina de aguinaldo para timbrado CFDI, póliza y descarga XML/PDF (brwNominaReporteTimbradoAguinaldo.aspx).
/// </summary>
public class PayrollAguinaldoStampReportRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LiquidationId { get; set; }
    public int EmployeeId { get; set; }
    public int PeriodId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string StampStatus { get; set; } = "PENDIENTE";
    public DateTime PeriodDateUtc { get; set; } = DateTime.UtcNow.Date;
    public DateTime? StampedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public int DepositBatchId { get; set; }
    public string BankReference { get; set; } = string.Empty;
    public decimal AguinaldoAmount { get; set; }
    public string? CfdiUuid { get; set; }
    public string? LastErrorMessage { get; set; }
    public int? AccountingPolicyId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Totales de nómina por concepto y departamento con filtro de categoría (brwNominaTotalesxDepartamento.aspx).
/// </summary>
public class PayrollConceptTotalByDepartmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PeriodTypeId { get; set; }
    public string PeriodTypeName { get; set; } = string.Empty;
    public int PeriodId { get; set; }
    public string PeriodLabel { get; set; } = string.Empty;
    public int PayrollCatalogId { get; set; }
    public int CategoryId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string PayrollConceptCode { get; set; } = string.Empty;
    public string PayrollConceptName { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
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
/// Totales de nómina ordinaria por concepto, trabajador y departamento (brwNominaTotalesxTrabajadorxDepartamento.aspx).
/// </summary>
public class PayrollConceptTotalByWorkerDeptRecord : Entity<int>, IAuditableEntity, ISoftDeletable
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
/// Registro de variabilidad bimestral IMSS y generación de layout afiliatorio SBC (brwNominaVariabilidad.aspx).
/// </summary>
public class PayrollVariabilityImssRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; } = DateTime.UtcNow.Year;
    public int BimesterNumber { get; set; } = 1;
    public int OperatorId { get; set; }
    public string PayrollNumber { get; set; } = string.Empty;
    public int AssociatedPayrollId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string SocialSecurityNumberNss { get; set; } = string.Empty;
    public decimal CurrentSbc { get; set; }
    public decimal VariableAmount { get; set; }
    public decimal AdjustedSbc { get; set; }
    public bool ShowSelectCheckbox { get; set; } = true;
    public bool UpdateApplied { get; set; }
    public string? LayoutToken { get; set; }
    public string? GeneratedImssLayoutText { get; set; }
    public int? LayoutHistoryId { get; set; }
    public DateTime? UpdatedSbcAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
