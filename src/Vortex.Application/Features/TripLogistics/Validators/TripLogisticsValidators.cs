using System;
using System.Globalization;
using Vortex.Application.Features.TripLogistics.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.TripLogistics.Validators;

public class CreateTripMasterLogRequestValidator : AbstractValidator<CreateTripMasterLogRequest>
{
    public CreateTripMasterLogRequestValidator()
    {
        RuleFor(x => x.Folio).NotEmpty().WithMessage("El folio de la bitácora es obligatorio.").MaximumLength(50);
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad motriz es obligatoria.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.PrimaryOperatorId).GreaterThan(0).WithMessage("El operador titular es obligatorio.");
        RuleFor(x => x.PrimaryOperatorName).NotEmpty().WithMessage("El nombre del operador titular es obligatorio.");
        RuleFor(x => x.OriginTerminal).NotEmpty().WithMessage("La terminal de origen es obligatoria.");
        RuleFor(x => x.DestinationTerminal).NotEmpty().WithMessage("La terminal de destino es obligatoria.");
        RuleFor(x => x.EstimatedTotalKm).GreaterThanOrEqualTo(0).WithMessage("Los kilómetros estimados deben ser mayores o iguales a cero.");
        RuleFor(x => x.EstimatedFuelLiters).GreaterThanOrEqualTo(0).WithMessage("Los litros estimados de combustible deben ser mayores o iguales a cero.");
    }
}

public class CreateTripTrackingRecordRequestValidator : AbstractValidator<CreateTripTrackingRecordRequest>
{
    public CreateTripTrackingRecordRequestValidator()
    {
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("La bitácora maestra asociada es obligatoria.");
        RuleFor(x => x.CurrentLocation).NotEmpty().WithMessage("La ubicación actual en ruta es obligatoria.");
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro debe ser mayor o igual a cero.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El estatus operativo es obligatorio.");
        RuleFor(x => x.DelayMinutes).GreaterThanOrEqualTo(0).WithMessage("Los minutos de demora no pueden ser negativos.");
    }
}

public class CreateCargoLashingAssignmentRequestValidator : AbstractValidator<CreateCargoLashingAssignmentRequest>
{
    public CreateCargoLashingAssignmentRequestValidator()
    {
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("La bitácora maestra asociada es obligatoria.");
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("El trabajador o amarrador es obligatorio.");
        RuleFor(x => x.WorkerName).NotEmpty().WithMessage("El nombre del amarrador es obligatorio.");
        RuleFor(x => x.ShiftType).NotEmpty().WithMessage("El turno de amarre es obligatorio.");
        RuleFor(x => x.LaborCost).GreaterThanOrEqualTo(0).WithMessage("El costo de mano de obra debe ser mayor o igual a cero.");
    }
}

public class CreateTripEmptyLegRequestValidator : AbstractValidator<CreateTripEmptyLegRequest>
{
    public CreateTripEmptyLegRequestValidator()
    {
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("La bitácora maestra asociada es obligatoria.");
        RuleFor(x => x.ReasonConcept).NotEmpty().WithMessage("El motivo o concepto de viaje en vacío es obligatorio.");
        RuleFor(x => x.OriginCity).NotEmpty().WithMessage("La ciudad de origen es obligatoria.");
        RuleFor(x => x.DestinationCity).NotEmpty().WithMessage("La ciudad de destino es obligatoria.");
        RuleFor(x => x.AuthorizedKm).GreaterThan(0).WithMessage("El kilometraje en vacío debe ser mayor a cero.");
    }
}

public class CreateTripCancellationRequestValidator : AbstractValidator<CreateTripCancellationRequest>
{
    public CreateTripCancellationRequestValidator()
    {
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("La bitácora maestra asociada es obligatoria.");
        RuleFor(x => x.CancellationReason).NotEmpty().WithMessage("El motivo de cancelación es obligatorio.");
        RuleFor(x => x.DetailedComments).NotEmpty().WithMessage("El detalle de la justificación o excepción es obligatorio.");
        RuleFor(x => x.PenaltyAmount).GreaterThanOrEqualTo(0).WithMessage("La penalización no puede ser negativa.");
    }
}

public class CreateTripFuelConciliationRequestValidator : AbstractValidator<CreateTripFuelConciliationRequest>
{
    public CreateTripFuelConciliationRequestValidator()
    {
        RuleFor(x => x.TripMasterLogId).GreaterThan(0).WithMessage("La bitácora maestra asociada es obligatoria.");
        RuleFor(x => x.FuelVoucherFolio).NotEmpty().WithMessage("El folio de vale o ticket de combustible es obligatorio.");
        RuleFor(x => x.GasStationName).NotEmpty().WithMessage("La estación de servicio o gasolinera es obligatoria.");
        RuleFor(x => x.Liters).GreaterThan(0).WithMessage("Los litros despachados deben ser mayores a cero.");
        RuleFor(x => x.PricePerLiter).GreaterThan(0).WithMessage("El precio por litro debe ser mayor a cero.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El importe total de la carga debe ser mayor a cero.");
    }
}

public class SaveEmptyTripDispatchLogRequestValidator : AbstractValidator<SaveEmptyTripDispatchLogRequest>
{
    public SaveEmptyTripDispatchLogRequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("La unidad motriz es obligatoria.");
        RuleFor(x => x.PrimaryOperatorId).GreaterThan(0).WithMessage("El operador titular es obligatorio.");
        RuleFor(x => x.DepartureDateTimeText)
            .Must(text => !string.IsNullOrWhiteSpace(text) && DateTime.TryParseExact(
                text.Trim(),
                "dd/MM/yyyy HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.NoCurrentDateDefault,
                out _))
            .WithMessage("Fecha de Salida Incorrecta.");
    }
}
