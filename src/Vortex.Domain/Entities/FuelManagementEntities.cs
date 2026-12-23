using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities
{
        public class FuelStorageTank : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string TankCode { get; set; } = string.Empty; 
        public string TankName { get; set; } = string.Empty;
        public int YardLocationId { get; set; }
        public string YardLocationName { get; set; } = string.Empty; 

        public string FuelType { get; set; } = "DIESEL_AUTOMOTRIZ_UBA";

        public decimal TotalCapacityLiters { get; set; } 
        public decimal CurrentVolumeLiters { get; set; } 
        public decimal SafetyMinimumLiters { get; set; } 
        public decimal UllageCapacityLiters => Math.Max(0, TotalCapacityLiters - CurrentVolumeLiters);

        public string ProbeTelemetryModel { get; set; } = "VEEDER_ROOT_TLS450";
        public decimal CurrentTemperatureCelsius { get; set; } = 20.0m;
        public decimal WaterHeightMm { get; set; } = 0.0m; 
        public DateTime LastTelemetrySyncUtc { get; set; } = DateTime.UtcNow;

        public string ProfecoCalibrationCertificateFolio { get; set; } = string.Empty;
        public DateTime? ProfecoCalibrationExpiryDateUtc { get; set; }

        public string Status { get; set; } = "ACTIVO";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class YardTankRefill : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string RefillFolio { get; set; } = string.Empty; 
        public int TankId { get; set; }
        public string TankCode { get; set; } = string.Empty;

        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public string VendorRfc { get; set; } = string.Empty;
        public string InvoiceFolio { get; set; } = string.Empty;
        public string InvoiceUuid { get; set; } = string.Empty; 

        public string DeliveryPipaPlate { get; set; } = string.Empty;
        public string DeliveryPipaEconomicNumber { get; set; } = string.Empty;
        public string PipaDriverName { get; set; } = string.Empty;

        public decimal GrossWeightKg { get; set; }
        public decimal TareWeightKg { get; set; }
        public decimal NetWeightKg => Math.Max(0, GrossWeightKg - TareWeightKg);
        public decimal FuelDensityCalculated { get; set; } = 0.845m; 

        public decimal LitersInvoiced { get; set; } 
        public decimal LitersBeforeRefill { get; set; } 
        public decimal LitersAfterRefill { get; set; } 
        public decimal LitersReceivedPhysical => Math.Max(0, LitersAfterRefill - LitersBeforeRefill);
        public decimal VolumeDiscrepancyLiters => LitersReceivedPhysical - LitersInvoiced;
        public decimal DiscrepancyPercentage => LitersInvoiced > 0 ? (VolumeDiscrepancyLiters / LitersInvoiced) * 100m : 0.0m;

        public decimal UnitPriceNet { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IepsAmount { get; set; }
        public decimal IvaAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "CONFIRMADO_INVENTARIO";

        public string ObservationNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class FuelDispenserTransaction : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string TransactionFolio { get; set; } = string.Empty; 
        public int TankId { get; set; }
        public string TankCode { get; set; } = string.Empty;
        public string DispenserHoseCode { get; set; } = "BOMBA-01-MANG-A";

        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;
        public string RfidCardNumber { get; set; } = string.Empty; 

        public DateTime TransactionDateUtc { get; set; } = DateTime.UtcNow;

        public decimal OdometerKm { get; set; }
        public decimal EcmOdometerKm { get; set; } 
        public decimal OdometerDiscrepancyKm => Math.Abs(OdometerKm - EcmOdometerKm);

        public decimal LitersDispensed { get; set; }
        public decimal UnitCostPrice { get; set; }
        public decimal TotalCostAmount => LitersDispensed * UnitCostPrice;

        public decimal PreviousOdometerKm { get; set; }
        public decimal DistanceTraveledKm => Math.Max(0, OdometerKm - PreviousOdometerKm);
        public decimal CalculatedEfficiencyKmpl => LitersDispensed > 0 && DistanceTraveledKm > 0 ? DistanceTraveledKm / LitersDispensed : 0.0m;

        public string EfficiencyStatus { get; set; } = "NORMAL";

        public string PhotoEvidenceUrl { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class RouteFuelVoucher : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string VoucherFolio { get; set; } = string.Empty; 
        public string TripAssignmentFolio { get; set; } = string.Empty; 

        public int UnitId { get; set; }
        public string EconomicNumber { get; set; } = string.Empty;
        public int OperatorId { get; set; }
        public string OperatorName { get; set; } = string.Empty;

        public int ExternalStationId { get; set; }
        public string StationName { get; set; } = string.Empty;
        public string StationBrandCode { get; set; } = "OXXO_GAS"; 
        public string LocationDescription { get; set; } = string.Empty; 

        public decimal AuthorizedLiters { get; set; }
        public decimal MaxAuthorizedAmount { get; set; }
        public string FuelType { get; set; } = "DIESEL_UBA"; 

        public string VoucherAuthCode { get; set; } = string.Empty; 
        public string CardFolio { get; set; } = string.Empty; 

        public string Status { get; set; } = "EMITIDO";

        public decimal ConfirmedLiters { get; set; }
        public decimal ConfirmedUnitPrice { get; set; }
        public decimal ConfirmedTotalAmount { get; set; }
        public DateTime? ConfirmedAtUtc { get; set; }
        public string ConfirmedInvoiceFolio { get; set; } = string.Empty;
        public string ConfirmedInvoiceUuid { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class FuelInvoiceReconciliationRecord : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public new int Id
        {
            get => base.Id;
            set => base.Id = value;
        }

        public int CompanyId { get; set; }
        public string ReconciliationFolio { get; set; } = string.Empty; 
        public int VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;

        public DateTime PeriodStartDateUtc { get; set; }
        public DateTime PeriodEndDateUtc { get; set; }

        public int TotalVouchersCount { get; set; }
        public decimal TotalInvoicedLiters { get; set; }
        public decimal TotalVoucherLiters { get; set; }
        public decimal LitersDiscrepancy => TotalVoucherLiters - TotalInvoicedLiters;

        public decimal TotalInvoicedAmount { get; set; }
        public decimal TotalVoucherAmount { get; set; }
        public decimal AmountDiscrepancy => TotalVoucherAmount - TotalInvoicedAmount;

        public string ReconciliationStatus { get; set; } = "CONCILIADO_EXACTO";

        public string ResolutionNotes { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

    public class YardTankRefillFiscalLink : Entity<int>, IAuditableEntity, ISoftDeletable
    {
        public int CompanyId { get; set; }
        public int YardTankRefillId { get; set; }
        public DateTime LoadTimestampUtc { get; set; } = DateTime.UtcNow;
        public int? VendorInvoiceId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? CreditNoteId { get; set; }
        public bool SentToAccountsPayable { get; set; }
        public DateTime? SentToAccountsPayableAtUtc { get; set; }
        public string? SentToAccountsPayableBy { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
