using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class CarHaulerCarrier : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty; 
        public string PlateNumber { get; set; } = string.Empty; 
        public string SerialNumber { get; set; } = string.Empty;
        public string CarrierModel { get; set; } = "Stinger-Steered 10-Car Carrier";
        public string Make { get; set; } = "Boydstun / Cottrell";
        public int ModelYear { get; set; } = 2024;

        public int MaxCapacityUnits { get; set; } = 10;
        public int LowerDeckCapacity { get; set; } = 4;
        public int UpperDeckCapacity { get; set; } = 6;
        public decimal MaxOverallHeightMeters { get; set; } = 4.25m; 
        public decimal MaxTotalPayloadWeightTons { get; set; } = 28.5m;
        public int NumberOfHydraulicRamps { get; set; } = 8;
        public bool HasOverCabDeck { get; set; } = true; 
        public bool HasNegativeDropBelly { get; set; } = true; 

        public string Status { get; set; } = "Disponible"; 
        public string CurrentYardLocation { get; set; } = "Patio Central Aguascalientes";
        public DateTime? LastInspectionDateUtc { get; set; }
        public decimal CurrentOdometerKm { get; set; }
        public string AssignedTractorPlate { get; set; } = string.Empty;
        public string AssignedTrailerPlate { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual ICollection<CarHaulerLoadingAssignment> LoadingAssignments { get; set; } = new List<CarHaulerLoadingAssignment>();
    }

        public class VehicleVinMaster : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string Vin { get; set; } = string.Empty; 
        public string OemManufacturer { get; set; } = "Nissan"; 
        public string VehicleModel { get; set; } = string.Empty; 
        public int ModelYear { get; set; } = 2026;
        public string ColorCode { get; set; } = string.Empty;
        public string ColorDescription { get; set; } = string.Empty; 
        public string BodyType { get; set; } = "Sedan"; 

        public decimal WeightKg { get; set; } = 1380.0m;
        public decimal HeightMeters { get; set; } = 1.45m;
        public decimal LengthMeters { get; set; } = 4.64m;
        public decimal WidthMeters { get; set; } = 1.81m;

        public string CurrentStatus { get; set; } = "EnPatioOrigen"; 
        public int? OriginYardId { get; set; }
        public string OriginYardName { get; set; } = "Patio Planta A1 Aguascalientes";

        public int? DestinationDealershipId { get; set; }
        public string DestinationDealershipCode { get; set; } = string.Empty; 
        public string DestinationDealershipName { get; set; } = string.Empty; 
        public string DestinationAddress { get; set; } = string.Empty;
        public string DestinationCity { get; set; } = string.Empty;
        public string DestinationState { get; set; } = string.Empty;

        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = "Nissan Mexicana S.A. de C.V.";
        public string CommercialInvoiceFolio { get; set; } = string.Empty;
        public decimal UnitTariffMxn { get; set; } = 4250.00m;
        public decimal TotalBillingAmountMxn { get; set; } = 4930.00m; 
        public bool IsBilled { get; set; }
        public DateTime? BillingDateUtc { get; set; }

        public bool HasActiveDamageClaims { get; set; }
        public int TotalDamageClaimsCount { get; set; }
        public bool IsHoldForDamage { get; set; }
        public string DamageHoldReason { get; set; } = string.Empty;

        public int? CurrentCarrierAssignmentId { get; set; }
        public int? CurrentPreManifestId { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual ICollection<CarHaulerStowagePosition> StowageHistories { get; set; } = new List<CarHaulerStowagePosition>();
        public virtual ICollection<AutomotiveAiagDamageClaim> DamageClaims { get; set; } = new List<AutomotiveAiagDamageClaim>();
    }

        public class CarHaulerLoadingAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string AssignmentFolio { get; set; } = string.Empty; 
        public int CarrierId { get; set; }
        public string CarrierEconomicNumber { get; set; } = string.Empty;

        public int? TractorUnitId { get; set; }
        public string TractorEconomicNumber { get; set; } = string.Empty;
        public int? Trailer1Id { get; set; }
        public string Trailer1Plate { get; set; } = string.Empty;
        public int? DollyId { get; set; }
        public int? Trailer2Id { get; set; }
        public string Trailer2Plate { get; set; } = string.Empty;

        public int PrimaryDriverId { get; set; }
        public string PrimaryDriverName { get; set; } = string.Empty;
        public int? SecondaryDriverId { get; set; }
        public string? SecondaryDriverName { get; set; }

        public string PreManifestFolio { get; set; } = string.Empty; 
        public string TripFolio { get; set; } = string.Empty; 

        public int TotalAssignedUnits { get; set; }
        public int UpperDeckUnitsCount { get; set; }
        public int LowerDeckUnitsCount { get; set; }
        public decimal MaxMeasuredOverallHeightMeters { get; set; } 
        public decimal TotalPayloadWeightTons { get; set; }
        public bool IsHeightCompliant { get; set; } = true;
        public bool IsWeightCompliant { get; set; } = true;
        public bool HasCtpatSecurityChecklistPassed { get; set; } = true;

        public string Status { get; set; } = "Borrador"; 
        public DateTime AssignmentDateUtc { get; set; } = DateTime.UtcNow;
        public DateTime? VerifiedDepartureDateUtc { get; set; }
        public DateTime? CompletionDateUtc { get; set; }
        public string Comments { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual CarHaulerCarrier? Carrier { get; set; }
        public virtual ICollection<CarHaulerStowagePosition> StowagePositions { get; set; } = new List<CarHaulerStowagePosition>();
    }

        public class CarHaulerStowagePosition : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int LoadingAssignmentId { get; set; }
        public int PositionNumber { get; set; } 
        public string DeckLevel { get; set; } = "Upper"; 
        public string PositionDescription { get; set; } = string.Empty; 

        public int VehicleVinMasterId { get; set; }
        public string Vin { get; set; } = string.Empty;

        public decimal RampAngleDegrees { get; set; } = 0.0m;
        public int TieDownStrapsCount { get; set; } = 4; 
        public int WheelChocksCount { get; set; } = 2; 
        public int LoadingSequenceOrder { get; set; } 
        public int UnloadingSequenceOrder { get; set; } 

        public bool IsUnstowed { get; set; }
        public DateTime StowedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UnstowedAtUtc { get; set; }
        public string UnstowReason { get; set; } = string.Empty; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual CarHaulerLoadingAssignment? LoadingAssignment { get; set; }
        public virtual VehicleVinMaster? VehicleVinMaster { get; set; }
    }

        public class AutomotiveAiagDamageClaim : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string ClaimFolio { get; set; } = string.Empty; 
        public int VehicleVinMasterId { get; set; }
        public string Vin { get; set; } = string.Empty;
        public int? CarrierAssignmentId { get; set; }
        public int? PreManifestId { get; set; }
        public string TripFolio { get; set; } = string.Empty;

        public string InspectionType { get; set; } = "RecepcionPatioOrigen"; 

        public string AiagPartCode { get; set; } = "02"; 
        public string AiagPartDescription { get; set; } = "Cofre / Hood";

        public string AiagDamageTypeCode { get; set; } = "04"; 
        public string AiagDamageTypeDescription { get; set; } = "Rayón superficial / Scratch";

        public string AiagSeverityCode { get; set; } = "01"; 
        public string AiagSeverityDescription { get; set; } = "Severidad 1: Menor a 1 pulgada";

        public string AiagLocationSideCode { get; set; } = "01"; 
        public string AiagLocationSideDescription { get; set; } = "Frontal";

        public string FullAiagCode { get; set; } = "02040101"; 

        public string DamageOrigin { get; set; } = "PatioArmadora"; 
        public string DamageZone { get; set; } = "Zona Frontal Externa";
        public int? StowagePositionNumber { get; set; } 
        public string DamageHeadingDirection { get; set; } = "Frente"; 
        public bool ReceivedWithDamageAtOrigin { get; set; } = false;

        public decimal RepairCostMxn { get; set; } = 0.0m;
        public bool InHouseFloorRepair { get; set; } = false; 
        public bool DriverLiability { get; set; } = false; 
        public decimal DriverLiabilityAmountMxn { get; set; } = 0.0m;
        public bool AgreedSettlement { get; set; } = false; 

        public bool QualityApproved { get; set; } = false;
        public string? QualityApprovedBy { get; set; }
        public DateTime? QualityApprovalDateUtc { get; set; }

        public bool DriverLiabilityApproved { get; set; } = false;
        public string? DriverLiabilityApprovedBy { get; set; }
        public DateTime? DriverLiabilityApprovalDateUtc { get; set; }

        public string Observations { get; set; } = string.Empty;
        public string Status { get; set; } = "Registrado"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual VehicleVinMaster? VehicleVinMaster { get; set; }
        public virtual ICollection<AiagDamageEvidenceAttachment> EvidenceAttachments { get; set; } = new List<AiagDamageEvidenceAttachment>();
    }

        public class AiagDamageEvidenceAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int DamageClaimId { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public string PhotoAngle { get; set; } = "AcercamientoMilimetrico"; 
        public string UploadedDevice { get; set; } = "AndroidHandheld_Honeywell";
        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
        public string UploadedBy { get; set; } = "SYSTEM";
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }

        public virtual AutomotiveAiagDamageClaim? DamageClaim { get; set; }
    }

        public class VinDeliveryPreManifest : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string PreManifestFolio { get; set; } = string.Empty; 
        public int CarrierAssignmentId { get; set; }
        public string CarrierEconomicNumber { get; set; } = string.Empty;
        public int DriverId { get; set; }
        public string DriverName { get; set; } = string.Empty;

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "Nissan Mexicana S.A. de C.V.";
        public int DealershipId { get; set; }
        public string DealershipName { get; set; } = "Distribuidora Satélite Automotriz";
        public int? RouteId { get; set; }
        public string RouteName { get; set; } = "Aguascalientes - CDMX Periférico Norte";

        public string OriginBaseCode { get; set; } = "AGS-A1";
        public string DestinationBaseCode { get; set; } = "CDMX-SAT";
        public DateTime ScheduledDepartureUtc { get; set; } = DateTime.UtcNow;
        public DateTime ScheduledArrivalUtc { get; set; } = DateTime.UtcNow.AddHours(14);
        public DateTime? ActualArrivalUtc { get; set; }
        public decimal TotalDistanceKm { get; set; } = 510.0m;
        public decimal RouteCostMxn { get; set; } = 18500.00m;
        public decimal DieselLitersAssigned { get; set; } = 320.0m;

        public string Status { get; set; } = "Activa"; 
        public int TotalVinsDelivered { get; set; }
        public int TotalVinsWithDamage { get; set; }
        public string ReceivedByContactName { get; set; } = string.Empty;
        public string ReceivedBySignatureHash { get; set; } = string.Empty; 
        public string DeliveryNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
