using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YardBayTerminal : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string YardCode { get; set; } = string.Empty;
    public string YardName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int TotalSlotsCapacity { get; set; }
    public int TotalRampBaysCapacity { get; set; }
    public string YardType { get; set; } = "CROSSDOCK"; 
    public string Status { get; set; } = "ACTIVO"; 
    public string? ManagerContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardBaySlot : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string SlotNumber { get; set; } = string.Empty; 
    public string BlockZone { get; set; } = string.Empty; 
    public string SlotType { get; set; } = "RAMPA_CARGA"; 
    public string OccupancyStatus { get; set; } = "DISPONIBLE"; 
    public string? CurrentUnitEconomicNumber { get; set; }
    public string? CurrentTrailerEconomicNumber { get; set; }
    public string? CurrentVinOrContainer { get; set; }
    public DateTime? OccupiedSinceUtc { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardGateAccess : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string AccessFolio { get; set; } = string.Empty; 
    public string AccessType { get; set; } = "ENTRADA"; 
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string? Trailer1EconomicNumber { get; set; }
    public string? Trailer2EconomicNumber { get; set; }
    public string? DollyEconomicNumber { get; set; }
    public string DriverFullName { get; set; } = string.Empty;
    public string? DriverLicenseNumber { get; set; }
    public double OdometerKm { get; set; }
    public double FuelLevelPercentage { get; set; }
    public string? SecuritySealNumber { get; set; }
    public bool Inspection17PointsPassed { get; set; } 
    public string? InspectionObservations { get; set; }
    public string VisitReason { get; set; } = "CARGA_PROGRAMADA"; 
    public DateTime AccessDateUtc { get; set; } = DateTime.UtcNow;
    public string GateGuardUser { get; set; } = "CASETA_PPAL";
    public string Status { get; set; } = "COMPLETADO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardMovementOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int YardLocationId { get; set; }
    public string MovementFolio { get; set; } = string.Empty; 
    public string UnitOrTrailerIdentifier { get; set; } = string.Empty;
    public string? ContainerOrBooking { get; set; }
    public int? OriginSlotId { get; set; }
    public string OriginSlotCode { get; set; } = string.Empty;
    public int? DestinationSlotId { get; set; }
    public string DestinationSlotCode { get; set; } = string.Empty;
    public string MovementReason { get; set; } = "POSICIONAR_RAMPA"; 
    public string? YardMuleEconomicNumber { get; set; } 
    public string YardOperatorFullName { get; set; } = string.Empty; 
    public string Status { get; set; } = "PENDIENTE"; 
    public DateTime ScheduledAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public int CycleDurationMinutes { get; set; }
    public decimal CostAmount { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardManeuverRate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RateCode { get; set; } = string.Empty; 
    public string ServiceDescription { get; set; } = string.Empty;
    public decimal BaseAmount { get; set; }
    public decimal TaxVatPercentage { get; set; } = 16.0m;
    public decimal TaxVatAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "MXN";
    public bool IsCustomerBillable { get; set; } = false;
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
