using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos
{
    public record CreateCarHaulerCarrierRequest(
        int CompanyId,
        string EconomicNumber,
        string PlateNumber,
        string SerialNumber,
        string CarrierModel,
        string Make,
        int ModelYear,
        int MaxCapacityUnits,
        int LowerDeckCapacity,
        int UpperDeckCapacity,
        decimal MaxOverallHeightMeters,
        decimal MaxTotalPayloadWeightTons,
        int NumberOfHydraulicRamps,
        bool HasOverCabDeck,
        bool HasNegativeDropBelly,
        string CurrentYardLocation
    );

    public record CreateVehicleVinMasterRequest(
        int CompanyId,
        string Vin,
        string OemManufacturer,
        string VehicleModel,
        int ModelYear,
        string ColorCode,
        string ColorDescription,
        string BodyType,
        decimal WeightKg,
        decimal HeightMeters,
        decimal LengthMeters,
        decimal WidthMeters,
        int? OriginYardId,
        string OriginYardName,
        int? DestinationDealershipId,
        string DestinationDealershipCode,
        string DestinationDealershipName,
        string DestinationAddress,
        string DestinationCity,
        string DestinationState,
        int? CustomerId,
        string CustomerName,
        decimal UnitTariffMxn
    );

    public record UpdateVinDealershipDestinationRequest(
        int VinMasterId,
        int DestinationDealershipId,
        string DestinationDealershipCode,
        string DestinationDealershipName,
        string DestinationAddress,
        string DestinationCity,
        string DestinationState,
        string Reason
    );

    public record BatchUpdateVinDealershipRequest(
        List<int> VinMasterIds,
        int DestinationDealershipId,
        string DestinationDealershipCode,
        string DestinationDealershipName,
        string DestinationAddress,
        string DestinationCity,
        string DestinationState,
        string Reason
    );

    public record CreateCarHaulerLoadingAssignmentRequest(
        int CompanyId,
        int CarrierId,
        int? TractorUnitId,
        string TractorEconomicNumber,
        int? Trailer1Id,
        string Trailer1Plate,
        int? DollyId,
        int? Trailer2Id,
        string Trailer2Plate,
        int PrimaryDriverId,
        string PrimaryDriverName,
        int? SecondaryDriverId,
        string? SecondaryDriverName,
        string PreManifestFolio,
        string TripFolio,
        string Comments
    );

    public record StowVinInCarrierRequest(
        int LoadingAssignmentId,
        int PositionNumber, 
        string DeckLevel, 
        int VehicleVinMasterId,
        decimal RampAngleDegrees,
        int TieDownStrapsCount,
        int WheelChocksCount,
        int LoadingSequenceOrder,
        int UnloadingSequenceOrder
    );

    public record UnstowVinFromCarrierRequest(
        int StowagePositionId,
        string Reason, 
        int? NewDestinationDealershipId
    );

    public record CreateAiagDamageClaimRequest(
        int CompanyId,
        int VehicleVinMasterId,
        string FullAiagCode, 
        string InspectionType, 
        string DamageOrigin,
        string DamageZone,
        int? StowagePositionNumber,
        string DamageHeadingDirection,
        bool ReceivedWithDamageAtOrigin,
        decimal RepairCostMxn,
        bool InHouseFloorRepair,
        bool DriverLiability,
        decimal DriverLiabilityAmountMxn,
        bool AgreedSettlement,
        string Observations,
        List<string> InitialPhotoUrls
    );

    public record ApproveDamageClaimQualityRequest(
        int ClaimId,
        string QualityAuditorName,
        bool Approved,
        string AuditorComments
    );

    public record AssessDriverDamageLiabilityRequest(
        int ClaimId,
        bool DriverLiabilityApproved,
        decimal FinalLiabilityAmountMxn,
        string SupervisorName,
        string Justification
    );

    public record AddDamageEvidencePhotoRequest(
        int ClaimId,
        string PhotoUrl,
        string PhotoAngle,
        string UploadedDevice,
        string Notes
    );

    public record CreateVinDeliveryPreManifestRequest(
        int CompanyId,
        int CarrierAssignmentId,
        int CustomerId,
        string CustomerName,
        int DealershipId,
        string DealershipName,
        int? RouteId,
        string RouteName,
        string OriginBaseCode,
        string DestinationBaseCode,
        DateTime ScheduledDepartureUtc,
        DateTime ScheduledArrivalUtc,
        decimal TotalDistanceKm,
        decimal RouteCostMxn,
        decimal DieselLitersAssigned
    );

    public record CompleteVinDeliveryRequest(
        int PreManifestId,
        string ReceivedByContactName,
        string DeliveryNotes,
        List<int> VinsWithReportedDamage
    );

    public class CreateCarHaulerCarrierValidator : AbstractValidator<CreateCarHaulerCarrierRequest>
    {
        public CreateCarHaulerCarrierValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de la madrina es obligatorio.");
            RuleFor(x => x.PlateNumber).NotEmpty().MaximumLength(50).WithMessage("La placa de la madrina es obligatoria.");
            RuleFor(x => x.MaxCapacityUnits).InclusiveBetween(4, 12).WithMessage("La capacidad de la madrina debe oscilar entre 4 y 12 vehículos.");
            RuleFor(x => x.MaxOverallHeightMeters).InclusiveBetween(3.50m, 4.50m).WithMessage("La altura máxima debe cumplir con las tolerancias de la NOM-012-SCT.");
            RuleFor(x => x.MaxTotalPayloadWeightTons).InclusiveBetween(10.0m, 35.0m).WithMessage("El peso vehicular máximo debe ser razonable.");
        }
    }

    public class CreateVehicleVinMasterValidator : AbstractValidator<CreateVehicleVinMasterRequest>
    {
        public CreateVehicleVinMasterValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.Vin)
                .NotEmpty()
                .Length(17)
                .Matches("^[A-HJ-NPR-Z0-9]{17}$")
                .WithMessage("El VIN debe ser un código alfanumérico ISO 3779 de exactamente 17 caracteres (sin letras I, O, Q).");
            RuleFor(x => x.OemManufacturer).NotEmpty().MaximumLength(100).WithMessage("La armadora (OEM) es obligatoria.");
            RuleFor(x => x.VehicleModel).NotEmpty().MaximumLength(100).WithMessage("El modelo del vehículo es obligatorio.");
            RuleFor(x => x.WeightKg).GreaterThan(0).WithMessage("El peso del vehículo debe ser mayor a 0 kg.");
            RuleFor(x => x.HeightMeters).InclusiveBetween(1.0m, 2.80m).WithMessage("La altura unitaria del vehículo debe oscilar entre 1.0m y 2.80m.");
            RuleFor(x => x.UnitTariffMxn).GreaterThanOrEqualTo(0).WithMessage("La tarifa de flete unitario debe ser válida.");
        }
    }

    public class UpdateVinDealershipDestinationValidator : AbstractValidator<UpdateVinDealershipDestinationRequest>
    {
        public UpdateVinDealershipDestinationValidator()
        {
            RuleFor(x => x.VinMasterId).GreaterThan(0).WithMessage("El ID del VIN es obligatorio.");
            RuleFor(x => x.DestinationDealershipId).GreaterThan(0).WithMessage("El concesionario destino es obligatorio.");
            RuleFor(x => x.DestinationDealershipName).NotEmpty().WithMessage("El nombre del concesionario es obligatorio.");
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo del cambio de distribuidor es obligatorio.");
        }
    }

    public class BatchUpdateVinDealershipValidator : AbstractValidator<BatchUpdateVinDealershipRequest>
    {
        public BatchUpdateVinDealershipValidator()
        {
            RuleFor(x => x.VinMasterIds).NotEmpty().WithMessage("Debe especificar al menos un VIN a reasignar.");
            RuleFor(x => x.DestinationDealershipId).GreaterThan(0).WithMessage("El concesionario destino es obligatorio.");
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo de la reasignación en lote es obligatorio.");
        }
    }

    public class CreateCarHaulerLoadingAssignmentValidator : AbstractValidator<CreateCarHaulerLoadingAssignmentRequest>
    {
        public CreateCarHaulerLoadingAssignmentValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.CarrierId).GreaterThan(0).WithMessage("La madrina asignada es obligatoria.");
            RuleFor(x => x.PrimaryDriverId).GreaterThan(0).WithMessage("El operador principal es obligatorio.");
            RuleFor(x => x.PrimaryDriverName).NotEmpty().WithMessage("El nombre del operador principal es obligatorio.");
        }
    }

    public class StowVinInCarrierValidator : AbstractValidator<StowVinInCarrierRequest>
    {
        public StowVinInCarrierValidator()
        {
            RuleFor(x => x.LoadingAssignmentId).GreaterThan(0).WithMessage("La asignación de madrina es obligatoria.");
            RuleFor(x => x.PositionNumber).InclusiveBetween(1, 10).WithMessage("La posición física de estiba en madrina debe ser entre 1 y 10.");
            RuleFor(x => x.DeckLevel).Must(d => d == "Upper" || d == "Lower").WithMessage("El nivel de piso debe ser 'Upper' o 'Lower'.");
            RuleFor(x => x.VehicleVinMasterId).GreaterThan(0).WithMessage("El VIN a estibar es obligatorio.");
            RuleFor(x => x.TieDownStrapsCount).InclusiveBetween(2, 6).WithMessage("Las correas de trinquete deben ser entre 2 y 6 por vehículo según AIAG.");
        }
    }

    public class UnstowVinFromCarrierValidator : AbstractValidator<UnstowVinFromCarrierRequest>
    {
        public UnstowVinFromCarrierValidator()
        {
            RuleFor(x => x.StowagePositionId).GreaterThan(0).WithMessage("El ID de la posición de estiba es obligatorio.");
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(200).WithMessage("El motivo de desligue / desestiba es obligatorio.");
        }
    }

    public class CreateAiagDamageClaimValidator : AbstractValidator<CreateAiagDamageClaimRequest>
    {
        public CreateAiagDamageClaimValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.VehicleVinMasterId).GreaterThan(0).WithMessage("El VIN afectado es obligatorio.");
            RuleFor(x => x.FullAiagCode)
                .NotEmpty()
                .Length(8)
                .Matches("^[0-9]{8}$")
                .WithMessage("El código universal AIAG debe contener exactamente 8 dígitos (PE + TD + SD + LD).");
            RuleFor(x => x.InspectionType).NotEmpty().WithMessage("El tipo de inspección es obligatorio.");
            RuleFor(x => x.RepairCostMxn).GreaterThanOrEqualTo(0).WithMessage("El costo de reparación debe ser mayor o igual a 0.");
        }
    }

    public class ApproveDamageClaimQualityValidator : AbstractValidator<ApproveDamageClaimQualityRequest>
    {
        public ApproveDamageClaimQualityValidator()
        {
            RuleFor(x => x.ClaimId).GreaterThan(0).WithMessage("El ID de la reclamación es obligatorio.");
            RuleFor(x => x.QualityAuditorName).NotEmpty().WithMessage("El nombre del auditor de calidad es obligatorio.");
        }
    }

    public class AssessDriverDamageLiabilityValidator : AbstractValidator<AssessDriverDamageLiabilityRequest>
    {
        public AssessDriverDamageLiabilityValidator()
        {
            RuleFor(x => x.ClaimId).GreaterThan(0).WithMessage("El ID de la reclamación es obligatorio.");
            RuleFor(x => x.SupervisorName).NotEmpty().WithMessage("El nombre del supervisor es obligatorio.");
            RuleFor(x => x.FinalLiabilityAmountMxn).GreaterThanOrEqualTo(0).WithMessage("El monto de cargo debe ser mayor o igual a 0.");
        }
    }

    public class CreateVinDeliveryPreManifestValidator : AbstractValidator<CreateVinDeliveryPreManifestRequest>
    {
        public CreateVinDeliveryPreManifestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
            RuleFor(x => x.CarrierAssignmentId).GreaterThan(0).WithMessage("La asignación de estiba es obligatoria.");
            RuleFor(x => x.DealershipId).GreaterThan(0).WithMessage("El concesionario receptor es obligatorio.");
            RuleFor(x => x.TotalDistanceKm).GreaterThan(0).WithMessage("La distancia total debe ser mayor a 0 km.");
        }
    }

    public class CompleteVinDeliveryValidator : AbstractValidator<CompleteVinDeliveryRequest>
    {
        public CompleteVinDeliveryValidator()
        {
            RuleFor(x => x.PreManifestId).GreaterThan(0).WithMessage("El ID de la pre-bitácora es obligatorio.");
            RuleFor(x => x.ReceivedByContactName).NotEmpty().MaximumLength(200).WithMessage("El nombre de quien recibe en concesionario es obligatorio.");
        }
    }
}
