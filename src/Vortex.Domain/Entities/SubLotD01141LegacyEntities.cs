using System;

namespace Vortex.Domain.Entities;

// L731 / L732 - Documentos de cierre de conciliación bancaria (CARATULA, ANEXO1..ANEXO4)
public class BankReconciliationDossierDocumentRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BankReconciliationRecordId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentTitle { get; set; } = string.Empty;
    public string FileChecksumSha256 { get; set; } = string.Empty;
    public long DocumentSizeBytes { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

// L733 - brwconciliacioncasetafactura.aspx: Conciliación Mensual de Peajes y Tags vs Facturación CFDI (CxP)
public class MonthlyTollPayableReconciliationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ReconciliationFolio { get; set; } = string.Empty;
    public string TagProvider { get; set; } = string.Empty;
    public int? VendorInvoiceId { get; set; }
    public string InvoiceUuid { get; set; } = string.Empty;
    public DateTime PeriodStartDateUtc { get; set; }
    public DateTime PeriodEndDateUtc { get; set; }
    public int TotalCrossingsCount { get; set; }
    public decimal InvoicedAmount { get; set; }
    public decimal CalculatedTollAmount { get; set; }
    public decimal AmountDiscrepancy { get; set; }
    public string ReconciliationStatus { get; set; } = "PENDIENTE";
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
