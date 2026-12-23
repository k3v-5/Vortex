using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("LogisticsLoadPlans", Schema = "LogisticsAndLoad")]
public class LogisticsLoadPlan : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PlanFolio { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(100)]
    public string OriginTerminal { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DestinationTerminal { get; set; } = string.Empty;

    public DateTime ScheduledDepartureDateUtc { get; set; }

    public DateTime? ActualDepartureDateUtc { get; set; }

    [MaxLength(50)]
    public string AssignedTractorNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AssignedCarHaulerMadrinaNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string AssignedOperatorName { get; set; } = string.Empty;

    public int MaxVehicleCapacity { get; set; } = 10;

    public int LoadedVehicleCount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalWeightKg { get; set; } = 0.00m;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Borrador"; 

    [MaxLength(256)]
    public string SupervisorValidationSignature { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("TransportOrderRequests", Schema = "LogisticsAndLoad")]
public class TransportOrderRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string OrderFolio { get; set; } = string.Empty;

    public int ClientId { get; set; }

    [MaxLength(150)]
    public string ClientName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string PickupAddress { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DeliveryAddress { get; set; } = string.Empty;

    public DateTime RequestedDeliveryDateUtc { get; set; }

    public int RequestedVehicleCount { get; set; } = 1;

    public int AssignedVehicleCount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal AgreedFreightRate { get; set; } = 0.00m;

    [MaxLength(10)]
    public string CurrencyCode { get; set; } = "MXN";

    public int? AssociatedLoadPlanId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Registrado"; 

    [MaxLength(500)]
    public string SpecialInstructions { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("CarHaulerMadrinaYardItems", Schema = "LogisticsAndLoad")]
public class CarHaulerMadrinaYardItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string MadrinaNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string LicensePlate { get; set; } = string.Empty;

    [MaxLength(50)]
    public string SerialOrDollyNumber { get; set; } = string.Empty;

    public int VehicleCapacity { get; set; } = 10;

    public int CurrentOccupiedSlots { get; set; } = 0;

    [MaxLength(100)]
    public string CurrentYardLocation { get; set; } = string.Empty;

    public DateTime? InspectionExpirationDateUtc { get; set; }

    [Required]
    [MaxLength(30)]
    public string OperationalStatus { get; set; } = "Disponible"; 

    public bool HasFrontLicensePlate { get; set; } = true;

    [MaxLength(250)]
    public string PhysicalConditionNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("VehicleVinTrackingItems", Schema = "LogisticsAndLoad")]
public class VehicleVinTrackingItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(17)]
    public string VinNumber { get; set; } = string.Empty; 

    [MaxLength(80)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Model { get; set; } = string.Empty;

    public int ModelYear { get; set; } = DateTime.UtcNow.Year;

    [MaxLength(50)]
    public string Color { get; set; } = string.Empty;

    public int? AssociatedTransportOrderId { get; set; }

    public int? AssociatedLoadPlanId { get; set; }

    [MaxLength(50)]
    public string AssignedCarHaulerNumber { get; set; } = string.Empty;

    public int PositionDeckIndex { get; set; } = 1; 

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Recibido"; 

    public bool HasTransitDamageReported { get; set; } = false;

    [MaxLength(500)]
    public string DamageDescription { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("CargoRiggingEquipmentAssignments", Schema = "LogisticsAndLoad")]
public class CargoRiggingEquipmentAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string AssignmentFolio { get; set; } = string.Empty;

    [MaxLength(50)]
    public string EquipmentType { get; set; } = "BandaTensora"; 

    [MaxLength(50)]
    public string SerialOrCode { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    [MaxLength(50)]
    public string AssignedTractorOrTrailerNumber { get; set; } = string.Empty;

    [MaxLength(150)]
    public string AssignedOperatorName { get; set; } = string.Empty;

    public DateTime AssignedDateUtc { get; set; } = DateTime.UtcNow;

    public DateTime? ReturnDateUtc { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Asignado"; 

    [MaxLength(250)]
    public string InspectionConditionNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("CargoTypeClassifications", Schema = "LogisticsAndLoad")]
public class CargoTypeClassification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }

    [Required]
    [MaxLength(50)]
    public string CargoCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Category { get; set; } = "Automotriz"; 

    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxAllowableWeightKg { get; set; } = 30000.00m;

    public bool RequiresSpecialRiggingPermit { get; set; } = false;

    public bool IsActive { get; set; } = true;

    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
