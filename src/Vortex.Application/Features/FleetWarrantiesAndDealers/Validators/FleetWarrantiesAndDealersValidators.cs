using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.FleetWarrantiesAndDealers.Validators;

public class CreateWarrantyPolicyRequestValidator : AbstractValidator<CreateWarrantyPolicyRequest>
{
    public CreateWarrantyPolicyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.PolicyFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de la póliza de garantía es obligatorio (máx 50 caracteres).");
        RuleFor(x => x.OemManufacturer).NotEmpty().MaximumLength(50).WithMessage("El fabricante OEM es obligatorio.");
        RuleFor(x => x.EquipmentType).NotEmpty().MaximumLength(50).WithMessage("El tipo de equipo cubierto es obligatorio.");
        RuleFor(x => x.CoverageName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la cobertura es obligatorio.");
        RuleFor(x => x.LaborCoveragePercent).InclusiveBetween(0m, 1.0m).WithMessage("El porcentaje de cobertura de mano de obra debe estar entre 0.0 y 1.0.");
        RuleFor(x => x.PartsCoveragePercent).InclusiveBetween(0m, 1.0m).WithMessage("El porcentaje de cobertura de refacciones debe estar entre 0.0 y 1.0.");
        RuleFor(x => x.ExpirationDateUtc).GreaterThan(x => x.StartDateUtc).WithMessage("La fecha de vencimiento de la póliza debe ser posterior a la fecha de inicio.");
    }
}

public class CreateWarrantyClaimRequestValidator : AbstractValidator<CreateWarrantyClaimRequest>
{
    public CreateWarrantyClaimRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.ClaimFolio).NotEmpty().MaximumLength(50).WithMessage("El folio del reclamo de garantía es obligatorio.");
        RuleFor(x => x.PolicyId).GreaterThan(0).WithMessage("Debe asociarse una póliza de garantía válida.");
        RuleFor(x => x.VehicleVin)
            .NotEmpty()
            .Length(17)
            .WithMessage("El número de serie vehicular (VIN) debe contener exactamente 17 caracteres alfanuméricos conforme a la norma ISO 3779.");
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.TechnicalDiagnosis).NotEmpty().MaximumLength(1000).WithMessage("El diagnóstico técnico detallado de la falla es obligatorio.");
        RuleFor(x => x.ClaimedPartsAmountMxn).GreaterThanOrEqualTo(0m).WithMessage("El monto reclamado de refacciones no puede ser negativo.");
        RuleFor(x => x.ClaimedLaborAmountMxn).GreaterThanOrEqualTo(0m).WithMessage("El monto reclamado de mano de obra no puede ser negativo.");
    }
}

public class CreateDealerAgencyRequestValidator : AbstractValidator<CreateDealerAgencyRequest>
{
    public CreateDealerAgencyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.DealerCode).NotEmpty().MaximumLength(30).WithMessage("El código del distribuidor/concesionario es obligatorio.");
        RuleFor(x => x.LegalBusinessName).NotEmpty().MaximumLength(200).WithMessage("La razón social del concesionario es obligatoria.");
        RuleFor(x => x.TradeName).NotEmpty().MaximumLength(150).WithMessage("El nombre comercial es obligatorio.");
        RuleFor(x => x.BrandOem).NotEmpty().MaximumLength(50).WithMessage("La marca o fabricante OEM que representa es obligatoria.");
        RuleFor(x => x.StateProvince).NotEmpty().MaximumLength(50).WithMessage("El estado o provincia es obligatorio.");
        RuleFor(x => x.City).NotEmpty().MaximumLength(100).WithMessage("La ciudad es obligatoria.");
        RuleFor(x => x.FullAddress).NotEmpty().MaximumLength(300).WithMessage("La dirección completa es obligatoria.");
        RuleFor(x => x.CreditDays).GreaterThanOrEqualTo(0).WithMessage("Los días de crédito no pueden ser negativos.");
        RuleFor(x => x.CreditLimitMxn).GreaterThanOrEqualTo(0m).WithMessage("El límite de crédito no puede ser negativo.");
    }
}

