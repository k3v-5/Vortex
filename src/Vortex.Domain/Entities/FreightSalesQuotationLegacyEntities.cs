using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FreightSalesQuotationProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightPricingQuoteId { get; set; }
    public FreightPricingQuote? FreightPricingQuote { get; set; }

    public string BusinessUnitCode { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public int? OriginId { get; set; }
    public string OriginName { get; set; } = string.Empty;
    public int? DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public decimal WithholdingTaxAmount { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int? LegendId { get; set; }
    public string LegendText { get; set; } = string.Empty;
    public string PaymentTerms { get; set; } = string.Empty;
    public string ServiceType { get; set; } = string.Empty;
    public string SalesRep { get; set; } = string.Empty;
    public string TransitDays { get; set; } = string.Empty;
    public bool IsAuthorized { get; set; }
    public string? AuthorizedBy { get; set; }
    public DateTime? AuthorizedAtUtc { get; set; }
    public int? ConvertedAgreementId { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public ICollection<FreightSalesQuotationAmount> Amounts { get; set; } = new List<FreightSalesQuotationAmount>();
    public ICollection<FreightSalesQuotationRoute> Routes { get; set; } = new List<FreightSalesQuotationRoute>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightSalesQuotationAmount : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightPricingQuoteId { get; set; }
    public int FreightSalesQuotationProfileId { get; set; }
    public FreightSalesQuotationProfile? Profile { get; set; }
    public int? RouteId { get; set; }
    public int ChargeConceptId { get; set; }
    public int? ConceptGroupId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal VatPercent { get; set; }
    public decimal WithholdingAmount { get; set; }
    public decimal WithholdingPercent { get; set; }
    public string Currency { get; set; } = "MXN";
    public decimal Total { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FreightSalesQuotationRoute : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FreightPricingQuoteId { get; set; }
    public int FreightSalesQuotationProfileId { get; set; }
    public FreightSalesQuotationProfile? Profile { get; set; }
    public int CustomerId { get; set; }
    public int? OriginId { get; set; }
    public string OriginName { get; set; } = string.Empty;
    public int? DestinationId { get; set; }
    public string DestinationName { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal WithholdingTaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal Total { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
