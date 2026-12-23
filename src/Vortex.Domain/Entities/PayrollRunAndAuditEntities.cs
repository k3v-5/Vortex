using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum PayrollRunStatus
{
    Borrador = 1,
    Calculado = 2,
    Autorizado = 3,
    Timbrado = 4,
    Dispersado = 5,
    Cancelado = 6
}

public enum VariabilityBiMonth
{
    EneFeb = 1,
    MarAbr = 2,
    MayJun = 3,
    JulAgo = 4,
    SepOct = 5,
    NovDic = 6
}

public enum ConfrontaSourceType
{
    SuaEmision = 1,
    ImssCedula = 2,
    NominaInterna = 3,
    InfonavitEba = 4
}

public enum ConfrontaDifferenceType
{
    Coincidente = 0,
    DiferenciaDias = 1,
    DiferenciaSbc = 2,
    TrabajadorFaltante = 3,
    DiferenciaAmortizacionInfonavit = 4,
    DiferenciaCuotaObreroPatronal = 5
}

public enum CrossBorderPaymentStatus
{
    Pendiente = 1,
    LayoutGenerado = 2,
    DispersadoAch = 3,
    Rechazado = 4
}

public class PayrollRunHeader : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public PayrollPeriodType PeriodType { get; set; } = PayrollPeriodType.Quincenal;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime PaymentDate { get; set; }
    public DateTime CutoffDate { get; set; }
    public PayrollRunStatus Status { get; set; } = PayrollRunStatus.Borrador;

    public int TotalEmployees { get; set; }
    public decimal TotalGrossSalary { get; set; }
    public decimal TotalTaxablePerceptions { get; set; }
    public decimal TotalExemptPerceptions { get; set; }
    public decimal TotalOtherPayments { get; set; }
    public decimal TotalIsrWithheld { get; set; }
    public decimal TotalImssWorkerWithheld { get; set; }
    public decimal TotalOtherDeductions { get; set; }
    public decimal TotalNetPayable { get; set; }
    public decimal TotalStatePayrollTax { get; set; }

    public bool IsAuthorized { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? AuthorizedBy { get; set; }
    public string? AuthorizationNotes { get; set; }

    public bool IsDispersed { get; set; }
    public DateTime? DispersedAtUtc { get; set; }
    public string? BankingDispersalReference { get; set; }

    public ICollection<PayrollRunReceipt> Receipts { get; set; } = new List<PayrollRunReceipt>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollRunReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int PayrollRunHeaderId { get; set; }
    public PayrollRunHeader? PayrollRunHeader { get; set; }

    public int CompanyId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int? CostCenterId { get; set; }

    public decimal BaseDailySalary { get; set; }
    public decimal IntegratedDailySalary { get; set; } 
    public decimal DaysWorked { get; set; }
    public decimal DaysAbsence { get; set; }
    public decimal DaysIncapacity { get; set; }

    public decimal RegularSalaryAmount { get; set; }
    public decimal OvertimeAmount { get; set; }
    public decimal SundayBonusAmount { get; set; }
    public decimal HolidayBonusAmount { get; set; }
    public decimal ProductivityBonusAmount { get; set; }
    public decimal OtherPerceptionsAmount { get; set; }
    public decimal GrossPerceptionsTotal { get; set; }

    public decimal IsrWithheld { get; set; }
    public decimal ImssWorkerQuota { get; set; }
    public decimal InfonavitAmortization { get; set; }
    public decimal FonacotWithheld { get; set; }
    public decimal AlimonyWithheld { get; set; }
    public decimal ScheduledDeductionsWithheld { get; set; }
    public decimal TotalDeductions { get; set; }

    public decimal EmploymentSubsidy { get; set; }
    public decimal NetPayableAmount { get; set; }

    public PayrollReceiptStatus Status { get; set; } = PayrollReceiptStatus.Borrador;
    public string? CfdiUuid { get; set; }
    public DateTime? StampedAtUtc { get; set; }
    public string? SatSign { get; set; }
    public string? SatXmlPath { get; set; }

    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? BankClabe { get; set; }
    public bool IsDispersed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollImssVariabilityRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public VariabilityBiMonth BiMonth { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;

    public decimal FixedBaseDailySalary { get; set; }
    public decimal SeniorityFactor { get; set; }
    public decimal FixedSbc { get; set; }

    public decimal VariablePerceptionsTotal { get; set; } 
    public int DaysWorkedInBiMonth { get; set; }
    public decimal AverageDailyVariableAmount { get; set; } 

    public decimal CalculatedTotalSbc { get; set; } 
    public decimal CappedSbcApplied { get; set; } 
    public decimal PreviousSbc { get; set; }
    public decimal SbcVarianceDelta { get; set; }

    public bool IsApproved { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? ApprovedBy { get; set; }
    public bool IsNotifiedToImssIdse { get; set; }
    public string? IdseFolioLote { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollSuaInfonavitConfronta : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int MonthNumber { get; set; }
    public string EmployerRegistrationNumber { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Nss { get; set; } = string.Empty;
    public string? InfonavitCreditNumber { get; set; }

    public decimal InternalPayrollAmount { get; set; }
    public decimal SuaEmittedAmount { get; set; }
    public decimal ImssCedulaAmount { get; set; }
    public decimal InfonavitEbaAmount { get; set; }
    public decimal NetDifferenceAmount { get; set; }

    public ConfrontaDifferenceType DifferenceType { get; set; } = ConfrontaDifferenceType.Coincidente;
    public string ExplanationNotes { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public string? ResolvedBy { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class StatePayrollTaxConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string StateCode { get; set; } = string.Empty; 
    public string StateName { get; set; } = string.Empty;
    public decimal TaxRatePercentage { get; set; } 
    public decimal SurchargeOrEcologicalRatePercentage { get; set; } 
    public decimal TotalEffectiveRate { get; set; } 
    public bool AllowsExemptBonuses { get; set; }
    public string LegalTreasuryKey { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CrossBorderPayrollBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal ExchangeRateUsdMxn { get; set; }
    public int TotalDriversCount { get; set; }
    public decimal TotalGrossUsd { get; set; }
    public decimal TotalGrossMxnEquivalent { get; set; }
    public decimal TotalWithholdingUsd { get; set; }
    public decimal TotalNetPayableUsd { get; set; }
    public CrossBorderPaymentStatus PaymentStatus { get; set; } = CrossBorderPaymentStatus.Pendiente;
    public string? AchPaymentBatchReference { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatorSalaryBandCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string OperationType { get; set; } = "FORANEO"; 
    public decimal BaseSalaryWeekly { get; set; }
    public decimal GuaranteedDailyRate { get; set; }
    public decimal RatePerKilometer { get; set; }
    public decimal PerformanceFuelBonusTarget { get; set; } 
    public decimal FuelBonusAmountPerTarget { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollCostCenterItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CostCenterCode { get; set; } = string.Empty;
    public string CostCenterName { get; set; } = string.Empty;
    public string DepartmentCode { get; set; } = string.Empty;
    public decimal TotalPerceptionsAllocated { get; set; }
    public decimal TotalDeductionsAllocated { get; set; }
    public decimal TotalNetAllocated { get; set; }
    public string AccountingLedgerAccount { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollRunLookupItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LookupType { get; set; } = string.Empty; 
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal NumericValue { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}


public class OperatorSalaryClassificationTier : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TabulatorId { get; set; }
    public string TabulatorName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public DateTime EffectiveFromDate { get; set; }
    public decimal StartKm { get; set; }
    public decimal EndKm { get; set; }
    public decimal OperatorLoadedKmRate { get; set; }
    public decimal OperatorEmptyKmRate { get; set; }
    public decimal HelperLoadedKmRate { get; set; }
    public decimal HelperEmptyKmRate { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
