using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities
{
        public class TrailerBrakeOrder
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string Folio { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string TrailerType { get; set; } = "CajaSeca";
        public string Subtype { get; set; } = "Semirremolque";
        public string MaintenanceType { get; set; } = "Preventivo";
        public string Priority { get; set; } = "MEDIA";
        public string WorkshopName { get; set; } = string.Empty;
        public string MechanicName { get; set; } = string.Empty;
        public decimal OdometerKm { get; set; }
        public string Status { get; set; } = "PROGRAMADA";
        public decimal TotalCost { get; set; }
        public DateTime ScheduledDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedDate { get; set; }
        public string? Observations { get; set; }

        public List<AirBrakeInspection> AirBrakeInspections { get; set; } = new();
        public List<SuspensionCalibration> SuspensionCalibrations { get; set; } = new();

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class AirBrakeInspection
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string Folio { get; set; } = string.Empty;
        public long? TrailerBrakeOrderId { get; set; }
        public TrailerBrakeOrder? TrailerBrakeOrder { get; set; }

        public string TrailerNumber { get; set; } = string.Empty;
        public DateTime InspectionDate { get; set; } = DateTime.UtcNow;
        public string InspectorName { get; set; } = string.Empty;
        public string BrakeChamberType { get; set; } = "Tipo 30/30 Vastago Estandar";

        public decimal StrokeMeasurementMmAxle1 { get; set; }
        public decimal StrokeMeasurementMmAxle2 { get; set; }
        public decimal? StrokeMeasurementMmAxle3 { get; set; }
        public decimal LiningThicknessMmAxle1 { get; set; }
        public decimal LiningThicknessMmAxle2 { get; set; }
        public decimal DrumDiameterMmAxle1 { get; set; }
        public decimal DrumDiameterMmAxle2 { get; set; }
        public decimal AirPressureLeakPsiPerMin { get; set; }

        public bool Nom068Compliant { get; set; }
        public string Verdict { get; set; } = "APROBADO";
        public string? Recommendations { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class PneumaticValveConfig
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string ValveCode { get; set; } = string.Empty;
        public string ValveType { get; set; } = "ValvulaRelay";
        public string Manufacturer { get; set; } = "Bendix";
        public string PartNumber { get; set; } = string.Empty;
        public decimal OperatingPressurePsi { get; set; } = 120.0m;
        public decimal RelayCrackPressurePsi { get; set; } = 4.5m;
        public string? AbsBlinkCode { get; set; }
        public string Status { get; set; } = "OPERATIVA";
        public DateTime? LastServiceDate { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class SuspensionCalibration
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string Folio { get; set; } = string.Empty;
        public long? TrailerBrakeOrderId { get; set; }
        public TrailerBrakeOrder? TrailerBrakeOrder { get; set; }

        public string TrailerNumber { get; set; } = string.Empty;
        public string SuspensionType { get; set; } = "NeumaticaHendrickson";
        public decimal RideHeightTargetMm { get; set; } = 381.0m;
        public decimal RideHeightActualMm { get; set; } = 381.0m;
        public string AirBagCondition { get; set; } = "BUENA";
        public string ShockAbsorberStatus { get; set; } = "OPERATIVO";
        public decimal AxleAlignmentDeviationDegrees { get; set; }
        public string CalibratedBy { get; set; } = string.Empty;
        public DateTime CalibrationDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "CALIBRADA";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class TrailerNom068Certification
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string CertificateFolio { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string TrailerVin { get; set; } = string.Empty;
        public string Plates { get; set; } = string.Empty;
        public DateTime InspectionDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpirationDate { get; set; } = DateTime.UtcNow.AddMonths(6);
        public string AuthorizedInspectionUnit { get; set; } = "UVV-024-SCT";
        public string TechnicianLicense { get; set; } = string.Empty;
        public string StickerNumber { get; set; } = string.Empty;

        public decimal BrakesScore { get; set; } = 95.0m;
        public decimal SuspensionScore { get; set; } = 95.0m;
        public decimal TiresScore { get; set; } = 90.0m;
        public decimal LightsAndElectricalScore { get; set; } = 100.0m;

        public bool IsApproved { get; set; } = true;
        public string? CertificatePdfPath { get; set; }
        public string? Observations { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }

        public class TrailerBrakeAuditLog
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public long EntityId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string TrailerNumber { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string Details { get; set; } = string.Empty;
        public string IntegrityDigest { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "SYSTEM";
        public DateTime? UpdatedAtUtc { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }
        public string? DeletedBy { get; set; }
    }
}
