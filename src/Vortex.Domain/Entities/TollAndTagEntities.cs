using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class HighwayTollBooth : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string BoothCode { get; set; } = string.Empty;
    public string BoothName { get; set; } = string.Empty;
    public string HighwaySection { get; set; } = string.Empty;
    public string ConcessionaireName { get; set; } = "CAPUFE";
    public string State { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public decimal RateC2 { get; set; }
    public decimal RateC3 { get; set; }
    public decimal RateC4 { get; set; }
    public decimal RateC5 { get; set; } 
    public decimal RateC6 { get; set; } 
    public decimal RateC7 { get; set; }
    public decimal RateC8 { get; set; }
    public decimal RateC9 { get; set; } 

    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ElectronicTollTag : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TagNumber { get; set; } = string.Empty; 
    public string TagProvider { get; set; } = "IAVE"; 
    public string? AssignedVehicleEconomicNumber { get; set; }
    public string? AssignedDriverFullName { get; set; }
    public decimal BalanceAmount { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public DateTime ActivationDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastRechargeDateUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollRouteConfig : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RouteCode { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public string OriginCity { get; set; } = string.Empty;
    public string DestinationCity { get; set; } = string.Empty;
    public int TotalDistanceKm { get; set; }
    public decimal ExpectedTollCostC5 { get; set; }
    public decimal ExpectedTollCostC9 { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollCrossRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CrossFolio { get; set; } = string.Empty; 
    public string TagNumber { get; set; } = string.Empty;
    public int? TollBoothId { get; set; }
    public string TollBoothName { get; set; } = string.Empty;
    public string HighwayName { get; set; } = string.Empty;
    public string VehicleEconomicNumber { get; set; } = string.Empty;
    public string? DriverFullName { get; set; }
    public string? TripAssignmentFolio { get; set; }
    public DateTime CrossDateUtc { get; set; }
    public string AxleConfigurationKey { get; set; } = "C5"; 
    public decimal DebitedAmount { get; set; }
    public string MatchedStatus { get; set; } = "PENDIENTE_CONCILIAR"; 
    public string? SatInvoiceUuid { get; set; } 
    public string? DisputedReason { get; set; }
    public bool IsApprovedForSettlement { get; set; }
    public string? Notes { get; set; }
    public string? LaneNumber { get; set; }
    public string? ClassCode { get; set; }
    public string? RecordSequenceNumber { get; set; }
    public decimal RemainingBalance { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollBoothLegacyProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TollBoothId { get; set; }
    public string CrossingType { get; set; } = "CRUCE";
    public int? SupplierId { get; set; }
    public int? TaxId { get; set; }
    public string SctOfficialName { get; set; } = string.Empty;
    public bool HasAgreement { get; set; }
    public bool HasTaxBreakdown { get; set; }
    public decimal RateC1 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TollDisputeClaim : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ClaimFolio { get; set; } = string.Empty; 
    public int CrossRecordId { get; set; }
    public string TagNumber { get; set; } = string.Empty;
    public string DisputeReason { get; set; } = "DOBLE_CARGO"; 
    public string ClaimStatus { get; set; } = "REPORTADO"; 
    public decimal ClaimAmount { get; set; }
    public decimal RefundAmount { get; set; }
    public string? ConcessionaireTicketNumber { get; set; }
    public string? ResolutionNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
