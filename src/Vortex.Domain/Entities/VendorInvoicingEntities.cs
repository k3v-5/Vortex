using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum VendorInvoiceSatStatus
{
    PendienteValidacion = 1,
    Vigente = 2,
    Cancelado = 3,
    NoEncontrado = 4,
    RechazadoListaNegra69B = 5
}

public enum VendorTaxBlacklistStatus
{
    Limpio = 1,
    Presunto = 2,
    Desvirtuado = 3,
    Definitivo = 4,
    SentenciaFavorable = 5
}

public enum VendorInvoiceApprovalStatus
{
    PendienteRevision = 1,
    EnAprobacion = 2,
    Aprobada = 3,
    Rechazada = 4,
    Contabilizada = 5,
    PagadaParcial = 6,
    PagadaTotal = 7
}

public enum VendorPaymentMethod
{
    PUE = 1, 
    PPD = 2  
}

public enum VendorExpenseCategory
{
    RefaccionesTaller = 1,
    CombustibleDiesel = 2,
    CasetasPeajeIAVE = 3,
    FletePermisionarioTercero = 4,
    ManiobrasYPensiones = 5,
    ArrendamientoFinanciero = 6,
    SegurosYPolizas = 7,
    ServiciosAdministrativos = 8
}

public class VendorTaxInvoice
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InternalFolio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string InvoiceFolio { get; set; } = string.Empty;
    public string FiscalUuid { get; set; } = string.Empty;
    public DateTime IssuedAtUtc { get; set; }
    public DateTime? StampedAtUtc { get; set; }

    public int VendorId { get; set; }
    public string VendorRfc { get; set; } = string.Empty;
    public string VendorLegalName { get; set; } = string.Empty;
    public string VendorTaxRegime { get; set; } = string.Empty;
    public string VendorPostalCode { get; set; } = string.Empty;

    public string ReceiverRfc { get; set; } = string.Empty;
    public string ReceiverLegalName { get; set; } = string.Empty;
    public string CfdiUse { get; set; } = "G03";

    public decimal SubtotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal IvaAmount { get; set; }
    public decimal IvaWithholdingAmount { get; set; }
    public decimal IsrWithholdingAmount { get; set; }
    public decimal OtherTaxesAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal PaidAmount { get; set; }

    public string CurrencyCode { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public VendorPaymentMethod PaymentMethod { get; set; } = VendorPaymentMethod.PPD;
    public string PaymentFormCode { get; set; } = "99";
    public VendorExpenseCategory ExpenseCategory { get; set; } = VendorExpenseCategory.RefaccionesTaller;

    public VendorInvoiceSatStatus SatStatus { get; set; } = VendorInvoiceSatStatus.PendienteValidacion;
    public DateTime? SatValidationDateUtc { get; set; }
    public string? SatValidationMessage { get; set; }

    public VendorTaxBlacklistStatus Blacklist69BStatus { get; set; } = VendorTaxBlacklistStatus.Limpio;
    public DateTime? BlacklistCheckedAtUtc { get; set; }

    public VendorInvoiceApprovalStatus ApprovalStatus { get; set; } = VendorInvoiceApprovalStatus.PendienteRevision;
    public string? ApprovedByUsername { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public string? ApprovalNotes { get; set; }
    public string? DigitalSealSha256 { get; set; }

    public int? PurchaseOrderId { get; set; }
    public string? PurchaseOrderFolio { get; set; }
    public int? AccountingJournalEntryId { get; set; }
    public string? AccountingJournalEntryFolio { get; set; }

    public string? XmlStorageUri { get; set; }
    public string? PdfStorageUri { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<VendorBillPurchaseItem> Items { get; set; } = new List<VendorBillPurchaseItem>();
    public virtual ICollection<VendorInvoiceAddenda> Addendas { get; set; } = new List<VendorInvoiceAddenda>();
    public virtual ICollection<VendorCarrierComplement> CarrierComplements { get; set; } = new List<VendorCarrierComplement>();
    public virtual ICollection<VendorInvoiceCancellationLog> CancellationLogs { get; set; } = new List<VendorInvoiceCancellationLog>();
}

public class VendorBillPurchaseItem
{
    public int Id { get; set; }
    public int VendorTaxInvoiceId { get; set; }
    public virtual VendorTaxInvoice? VendorTaxInvoice { get; set; }

    public int ItemNumber { get; set; }
    public string ProductServiceSatCode { get; set; } = "78101802";
    public string UnitOfMeasureSatCode { get; set; } = "E48";
    public string InternalSku { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal IvaRatePercentage { get; set; } = 16.0m;
    public decimal IvaAmount { get; set; }
    public decimal Total { get; set; }

    public int? LinkedPurchaseOrderItemId { get; set; }
    public int? LinkedWorkOrderPartId { get; set; }
    public string? Notes { get; set; }
}

public class VendorInvoiceAddenda
{
    public int Id { get; set; }
    public int VendorTaxInvoiceId { get; set; }
    public virtual VendorTaxInvoice? VendorTaxInvoice { get; set; }

    public string AddendaFormat { get; set; } = "GenericaProveedor";
    public string FieldKey { get; set; } = string.Empty;
    public string FieldValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "string";
    public bool IsMandatory { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class VendorCarrierComplement
{
    public int Id { get; set; }
    public int VendorTaxInvoiceId { get; set; }
    public virtual VendorTaxInvoice? VendorTaxInvoice { get; set; }

    public string CarrierPermitNumberSct { get; set; } = string.Empty;
    public string VehicleTractorPlate { get; set; } = string.Empty;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public string OriginLocationAddress { get; set; } = string.Empty;
    public string DestinationLocationAddress { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal TotalWeightTons { get; set; }
    public string SecuritySealNumber { get; set; } = string.Empty;

    public bool IsVerifiedByLogistics { get; set; }
    public DateTime? VerifiedAtUtc { get; set; }
    public string? VerifiedByUsername { get; set; }
}

public class VendorInvoiceCancellationLog
{
    public int Id { get; set; }
    public int VendorTaxInvoiceId { get; set; }
    public virtual VendorTaxInvoice? VendorTaxInvoice { get; set; }

    public string SatCancellationReasonCode { get; set; } = "02"; 
    public string? ReplacementFiscalUuid { get; set; }
    public DateTime RequestedAtUtc { get; set; } = DateTime.UtcNow;
    public string RequestedByUsername { get; set; } = string.Empty;
    public string CancellationReceiptXmlSnippet { get; set; } = string.Empty;
    public string? CancellationNotes { get; set; }
}
