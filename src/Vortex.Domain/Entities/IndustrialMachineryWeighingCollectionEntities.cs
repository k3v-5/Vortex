using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("WeighingScaleTicketRecords", Schema = "Operations")]
public class WeighingScaleTicketRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TicketFolio { get; set; } = string.Empty;
    public string WeighingType { get; set; } = "VENTA_BASCULA"; 
    public decimal GrossWeightKg { get; set; }
    public decimal TareWeightKg { get; set; }
    public decimal NetWeightKg { get; set; }
    public decimal PricePerTon { get; set; }
    public decimal TotalAmount { get; set; }
    public int? ClientId { get; set; }
    public string ClientBusinessName { get; set; } = string.Empty;
    public string VehiclePlates { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ScaleTerminalCode { get; set; } = "BASCULA-01";
    public string Status { get; set; } = "COMPLETO"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MaterialCollectionOrders", Schema = "Operations")]
public class MaterialCollectionOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CollectionFolio { get; set; } = string.Empty;
    public int? ShippingOrderId { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public TimeSpan? ArrivalWindowStart { get; set; }
    public TimeSpan? ArrivalWindowEnd { get; set; }
    public string CollectionAddress { get; set; } = string.Empty;
    public int RouteOrder { get; set; } = 1;
    public decimal EstimatedWeightKg { get; set; }
    public decimal AgreedAmount { get; set; }
    public string Status { get; set; } = "PROGRAMADA"; 
    public string? AssignedVehiclePlates { get; set; }
    public string? DriverName { get; set; }
    public string? Observation { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CollectionItemCargoManifests", Schema = "Operations")]
public class CollectionItemCargoManifest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CollectionOrderId { get; set; }
    public string SatProductCode { get; set; } = "24112600";
    public string SatUnitCode { get; set; } = "KGM";
    public string ProductDescription { get; set; } = string.Empty;
    public decimal LoadingQuantity { get; set; }
    public decimal UnloadingQuantity { get; set; }
    public string UnitOfMeasure { get; set; } = "KG";
    public string? StccHazardousCode { get; set; }
    public bool IsHazardousMaterial { get; set; }
    public string? CofeprisSectorCode { get; set; }
    public string? ActiveIngredientName { get; set; }
    public string? ChemicalName { get; set; }
    public string? BatchNumber { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("IndustrialMachineryUnits", Schema = "Operations")]
public class IndustrialMachineryUnit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string MachineryType { get; set; } = "EXCAVADORA"; 
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public string SerialVinNumber { get; set; } = string.Empty;
    public decimal CurrentHourMeter { get; set; } 
    public decimal OperatingCapacityTons { get; set; }
    public string AssignedBaseLocation { get; set; } = string.Empty;
    public string Status { get; set; } = "DISPONIBLE"; 
    public decimal HourlyRentalRate { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MachineryWorkOrderTasks", Schema = "Operations")]
public class MachineryWorkOrderTask : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MachineryUnitId { get; set; }
    public int? ShippingOrderId { get; set; }
    public string TaskCode { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public decimal InitialHourMeter { get; set; }
    public decimal FinalHourMeter { get; set; }
    public decimal TotalHoursWorked { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal SubtotalAmount { get; set; }
    public int OperatorEmployeeId { get; set; }
    public string OperatorName { get; set; } = string.Empty;
    public string Status { get; set; } = "REGISTRADA"; 
    public string? SupervisorNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("FerryCrossingTransitRecords", Schema = "Operations")]
public class FerryCrossingTransitRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string CrossingFolio { get; set; } = string.Empty;
    public string FerryShippingLine { get; set; } = "BAJA_FERRIES"; 
    public string RoutePath { get; set; } = "TOPOLOBAMPO - LA PAZ";
    public string VesselName { get; set; } = string.Empty;
    public DateTime DepartureScheduledUtc { get; set; }
    public DateTime? ArrivalActualUtc { get; set; }
    public string TractorPlates { get; set; } = string.Empty;
    public string? TrailerPlates { get; set; }
    public decimal CrossingFareAmount { get; set; }
    public string BookingConfirmationCode { get; set; } = string.Empty;
    public string Status { get; set; } = "RESERVADO"; 
    public string? DriverName { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SanitaryLandfillHaulageUnits", Schema = "Operations")]
public class SanitaryLandfillHaulageUnit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string EconomicNumber { get; set; } = string.Empty;
    public string VehiclePlates { get; set; } = string.Empty;
    public string EnvironmentalPermitNumber { get; set; } = string.Empty;
    public string LandfillFacilityName { get; set; } = string.Empty;
    public decimal AuthorizedVolumeCapacityM3 { get; set; }
    public decimal MaxGrossPayloadTons { get; set; }
    public DateTime PermitExpirationDate { get; set; }
    public string AuthorizedWasteCategory { get; set; } = "SOLIDOS_URBANOS"; 
    public bool HasTarpCoverVerification { get; set; } = true;
    public string Status { get; set; } = "VIGENTE"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CofeprisSanitaryRegulatoryProfiles", Schema = "Operations")]
public class CofeprisSanitaryRegulatoryProfile : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string SectorCofeprisCode { get; set; } = "01"; 
    public string SectorDescription { get; set; } = "Medicamentos y Productos Farmacéuticos";
    public string ActiveIngredientName { get; set; } = string.Empty;
    public string ChemicalFormalName { get; set; } = string.Empty;
    public string SanitaryRegistrationFolio { get; set; } = string.Empty;
    public string VucemImportPermitFolio { get; set; } = string.Empty;
    public string CasChemicalAbstractNumber { get; set; } = string.Empty;
    public bool RequiresColdChainMonitoring { get; set; }
    public decimal? TargetTemperatureCelsius { get; set; }
    public decimal? MaxTemperatureToleranceCelsius { get; set; }
    public string Status { get; set; } = "VALIDADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SpecializedTankerOrders", Schema = "Operations")]
public class SpecializedTankerOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ShippingOrderId { get; set; }
    public string TankerEconomicNumber { get; set; } = string.Empty;
    public decimal CapacityLiters { get; set; }
    public string TankMaterialGrade { get; set; } = "ACERO_INOXIDABLE_316L";
    public int CompartmentsCount { get; set; } = 1;
    public bool IsFoodGradeCertified { get; set; }
    public bool HasVaporRecoverySystem { get; set; }
    public string WashoutCertificateFolio { get; set; } = string.Empty;
    public DateTime WashoutCertificateDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "CERTIFICADA"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("MachineryOperationBeneficiaryTypes", Schema = "Operations")]
public class MachineryOperationBeneficiaryType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OperationCode { get; set; } = string.Empty;
    public string OperationName { get; set; } = string.Empty;
    public string BeneficiaryCategory { get; set; } = "CLIENTE_MINERO"; 
    public bool AllowsDifferentialRates { get; set; } = true;
    public bool RequiresSupervisorDigitalSign { get; set; } = true;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
