using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos
{
    public record TrailerBrakeOrderDto(
        long Id,
        long CompanyId,
        string Folio,
        string TrailerNumber,
        string TrailerType,
        string Subtype,
        string MaintenanceType,
        string Priority,
        string WorkshopName,
        string MechanicName,
        decimal OdometerKm,
        string Status,
        decimal TotalCost,
        DateTime ScheduledDate,
        DateTime? CompletedDate,
        string? Observations
    );

    public record AirBrakeInspectionDto(
        long Id,
        long CompanyId,
        string Folio,
        long? TrailerBrakeOrderId,
        string TrailerNumber,
        DateTime InspectionDate,
        string InspectorName,
        string BrakeChamberType,
        decimal StrokeMeasurementMmAxle1,
        decimal StrokeMeasurementMmAxle2,
        decimal? StrokeMeasurementMmAxle3,
        decimal LiningThicknessMmAxle1,
        decimal LiningThicknessMmAxle2,
        decimal DrumDiameterMmAxle1,
        decimal DrumDiameterMmAxle2,
        decimal AirPressureLeakPsiPerMin,
        bool Nom068Compliant,
        string Verdict,
        string? Recommendations
    );

    public record PneumaticValveConfigDto(
        long Id,
        long CompanyId,
        string ValveCode,
        string ValveType,
        string Manufacturer,
        string PartNumber,
        decimal OperatingPressurePsi,
        decimal RelayCrackPressurePsi,
        string? AbsBlinkCode,
        string Status,
        DateTime? LastServiceDate,
        string? Notes
    );

    public record SuspensionCalibrationDto(
        long Id,
        long CompanyId,
        string Folio,
        long? TrailerBrakeOrderId,
        string TrailerNumber,
        string SuspensionType,
        decimal RideHeightTargetMm,
        decimal RideHeightActualMm,
        string AirBagCondition,
        string ShockAbsorberStatus,
        decimal AxleAlignmentDeviationDegrees,
        string CalibratedBy,
        DateTime CalibrationDate,
        string Status
    );

    public record TrailerNom068CertificationDto(
        long Id,
        long CompanyId,
        string CertificateFolio,
        string TrailerNumber,
        string TrailerVin,
        string Plates,
        DateTime InspectionDate,
        DateTime ExpirationDate,
        string AuthorizedInspectionUnit,
        string TechnicianLicense,
        string StickerNumber,
        decimal BrakesScore,
        decimal SuspensionScore,
        decimal TiresScore,
        decimal LightsAndElectricalScore,
        bool IsApproved,
        string? CertificatePdfPath,
        string? Observations
    );

    public record TrailerBrakeAuditLogDto(
        long Id,
        long CompanyId,
        string EntityName,
        long EntityId,
        string Action,
        string TrailerNumber,
        string PerformedBy,
        DateTime TimestampUtc,
        string Details,
        string IntegrityDigest
    );

    public record TrailerAirBrakeKpisSummaryDto(
        int TotalActiveTrailers,
        int OrdersInProgress,
        int BrakeInspectionsMonth,
        decimal Nom068CompliantPercentage,
        int CriticalAirLeaksDetected,
        int SuspensionsRequiringCalibration
    );

    public record CreateTrailerBrakeOrderRequest(
        long CompanyId,
        string TrailerNumber,
        string TrailerType,
        string Subtype,
        string MaintenanceType,
        string Priority,
        string WorkshopName,
        string MechanicName,
        decimal OdometerKm,
        DateTime ScheduledDate,
        string? Observations
    );

    public record CreateAirBrakeInspectionRequest(
        long CompanyId,
        long? TrailerBrakeOrderId,
        string TrailerNumber,
        string InspectorName,
        string BrakeChamberType,
        decimal StrokeMeasurementMmAxle1,
        decimal StrokeMeasurementMmAxle2,
        decimal? StrokeMeasurementMmAxle3,
        decimal LiningThicknessMmAxle1,
        decimal LiningThicknessMmAxle2,
        decimal DrumDiameterMmAxle1,
        decimal DrumDiameterMmAxle2,
        decimal AirPressureLeakPsiPerMin,
        string? Recommendations
    );

    public record CreateSuspensionCalibrationRequest(
        long CompanyId,
        long? TrailerBrakeOrderId,
        string TrailerNumber,
        string SuspensionType,
        decimal RideHeightTargetMm,
        decimal RideHeightActualMm,
        string AirBagCondition,
        string ShockAbsorberStatus,
        decimal AxleAlignmentDeviationDegrees,
        string CalibratedBy
    );

    public record CreatePneumaticValveConfigRequest(
        long CompanyId,
        string ValveCode,
        string ValveType,
        string Manufacturer,
        string PartNumber,
        decimal OperatingPressurePsi,
        decimal RelayCrackPressurePsi,
        string? AbsBlinkCode,
        string? Notes
    );

    public record CreateNom068CertificationRequest(
        long CompanyId,
        string TrailerNumber,
        string TrailerVin,
        string Plates,
        string AuthorizedInspectionUnit,
        string TechnicianLicense,
        string StickerNumber,
        decimal BrakesScore,
        decimal SuspensionScore,
        decimal TiresScore,
        decimal LightsAndElectricalScore,
        string? Observations
    );

    public class CreateTrailerBrakeOrderRequestValidator : AbstractValidator<CreateTrailerBrakeOrderRequest>
    {
        public CreateTrailerBrakeOrderRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(50).WithMessage("El número de remolque es obligatorio.");
            RuleFor(x => x.TrailerType).NotEmpty().WithMessage("El tipo de remolque es obligatorio.");
            RuleFor(x => x.MaintenanceType).NotEmpty().WithMessage("El tipo de mantenimiento es obligatorio.");
            RuleFor(x => x.WorkshopName).NotEmpty().WithMessage("El taller es obligatorio.");
        }
    }

    public class CreateAirBrakeInspectionRequestValidator : AbstractValidator<CreateAirBrakeInspectionRequest>
    {
        public CreateAirBrakeInspectionRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.TrailerNumber).NotEmpty().WithMessage("El número de remolque es obligatorio.");
            RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El nombre del inspector es obligatorio.");
            RuleFor(x => x.StrokeMeasurementMmAxle1).GreaterThan(0).WithMessage("La carrera del vástago eje 1 debe ser mayor a cero.");
            RuleFor(x => x.StrokeMeasurementMmAxle2).GreaterThan(0).WithMessage("La carrera del vástago eje 2 debe ser mayor a cero.");
            RuleFor(x => x.LiningThicknessMmAxle1).GreaterThan(0).WithMessage("El espesor de balata eje 1 debe ser mayor a cero.");
            RuleFor(x => x.LiningThicknessMmAxle2).GreaterThan(0).WithMessage("El espesor de balata eje 2 debe ser mayor a cero.");
        }
    }

    public class CreateSuspensionCalibrationRequestValidator : AbstractValidator<CreateSuspensionCalibrationRequest>
    {
        public CreateSuspensionCalibrationRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.TrailerNumber).NotEmpty().WithMessage("El número de remolque es obligatorio.");
            RuleFor(x => x.RideHeightTargetMm).GreaterThan(0).WithMessage("La altura objetivo de suspensión debe ser mayor a cero.");
            RuleFor(x => x.RideHeightActualMm).GreaterThan(0).WithMessage("La altura real de suspensión debe ser mayor a cero.");
            RuleFor(x => x.CalibratedBy).NotEmpty().WithMessage("El técnico calibrador es obligatorio.");
        }
    }

    public class CreatePneumaticValveConfigRequestValidator : AbstractValidator<CreatePneumaticValveConfigRequest>
    {
        public CreatePneumaticValveConfigRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.ValveCode).NotEmpty().WithMessage("El código de válvula es obligatorio.");
            RuleFor(x => x.ValveType).NotEmpty().WithMessage("El tipo de válvula es obligatorio.");
            RuleFor(x => x.OperatingPressurePsi).GreaterThan(0).WithMessage("La presión operativa debe ser mayor a cero.");
        }
    }

    public class CreateNom068CertificationRequestValidator : AbstractValidator<CreateNom068CertificationRequest>
    {
        public CreateNom068CertificationRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.TrailerNumber).NotEmpty().WithMessage("El número de remolque es obligatorio.");
            RuleFor(x => x.TrailerVin).NotEmpty().WithMessage("El VIN del remolque es obligatorio.");
            RuleFor(x => x.Plates).NotEmpty().WithMessage("Las placas son obligatorias.");
            RuleFor(x => x.StickerNumber).NotEmpty().WithMessage("El número de calcomanía Físico-Mecánica es obligatorio.");
        }
    }
}
