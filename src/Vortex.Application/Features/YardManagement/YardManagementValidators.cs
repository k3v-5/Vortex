using System;
using FluentValidation;

namespace Vortex.Application.Features.YardManagement;

public class CreateYardFacilityValidator : AbstractValidator<CreateYardFacilityCommand>
{
    public CreateYardFacilityValidator()
    {
        RuleFor(x => x.YardCode)
            .NotEmpty().WithMessage("El código del patio es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.YardName)
            .NotEmpty().WithMessage("El nombre del patio es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no debe exceder 200 caracteres.");

        RuleFor(x => x.TotalSlotCapacity)
            .GreaterThan(0).WithMessage("La capacidad total de cajones debe ser mayor a 0.");

        RuleFor(x => x.TotalDockBays)
            .GreaterThanOrEqualTo(0).WithMessage("El número de bahías/docks no puede ser negativo.");
    }
}

public class UpdateYardFacilityValidator : AbstractValidator<UpdateYardFacilityCommand>
{
    public UpdateYardFacilityValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.YardName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TotalSlotCapacity).GreaterThan(0);
    }
}

public class RegisterGatePassValidator : AbstractValidator<RegisterGatePassCommand>
{
    public RegisterGatePassValidator()
    {
        RuleFor(x => x.YardFacilityId).GreaterThan(0).WithMessage("El patio de acceso es requerido.");
        RuleFor(x => x.GatePassFolio).NotEmpty().WithMessage("El folio de pase de caseta es obligatorio.");
        RuleFor(x => x.DriverName).NotEmpty().WithMessage("El nombre del operador es requerido.");
        RuleFor(x => x.GateGuardUser).NotEmpty().WithMessage("El guardia de caseta es requerido.");
    }
}

public class CreateShuntMovementValidator : AbstractValidator<CreateShuntMovementCommand>
{
    public CreateShuntMovementValidator()
    {
        RuleFor(x => x.YardFacilityId).GreaterThan(0);
        RuleFor(x => x.MovementFolio).NotEmpty().WithMessage("El folio de maniobra es obligatorio.");
        RuleFor(x => x.TargetEquipmentNumber).NotEmpty().WithMessage("El equipo a mover es requerido.");
        RuleFor(x => x.OriginNode).NotEmpty().WithMessage("El nodo origen es obligatorio.");
        RuleFor(x => x.DestinationNode).NotEmpty().WithMessage("El nodo destino es obligatorio.");
    }
}

public class AssignParkingSlotValidator : AbstractValidator<AssignParkingSlotCommand>
{
    public AssignParkingSlotValidator()
    {
        RuleFor(x => x.SlotId).GreaterThan(0);
        RuleFor(x => x.OccupyingEquipmentNumber).NotEmpty().WithMessage("El número de equipo es obligatorio.");
    }
}

public class SaveYardDemurrageTariffValidator : AbstractValidator<SaveYardDemurrageTariffCommand>
{
    public SaveYardDemurrageTariffValidator()
    {
        RuleFor(x => x.YardFacilityId).GreaterThan(0);
        RuleFor(x => x.TariffCode).NotEmpty().WithMessage("El código de tarifa es obligatorio.");
        RuleFor(x => x.ConceptDescription).NotEmpty().WithMessage("El concepto de demora es requerido.");
        RuleFor(x => x.FreeHoursAllowed).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RatePerHourAfterFreeTime).GreaterThanOrEqualTo(0);
    }
}
