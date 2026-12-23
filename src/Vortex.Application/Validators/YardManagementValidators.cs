using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateYardLocationValidator : AbstractValidator<CreateYardLocationRequest>
{
    public CreateYardLocationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("El código del patio es obligatorio (máx. 50 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200).WithMessage("El nombre del patio es obligatorio (máx. 200 caracteres).");
        RuleFor(x => x.TotalCapacitySlots).GreaterThan(0).WithMessage("La capacidad del patio debe ser mayor a 0 cajones.");
    }
}

public class RegisterGateEventValidator : AbstractValidator<RegisterGateEventRequest>
{
    public RegisterGateEventValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.YardLocationId).GreaterThan(0).WithMessage("El patio de acceso es obligatorio.");
        RuleFor(x => x.EventType).Must(t => t == "GATE_IN" || t == "GATE_OUT").WithMessage("El tipo de evento debe ser GATE_IN o GATE_OUT.");
        RuleFor(x => x.TractorCode).NotEmpty().WithMessage("La unidad tractora es requerida.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.Odometer).GreaterThanOrEqualTo(0).WithMessage("El odómetro no puede ser negativo.");
    }
}

public class CreatePhysicalInspectionValidator : AbstractValidator<CreatePhysicalInspectionRequest>
{
    public CreatePhysicalInspectionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.YardLocationId).GreaterThan(0).WithMessage("El patio de inspección es obligatorio.");
        RuleFor(x => x.TractorCode).NotEmpty().WithMessage("La unidad a inspeccionar es obligatoria.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El operador es obligatorio.");
        RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El nombre del inspector físico-mecánico es obligatorio.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("La inspección Físico-Mecánica debe contener al menos un punto evaluado.");
    }
}

public class CreateCtpatInspectionValidator : AbstractValidator<CreateCtpatInspectionRequest>
{
    public CreateCtpatInspectionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.YardLocationId).GreaterThan(0).WithMessage("El patio de inspección es obligatorio.");
        RuleFor(x => x.TractorCode).NotEmpty().WithMessage("El tracto es obligatorio para inspección Seguridad.");
        RuleFor(x => x.TrailerOrContainerCode).NotEmpty().WithMessage("El remolque o contenedor es obligatorio.");
        RuleFor(x => x.InspectorName).NotEmpty().WithMessage("El inspector de seguridad Seguridad es obligatorio.");
        RuleFor(x => x.Points).NotEmpty().WithMessage("La lista de puntos Seguridad no puede estar vacía.");
    }
}

public class CreateYardMovementValidator : AbstractValidator<CreateYardMovementRequest>
{
    public CreateYardMovementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.YardLocationId).GreaterThan(0).WithMessage("El patio es obligatorio.");
        RuleFor(x => x.TrailerOrContainerCode).NotEmpty().WithMessage("El equipo a mover es obligatorio.");
        RuleFor(x => x.OriginSpot).NotEmpty().WithMessage("El cajón o rampa de origen es obligatorio.");
        RuleFor(x => x.DestinationSpot).NotEmpty().WithMessage("El destino del movimiento es obligatorio.");
        RuleFor(x => x.HostlerUnitCode).NotEmpty().WithMessage("La unidad de maniobras (Hostler) es obligatoria.");
    }
}
