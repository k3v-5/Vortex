using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum FreightInvoiceStatus
{
    Draft = 1,
    PendingPac = 2,
    Stamped = 3,
    CancellationRequested = 4,
    Cancelled = 5,
    Rejected = 6
}

public enum FreightInvoiceCancellationReason
{
    Motivo01_ErroresConRelacion = 1,
    Motivo02_ErroresSinRelacion = 2,
    Motivo03_NoSeLlevoACabo = 3,
    Motivo04_OperacionNominativaGlobal = 4
}

public enum CustomerAddendaType
{
    None = 0,
    Walmart = 1,
    Soriana = 2,
    NissanAutomotive = 3,
    GeneralMotors = 4,
    Liverpool = 5,
    StandardRetail = 6
}

public enum BillingPacProvider
{
    Edicom = 1,
    Diverza = 2,
    Finkok = 3,
    SolucionFactible = 4,
    Carvajal = 5
}

public class FreightInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Serie { get; set; } = "F";
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerRfc { get; set; } = string.Empty;
    public string CustomerTaxRegime { get; set; } = "601";
    public string CustomerZipCode { get; set; } = string.Empty;
    public string CfdiUse { get; set; } = "G03";
    public string PaymentMethod { get; set; } = "PPD";
    public string PaymentForm { get; set; } = "99";
    public string Currency { get; set; } = "MXN";
    public decimal ExchangeRate { get; set; } = 1.0m;

    public decimal Subtotal { get; set; }
    public decimal VatRate { get; set; } = 0.16m;
    public decimal VatAmount { get; set; }
    public decimal RetentionVatRate { get; set; } = 0.04m;
    public decimal RetentionVatAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public BillingPacProvider PacProvider { get; set; } = BillingPacProvider.Edicom;
    public string PacEnvironment { get; set; } = "PRODUCCION";
    public string? FiscalUuid { get; set; }
    public string? SatSeal { get; set; }
    public string? CfdiSeal { get; set; }
    public string? SatCertificateNumber { get; set; }
    public DateTime? TimbradoAtUtc { get; set; }

    public FreightInvoiceStatus Status { get; set; } = FreightInvoiceStatus.Draft;
    public FreightInvoiceCancellationReason? CancellationReasonCode { get; set; }
    public string? SubstituteUuid { get; set; }
    public string? CancellationAcuseSha256 { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public string? CancelledByUser { get; set; }

    public string SecurityHashSha256 { get; set; } = string.Empty;
    public bool HasAddenda { get; set; }
    public CustomerAddendaType AddendaType { get; set; } = CustomerAddendaType.None;
    public bool HasCartaPorteComplement { get; set; } = true;
    public string? CartaPorteVersion { get; set; } = "3.1";
    public string? IdCcp { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<FreightInvoiceItem> Items { get; set; } = new List<FreightInvoiceItem>();
    public virtual ICollection<FreightInvoiceAddendaPayload> AddendaPayloads { get; set; } = new List<FreightInvoiceAddendaPayload>();
    public virtual ICollection<FreightInvoiceCancellationLog> CancellationLogs { get; set; } = new List<FreightInvoiceCancellationLog>();
}

public class FreightInvoiceItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int FreightInvoiceId { get; set; }
    public virtual FreightInvoice? FreightInvoice { get; set; }

    public int? TripAssignmentId { get; set; }
    public string? TripFolio { get; set; }
    public string SatProductCode { get; set; } = "78101802";
    public string SatUnitCode { get; set; } = "E48";
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; } = 1.0m;
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal RetentionVatAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public string? StretchOrigin { get; set; }
    public string? StretchDestination { get; set; }
    public decimal DistanceKm { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CustomerAddendaDefinition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public CustomerAddendaType AddendaType { get; set; }
    public string VendorCode { get; set; } = string.Empty;
    public string? CustomerGln { get; set; }
    public string? StoreCedisCode { get; set; }
    public bool RequiresPurchaseOrder { get; set; } = true;
    public bool RequiresDeliveryNote { get; set; } = true;
    public string XmlSchemaTemplate { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoiceAddendaPayload : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int FreightInvoiceId { get; set; }
    public virtual FreightInvoice? FreightInvoice { get; set; }

    public int? CustomerAddendaDefinitionId { get; set; }
    public virtual CustomerAddendaDefinition? CustomerAddendaDefinition { get; set; }

    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string DeliveryNoteNumber { get; set; } = string.Empty;
    public string CedisStoreCode { get; set; } = string.Empty;
    public string PayloadXml { get; set; } = string.Empty;
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Generated";
    public string? ValidationErrorMessage { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightBillingConfiguration : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int CompanyId { get; set; }
    public string DefaultSeries { get; set; } = "F";
    public int NextFolio { get; set; } = 1001;
    public BillingPacProvider PrimaryPacProvider { get; set; } = BillingPacProvider.Edicom;
    public string PrimaryPacUrl { get; set; } = "https://pac1.edicomnet.com/cfdi/ws";
    public BillingPacProvider SecondaryPacProvider { get; set; } = BillingPacProvider.Diverza;
    public string SecondaryPacUrl { get; set; } = "https://pac2.diverza.com/cfdi/ws";
    public bool EnableAutomaticFailover { get; set; } = true;
    public int PacTimeoutSeconds { get; set; } = 5;
    public string CertificateNumber { get; set; } = "30001000000500003416";
    public DateTime CertificateValidToUtc { get; set; } = DateTime.UtcNow.AddYears(2);
    public string DefaultPaymentMethod { get; set; } = "PPD";
    public string DefaultPaymentForm { get; set; } = "99";
    public bool RequiresAddendaStrictValidation { get; set; } = false;
    public bool EnforceNoCancelWithReceiptRule { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoiceCancellationLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get; set; }
    public int FreightInvoiceId { get; set; }
    public virtual FreightInvoice? FreightInvoice { get; set; }

    public string FiscalUuid { get; set; } = string.Empty;
    public FreightInvoiceCancellationReason ReasonCode { get; set; }
    public string ReasonDescription { get; set; } = string.Empty;
    public string? SubstituteUuid { get; set; }
    public string AcuseXmlSha256 { get; set; } = string.Empty;
    public string RequestedByUser { get; set; } = string.Empty;
    public string? AuthorizedByUser { get; set; }
    public string SatResponseCode { get; set; } = "201";
    public string SatResponseMessage { get; set; } = "Solicitud de cancelación recibida exitosamente";
    public string Status { get; set; } = "Accepted";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
