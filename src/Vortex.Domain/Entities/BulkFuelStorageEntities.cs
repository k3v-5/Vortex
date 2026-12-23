using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class BulkFuelStorageTank : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string TankCode { get; set; } = string.Empty; 
        public string TankName { get; set; } = string.Empty; 
        public string YardLocation { get; set; } = string.Empty; 
        public string FuelType { get; set; } = "DieselUba"; 

        public decimal NominalCapacityLiters { get; set; } 
        public decimal SafeOperationalCapacityLiters { get; set; } 
        public decimal CurrentVolumeLiters { get; set; } 
        public decimal CurrentVolumeCompensated15CLiters { get; set; } 
        public decimal CurrentWaterLevelMm { get; set; } 
        public decimal CurrentTemperatureCelsius { get; set; } = 15.0m;
        public decimal CriticalLowLevelThresholdLiters { get; set; } 
        public decimal HighLevelAlarmThresholdLiters { get; set; } 

        public bool HasVeederRootTelemetryProbe { get; set; } = true;
        public string TelemetryProbeModel { get; set; } = "VeederRoot_TLS450Plus";
        public string TelemetryProbeSerialNumber { get; set; } = string.Empty;
        public DateTime? LastAforoCalibrationDateUtc { get; set; }
        public string AforoCertificateFolio { get; set; } = string.Empty; 
        public string Status { get; set; } = "Operational"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class BulkFuelReception : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string ReceptionFolio { get; set; } = string.Empty; 
        public int StorageTankId { get; set; }
        public string TankCode { get; set; } = string.Empty;

        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string VendorRfc { get; set; } = string.Empty;
        public string RemisionFolio { get; set; } = string.Empty;
        public string SupplierInvoiceUuid { get; set; } = string.Empty; 
        public decimal InvoicedLiters { get; set; }
        public decimal InvoicedUnitPriceMxn { get; set; }
        public decimal TotalInvoicedAmountMxn { get; set; }

        public string CarrierTruckPlates { get; set; } = string.Empty;
        public string PipaEconomicNumber { get; set; } = string.Empty;
        public string PipaDriverName { get; set; } = string.Empty;

        public decimal GrossWeightKg { get; set; }
        public decimal TareWeightKg { get; set; }
        public decimal NetWeightKg { get; set; }
        public decimal CalculatedDensityKgPerLiter { get; set; } = 0.845m; 

        public decimal ProbeVolumeBeforeDischargeLiters { get; set; }
        public decimal ProbeVolumeAfterDischargeLiters { get; set; }
        public decimal PhysicalLitersReceived { get; set; }
        public decimal DischargeTemperatureCelsius { get; set; } = 15.0m;
        public decimal VolumeCorrectionFactorVcf { get; set; } = 1.000m; 
        public decimal CompensatedLiters15C { get; set; }

        public decimal VolumeDiscrepancyLiters { get; set; }
        public decimal DiscrepancyPercentage { get; set; }

        public bool WaterContaminationTestPassed { get; set; } = true; 
        public decimal MeasuredWaterMm { get; set; }
        public bool QualityInspectionPassed { get; set; } = true;
        public string DigitalSealSha256 { get; set; } = string.Empty;
        public string Status { get; set; } = "Approved"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class FuelDispensaryPump : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public int StorageTankId { get; set; }
        public string TankCode { get; set; } = string.Empty;
        public string DispensaryCode { get; set; } = string.Empty; 
        public string DispensaryName { get; set; } = string.Empty; 
        public string BrandModel { get; set; } = "Wayne Helix 5000";
        public string PumpSerialNumber { get; set; } = string.Empty;

        public decimal CurrentMechanicalTotalizerLiters { get; set; } 
        public decimal CurrentElectronicTotalizerLiters { get; set; } 
        public decimal FlowRateLitersPerMinute { get; set; } = 90.0m; 

        public DateTime? LastProverCalibrationDateUtc { get; set; }
        public string CalibrationCertificateFolio { get; set; } = string.Empty; 
        public decimal VolumetricErrorPercentage { get; set; } 
        public string CalibrationLeadSealFolio { get; set; } = string.Empty; 
        public bool IsNom005Certified { get; set; } = true;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class YardFuelDispensation : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string DispensationFolio { get; set; } = string.Empty; 
        public int StorageTankId { get; set; }
        public string TankCode { get; set; } = string.Empty;
        public int DispensaryPumpId { get; set; }
        public string DispensaryCode { get; set; } = string.Empty;

        public int TractorId { get; set; }
        public string TractorCode { get; set; } = string.Empty; 
        public string TractorLicensePlate { get; set; } = string.Empty;
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public string RfidTagOrVoucherCode { get; set; } = string.Empty; 
        public string WorkOrderOrTripFolio { get; set; } = string.Empty;

        public DateTime DispensationDateUtc { get; set; } = DateTime.UtcNow;
        public decimal StartTotalizerLiters { get; set; }
        public decimal EndTotalizerLiters { get; set; }
        public decimal LitersDispensed { get; set; }
        public decimal OdometerKm { get; set; }
        public decimal EngineHours { get; set; }
        public decimal UnitCostMxn { get; set; }
        public decimal TotalCostMxn { get; set; }
        public decimal FuelTemperatureCelsius { get; set; } = 15.0m;

        public string DigitalSignatureSha256 { get; set; } = string.Empty;
        public string Status { get; set; } = "Completed"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class BulkFuelTransfer : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string TransferFolio { get; set; } = string.Empty; 
        public int SourceTankId { get; set; }
        public string SourceTankCode { get; set; } = string.Empty;
        public string SourceYardLocation { get; set; } = string.Empty;
        public int TargetTankId { get; set; }
        public string TargetTankCode { get; set; } = string.Empty;
        public string TargetYardLocation { get; set; } = string.Empty;

        public DateTime TransferDateUtc { get; set; } = DateTime.UtcNow;
        public decimal TransferredLitersSent { get; set; }
        public decimal TransferredLitersReceived { get; set; }
        public decimal SourceTemperatureCelsius { get; set; } = 15.0m;
        public decimal TargetTemperatureCelsius { get; set; } = 15.0m;
        public decimal InTransitLossLiters { get; set; }
        public decimal LossPercentage { get; set; }
        public decimal UnitCostMxn { get; set; }
        public decimal TotalTransferAmountMxn { get; set; }

        public string TransportVehiclePlate { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string AuthorizedBy { get; set; } = string.Empty;
        public string ConfirmedBy { get; set; } = string.Empty;
        public string RejectionReason { get; set; } = string.Empty;
        public string DigitalSealSha256 { get; set; } = string.Empty;
        public string Status { get; set; } = "Requested"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class VeederRootAnnex30Reconciliation : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string ReconciliationFolio { get; set; } = string.Empty; 
        public int StorageTankId { get; set; }
        public string TankCode { get; set; } = string.Empty;
        public DateTime ReconciliationDate { get; set; } = DateTime.UtcNow.Date;

        public decimal OpeningInventoryLiters { get; set; } 
        public decimal TotalReceptionsPurchasedLiters { get; set; } 
        public decimal TotalDispensedLiters { get; set; } 
        public decimal TotalTransfersInLiters { get; set; } 
        public decimal TotalTransfersOutLiters { get; set; } 

        public decimal TheoreticalClosingInventoryLiters { get; set; }
        public decimal PhysicalVeederRootClosingLiters { get; set; }
        public decimal VolumeVarianceLiters { get; set; }
        public decimal VariancePercentage { get; set; }

        public decimal AverageTemperatureCelsius { get; set; } = 15.0m;
        public decimal CompensatedClosingInventory15CLiters { get; set; }
        public bool IsWithinSatTolerance { get; set; } = true; 
        public string SatAnnex30JsonHash { get; set; } = string.Empty; 
        public string DigitalSignatureSha256 { get; set; } = string.Empty;
        public string AuditorComments { get; set; } = string.Empty;
        public string Status { get; set; } = "Balanced"; 

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
