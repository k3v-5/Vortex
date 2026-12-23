using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum AgingBucketRange
{
    Corriente0a15 = 1,
    Corriente16a30 = 2,
    Vencido1a30 = 3,
    Vencido31a60 = 4,
    Vencido61a90 = 5,
    VencidoMasDe90 = 6
}

public enum ForecastCollectionProbability
{
    Baja = 1,
    Media = 2,
    Alta = 3,
    Confirmada = 4
}

public enum CollectionChannel
{
    TransferenciaSpei = 1,
    Cheque = 2,
    FactorajeFinanciero = 3,
    NeteoProveedor = 4,
    EfectivoCaja = 5
}

public enum ForecastStatus
{
    Proyectado = 1,
    ConfirmadoCliente = 2,
    CobradoParcial = 3,
    CobradoTotal = 4,
    ReprogramadoSiguienteCorte = 5
}

public enum RetailAddendaType
{
    Walmart = 1,
    Liverpool = 2,
    Soriana = 3,
    Femsa = 4,
    Volkswagen = 5,
    ProcterGamble = 6,
    Generica = 7
}

public enum BillingFrequency
{
    PorViaje = 1,
    Semanal = 2,
    Decenal = 3,
    Quincenal = 4,
    MensualConsolidado = 5
}

public class AccountsReceivableInvoice : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty; 
    public string FiscalUuid { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public string PodFolio { get; set; } = string.Empty;
    public DateTime IssuedAtUtc { get; set; }
    public DateTime DueDateUtc { get; set; }
    public int CreditDaysAllowed { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal OutstandingBalance { get; set; }
    public string CurrencyCode { get; set; } = "MXN";
    public AgingBucketRange CurrentBucket { get; set; } = AgingBucketRange.Corriente0a15;
    public int OverdueDays { get; set; }
    public bool IsCreditBlocked { get; set; }
    public bool HasRetailAddenda { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<RetailInvoiceAddenda> Addendas { get; set; } = new List<RetailInvoiceAddenda>();
    public virtual ICollection<CashFlowForecastDetail> ForecastDetails { get; set; } = new List<CashFlowForecastDetail>();
}

public class CashFlowCollectionForecast : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ForecastFolio { get; set; } = string.Empty; 
    public string PeriodDescription { get; set; } = string.Empty; 
    public DateTime CutoffDateUtc { get; set; }
    public DateTime ProjectedPaymentDateUtc { get; set; }
    public decimal TotalProjectedAmount { get; set; }
    public decimal TotalCollectedAmount { get; set; }
    public decimal VarianceAmount { get; set; }
    public decimal ComplianceRatePercentage { get; set; }
    public bool IsClosed { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public string ClosedByUsername { get; set; } = string.Empty;
    public string DigitalSealSha256 { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual ICollection<CashFlowForecastDetail> Details { get; set; } = new List<CashFlowForecastDetail>();
}

public class CashFlowForecastDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CashFlowCollectionForecastId { get; set; }
    public int AccountsReceivableInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal ProjectedAmount { get; set; }
    public decimal ActualCollectedAmount { get; set; }
    public ForecastCollectionProbability Probability { get; set; } = ForecastCollectionProbability.Alta;
    public CollectionChannel ExpectedChannel { get; set; } = CollectionChannel.TransferenciaSpei;
    public ForecastStatus Status { get; set; } = ForecastStatus.Proyectado;
    public string BankReferenceTrackingKey { get; set; } = string.Empty;
    public DateTime? ReconciledAtUtc { get; set; }
    public string ReconciledByUsername { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual CashFlowCollectionForecast? Forecast { get; set; }
    public virtual AccountsReceivableInvoice? Invoice { get; set; }
}

public class RetailInvoiceAddenda : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int AccountsReceivableInvoiceId { get; set; }
    public string InvoiceFolio { get; set; } = string.Empty;
    public RetailAddendaType AddendaType { get; set; } = RetailAddendaType.Walmart;
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string VendorGlnNumber { get; set; } = string.Empty; 
    public string DeliveryStoreOrCedisCode { get; set; } = string.Empty;
    public string DockAppointmentNumber { get; set; } = string.Empty;
    public bool IsSchemaValid { get; set; }
    public DateTime? ValidatedAtUtc { get; set; }
    public string ValidationNotes { get; set; } = string.Empty;
    public bool IsInjectedToXml { get; set; }
    public DateTime? InjectedAtUtc { get; set; }
    public string InjectedXmlSnippet { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual AccountsReceivableInvoice? Invoice { get; set; }
    public virtual ICollection<RetailInvoiceAddendaField> Fields { get; set; } = new List<RetailInvoiceAddendaField>();
}

public class RetailInvoiceAddendaField : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int RetailInvoiceAddendaId { get; set; }
    public string FieldKey { get; set; } = string.Empty;
    public string FieldValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "string";
    public bool IsMandatory { get; set; }
    public string FieldDescription { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public virtual RetailInvoiceAddenda? Addenda { get; set; }
}

public class BillingFrequencyRule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public BillingFrequency Frequency { get; set; } = BillingFrequency.Semanal;
    public int CutoffDayOfWeek { get; set; } = 5; 
    public bool RequiresSignedPodBeforeBilling { get; set; } = true;
    public bool ConsolidateMultipleTripsInSingleInvoice { get; set; }
    public decimal MaxConsolidatedAmountPerInvoice { get; set; } = 500000.0m;
    public bool IsActive { get; set; } = true;
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
