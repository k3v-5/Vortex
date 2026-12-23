using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record BulkFuelStorageTankDto(
        int Id,
        int CompanyId,
        string TankCode,
        string TankName,
        string YardLocation,
        string FuelType,
        decimal NominalCapacityLiters,
        decimal SafeOperationalCapacityLiters,
        decimal CurrentVolumeLiters,
        decimal CurrentVolumeCompensated15CLiters,
        decimal CurrentWaterLevelMm,
        decimal CurrentTemperatureCelsius,
        decimal CriticalLowLevelThresholdLiters,
        decimal HighLevelAlarmThresholdLiters,
        bool HasVeederRootTelemetryProbe,
        string TelemetryProbeModel,
        string TelemetryProbeSerialNumber,
        DateTime? LastAforoCalibrationDateUtc,
        string AforoCertificateFolio,
        string Status,
        DateTime CreatedAtUtc
    );

    public record CreateBulkFuelStorageTankRequest(
        string TankCode,
        string TankName,
        string YardLocation,
        string FuelType,
        decimal NominalCapacityLiters,
        decimal SafeOperationalCapacityLiters,
        decimal CurrentVolumeLiters,
        decimal CurrentWaterLevelMm,
        decimal CurrentTemperatureCelsius,
        decimal CriticalLowLevelThresholdLiters,
        decimal HighLevelAlarmThresholdLiters,
        bool HasVeederRootTelemetryProbe,
        string TelemetryProbeModel,
        string TelemetryProbeSerialNumber,
        string AforoCertificateFolio
    );

    public record BulkFuelReceptionDto(
        int Id,
        int CompanyId,
        string ReceptionFolio,
        int StorageTankId,
        string TankCode,
        int VendorId,
        string VendorName,
        string VendorRfc,
        string RemisionFolio,
        string SupplierInvoiceUuid,
        decimal InvoicedLiters,
        decimal InvoicedUnitPriceMxn,
        decimal TotalInvoicedAmountMxn,
        string CarrierTruckPlates,
        string PipaEconomicNumber,
        string PipaDriverName,
        decimal GrossWeightKg,
        decimal TareWeightKg,
        decimal NetWeightKg,
        decimal CalculatedDensityKgPerLiter,
        decimal ProbeVolumeBeforeDischargeLiters,
        decimal ProbeVolumeAfterDischargeLiters,
        decimal PhysicalLitersReceived,
        decimal DischargeTemperatureCelsius,
        decimal VolumeCorrectionFactorVcf,
        decimal CompensatedLiters15C,
        decimal VolumeDiscrepancyLiters,
        decimal DiscrepancyPercentage,
        bool WaterContaminationTestPassed,
        decimal MeasuredWaterMm,
        bool QualityInspectionPassed,
        string DigitalSealSha256,
        string Status,
        DateTime CreatedAtUtc
    );

    public record CreateBulkFuelReceptionRequest(
        int StorageTankId,
        int VendorId,
        string VendorName,
        string VendorRfc,
        string RemisionFolio,
        string SupplierInvoiceUuid,
        decimal InvoicedLiters,
        decimal InvoicedUnitPriceMxn,
        string CarrierTruckPlates,
        string PipaEconomicNumber,
        string PipaDriverName,
        decimal GrossWeightKg,
        decimal TareWeightKg,
        decimal ProbeVolumeBeforeDischargeLiters,
        decimal ProbeVolumeAfterDischargeLiters,
        decimal DischargeTemperatureCelsius,
        decimal MeasuredWaterMm
    );

    public record FuelDispensaryPumpDto(
        int Id,
        int CompanyId,
        int StorageTankId,
        string TankCode,
        string DispensaryCode,
        string DispensaryName,
        string BrandModel,
        string PumpSerialNumber,
        decimal CurrentMechanicalTotalizerLiters,
        decimal CurrentElectronicTotalizerLiters,
        decimal FlowRateLitersPerMinute,
        DateTime? LastProverCalibrationDateUtc,
        string CalibrationCertificateFolio,
        decimal VolumetricErrorPercentage,
        string CalibrationLeadSealFolio,
        bool IsNom005Certified,
        bool IsActive
    );

    public record CreateFuelDispensaryPumpRequest(
        int StorageTankId,
        string DispensaryCode,
        string DispensaryName,
        string BrandModel,
        string PumpSerialNumber,
        decimal InitialMechanicalTotalizerLiters,
        decimal InitialElectronicTotalizerLiters,
        decimal FlowRateLitersPerMinute,
        string CalibrationCertificateFolio,
        decimal VolumetricErrorPercentage,
        string CalibrationLeadSealFolio
    );

    public record CalibrateDispensaryPumpRequest(
        int DispensaryPumpId,
        decimal MechanicalTotalizerReading,
        decimal ElectronicTotalizerReading,
        decimal ProverMeasuredErrorPercentage,
        string CalibrationCertificateFolio,
        string NewLeadSealFolio,
        string VerifierTechnicianName
    );

    public record YardFuelDispensationDto(
        int Id,
        int CompanyId,
        string DispensationFolio,
        int StorageTankId,
        string TankCode,
        int DispensaryPumpId,
        string DispensaryCode,
        int TractorId,
        string TractorCode,
        string TractorLicensePlate,
        int OperatorId,
        string OperatorName,
        string RfidTagOrVoucherCode,
        string WorkOrderOrTripFolio,
        DateTime DispensationDateUtc,
        decimal StartTotalizerLiters,
        decimal EndTotalizerLiters,
        decimal LitersDispensed,
        decimal OdometerKm,
        decimal EngineHours,
        decimal UnitCostMxn,
        decimal TotalCostMxn,
        decimal FuelTemperatureCelsius,
        string DigitalSignatureSha256,
        string Status
    );

    public record CreateYardFuelDispensationRequest(
        int StorageTankId,
        int DispensaryPumpId,
        int TractorId,
        string TractorCode,
        string TractorLicensePlate,
        int OperatorId,
        string OperatorName,
        string RfidTagOrVoucherCode,
        string WorkOrderOrTripFolio,
        decimal LitersToDispense,
        decimal OdometerKm,
        decimal EngineHours
    );

    public record BulkFuelTransferDto(
        int Id,
        int CompanyId,
        string TransferFolio,
        int SourceTankId,
        string SourceTankCode,
        string SourceYardLocation,
        int TargetTankId,
        string TargetTankCode,
        string TargetYardLocation,
        DateTime TransferDateUtc,
        decimal TransferredLitersSent,
        decimal TransferredLitersReceived,
        decimal SourceTemperatureCelsius,
        decimal TargetTemperatureCelsius,
        decimal InTransitLossLiters,
        decimal LossPercentage,
        decimal UnitCostMxn,
        decimal TotalTransferAmountMxn,
        string TransportVehiclePlate,
        string DriverName,
        string AuthorizedBy,
        string ConfirmedBy,
        string RejectionReason,
        string DigitalSealSha256,
        string Status
    );

    public record CreateBulkFuelTransferRequest(
        int SourceTankId,
        int TargetTankId,
        decimal TransferredLitersSent,
        decimal SourceTemperatureCelsius,
        string TransportVehiclePlate,
        string DriverName,
        string AuthorizedBy
    );

    public record ConfirmBulkFuelTransferRequest(
        int TransferId,
        decimal TransferredLitersReceived,
        decimal TargetTemperatureCelsius,
        string ConfirmedBy,
        string Notes
    );

    public record RejectBulkFuelTransferRequest(
        int TransferId,
        string RejectionReason,
        string RejectedBy
    );

    public record VeederRootAnnex30ReconciliationDto(
        int Id,
        int CompanyId,
        string ReconciliationFolio,
        int StorageTankId,
        string TankCode,
        DateTime ReconciliationDate,
        decimal OpeningInventoryLiters,
        decimal TotalReceptionsPurchasedLiters,
        decimal TotalDispensedLiters,
        decimal TotalTransfersInLiters,
        decimal TotalTransfersOutLiters,
        decimal TheoreticalClosingInventoryLiters,
        decimal PhysicalVeederRootClosingLiters,
        decimal VolumeVarianceLiters,
        decimal VariancePercentage,
        decimal AverageTemperatureCelsius,
        decimal CompensatedClosingInventory15CLiters,
        bool IsWithinSatTolerance,
        string SatAnnex30JsonHash,
        string DigitalSignatureSha256,
        string AuditorComments,
        string Status
    );

    public record ExecuteAnnex30ReconciliationRequest(
        int StorageTankId,
        DateTime ReconciliationDate,
        decimal PhysicalVeederRootClosingLiters,
        decimal AverageTemperatureCelsius,
        string AuditorComments
    );

    public record BulkFuelStorageKpisDto(
        int TotalTanksCount,
        decimal TotalStorageCapacityLiters,
        decimal TotalCurrentVolumeLiters,
        decimal StorageOccupancyPercentage,
        int ActivePumpsCount,
        decimal TotalDispensedMonthLiters,
        decimal TotalReceivedMonthLiters,
        int CriticalLowLevelTanksCount,
        int Annex30DiscrepancyAlarmsCount,
        decimal AverageInventoryVariancePercentage
    );

    public record BulkFuelFilterDto(
        string? YardLocation = null,
        string? FuelType = null,
        string? Status = null,
        DateTime? DateFrom = null,
        DateTime? DateTo = null,
        int PageIndex = 1,
        int PageSize = 25
    );
}
