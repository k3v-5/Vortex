using FluentValidation;
using Vortex.Application.Features.TravelExpenseAudit.DTOs;

namespace Vortex.Application.Features.TravelExpenseAudit.Validators;

public class CreateExpenseVoucherRequestValidator : AbstractValidator<CreateExpenseVoucherRequest>
{
    public CreateExpenseVoucherRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del trabajador es obligatorio.");

        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("La clave de nómina del trabajador es obligatoria.")
            .MaximumLength(50);

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre completo del trabajador es obligatorio.")
            .MaximumLength(200);

        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0).WithMessage("El importe solicitado para viáticos debe ser mayor a cero.");

        RuleFor(x => x.Purpose)
            .NotEmpty().WithMessage("El motivo o comisión del viaje es obligatorio.")
            .MaximumLength(500);

        RuleFor(x => x.Destination)
            .NotEmpty().WithMessage("El destino del viaje es obligatorio.")
            .MaximumLength(200);
    }
}

public class AddExpenseVoucherDetailRequestValidator : AbstractValidator<AddExpenseVoucherDetailRequest>
{
    public AddExpenseVoucherDetailRequestValidator()
    {
        RuleFor(x => x.ExpenseHeaderId)
            .GreaterThan(0).WithMessage("El identificador de la solicitud de viáticos es obligatorio.");

        RuleFor(x => x.DocumentType)
            .NotEmpty().WithMessage("El tipo de comprobante es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.DocumentFolio)
            .NotEmpty().WithMessage("El folio del comprobante es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.ExpenseCategory)
            .NotEmpty().WithMessage("El concepto o categoría de gasto es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.NetTotalAmount)
            .GreaterThan(0).WithMessage("El importe neto total del comprobante debe ser mayor a cero.");

        RuleFor(x => x.SubtotalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El subtotal no puede ser negativo.");
    }
}

public class CreateExtraordinaryExpenseRequestValidator : AbstractValidator<CreateExtraordinaryExpenseRequest>
{
    public CreateExtraordinaryExpenseRequestValidator()
    {
        RuleFor(x => x.TripFolio)
            .NotEmpty().WithMessage("El folio de viaje es obligatorio.")
            .MaximumLength(50);

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del operador es obligatorio.");

        RuleFor(x => x.ExpenseConcept)
            .NotEmpty().WithMessage("El concepto de gasto extraordinario es obligatorio.")
            .MaximumLength(100);

        RuleFor(x => x.AmountRequested)
            .GreaterThan(0).WithMessage("El importe solicitado de gasto extraordinario debe ser mayor a cero.");

        RuleFor(x => x.Justification)
            .NotEmpty().WithMessage("La justificación operativa de la maniobra o contingencia es obligatoria.")
            .MaximumLength(1000);
    }
}

public class ConsolidateExpenseRequestsPayloadValidator : AbstractValidator<ConsolidateExpenseRequestsPayload>
{
    public ConsolidateExpenseRequestsPayloadValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del trabajador es obligatorio.");

        RuleFor(x => x.ExpenseHeaderIds)
            .NotEmpty().WithMessage("Debe especificar al menos 2 solicitudes de viáticos para consolidar.")
            .Must(x => x != null && x.Count >= 2).WithMessage("Se requieren al menos 2 folios de viáticos para fusionar.");

        RuleFor(x => x.ConsolidationReason)
            .NotEmpty().WithMessage("El motivo de consolidación o circuito operativo es obligatorio.")
            .MaximumLength(500);
    }
}
