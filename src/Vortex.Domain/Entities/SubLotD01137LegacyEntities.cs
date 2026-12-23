using System;

namespace Vortex.Domain.Entities;

/// <summary>
/// Representa el catálogo de casetas de cobro y autopistas (brwcasetas.aspx - L704).
/// </summary>
public class HighwayTollBoothCatalogRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TollBoothCode { get; set; } = string.Empty;
    public string TollBoothName { get; set; } = string.Empty;
    public string HighwayName { get; set; } = string.Empty;
    public string ConcessionaireName { get; set; } = string.Empty;
    public decimal BaseTollAmount { get; set; }
    public string TagType { get; set; } = "IAVE";
    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa la solicitud y registro de autorización de casetas para liquidación de bitácora (brwCasetasAutorizar.aspx - L705).
/// </summary>
public class TollBoothExpenseAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public string TripLogFolio { get; set; } = string.Empty;
    public string TollBoothName { get; set; } = string.Empty;
    public string TicketFolio { get; set; } = string.Empty;
    public decimal NetAmount { get; set; }
    public string AuthorizationStatus { get; set; } = "PENDIENTE";
    public string? RequestEmailRecipient { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizationDateUtc { get; set; }
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa la conciliación de comprobantes CFDI de autopistas contra gastos de viaje (brwCasetasCFDI.aspx - L706).
/// </summary>
public class TollConcessionCfdiReconciliationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TripLogId { get; set; }
    public int TollExpenseId { get; set; }
    public int CfdiInvoiceId { get; set; }
    public string FiscalUuid { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Folio { get; set; } = string.Empty;
    public string ConcessionaireRfc { get; set; } = string.Empty;
    public decimal ExpenseAmount { get; set; }
    public decimal CfdiAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public decimal TolerancePercentage { get; set; }
    public string ReconciliationStatus { get; set; } = "VINCULADO";
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa la autorización directiva de conciliaciones CFDI de casetas (brwCasetasCFDIAutorizar.aspx - L707).
/// </summary>
public class TollCfdiAuthorizationRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ReconciliationId { get; set; }
    public string TripLogFolio { get; set; } = string.Empty;
    public string TicketFolio { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public decimal AuthorizedAmount { get; set; }
    public string AuthorizationStatus { get; set; } = "AUTORIZADO";
    public string AuthorizedBy { get; set; } = "SYSTEM";
    public DateTime AuthorizationDateUtc { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el seguimiento complementario y expediente digital de comprobación CFDI de casetas (brwCasetasCFDIComp.aspx - L708).
/// </summary>
public class TollConcessionCfdiComplementRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ReconciliationId { get; set; }
    public string TripLogFolio { get; set; } = string.Empty;
    public string TicketFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public string? PdfStoragePath { get; set; }
    public string? XmlStoragePath { get; set; }
    public bool HasPdfAttachment { get; set; }
    public bool HasXmlAttachment { get; set; }
    public string ValidationStatus { get; set; } = "VALIDADO";
    public string? Notes { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Representa el registro de cruces de peaje cobrados mediante TAG / IAVE electrónico (brwcasetasiavecobradas.aspx - L709).
/// </summary>
public class TollElectronicTagCrossingRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TagIdentifier { get; set; } = string.Empty;
    public string UnitCode { get; set; } = string.Empty;
    public DateTime CrossingDateUtc { get; set; }
    public string TollPlazaCode { get; set; } = string.Empty;
    public string TollPlazaName { get; set; } = string.Empty;
    public decimal ChargedAmount { get; set; }
    public decimal BalanceAfterCrossing { get; set; }
    public string CrossingStatus { get; set; } = "COBRADO";
    public string? ExternalTransactionId { get; set; }

    // Auditoría Canónica
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
