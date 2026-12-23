using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class FuelPurchaseCosting : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Corridor { get; set; } = string.Empty;
    public DateTime EffectiveDateUtc { get; set; } = DateTime.UtcNow;
    public decimal BaseFuelCost { get; set; }
    public decimal FuelEfficiency { get; set; }
    public decimal IncrementAmount { get; set; }
    public int? DefaultAgreementId { get; set; }
    public bool SingleLineOnly { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public ICollection<FuelPurchaseCostingConventionItem> ConventionItems { get; set; } = new List<FuelPurchaseCostingConventionItem>();
    public ICollection<FuelPurchaseCostingDetailV2> DetailsV2 { get; set; } = new List<FuelPurchaseCostingDetailV2>();

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelPurchaseCostingConventionItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FuelPurchaseCostingId { get; set; }
    public FuelPurchaseCosting? FuelPurchaseCosting { get; set; }
    public int CustomerId { get; set; }
    public DateTime EffectiveFromUtc { get; set; } = DateTime.UtcNow;
    public string Corridor { get; set; } = string.Empty;
    public int CommercialFreightAgreementId { get; set; }
    public decimal FuelCost { get; set; }
    public double Efficiency { get; set; }
    public decimal ExchangeRate { get; set; } = 1m;
    public string Observations { get; set; } = string.Empty;
    public bool SingleLineOnly { get; set; }
    public bool DoNotCalculateKms { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FuelPurchaseCostingDetailV2 : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int FuelPurchaseCostingId { get; set; }
    public FuelPurchaseCosting? FuelPurchaseCosting { get; set; }
    public int CustomerId { get; set; }
    public int CommercialFreightAgreementId { get; set; }
    public decimal Factor { get; set; }
    public decimal Efficiency { get; set; }
    public decimal IepsAmount { get; set; }
    public string Currency { get; set; } = "PESOS";
    public bool ApplyAllCustomerAgreements { get; set; }
    public DateTime StartDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime EndDateUtc { get; set; } = DateTime.UtcNow.AddMonths(1);
    public string Observations { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
