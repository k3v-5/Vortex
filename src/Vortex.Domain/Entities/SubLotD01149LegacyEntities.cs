using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// brwcontabilidadelectronica_periodosfiscales.aspx (L779) - Períodos fiscales de contabilidad electrónica SAT.
/// </summary>
public class ElectronicAccountingFiscalPeriodRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }
    public string CompanyRfc { get; set; } = string.Empty;
    public string SchemaVersion { get; set; } = "1.3";
    public bool IsClosed { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcontabilidadelectronica_cuentas.aspx (L777) - Catálogo de cuentas para contabilidad electrónica SAT.
/// </summary>
public class ElectronicAccountingChartAccountRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public string? ParentAccountNumber { get; set; }
    public string? SatGroupingCode { get; set; }
    public int AccountLevel { get; set; } = 1;
    public string AccountNature { get; set; } = "D";
    public bool HasMovementsInPeriod { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwContabilidadElectronica_CuentasXML.aspx (L778) - Encabezado y archivo XML guardado del catálogo de cuentas SAT.
/// </summary>
public class ElectronicAccountingChartXmlRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalPeriodId { get; set; }
    public string CompanyRfc { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string SchemaVersion { get; set; } = "1.3";
    public string FileName { get; set; } = string.Empty;
    public int TotalAccountsIncluded { get; set; }
    public bool OnlyAccountsWithMovements { get; set; }
    public string XmlPayload { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwContabilidadElectronica_BalanzaXML.aspx (L776) - Encabezado y XML guardado de balanza de comprobación SAT.
/// </summary>
public class ElectronicAccountingTrialBalanceXmlRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalPeriodId { get; set; }
    public string CompanyRfc { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string SchemaVersion { get; set; } = "1.3";
    public string SendType { get; set; } = "N";
    public string OutputFormat { get; set; } = "XML";
    public string FileName { get; set; } = string.Empty;
    public int TotalAccountsIncluded { get; set; }
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public string XmlPayload { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwcontabilidadelectronica_polizas.aspx (L780) & brwContabilidadElectronica_PolizaXML.aspx (L781) - Encabezado y XML de pólizas SAT.
/// </summary>
public class ElectronicAccountingPolicyHeaderRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int FiscalPeriodId { get; set; }
    public string CompanyRfc { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public int FiscalMonth { get; set; }
    public string SchemaVersion { get; set; } = "1.3";
    public string RequestType { get; set; } = "AF";
    public string? OrderNumber { get; set; }
    public string? ProcessNumber { get; set; }
    public string FileName { get; set; } = string.Empty;
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public string? XmlPayload { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// brwContabilidadElectronica_PolizaXML.aspx (L781) - Partidas detalladas de pólizas de contabilidad electrónica SAT.
/// </summary>
public class ElectronicAccountingPolicyEntryRecord : IAuditableEntity, ISoftDeletable
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int PolicyHeaderId { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime PolicyDateUtc { get; set; } = DateTime.UtcNow;
    public string Concept { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? CfdiUuid { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
