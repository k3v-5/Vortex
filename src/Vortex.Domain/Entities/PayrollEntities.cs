using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum PayrollPeriodType
{
    Semanal = 1,
    Catorcenal = 2,
    Quincenal = 3,
    Mensual = 4,
    Extraordinaria = 5
}

public enum PayrollPeriodStatus
{
    Borrador = 1,
    Calculado = 2,
    EnRevisionPrenomina = 3,
    Autorizado = 4,
    DispersadoBanco = 5,
    TimbradoCompleto = 6,
    Cerrado = 7
}

public enum PayrollReceiptStatus
{
    Borrador = 1,
    Calculado = 2,
    Autorizado = 3,
    Timbrado = 4,
    Cancelado = 5
}

public enum PayrollPerceptionTypeSat
{
    SueldosSalarios = 1,        
    SeptimoDia = 2,             
    HorasExtras = 3,            
    PrimaVacacional = 4,        
    Aguinaldo = 5,              
    BonoProductividad = 6,      
    ValesDespensa = 7,          
    FondoAhorroPatron = 8,      
    Comisiones = 9              
}

public enum PayrollDeductionTypeSat
{
    SeguridadSocialImss = 1,    
    RetencionIsr = 2,           
    AportacionFondoAhorro = 3,  
    AmortizacionInfonavit = 4,  
    PagoFonacot = 5,            
    AnticipoSueldo = 6,         
    PensionAlimenticia = 7,     
    CuotaSindical = 8           
}

public class PayrollEnginePeriod : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string PeriodCode { get; set; } = string.Empty; 
    public int FiscalYear { get; set; }
    public int PeriodNumber { get; set; }
    public PayrollPeriodType PeriodType { get; set; } = PayrollPeriodType.Semanal;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public DateTime PaymentDateUtc { get; set; }
    public int DaysCount { get; set; } = 7;
    public PayrollPeriodStatus Status { get; set; } = PayrollPeriodStatus.Borrador;
    public decimal TotalGrossPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetDisbursed { get; set; }
    public int TotalEmployeesCount { get; set; }
    public string? AuthorizedByUser { get; set; }
    public DateTime? AuthorizedDateUtc { get; set; }
    public string? SecondAuthorizedByUser { get; set; }
    public DateTime? SecondAuthorizedDateUtc { get; set; }
    public string DigitalAuthorizationSealSha256 { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PayrollEngineReceipt> Receipts { get; set; } = new List<PayrollEngineReceipt>();
}

public class PayrollEngineReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PayrollPeriodId { get; set; }
    public PayrollEnginePeriod? PayrollPeriod { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty; 
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeRfc { get; set; } = string.Empty;
    public string EmployeeCurp { get; set; } = string.Empty;
    public string EmployeeNss { get; set; } = string.Empty;
    public string JobPosition { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal DailySalary { get; set; }
    public decimal IntegratedDailySalarySbc { get; set; }
    public decimal DaysWorked { get; set; }
    public decimal DaysIncurredAbsence { get; set; }

    public decimal TotalGrossPerceptions { get; set; }
    public decimal TotalTaxablePerceptions { get; set; }
    public decimal TotalExemptPerceptions { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalTaxWithheldIsr { get; set; }
    public decimal EmploymentSubsidyApplied { get; set; }
    public decimal SocialSecurityEmployeeWithheldImss { get; set; }
    public decimal NetSalaryToPay { get; set; }

    public decimal SocialSecurityEmployerContributionImss { get; set; }
    public decimal InfonavitEmployerContribution { get; set; }
    public decimal StatePayrollTaxAmount { get; set; }
    public decimal TotalCompanyLaborCost { get; set; }

    public string BankName { get; set; } = string.Empty;
    public string BankClabe { get; set; } = string.Empty;
    public string DispersionReference { get; set; } = string.Empty;

    public PayrollReceiptStatus Status { get; set; } = PayrollReceiptStatus.Borrador;
    public string? FiscalUuid { get; set; }
    public DateTime? StampedDateTimeUtc { get; set; }
    public string? PacProviderName { get; set; }
    public string? DigitalSealCfd { get; set; }
    public string? DigitalSealSat { get; set; }
    public string? OriginalChainSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<PayrollEngineReceiptPerceptionItem> Perceptions { get; set; } = new List<PayrollEngineReceiptPerceptionItem>();
    public ICollection<PayrollEngineReceiptDeductionItem> Deductions { get; set; } = new List<PayrollEngineReceiptDeductionItem>();
}

public class PayrollEngineReceiptPerceptionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PayrollReceiptId { get; set; }
    public PayrollEngineReceipt? PayrollReceipt { get; set; }
    public string PerceptionCode { get; set; } = string.Empty;
    public string SatPerceptionKey { get; set; } = "001";
    public string Description { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal ExemptAmount { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollEngineReceiptDeductionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PayrollReceiptId { get; set; }
    public PayrollEngineReceipt? PayrollReceipt { get; set; }
    public string DeductionCode { get; set; } = string.Empty;
    public string SatDeductionKey { get; set; } = "002";
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string AccountingAccountCode { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollEnginePerceptionCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string SatKey { get; set; } = "001";
    public string Name { get; set; } = string.Empty;
    public PayrollPerceptionTypeSat Category { get; set; } = PayrollPerceptionTypeSat.SueldosSalarios;
    public bool IsTaxable { get; set; } = true;
    public decimal UmaExemptCap { get; set; }
    public string DefaultAccountingAccount { get; set; } = "5101-001-000";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollEngineDeductionCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string SatKey { get; set; } = "002";
    public string Name { get; set; } = string.Empty;
    public PayrollDeductionTypeSat Category { get; set; } = PayrollDeductionTypeSat.RetencionIsr;
    public string DefaultAccountingAccount { get; set; } = "2105-001-000";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
