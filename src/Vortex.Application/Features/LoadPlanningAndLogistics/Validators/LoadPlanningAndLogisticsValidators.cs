using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.LoadPlanningAndLogistics.Validators;

public class CreateLogisticsLoadPlanRequestValidator : AbstractValidator<CreateLogisticsLoadPlanRequest>
{
    public CreateLogisticsLoadPlanRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.PlanFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de plan de carga es obligatorio (máximo 50 caracteres).");
        RuleFor(x => x.OriginTerminal).NotEmpty().MaximumLength(100).WithMessage("La terminal de origen es obligatoria.");
        RuleFor(x => x.DestinationTerminal).NotEmpty().MaximumLength(100).WithMessage("La terminal de destino es obligatoria.");
        RuleFor(x => x.MaxVehicleCapacity).InclusiveBetween(1, 15).WithMessage("La capacidad debe ser entre 1 y 15 vehículos.");
        RuleFor(x => x.TotalWeightKg).GreaterThanOrEqualTo(0).WithMessage("El peso total en Kg no puede ser negativo.");
    }
}

public class CreateTransportOrderRequestValidator : AbstractValidator<CreateTransportOrderRequest>
{
    public CreateTransportOrderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.OrderFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de pedido es obligatorio.");
        RuleFor(x => x.ClientId).GreaterThan(0).WithMessage("El cliente debe ser especificado.");
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(150).WithMessage("La razón social del cliente es obligatoria.");
        RuleFor(x => x.RequestedVehicleCount).GreaterThan(0).WithMessage("La cantidad de vehículos requeridos debe ser al menos 1.");
        RuleFor(x => x.AgreedFreightRate).GreaterThanOrEqualTo(0).WithMessage("La tarifa pactada de flete no puede ser negativa.");
    }
}

public class CreateCarHaulerMadrinaYardItemRequestValidator : AbstractValidator<CreateCarHaulerMadrinaYardItemRequest>
{
    public CreateCarHaulerMadrinaYardItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.MadrinaNumber).NotEmpty().MaximumLength(50).WithMessage("El número económico de madrina es obligatorio.");
        RuleFor(x => x.VehicleCapacity).InclusiveBetween(1, 15).WithMessage("La capacidad de vehículos debe ser entre 1 y 15.");
        RuleFor(x => x.CurrentYardLocation).NotEmpty().MaximumLength(100).WithMessage("El patio o terminal actual es obligatorio.");
    }
}

public class CreateVehicleVinTrackingItemRequestValidator : AbstractValidator<CreateVehicleVinTrackingItemRequest>
{
    public CreateVehicleVinTrackingItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.VinNumber).NotEmpty().Length(17).WithMessage("El VIN debe contener exactamente 17 caracteres alfanuméricos (ISO 3779).");
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(80).WithMessage("La marca del vehículo es requerida.");
        RuleFor(x => x.Model).NotEmpty().MaximumLength(80).WithMessage("El modelo del vehículo es requerido.");
        RuleFor(x => x.PositionDeckIndex).InclusiveBetween(1, 15).WithMessage("El índice de posición debe estar entre 1 y 15.");
    }
}

public class CreateCargoRiggingEquipmentAssignmentRequestValidator : AbstractValidator<CreateCargoRiggingEquipmentAssignmentRequest>
{
    public CreateCargoRiggingEquipmentAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.AssignmentFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de asignación de equipo es obligatorio.");
        RuleFor(x => x.EquipmentType).NotEmpty().MaximumLength(50).WithMessage("El tipo de equipo de amarre es requerido.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("La cantidad de piezas debe ser mayor a cero.");
    }
}

public class CreateCargoTypeClassificationRequestValidator : AbstractValidator<CreateCargoTypeClassificationRequest>
{
    public CreateCargoTypeClassificationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.CargoCode).NotEmpty().MaximumLength(50).WithMessage("El código de clasificación de carga es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithMessage("El nombre de la carga es obligatorio.");
        RuleFor(x => x.MaxAllowableWeightKg).GreaterThan(0).WithMessage("El peso máximo permitido debe ser mayor a cero.");
    }
}
