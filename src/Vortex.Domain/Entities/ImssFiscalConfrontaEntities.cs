using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("ImssConfrontaBatches", Schema = "FiscalAudit")]
public class ImssConfrontaBatch : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string BatchType { get; set; } = "SUA_VS_EMIS";
    public string SourceFileName { get; set; } = string.Empty;
    public int TotalRecordsProcessed { get; set; }
    public int DiscrepanciesCount { get; set; }
    public decimal TotalErpSbcSumMxn { get; set; }
    public decimal TotalImssSbcSumMxn { get; set; }
    public decimal TotalVarianceMxn { get; set; }
    public string Status { get; set; } = "PROCESSED";
    public string ProcessedBy { get; set; } = string.Empty;
    public DateTime ProcessedDateUtc { get; set; } = DateTime.UtcNow;
    public string SummaryNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ImssConfrontaDiscrepancies", Schema = "FiscalAudit")]
public class ImssConfrontaDiscrepancy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BatchId { get; set; }
    public string DiscrepancyFolio { get; set; } = string.Empty;
    public string EmployeeNumber { get; set; } = string.Empty;
    public string SocialSecurityNumber { get; set; } = string.Empty;
    public string Curp { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string DiscrepancyType { get; set; } = "SBC_MISMATCH";
    public decimal ErpValue { get; set; }
    public decimal ImssValue { get; set; }
    public decimal VarianceAmount { get; set; }
    public string Severity { get; set; } = "MEDIUM";
    public string Status { get; set; } = "OPEN";
    public string ResolutionNotes { get; set; } = string.Empty;
    public string? ResolvedBy { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ImssDeterminationCedulas", Schema = "FiscalAudit")]
public class ImssDeterminationCedula : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CedulaFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalBimester { get; set; }
    public string EmployerRegistrationNumber { get; set; } = string.Empty;
    public int ActiveWorkersCount { get; set; }
    public decimal FixedPatronalQuotaMxn { get; set; }
    public decimal ExcedentObreroQuotaMxn { get; set; }
    public decimal CashBenefitsQuotaMxn { get; set; }
    public decimal DisabilityAndLifeQuotaMxn { get; set; }
    public decimal SeveranceAndOldAgeQuotaMxn { get; set; }
    public decimal DaycareAndBenefitsQuotaMxn { get; set; }
    public decimal OccupationalRiskQuotaMxn { get; set; }
    public decimal InfonavitTotalAmortizationMxn { get; set; }
    public decimal TotalAmountPayableMxn { get; set; }
    public string PaymentStatus { get; set; } = "PENDING";
    public DateTime? PaymentDueDateUtc { get; set; }
    public DateTime? ActualPaymentDateUtc { get; set; }
    public string BankPaymentReference { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("AnnualTaxAdjustmentRecords", Schema = "FiscalAudit")]
public class AnnualTaxAdjustmentRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string AdjustmentFolio { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string Rfc { get; set; } = string.Empty;
    public decimal TotalTaxableEarningsMxn { get; set; }
    public decimal TotalTaxExemptEarningsMxn { get; set; }
    public decimal TotalIsrWithheldDuringYearMxn { get; set; }
    public decimal CalculatedAnnualIsrMxn { get; set; }
    public decimal BalanceInFavorMxn { get; set; }
    public decimal BalancePayableMxn { get; set; }
    public bool EmployeePresentsOwnDeclaration { get; set; }
    public string Status { get; set; } = "CALCULATED";
    public string AppliedInPayrollPeriod { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("GenericLayoutMasters", Schema = "FiscalAudit")]
public class GenericLayoutMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string LayoutCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "IMSS_SUA";
    public string TargetEntity { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "CSV";
    public string Delimiter { get; set; } = ",";
    public bool HasHeaderRow { get; set; } = true;
    public int TotalFieldsConfigured { get; set; }
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;
    public string? SampleDownloadPath { get; set; }
    public string? StoredProcedureKey { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("GenericLayoutFieldMappings", Schema = "FiscalAudit")]
public class GenericLayoutFieldMapping : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LayoutMasterId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string TargetColumnName { get; set; } = string.Empty;
    public int ColumnIndex { get; set; }
    public string DataType { get; set; } = "STRING";
    public bool IsRequired { get; set; } = true;
    public string? DefaultValue { get; set; }
    public string? ValidationRegex { get; set; }
    public string TransformationRule { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("FiscalVoucherConcepts", Schema = "FiscalAudit")]
public class FiscalVoucherConcept : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string SatClaveProdServ { get; set; } = string.Empty;
    public string SatClaveUnidad { get; set; } = "E48";
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DefaultUnitPriceMxn { get; set; }
    public decimal DefaultVatRate { get; set; } = 0.16m;
    public decimal DefaultRetentionVatRate { get; set; } = 0.04m;
    public decimal DefaultRetentionIsrRate { get; set; } = 0.00m;
    public bool AppliesToFreight { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("XmlCfdiAuditRecords", Schema = "FiscalAudit")]
public class XmlCfdiAuditRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string CfdiType { get; set; } = "I";
    public string IssuerRfc { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime EmissionDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime StampedDateUtc { get; set; } = DateTime.UtcNow;
    public decimal SubtotalMxn { get; set; }
    public decimal TotalTaxesMxn { get; set; }
    public decimal TotalAmountMxn { get; set; }
    public string PacRfc { get; set; } = string.Empty;
    public string SatStatus { get; set; } = "VIGENTE";
    public DateTime? SatCancellationDateUtc { get; set; }
    public bool HasValidDigitalStamp { get; set; } = true;
    public bool HasValidXmlSchema { get; set; } = true;
    public string ValidationNotes { get; set; } = "VALID";
    public string XmlContentSnippet { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("FiscalTaxMasters", Schema = "FiscalAudit")]
public class FiscalTaxMaster : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TaxCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TaxType { get; set; } = "TRASLADADO";
    public string SatTaxCode { get; set; } = "002";
    public decimal RatePercentage { get; set; } = 16.00m;
    public bool IsFactorCuota { get; set; }
    public bool AppliesToFreight { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
