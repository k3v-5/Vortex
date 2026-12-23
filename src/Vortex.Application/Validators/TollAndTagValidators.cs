using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateHighwayTollBoothValidator : AbstractValidator<CreateHighwayTollBoothDto>
{
    public CreateHighwayTollBoothValidator()
    {
        RuleFor(x => x.BoothCode)
            .NotEmpty().WithMessage("El código de la caseta es obligatorio.")
            .MaximumLength(30).WithMessage("El código de la caseta no debe exceder 30 caracteres.");

        RuleFor(x => x.BoothName)
            .NotEmpty().WithMessage("El nombre de la caseta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de la caseta no debe exceder 150 caracteres.");

        RuleFor(x => x.HighwaySection)
            .NotEmpty().WithMessage("El tramo carretero es obligatorio.");

        RuleFor(x => x.ConcessionaireName)
            .NotEmpty().WithMessage("El nombre de la concesionaria es obligatorio.");

        RuleFor(x => x.RateC5)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa de eje C5 no puede ser negativa.");

        RuleFor(x => x.RateC9)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa de eje C9 no puede ser negativa.");
    }
}

public class UpdateHighwayTollBoothValidator : AbstractValidator<UpdateHighwayTollBoothDto>
{
    public UpdateHighwayTollBoothValidator()
    {
        RuleFor(x => x.BoothName)
            .NotEmpty().WithMessage("El nombre de la caseta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre de la caseta no debe exceder 150 caracteres.");

        RuleFor(x => x.HighwaySection)
            .NotEmpty().WithMessage("El tramo carretero es obligatorio.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus de la caseta es obligatorio.");
    }
}

public class CreateElectronicTollTagValidator : AbstractValidator<CreateElectronicTollTagDto>
{
    public CreateElectronicTollTagValidator()
    {
        RuleFor(x => x.TagNumber)
            .NotEmpty().WithMessage("El número de tag de telepeaje es obligatorio.")
            .MaximumLength(50).WithMessage("El número de tag no debe exceder 50 caracteres.");

        RuleFor(x => x.TagProvider)
            .NotEmpty().WithMessage("El proveedor del tag es obligatorio.");

        RuleFor(x => x.BalanceAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El saldo inicial no puede ser negativo.");
    }
}

public class UpdateElectronicTollTagValidator : AbstractValidator<UpdateElectronicTollTagDto>
{
    public UpdateElectronicTollTagValidator()
    {
        RuleFor(x => x.TagProvider)
            .NotEmpty().WithMessage("El proveedor del tag es obligatorio.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus del tag es obligatorio.");
    }
}

public class CreateTollRouteConfigValidator : AbstractValidator<CreateTollRouteConfigDto>
{
    public CreateTollRouteConfigValidator()
    {
        RuleFor(x => x.RouteCode)
            .NotEmpty().WithMessage("El código de ruta es obligatorio.")
            .MaximumLength(30).WithMessage("El código de ruta no debe exceder 30 caracteres.");

        RuleFor(x => x.RouteName)
            .NotEmpty().WithMessage("El nombre de la ruta es obligatorio.");

        RuleFor(x => x.OriginCity)
            .NotEmpty().WithMessage("La ciudad de origen es obligatoria.");

        RuleFor(x => x.DestinationCity)
            .NotEmpty().WithMessage("La ciudad de destino es obligatoria.");

        RuleFor(x => x.TotalDistanceKm)
            .GreaterThan(0).WithMessage("La distancia total en km debe ser mayor a cero.");
    }
}

public class UpdateTollRouteConfigValidator : AbstractValidator<UpdateTollRouteConfigDto>
{
    public UpdateTollRouteConfigValidator()
    {
        RuleFor(x => x.RouteName)
            .NotEmpty().WithMessage("El nombre de la ruta es obligatorio.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus de la ruta es obligatorio.");
    }
}

public class CreateTollCrossRecordValidator : AbstractValidator<CreateTollCrossRecordDto>
{
    public CreateTollCrossRecordValidator()
    {
        RuleFor(x => x.TagNumber)
            .NotEmpty().WithMessage("El número de tag es obligatorio.");

        RuleFor(x => x.TollBoothName)
            .NotEmpty().WithMessage("El nombre de la caseta de peaje es obligatorio.");

        RuleFor(x => x.VehicleEconomicNumber)
            .NotEmpty().WithMessage("El económico de la unidad es obligatorio.");

        RuleFor(x => x.DebitedAmount)
            .GreaterThan(0).WithMessage("El importe debitado debe ser mayor a cero.");

        RuleFor(x => x.CrossDateUtc)
            .NotEmpty().WithMessage("La fecha y hora del cruce es obligatoria.");
    }
}

public class ReconcileTollCrossValidator : AbstractValidator<ReconcileTollCrossDto>
{
    public ReconcileTollCrossValidator()
    {
        RuleFor(x => x.TripAssignmentFolio)
            .NotEmpty().WithMessage("El folio de la asignación del viaje es obligatorio para la conciliación.");
    }
}

public class AssociateSatInvoiceUuidValidator : AbstractValidator<AssociateSatInvoiceUuidDto>
{
    public AssociateSatInvoiceUuidValidator()
    {
        RuleFor(x => x.SatInvoiceUuid)
            .NotEmpty().WithMessage("El UUID fiscal SAT es obligatorio.")
            .Length(36).WithMessage("El UUID fiscal SAT debe contener exactamente 36 caracteres.");
    }
}

public class CreateTollDisputeClaimValidator : AbstractValidator<CreateTollDisputeClaimDto>
{
    public CreateTollDisputeClaimValidator()
    {
        RuleFor(x => x.CrossRecordId)
            .GreaterThan(0).WithMessage("Debe asociar un registro de cruce válido.");

        RuleFor(x => x.DisputeReason)
            .NotEmpty().WithMessage("El motivo de la aclaración es obligatorio.");

        RuleFor(x => x.ClaimAmount)
            .GreaterThan(0).WithMessage("El monto reclamado debe ser mayor a cero.");
    }
}

public class ResolveTollDisputeClaimValidator : AbstractValidator<ResolveTollDisputeClaimDto>
{
    public ResolveTollDisputeClaimValidator()
    {
        RuleFor(x => x.ClaimStatus)
            .NotEmpty().WithMessage("El estatus de resolución de la reclamación es obligatorio.");

        RuleFor(x => x.ResolutionNotes)
            .NotEmpty().WithMessage("Las notas de resolución y dictamen son obligatorias.");
    }
}

public class SaveLegacyTollBoothRequestValidator : AbstractValidator<SaveLegacyTollBoothRequest>
{
    public SaveLegacyTollBoothRequestValidator()
    {
        RuleFor(x => x.CrossingType)
            .Must(t => !string.IsNullOrWhiteSpace(t))
            .WithMessage("Favor de seleccionar un tipo de cruce (Incorporación,Cruce,Salida).");

        RuleFor(x => x.BoothName)
            .Must(n => !string.IsNullOrWhiteSpace(n))
            .WithMessage("La descripción de caseta es obligatoria.");
    }
}

public class SaveUnreconciledTollCrossRequestValidator : AbstractValidator<SaveUnreconciledTollCrossRequest>
{
    public SaveUnreconciledTollCrossRequestValidator()
    {
        RuleFor(x => x.CrossDateUtc)
            .Must(d => d.HasValue && d.Value != default)
            .WithMessage("Capture la fecha");

        RuleFor(x => x.TollBoothName)
            .Must(n => !string.IsNullOrWhiteSpace(n))
            .WithMessage("El nombre de la caseta es obligatorio.");
    }
}
