using System.Text.RegularExpressions;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateTravelExpenseAdvanceRequestValidator : AbstractValidator<CreateTravelExpenseAdvanceRequest>
{
    public CreateTravelExpenseAdvanceRequestValidator()
    {
        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado u operador es obligatorio.")
            .MaximumLength(30).WithMessage("El número de empleado no puede superar 30 caracteres.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre completo del operador es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre completo no puede superar 150 caracteres.");

        RuleFor(x => x.RequestedAmount)
            .GreaterThan(0).WithMessage("El monto solicitado de viáticos debe ser mayor a cero.");

        RuleFor(x => x.EstimatedTripDays)
            .GreaterThan(0).WithMessage("Los días estimados de viaje deben ser al menos 1 día.");

        RuleFor(x => x.EstimatedReturnDateUtc)
            .GreaterThanOrEqualTo(x => x.DepartureDateUtc)
            .WithMessage("La fecha estimada de retorno no puede ser anterior a la fecha de salida.");

        RuleFor(x => x.Purpose)
            .NotEmpty().WithMessage("El motivo o justificación del viaje es obligatorio.")
            .MaximumLength(300).WithMessage("El motivo no puede superar 300 caracteres.");
    }
}

public class AuthorizeTravelExpenseAdvanceRequestValidator : AbstractValidator<AuthorizeTravelExpenseAdvanceRequest>
{
    public AuthorizeTravelExpenseAdvanceRequestValidator()
    {
        RuleFor(x => x.AuthorizedAmount)
            .GreaterThan(0).WithMessage("El monto autorizado de viáticos debe ser mayor a cero.");

        RuleFor(x => x.FirstAuthorizer)
            .NotEmpty().WithMessage("El usuario del primer autorizador es obligatorio.")
            .MaximumLength(80).WithMessage("El usuario autorizador no puede superar 80 caracteres.");
    }
}

public class CreateTravelExpenseDisbursementRequestValidator : AbstractValidator<CreateTravelExpenseDisbursementRequest>
{
    public CreateTravelExpenseDisbursementRequestValidator()
    {
        RuleFor(x => x.DisbursedAmount)
            .GreaterThan(0).WithMessage("El monto dispersado debe ser mayor a cero.");

        RuleFor(x => x.DisbursedBy)
            .NotEmpty().WithMessage("El usuario que realiza la dispersión es obligatorio.")
            .MaximumLength(80).WithMessage("El usuario no puede superar 80 caracteres.");

        When(x => x.PaymentMethod == DisbursementMethod.SpeiTransfer, () =>
        {
            RuleFor(x => x.BankKey)
                .NotEmpty().WithMessage("La clave o nombre del banco es obligatoria para dispersiones SPEI.");
        });
    }
}

public class RegisterTravelExpenseVoucherRequestValidator : AbstractValidator<RegisterTravelExpenseVoucherRequest>
{
    private static readonly Regex RfcRegex = new(@"^[A-Z&Ñ]{3,4}[0-9]{2}(0[1-9]|1[0-2])(0[1-9]|[12][0-9]|3[01])[A-Z0-9]{3}$", RegexOptions.Compiled);

    public RegisterTravelExpenseVoucherRequestValidator()
    {
        RuleFor(x => x.ExpenseConceptName)
            .NotEmpty().WithMessage("El concepto de gasto es obligatorio.")
            .MaximumLength(150).WithMessage("El concepto de gasto no puede exceder 150 caracteres.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe total del comprobante debe ser mayor a cero.");

        RuleFor(x => x.SubtotalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El subtotal no puede ser negativo.");

        RuleFor(x => x.TaxAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El importe de impuestos no puede ser negativo.");

        When(x => x.DocumentType == ExpenseDocumentType.CfdiFactura, () =>
        {
            RuleFor(x => x.VendorRfc)
                .NotEmpty().WithMessage("El RFC del proveedor emisor es obligatorio para comprobantes CFDI.")
                .Matches(RfcRegex).WithMessage("El RFC del emisor no tiene un formato válido SAT.");

            RuleFor(x => x.FiscalUuid)
                .NotEmpty().WithMessage("El UUID fiscal (folio fiscal digital) es obligatorio para comprobantes CFDI.")
                .Length(36).WithMessage("El UUID fiscal SAT debe tener exactamente 36 caracteres.");
        });

        When(x => !x.IsDeductible, () =>
        {
            RuleFor(x => x.NonDeductibleReason)
                .NotEmpty().WithMessage("Debe indicar la justificación o motivo por el cual el gasto es no deducible.");
        });
    }
}

public class VerifyVoucherOperationalRequestValidator : AbstractValidator<VerifyVoucherOperationalRequest>
{
    public VerifyVoucherOperationalRequestValidator()
    {
        RuleFor(x => x.VerifiedBy)
            .NotEmpty().WithMessage("El usuario que realiza la verificación operativa es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre de usuario no puede superar 80 caracteres.");

        When(x => !x.Approved, () =>
        {
            RuleFor(x => x.RejectionReason)
                .NotEmpty().WithMessage("Debe especificar el motivo del rechazo operativo.");
        });
    }
}

public class VerifyVoucherAccountingRequestValidator : AbstractValidator<VerifyVoucherAccountingRequest>
{
    public VerifyVoucherAccountingRequestValidator()
    {
        RuleFor(x => x.VerifiedBy)
            .NotEmpty().WithMessage("El usuario contador/auditor fiscal es obligatorio.")
            .MaximumLength(80).WithMessage("El nombre de usuario no puede superar 80 caracteres.");

        When(x => !x.IsDeductibleSat, () =>
        {
            RuleFor(x => x.NonDeductibleReason)
                .NotEmpty().WithMessage("Debe especificar la causa fiscal de no deducibilidad conforme al Art. 28 LISR.");
        });
    }
}
