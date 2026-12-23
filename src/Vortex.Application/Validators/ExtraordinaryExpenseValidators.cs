using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateExtraordinaryExpenseValidator : AbstractValidator<CreateExtraordinaryExpenseDto>
{
    public CreateExtraordinaryExpenseValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ConceptId).GreaterThan(0).WithMessage("El concepto de gasto es obligatorio.");
        RuleFor(x => x.ConceptName).NotEmpty().WithMessage("El nombre del concepto es obligatorio.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe del gasto debe ser mayor a 0.");
        RuleFor(x => x.Notes).NotEmpty().WithMessage("Las observaciones o justificación del gasto son obligatorias.");
    }
}

public class AuthorizeExtraordinaryExpenseValidator : AbstractValidator<AuthorizeExtraordinaryExpenseDto>
{
    public AuthorizeExtraordinaryExpenseValidator()
    {
        RuleFor(x => x.ExpenseId).GreaterThan(0).WithMessage("El identificador del gasto es obligatorio.");
        RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class BatchAuthorizeExpensesValidator : AbstractValidator<BatchAuthorizeExpensesDto>
{
    public BatchAuthorizeExpensesValidator()
    {
        RuleFor(x => x.ExpenseIds).NotEmpty().WithMessage("Debe seleccionar al menos un gasto para autorizar.");
        RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class CreateExtraordinaryManeuverVoucherValidator : AbstractValidator<CreateManeuverVoucherDto>
{
    public CreateExtraordinaryManeuverVoucherValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.VendorId).GreaterThan(0).WithMessage("El proveedor de maniobras es obligatorio.");
        RuleFor(x => x.VendorName).NotEmpty().WithMessage("El nombre del proveedor es obligatorio.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador asignado es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe del vale de maniobra debe ser mayor a 0.");
        RuleFor(x => x.Comments).NotEmpty().WithMessage("Los comentarios o justificación de la maniobra son obligatorios.");
    }
}

public class AuthorizeExtraordinaryManeuverVoucherValidator : AbstractValidator<AuthorizeExtraordinaryManeuverVoucherDto>
{
    public AuthorizeExtraordinaryManeuverVoucherValidator()
    {
        RuleFor(x => x.VoucherId).GreaterThan(0).WithMessage("El identificador del vale de maniobra es obligatorio.");
        RuleFor(x => x.AuthorizerUser).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class GenerateExpenseReceiptValidator : AbstractValidator<GenerateExpenseReceiptDto>
{
    public GenerateExpenseReceiptValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.ExpenseIds).NotEmpty().WithMessage("Debe incluir al menos un gasto en el recibo de liquidación.");
        RuleFor(x => x.GeneratedByUser).NotEmpty().WithMessage("El usuario generador es obligatorio.");
    }
}

public class CreateManeuverReconciliationValidator : AbstractValidator<CreateManeuverReconciliationDto>
{
    public CreateManeuverReconciliationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0).WithMessage("La factura del proveedor es obligatoria.");
        RuleFor(x => x.InvoiceFolio).NotEmpty().WithMessage("El folio de factura es obligatorio.");
        RuleFor(x => x.ManeuverVoucherId).GreaterThan(0).WithMessage("El vale de maniobra a conciliar es obligatorio.");
        RuleFor(x => x.ReconciledAmount).GreaterThan(0).WithMessage("El importe conciliado debe ser mayor a 0.");
        RuleFor(x => x.ReconciledByUser).NotEmpty().WithMessage("El usuario conciliador es obligatorio.");
    }
}

public class SaveExpenseConceptCatalogValidator : AbstractValidator<SaveExpenseConceptCatalogDto>
{
    public SaveExpenseConceptCatalogValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.Code).NotEmpty().WithMessage("El código del concepto es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del concepto es obligatorio.");
        RuleFor(x => x.Category).NotEmpty().WithMessage("La categoría del concepto es obligatoria.");
    }
}