public class CreateServiceAgreementRequestValidator : AbstractValidator<CreateServiceAgreementRequest>
{
    public CreateServiceAgreementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.AgreementFolio).NotEmpty().MaximumLength(50).WithMessage("El folio del acuerdo de servicio es obligatorio.");
        RuleFor(x => x.DealerAgencyId).GreaterThan(0).WithMessage("Debe asociarse un concesionario/distribuidor válido.");
        RuleFor(x => x.BrandOem).NotEmpty().MaximumLength(50).WithMessage("La marca OEM del acuerdo es obligatoria.");
        RuleFor(x => x.AgreedLaborHourlyRateMxn).GreaterThanOrEqualTo(0m).WithMessage("La tarifa de mano de obra por hora pactada no puede ser negativa.");
        RuleFor(x => x.OriginalPartsDiscountPercent).InclusiveBetween(0m, 1.0m).WithMessage("El porcentaje de descuento en refacciones debe estar entre 0.0 y 1.0.");
        RuleFor(x => x.RoadsideAssistanceSlaHours).GreaterThan(0).WithMessage("El SLA de auxilio vial debe ser mayor a 0 horas.");
        RuleFor(x => x.EffectiveEndDateUtc).GreaterThan(x => x.EffectiveStartDateUtc).WithMessage("La fecha de vigencia final debe ser posterior al inicio.");
    }
}

public class CreateRecoveredPartRequestValidator : AbstractValidator<CreateRecoveredPartRequest>
{
    public CreateRecoveredPartRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.RecoveryFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de recuperación es obligatorio.");
        RuleFor(x => x.SourceUnitNumber).NotEmpty().MaximumLength(50).WithMessage("La unidad económica de origen es obligatoria.");
        RuleFor(x => x.PartNumber).NotEmpty().MaximumLength(50).WithMessage("El número de parte es obligatorio.");
        RuleFor(x => x.PartDescription).NotEmpty().MaximumLength(200).WithMessage("La descripción de la refacción es obligatoria.");
        RuleFor(x => x.ComponentCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría del componente es obligatoria.");
        RuleFor(x => x.RecoveryCostMxn).GreaterThanOrEqualTo(0m).WithMessage("El costo de recuperación no puede ser negativo.");
        RuleFor(x => x.EstimatedRefurbishedValueMxn).GreaterThanOrEqualTo(0m).WithMessage("El valor estimado no puede ser negativo.");
    }
}

public class CreateVinAssignmentRequestValidator : AbstractValidator<CreateVinAssignmentRequest>
{
    public CreateVinAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.VehicleVin)
            .NotEmpty()
            .Length(17)
            .WithMessage("El VIN del vehículo debe tener exactamente 17 caracteres alfanuméricos conforme a la norma ISO 3779.");
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.UnitType).NotEmpty().MaximumLength(30).WithMessage("El tipo de unidad es obligatorio.");
        RuleFor(x => x.BrandModel).NotEmpty().MaximumLength(100).WithMessage("La marca y modelo son obligatorios.");
        RuleFor(x => x.WarrantyEndDateUtc).GreaterThan(x => x.WarrantyStartDateUtc).WithMessage("La fecha de fin de garantía debe ser posterior al inicio.");
    }
}

public class SettleWarrantyClaimRequestValidator : AbstractValidator<SettleWarrantyClaimRequest>
{
    public SettleWarrantyClaimRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador del reclamo debe ser mayor a 0.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.ApprovedAmountMxn).GreaterThanOrEqualTo(0m).WithMessage("El monto aprobado no puede ser negativo.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El estatus del dictamen es obligatorio.");
    }
}

public class InspectRecoveredPartRequestValidator : AbstractValidator<InspectRecoveredPartRequest>
{
    public InspectRecoveredPartRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador de la pieza recuperada debe ser mayor a 0.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a 0.");
        RuleFor(x => x.PhysicalCondition).NotEmpty().WithMessage("La condición física dictaminada es obligatoria.");
        RuleFor(x => x.QualityInspectorNotes).NotEmpty().WithMessage("Las notas del inspector de calidad son obligatorias.");
        RuleFor(x => x.FinalRefurbishedValueMxn).GreaterThanOrEqualTo(0m).WithMessage("El valor final reacondicionado no puede ser negativo.");
    }
}

