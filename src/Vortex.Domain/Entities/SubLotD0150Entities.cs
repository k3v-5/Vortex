using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FactoringContractLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FinancialFactoringContractId { get; set; }
    public string? ThirdPartyBankAccountCode { get; set; }
    public string? FactoristaName { get; set; }
    public string? FactoristaRfc { get; set; }
    public string? FactoristaAccountCode { get; set; }
    public bool PagoConFactorista { get; set; }
    public bool SinTimbreFiscal { get; set; }
    public string? ThirdPartyTaxHolderName { get; set; }
    public string? ThirdPartyTaxAddress { get; set; }
    public string? ThirdPartyTaxRegime { get; set; }
    public string? ThirdPartyTaxRfc { get; set; }
    public int? LinkedDepositId { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoiceLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightInvoiceId { get; set; }
    public string VariantCode { get; set; } = "V1";
    public string Exportacion { get; set; } = "01";
    public bool IsComercioExterior { get; set; }
    public string? ClavePedimentoCce { get; set; }
    public string? CertificadoOrigenCce { get; set; }
    public string? IncotermCce { get; set; }
    public decimal? TipoCambioCce { get; set; }
    public decimal? TotalCce { get; set; }
    public int? DestinatarioCceId { get; set; }
    public string? ReferenceCode { get; set; }
    public DateTime? PaymentDeadlineUtc { get; set; }
    public DateTime? ServiceStartUtc { get; set; }
    public DateTime? ServiceEndUtc { get; set; }
    public string? LeasePeriodicity { get; set; }
    public string? LeaseMonths { get; set; }
    public string? LeaseYear { get; set; }
    public string? Observations { get; set; }
    public string? AnnexOperator { get; set; }
    public string? AnnexPlates { get; set; }
    public string? AnnexOrigin { get; set; }
    public string? AnnexDestination { get; set; }
    public string? AnnexProduct { get; set; }
    public string? AnnexHolderPass { get; set; }
    public string? AnnexNotes { get; set; }
    public string? AnnexStopover { get; set; }
    public string? AnnexVehicle { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoiceLocalTax : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightInvoiceId { get; set; }
    public string TaxName { get; set; } = string.Empty;
    public string TaxType { get; set; } = "TRASLADO";
    public decimal RatePercentage { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal TaxAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightInvoiceCceMerchandise : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightInvoiceId { get; set; }
    public string TariffFraction { get; set; } = string.Empty;
    public string? IdentificationNumber { get; set; }
    public string ProductDescription { get; set; } = string.Empty;
    public decimal CustomsQuantity { get; set; }
    public string CustomsUnit { get; set; } = string.Empty;
    public decimal CustomsUnitPrice { get; set; }
    public decimal UsdTotalValue { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VendorInvoiceLocalTax : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VendorTaxInvoiceId { get; set; }
    public string TaxName { get; set; } = string.Empty;
    public string TaxType { get; set; } = "TRASLADO";
    public decimal RatePercentage { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal TaxAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
