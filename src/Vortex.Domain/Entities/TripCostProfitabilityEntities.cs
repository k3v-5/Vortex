using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public enum TripOperationalClosureStatus
{
    AbiertoEnRuta = 1,
    CompletadoPendienteTarifa = 2,
    CerradoOperativamente = 3,
    AuditadoFinanciero = 4,
    CanceladoRuta = 5
}

public enum TripProfitabilityRating
{
    ExcelenteMargen = 1, 
    Aceptable = 2,       
    BajoMargen = 3,      
    EnPerdida = 4        
}

public class TripCostParameters : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public decimal CostDieselBase { get; set; }
    public decimal CostMaintenancePerKm { get; set; }
    public decimal CostInsurancePerKm { get; set; }
    public decimal AdministrativeExpensesPercentage { get; set; }
    public string Status { get; set; } = "ACTIVO";
    public string? SystemComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripCostMatrix : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string VehicleConfiguration { get; set; } = string.Empty; 
    public string OperatorCategory { get; set; } = string.Empty; 
    public decimal LoadedRatePerKm { get; set; }
    public decimal EmptyRatePerKm { get; set; }
    public decimal LoadedRateFullPerKm { get; set; }
    public decimal EmptyRateFullPerKm { get; set; }
    public decimal MinKm { get; set; }
    public decimal MaxKm { get; set; }
    public decimal LocalTripFlatRate { get; set; }
    public string Currency { get; set; } = "MXN";
    public string Status { get; set; } = "ACTIVO";
    public string? SystemComments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripClosureType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool RequiresSupervisorApproval { get; set; }
    public bool DeductsOperatingBonus { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripProfitabilityAnalysis : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TripFolio { get; set; } = string.Empty; 
    public int? AssignmentOrderId { get; set; }
    public int? FreightOrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public string TractorUnitCode { get; set; } = string.Empty;
    public string DriverFullName { get; set; } = string.Empty;
    public decimal TotalDistanceKm { get; set; }
    public decimal FreightRevenue { get; set; }
    public decimal DieselFuelCost { get; set; }
    public decimal TollCost { get; set; }
    public decimal DriverPayrollCost { get; set; }
    public decimal MaintenanceProjectedCost { get; set; }
    public decimal AdministrativeExpensesCost { get; set; }
    public decimal TotalOperatingCost { get; set; }
    public decimal ContributionMargin { get; set; }
    public decimal NetProfitMarginPercentage { get; set; }
    public decimal CostPerKm { get; set; }
    public int? ClosureTypeId { get; set; }
    public TripClosureType? ClosureType { get; set; }
    public TripOperationalClosureStatus ClosureStatus { get; set; } = TripOperationalClosureStatus.AbiertoEnRuta;
    public TripProfitabilityRating ProfitabilityStatus { get; set; } = TripProfitabilityRating.Aceptable;
    public string? ClosingDigitalSignatureSha256 { get; set; }
    public string? ClosureNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TripHistoricalAuditLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TripFolio { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty; 
    public string PreviousStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TriggeredByUser { get; set; } = string.Empty;
    public DateTime EventTimestampUtc { get; set; } = DateTime.UtcNow;
    public string ActionHashSha256 { get; set; } = string.Empty;
    public string? Comments { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
