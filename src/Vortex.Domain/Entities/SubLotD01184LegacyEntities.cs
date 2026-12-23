using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PricingQuoteRouteAuthorizationLegacyRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public long QuoteId { get; set; }
    public string QuoteFolio { get; set; } = string.Empty;
    public string RouteFolio { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string OriginName { get; set; } = string.Empty;
    public string DestinationName { get; set; } = string.Empty;
    public decimal TotalCostExpense { get; set; }
    public decimal CustomerSellRate { get; set; }
    public decimal RatePerKm { get; set; }
    public decimal ProfitAmount { get; set; }
    public decimal ProfitMarginPct { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string RouteStatus { get; set; } = "PENDIENTE";
    public int EmailSentCount { get; set; }
    public DateTime? LastEmailSentAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
