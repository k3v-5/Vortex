using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum ExtraordinaryExpenseStatus
{
    PendienteAutorizar = 1,
    Autorizado = 2,
    Rechazado = 3,
    ComprobadoEnRecibo = 4,
    Cancelado = 5
}

public enum ExtraordinaryManeuverVoucherStatus
{
    Emitido = 1,
    AutorizadoOperaciones = 2,
    ConciliadoCXP = 3,
    Cancelado = 4
}

public enum ManeuverReconciliationStatus
{
    PendienteConciliar = 1,
    ConciliadoConFactura = 2,
    DiscrepanciaMonto = 3,
    EnviadoACuentasPorPagar = 4
}

public class ExtraordinaryExpense : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int? ReceiptId { get; set; }
    public int ConceptId { get; set; }
    public string ConceptName { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string? TractorUnitCode { get; set; }
    public string? TripFolio { get; set; }
    public decimal Amount { get; set; }
    public DateTime ExpenseDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int ExpenseType { get; set; } = 1; 
    public ExtraordinaryExpenseStatus Status { get; set; } = ExtraordinaryExpenseStatus.PendienteAutorizar;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public bool ReceiptGenerated { get; set; }
    public string? DigitalSignatureSha256 { get; set; }
    public string? ProofTicketReference { get; set; }
    public string? ProofInvoiceUuid { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManeuverVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public bool RelatedToTrip { get; set; } = true;
    public int? TripAssignmentOrderId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public int? TractorUnitId { get; set; }
    public string TractorUnitCode { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public int? RequestingDriverId { get; set; }
    public string? RequestingDriverFullName { get; set; }
    public DateTime VoucherDateUtc { get; set; }
    public decimal Amount { get; set; }
    public ExtraordinaryManeuverVoucherStatus Status { get; set; } = ExtraordinaryManeuverVoucherStatus.Emitido;
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public string? CancellationReason { get; set; }
    public string Comments { get; set; } = string.Empty;
    public string BaseLocationCode { get; set; } = "MTY";
    public string? DigitalSignatureSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseSettlementReceipt : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ReceiptFolio { get; set; } = string.Empty;
    public int DriverEmployeeId { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public DateTime SettlementDateUtc { get; set; }
    public decimal TotalExpensesPerception { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSettlementAmount { get; set; }
    public string Status { get; set; } = "GENERADO";
    public string GeneratedByUser { get; set; } = string.Empty;
    public string? ReceiptHashSha256 { get; set; }
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ManeuverInvoiceReconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public string? InvoiceFiscalUuid { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public int ManeuverVoucherId { get; set; }
    public string ManeuverVoucherFolio { get; set; } = string.Empty;
    public decimal InvoiceTotalAmount { get; set; }
    public decimal VoucherAmount { get; set; }
    public decimal ReconciledAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public DateTime ReconciliationDateUtc { get; set; }
    public ManeuverReconciliationStatus Status { get; set; } = ManeuverReconciliationStatus.ConciliadoConFactura;
    public string ReconciledByUser { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? ReconciliationHashSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ExpenseConceptCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; 
    public bool RequiresProofFile { get; set; } = true;
    public decimal DefaultMaxLimit { get; set; } = 2500m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
