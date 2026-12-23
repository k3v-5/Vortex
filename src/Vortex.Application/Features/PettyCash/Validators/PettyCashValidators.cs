using System;
using FluentValidation;
using Vortex.Application.Features.PettyCash.Dtos;

namespace Vortex.Application.Features.PettyCash.Validators;

public class CreateOrUpdatePettyCashFundValidator : AbstractValidator<CreateOrUpdatePettyCashFundPayload>
{
    public CreateOrUpdatePettyCashFundValidator()
    {
        RuleFor(x => x.FundCode)
            .NotEmpty().WithMessage("El código del fondo de caja chica es mandatorio.")
            .MaximumLength(30).WithMessage("El código del fondo no puede exceder 30 caracteres.");

        RuleFor(x => x.FundName)
            .NotEmpty().WithMessage("El nombre del fondo es mandatorio.")
            .MaximumLength(100).WithMessage("El nombre del fondo no puede exceder 100 caracteres.");

        RuleFor(x => x.TerminalOrHub)
            .NotEmpty().WithMessage("La terminal o centro de costos es mandatorio.")
            .MaximumLength(100).WithMessage("La terminal no puede exceder 100 caracteres.");

        RuleFor(x => x.CustodianEmployeeId)
            .GreaterThan(0).WithMessage("El custodio o responsable del fondo es mandatorio.");

        RuleFor(x => x.CustodianEmployeeName)
            .NotEmpty().WithMessage("El nombre del custodio es mandatorio.");

        RuleFor(x => x.AssignedAmount)
            .GreaterThan(0).WithMessage("El monto asignado al fondo debe ser mayor a cero.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("La moneda es mandatoria.")
            .Must(c => c == "MXN" || c == "USD").WithMessage("La moneda debe ser MXN o USD.");
    }
}

public class CreatePettyCashMovementValidator : AbstractValidator<CreatePettyCashMovementPayload>
{
    public CreatePettyCashMovementValidator()
    {
        RuleFor(x => x.FundId)
            .GreaterThan(0).WithMessage("El fondo de caja chica es mandatorio.");

        RuleFor(x => x.MovementType)
            .NotEmpty().WithMessage("El tipo de movimiento es mandatorio.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total del movimiento debe ser mayor a cero.");

        RuleFor(x => x.ConceptReason)
            .NotEmpty().WithMessage("El concepto o justificación del movimiento es mandatorio.")
            .MaximumLength(250).WithMessage("El concepto no puede exceder 250 caracteres.");
    }
}

public class AddVoucherDetailValidator : AbstractValidator<AddVoucherDetailPayload>
{
    public AddVoucherDetailValidator()
    {
        RuleFor(x => x.MovementId)
            .GreaterThan(0).WithMessage("El movimiento asociado es mandatorio.");

        RuleFor(x => x.ExpenseConceptName)
            .NotEmpty().WithMessage("El concepto de gasto es mandatorio.");

        RuleFor(x => x.Total)
            .GreaterThan(0).WithMessage("El importe del comprobante debe ser mayor a cero.");
    }
}

public class RegisterExtraordinaryExpenseValidator : AbstractValidator<RegisterExtraordinaryExpensePayload>
{
    public RegisterExtraordinaryExpenseValidator()
    {
        RuleFor(x => x.DriverEmployeeId)
            .GreaterThan(0).WithMessage("El operador solicitante es mandatorio.");

        RuleFor(x => x.DriverName)
            .NotEmpty().WithMessage("El nombre del operador es mandatorio.");

        RuleFor(x => x.VehicleEconomicNumber)
            .NotEmpty().WithMessage("El número económico de la unidad es mandatorio.");

        RuleFor(x => x.ExpenseCategory)
            .NotEmpty().WithMessage("La categoría del gasto es mandatoria.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El importe del gasto extraordinario debe ser mayor a cero.");

        RuleFor(x => x.Justification)
            .NotEmpty().WithMessage("La justificación operativa del gasto es mandatoria.")
            .MaximumLength(500).WithMessage("La justificación no puede exceder 500 caracteres.");
    }
}

public class AuthorizeMovementOrExpenseValidator : AbstractValidator<AuthorizeMovementOrExpensePayload>
{
    public AuthorizeMovementOrExpenseValidator()
    {
        RuleFor(x => x.TargetId)
            .GreaterThan(0).WithMessage("El ID de la transacción a dictaminar es mandatorio.");

        RuleFor(x => x.TargetType)
            .NotEmpty().WithMessage("El tipo de transacción es mandatorio.")
            .Must(t => t == "MOVEMENT" || t == "EXTRAORDINARY_EXPENSE")
            .WithMessage("El tipo de transacción debe ser MOVEMENT o EXTRAORDINARY_EXPENSE.");
    }
}
