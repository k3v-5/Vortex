using System;
using FluentValidation;

namespace Vortex.Application.Features.TollAudit;

public class CreateTollBoothCommandValidator : AbstractValidator<CreateTollBoothCommand>
{
    public CreateTollBoothCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de la caseta es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la caseta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.ConcessionaireProviderId)
            .GreaterThan(0).WithMessage("Debe seleccionarse un proveedor concesionario de peaje.");

        RuleFor(x => x.Rate5Axles)
            .GreaterThanOrEqualTo(0).WithMessage("La tarifa de 5 ejes no puede ser negativa.");

        RuleFor(x => x.TaxRate)
            .InclusiveBetween(0m, 1m).WithMessage("La tasa de IVA debe estar entre 0.00 y 1.00.");
    }
}

public class UpdateTollBoothCommandValidator : AbstractValidator<UpdateTollBoothCommand>
{
    public UpdateTollBoothCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El identificador de la caseta debe ser mayor a cero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la caseta es obligatorio.");

        RuleFor(x => x.ConcessionaireProviderId)
            .GreaterThan(0).WithMessage("Debe seleccionarse un proveedor concesionario.");
    }
}

public class RegisterTollTagCommandValidator : AbstractValidator<RegisterTollTagCommand>
{
    public RegisterTollTagCommandValidator()
    {
        RuleFor(x => x.TagNumber)
            .NotEmpty().WithMessage("El número de TAG electrónico es obligatorio.")
            .MaximumLength(100).WithMessage("El número de TAG no debe exceder 100 caracteres.");

        RuleFor(x => x.Provider)
            .NotEmpty().WithMessage("Debe especificarse el proveedor de telepeaje (ej. IAVE, PASE, Televía).");

        RuleFor(x => x.InitialBalance)
            .GreaterThanOrEqualTo(0).WithMessage("El saldo inicial del TAG no puede ser negativo.");
    }
}

public class AssignTagToVehicleCommandValidator : AbstractValidator<AssignTagToVehicleCommand>
{
    public AssignTagToVehicleCommandValidator()
    {
        RuleFor(x => x.VehicleId)
            .GreaterThan(0).WithMessage("El identificador de la unidad tractocamión debe ser mayor a cero.");

        RuleFor(x => x.EconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es mandatorio.");

        RuleFor(x => x.TagId)
            .GreaterThan(0).WithMessage("El identificador del TAG electrónico debe ser mayor a cero.");

        RuleFor(x => x.TagNumber)
            .NotEmpty().WithMessage("El número de TAG es mandatorio.");
    }
}

public class ImportTollCrossingsCommandValidator : AbstractValidator<ImportTollCrossingsCommand>
{
    public ImportTollCrossingsCommandValidator()
    {
        RuleFor(x => x.VerificationSource)
            .NotEmpty().WithMessage("Debe especificarse la fuente o proveedor de los cruces importados.");

        RuleFor(x => x.Crossings)
            .NotNull().WithMessage("La lista de cruces no puede ser nula.")
            .Must(x => x != null && x.Count > 0).WithMessage("Debe incluirse al menos un registro de cruce para importar.");
    }
}

public class ReconcileTollCrossingCommandValidator : AbstractValidator<ReconcileTollCrossingCommand>
{
    public ReconcileTollCrossingCommandValidator()
    {
        RuleFor(x => x.CrossingId)
            .GreaterThan(0).WithMessage("El identificador del cruce de caseta debe ser mayor a cero.");

        RuleFor(x => x.TripAssignmentId)
            .GreaterThan(0).WithMessage("El viaje o asignación de tráfico debe ser válido.");

        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de viaje es obligatorio.");

        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("El nombre del operador es obligatorio.");
    }
}

public class ResolveDiscrepancyCommandValidator : AbstractValidator<ResolveDiscrepancyCommand>
{
    public ResolveDiscrepancyCommandValidator()
    {
        RuleFor(x => x.DiscrepancyId)
            .GreaterThan(0).WithMessage("El identificador de la discrepancia de peaje debe ser mayor a cero.");

        RuleFor(x => x.Resolution)
            .IsInEnum().WithMessage("Debe seleccionarse una resolución válida para la discrepancia.");
    }
}

public class CreateConcessionaireStatementCommandValidator : AbstractValidator<CreateConcessionaireStatementCommand>
{
    public CreateConcessionaireStatementCommandValidator()
    {
        RuleFor(x => x.ProviderId)
            .GreaterThan(0).WithMessage("Debe especificarse el proveedor concesionario.");

        RuleFor(x => x.StatementFolio)
            .NotEmpty().WithMessage("El folio del estado de cuenta o remesa es obligatorio.");

        RuleFor(x => x.TotalNetAmount)
            .GreaterThan(0).WithMessage("El importe neto total debe ser mayor a cero.");
    }
}

public class ReconcileStatementWithInvoiceCommandValidator : AbstractValidator<ReconcileStatementWithInvoiceCommand>
{
    public ReconcileStatementWithInvoiceCommandValidator()
    {
        RuleFor(x => x.StatementId)
            .GreaterThan(0).WithMessage("El identificador del estado de cuenta debe ser mayor a cero.");

        RuleFor(x => x.CrossingEventIds)
            .NotNull().WithMessage("Debe proporcionarse la lista de cruces a conciliar.")
            .Must(x => x != null && x.Count > 0).WithMessage("Debe seleccionarse al menos un cruce para conciliar.");
    }
}
