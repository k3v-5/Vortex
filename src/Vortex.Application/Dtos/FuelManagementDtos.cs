using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record CreateFuelStorageTankRequest(
        string TankCode,
        string TankName,
        int YardLocationId,
        string YardLocationName,
        string FuelType,
        decimal TotalCapacityLiters,
        decimal SafetyMinimumLiters,
        string ProbeTelemetryModel,
        string ProfecoCalibrationCertificateFolio,
        DateTime? ProfecoCalibrationExpiryDateUtc
    );

    public record UpdateTankTelemetryRequest(
        decimal CurrentVolumeLiters,
        decimal CurrentTemperatureCelsius,
        decimal WaterHeightMm
    );

    public record CreateYardTankRefillRequest(
        int TankId,
        int VendorId,
        string VendorName,
        string VendorRfc,
        string InvoiceFolio,
        string InvoiceUuid,
        string DeliveryPipaPlate,
        string DeliveryPipaEconomicNumber,
        string PipaDriverName,
        decimal GrossWeightKg,
        decimal TareWeightKg,
        decimal LitersInvoiced,
        decimal LitersBeforeRefill,
        decimal LitersAfterRefill,
        decimal UnitPriceNet,
        decimal Subtotal,
        decimal IepsAmount,
        decimal IvaAmount,
        decimal TotalAmount,
        string ObservationNotes
    );

    public record DispenseFuelTransactionRequest(
        int TankId,
        string DispenserHoseCode,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        string RfidCardNumber,
        decimal OdometerKm,
        decimal EcmOdometerKm,
        decimal LitersDispensed,
        decimal UnitCostPrice,
        decimal PreviousOdometerKm,
        string PhotoEvidenceUrl
    );

    public record CreateRouteFuelVoucherRequest(
        string TripAssignmentFolio,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        int ExternalStationId,
        string StationName,
        string StationBrandCode,
        string LocationDescription,
        decimal AuthorizedLiters,
        decimal MaxAuthorizedAmount,
        string FuelType,
        string CardFolio
    );

    public record ConfirmRouteFuelVoucherRequest(
        decimal ConfirmedLiters,
        decimal ConfirmedUnitPrice,
        decimal ConfirmedTotalAmount,
        string ConfirmedInvoiceFolio,
        string ConfirmedInvoiceUuid
    );

    public record RunFuelReconciliationRequest(
        int VendorId,
        string VendorName,
        DateTime PeriodStartDateUtc,
        DateTime PeriodEndDateUtc,
        decimal TotalInvoicedLiters,
        decimal TotalInvoicedAmount,
        string ResolutionNotes
    );

    public record FuelStorageTankDto(
        int Id,
        int CompanyId,
        string TankCode,
        string TankName,
        int YardLocationId,
        string YardLocationName,
        string FuelType,
        decimal TotalCapacityLiters,
        decimal CurrentVolumeLiters,
        decimal SafetyMinimumLiters,
        decimal UllageCapacityLiters,
        string ProbeTelemetryModel,
        decimal CurrentTemperatureCelsius,
        decimal WaterHeightMm,
        DateTime LastTelemetrySyncUtc,
        string ProfecoCalibrationCertificateFolio,
        DateTime? ProfecoCalibrationExpiryDateUtc,
        string Status
    );

    public record YardTankRefillDto(
        int Id,
        int CompanyId,
        string RefillFolio,
        int TankId,
        string TankCode,
        int VendorId,
        string VendorName,
        string VendorRfc,
        string InvoiceFolio,
        string InvoiceUuid,
        string DeliveryPipaPlate,
        string DeliveryPipaEconomicNumber,
        string PipaDriverName,
        decimal GrossWeightKg,
        decimal TareWeightKg,
        decimal NetWeightKg,
        decimal FuelDensityCalculated,
        decimal LitersInvoiced,
        decimal LitersBeforeRefill,
        decimal LitersAfterRefill,
        decimal LitersReceivedPhysical,
        decimal VolumeDiscrepancyLiters,
        decimal DiscrepancyPercentage,
        decimal UnitPriceNet,
        decimal Subtotal,
        decimal IepsAmount,
        decimal IvaAmount,
        decimal TotalAmount,
        string Status,
        string ObservationNotes,
        DateTime CreatedAtUtc
    );

    public record FuelDispenserTransactionDto(
        int Id,
        int CompanyId,
        string TransactionFolio,
        int TankId,
        string TankCode,
        string DispenserHoseCode,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        string RfidCardNumber,
        DateTime TransactionDateUtc,
        decimal OdometerKm,
        decimal EcmOdometerKm,
        decimal OdometerDiscrepancyKm,
        decimal LitersDispensed,
        decimal UnitCostPrice,
        decimal TotalCostAmount,
        decimal PreviousOdometerKm,
        decimal DistanceTraveledKm,
        decimal CalculatedEfficiencyKmpl,
        string EfficiencyStatus,
        string PhotoEvidenceUrl
    );

    public record RouteFuelVoucherDto(
        int Id,
        int CompanyId,
        string VoucherFolio,
        string TripAssignmentFolio,
        int UnitId,
        string EconomicNumber,
        int OperatorId,
        string OperatorName,
        int ExternalStationId,
        string StationName,
        string StationBrandCode,
        string LocationDescription,
        decimal AuthorizedLiters,
        decimal MaxAuthorizedAmount,
        string FuelType,
        string VoucherAuthCode,
        string CardFolio,
        string Status,
        decimal ConfirmedLiters,
        decimal ConfirmedUnitPrice,
        decimal ConfirmedTotalAmount,
        DateTime? ConfirmedAtUtc,
        string ConfirmedInvoiceFolio,
        string ConfirmedInvoiceUuid,
        DateTime CreatedAtUtc
    );

    public record FuelInvoiceReconciliationDto(
        int Id,
        int CompanyId,
        string ReconciliationFolio,
        int VendorId,
        string VendorName,
        DateTime PeriodStartDateUtc,
        DateTime PeriodEndDateUtc,
        int TotalVouchersCount,
        decimal TotalInvoicedLiters,
        decimal TotalVoucherLiters,
        decimal LitersDiscrepancy,
        decimal TotalInvoicedAmount,
        decimal TotalVoucherAmount,
        decimal AmountDiscrepancy,
        string ReconciliationStatus,
        string ResolutionNotes,
        DateTime CreatedAtUtc
    );

    public record FuelManagementSummaryDto(
        int ActiveTanksCount,
        decimal TotalStoredVolumeLiters,
        decimal TotalStorageCapacityLiters,
        int BlockedTanksCount,
        int RefillsThisMonthCount,
        decimal RefillVolumeLiters,
        int DispenserTransactionsCount,
        decimal AverageFleetEfficiencyKmpl,
        int PendingVouchersCount,
        decimal MonthlyFuelExpenseAmount
    );
}
