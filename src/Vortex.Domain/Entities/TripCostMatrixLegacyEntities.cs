using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TripCostMatrixLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripCostMatrixId { get; set; }
    public TripCostMatrix? TripCostMatrix { get; set; }

    public decimal OperatorLoadedKm { get; set; }
    public decimal OperatorEmptyKm { get; set; }
    public decimal HelperLoadedKm { get; set; }
    public decimal HelperEmptyKm { get; set; }
    public decimal YardRate { get; set; }
    public decimal LeadOperatorPercentage { get; set; }
    public decimal HelperOperatorPercentage { get; set; }
    public DateTime EffectiveFromUtc { get; set; } = DateTime.UtcNow;
    public int? OperatorCostCategoryId { get; set; }
    public string OperatorLicenseType { get; set; } = string.Empty;
    public decimal SalaryPerKm { get; set; }
    public bool IsLoaded { get; set; }
    public string PaymentTariffUnitSubtype { get; set; } = string.Empty;
    public decimal OperatorOutboundKm { get; set; }
    public decimal OperatorReturnKm { get; set; }
    public decimal HelperOutboundKm { get; set; }
    public decimal HelperReturnKm { get; set; }
    public decimal OperatorLoadedFullKm { get; set; }
    public decimal OperatorReturnFullKm { get; set; }
    public decimal HelperLoadedFullKm { get; set; }
    public decimal HelperReturnFullKm { get; set; }
    public string SalaryOperationType { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public string Currency { get; set; } = "MXN";
    public decimal MinKm { get; set; }
    public decimal MaxKm { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
