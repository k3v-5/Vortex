using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TravelExpenseStatus
{
    Borrador = 1,
    Solicitado = 2,
    Autorizado = 3,
    Dispersado = 4,
    EnComprobacion = 5,
    Comprobado = 6,
    Liquidado = 7,
    Cancelado = 8
}

public enum TravelExpenseCategory
{
    Combustible = 1,
    CasetasPeaje = 2,
    AlimentosHospedaje = 3,
    ManiobrasCarga = 4,
    PensionesPatio = 5,
    ReparacionesMenoresCarretera = 6,
    Otros = 7
}

public enum ExpenseDocumentType
{
    CfdiFactura = 1,
    TicketFiscal = 2,
    ReciboSinComprobante = 3
}

public enum VerificationStatus
{
    Pendiente = 1,
    Aprobado = 2,
    Rechazado = 3
}

public enum DisbursementMethod
{
    SpeiTransfer = 1,
    TarjetaCorporativa = 2,
    EfectivaleMonedero = 3,
    EfectivoCajaChica = 4
}

public class TravelExpenseAdvance : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string EmployeeFullName { get; set; } = string.Empty;
    public string VehicleUnitCode { get; set; } = string.Empty;
    public string TrailerNumber { get; set; } = string.Empty;
    public string TripAssignmentFolio { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public int EstimatedTripDays { get; set; } = 1;
    public decimal RequestedAmount { get; set; }
    public decimal AuthorizedAmount { get; set; }
    public decimal DisbursedAmount { get; set; }
    public decimal TotalVoucherExpenses { get; set; }
    public decimal TotalDeductibleAmount { get; set; }
    public decimal TotalNonDeductibleAmount { get; set; }
    public decimal BalanceDifference { get; set; } 
    public TravelExpenseStatus Status { get; set; } = TravelExpenseStatus.Solicitado;
    public DateTime DepartureDateUtc { get; set; }
    public DateTime EstimatedReturnDateUtc { get; set; }
    public DateTime? ActualReturnDateUtc { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public bool RequiresDualAuthorization { get; set; }
    public string FirstAuthorizer { get; set; } = string.Empty;
    public string SecondAuthorizer { get; set; } = string.Empty;
    public DateTime? AuthorizationTimestampUtc { get; set; }
    public string DigitalSignatureSha256 { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public virtual ICollection<TravelExpenseDisbursement> Disbursements { get; set; } = new List<TravelExpenseDisbursement>();
    public virtual ICollection<TravelExpenseExpenseVoucher> ExpenseVouchers { get; set; } = new List<TravelExpenseExpenseVoucher>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseDisbursement : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TravelExpenseAdvanceId { get; set; }
    public string DisbursementFolio { get; set; } = string.Empty;
    public DisbursementMethod PaymentMethod { get; set; } = DisbursementMethod.SpeiTransfer;
    public string BankKey { get; set; } = string.Empty;
    public string BankAccountNumber { get; set; } = string.Empty;
    public decimal DisbursedAmount { get; set; }
    public DateTime DisbursementDateUtc { get; set; } = DateTime.UtcNow;
    public string TransactionReference { get; set; } = string.Empty;
    public string DisbursedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public virtual TravelExpenseAdvance TravelExpenseAdvance { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseExpenseVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int TravelExpenseAdvanceId { get; set; }
    public string ExpenseConceptCode { get; set; } = string.Empty;
    public string ExpenseConceptName { get; set; } = string.Empty;
    public TravelExpenseCategory Category { get; set; } = TravelExpenseCategory.AlimentosHospedaje;
    public ExpenseDocumentType DocumentType { get; set; } = ExpenseDocumentType.CfdiFactura;
    public string DocumentFolio { get; set; } = string.Empty;
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public DateTime ExpenseDateUtc { get; set; } = DateTime.UtcNow;
    public decimal SubtotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDeductible { get; set; } = true;
    public string NonDeductibleReason { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty; 
    public string XmlVerificationStatus { get; set; } = "ValidoSAT"; 
    public VerificationStatus OperationalVerificationStatus { get; set; } = VerificationStatus.Pendiente;
    public string OperationalVerifiedBy { get; set; } = string.Empty;
    public DateTime? OperationalVerifiedAtUtc { get; set; }
    public VerificationStatus AccountingVerificationStatus { get; set; } = VerificationStatus.Pendiente;
    public string AccountingVerifiedBy { get; set; } = string.Empty;
    public DateTime? AccountingVerifiedAtUtc { get; set; }
    public string Notes { get; set; } = string.Empty;

    public virtual TravelExpenseAdvance TravelExpenseAdvance { get; set; } = null!;
    public virtual ICollection<TravelExpenseVoucherTax> Taxes { get; set; } = new List<TravelExpenseVoucherTax>();
    public virtual ICollection<TravelExpenseAttachment> Attachments { get; set; } = new List<TravelExpenseAttachment>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseVoucherTax : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int TravelExpenseExpenseVoucherId { get; set; }
    public string TaxType { get; set; } = "IVA_16"; 
    public decimal TaxRate { get; set; } = 0.16m;
    public decimal BaseAmount { get; set; }
    public decimal TaxAmount { get; set; }

    public virtual TravelExpenseExpenseVoucher ExpenseVoucher { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseConceptPolicy : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ConceptCode { get; set; } = string.Empty;
    public string ConceptName { get; set; } = string.Empty;
    public TravelExpenseCategory Category { get; set; } = TravelExpenseCategory.AlimentosHospedaje;
    public decimal DailyCapAmount { get; set; }
    public bool RequiresFiscalInvoice { get; set; } = true;
    public string AccountingAccountCode { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TravelExpenseAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int TravelExpenseExpenseVoucherId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public long FileSizeBytes { get; set; }
    public string FileHashSha256 { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    public string UploadedBy { get; set; } = string.Empty;

    public virtual TravelExpenseExpenseVoucher ExpenseVoucher { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
