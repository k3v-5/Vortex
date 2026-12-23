using System;
using FluentValidation;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;

namespace Vortex.Application.Features.IsoQualityAndCompliance.Validators;

public class CreateArchiveLocationRequestValidator : AbstractValidator<CreateArchiveLocationRequest>
{
    public CreateArchiveLocationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.LocationCode).NotEmpty().MaximumLength(50).WithMessage("El código de ubicación es obligatorio (máx 50 caracteres).");
        RuleFor(x => x.LocationName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la ubicación de archivo es obligatorio.");
    }
}

public class GrantDocumentPermissionRequestValidator : AbstractValidator<GrantDocumentPermissionRequest>
{
    public GrantDocumentPermissionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El ID de usuario es obligatorio.");
        RuleFor(x => x.UserLogin).NotEmpty().MaximumLength(100).WithMessage("El login de usuario es obligatorio.");
    }
}

public class EstimateDeliveryDateRequestValidator : AbstractValidator<EstimateDeliveryDateRequest>
{
    public EstimateDeliveryDateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("La orden o viaje es obligatoria.");
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de la orden es obligatorio.");
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(200).WithMessage("El nombre del cliente es obligatorio.");
        RuleFor(x => x.ConfidencePercentage).InclusiveBetween(0, 100).WithMessage("El porcentaje de confianza debe estar entre 0 y 100.");
    }
}

public class CreateVolumetricParameterRequestValidator : AbstractValidator<CreateVolumetricParameterRequest>
{
    public CreateVolumetricParameterRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ParameterCode).NotEmpty().MaximumLength(50).WithMessage("El código de parámetro volumétrico es obligatorio.");
        RuleFor(x => x.TankEquipmentType).NotEmpty().MaximumLength(150).WithMessage("El tipo de tanque o equipo es obligatorio.");
        RuleFor(x => x.MaxGrossCapacityLiters).GreaterThan(0).WithMessage("La capacidad bruta en litros debe ser mayor a 0.");
        RuleFor(x => x.ExpansionTolerancePercentage).GreaterThanOrEqualTo(0).WithMessage("La tolerancia de expansión no puede ser negativa.");
    }
}

public class SaveDynamicControlConfigRequestValidator : AbstractValidator<SaveDynamicControlConfigRequest>
{
    public SaveDynamicControlConfigRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.ScreenKey).NotEmpty().MaximumLength(150).WithMessage("La clave de pantalla es obligatoria.");
        RuleFor(x => x.ControlOrColumnId).NotEmpty().MaximumLength(100).WithMessage("El ID del control o columna es obligatorio.");
    }
}

public class CreateDeliveryLocationQualityRequestValidator : AbstractValidator<CreateDeliveryLocationQualityRequest>
{
    public CreateDeliveryLocationQualityRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.LocationCode).NotEmpty().MaximumLength(50).WithMessage("El código de localidad es obligatorio.");
        RuleFor(x => x.LocationName).NotEmpty().MaximumLength(200).WithMessage("El nombre de la localidad es obligatorio.");
        RuleFor(x => x.FullAddress).NotEmpty().MaximumLength(300).WithMessage("La dirección completa es obligatoria.");
        RuleFor(x => x.GeofenceRadiusMeters).GreaterThan(0).WithMessage("El radio de geocerca en metros debe ser mayor a 0.");
    }
}

public class IssueUncontrolledPrintedCopyRequestValidator : AbstractValidator<IssueUncontrolledPrintedCopyRequest>
{
    public IssueUncontrolledPrintedCopyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.IsoDocumentId).GreaterThan(0).WithMessage("El documento ISO es obligatorio.");
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(150).WithMessage("El solicitante es obligatorio.");
        RuleFor(x => x.CopiesIssued).InclusiveBetween(1, 10).WithMessage("El número de copias impresas debe estar entre 1 y 10.");
    }
}
