using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateUniformPpeItemValidator : AbstractValidator<CreateUniformPpeItemRequest>
{
    public CreateUniformPpeItemValidator()
    {
        RuleFor(x => x.ItemCode)
            .NotEmpty().WithMessage("El código del artículo/prenda es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la prenda o EPP es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.StandardNorm)
            .NotEmpty().WithMessage("La norma técnica o certificación (NOM-017, NOM-113, Seguridad) es obligatoria.");

        RuleFor(x => x.UnitCost)
            .GreaterThan(0).WithMessage("El costo unitario de la prenda debe ser mayor a cero.");

        RuleFor(x => x.ReplacementCycleMonths)
            .GreaterThan(0).WithMessage("El ciclo de reposición debe ser de al menos 1 mes.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThanOrEqualTo(0).WithMessage("El punto de reorden no puede ser negativo.");

        RuleFor(x => x.YardLocation)
            .NotEmpty().WithMessage("La ubicación o patio de resguardo es obligatoria.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
    }
}

public class UpdateUniformPpeItemValidator : AbstractValidator<UpdateUniformPpeItemRequest>
{
    public UpdateUniformPpeItemValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El ID del artículo debe ser válido.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la prenda o EPP es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede exceder 200 caracteres.");

        RuleFor(x => x.StandardNorm)
            .NotEmpty().WithMessage("La norma técnica o certificación es obligatoria.");

        RuleFor(x => x.UnitCost)
            .GreaterThan(0).WithMessage("El costo unitario debe ser mayor a cero.");

        RuleFor(x => x.ReplacementCycleMonths)
            .GreaterThan(0).WithMessage("El ciclo de reposición debe ser mayor a cero.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThanOrEqualTo(0).WithMessage("El punto de reorden no puede ser negativo.");

        RuleFor(x => x.YardLocation)
            .NotEmpty().WithMessage("El patio de resguardo es obligatorio.");
    }
}

public class SaveEmployeeUniformProfileValidator : AbstractValidator<SaveEmployeeUniformProfileRequest>
{
    public SaveEmployeeUniformProfileValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador debe ser válido.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.");

        RuleFor(x => x.Department)
            .NotEmpty().WithMessage("El departamento o puesto del colaborador es obligatorio.");

        RuleFor(x => x.ShirtSize)
            .NotEmpty().WithMessage("La talla de camisa es obligatoria.");

        RuleFor(x => x.PantsSize)
            .NotEmpty().WithMessage("La talla de pantalón es obligatoria.");

        RuleFor(x => x.ShoeSize)
            .NotEmpty().WithMessage("La talla de calzado es obligatoria.");

        RuleFor(x => x.ReflectiveVestSize)
            .NotEmpty().WithMessage("La talla del chaleco reflectante es obligatoria.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El ID de empresa debe ser válido.");
    }
}

public class CreateUniformIssuanceItemValidator : AbstractValidator<CreateUniformIssuanceItemRequest>
{
    public CreateUniformIssuanceItemValidator()
    {
        RuleFor(x => x.UniformPpeItemId)
            .GreaterThan(0).WithMessage("El ID de la prenda o EPP es obligatorio.");

        RuleFor(x => x.Size)
            .NotEmpty().WithMessage("La talla de la prenda es obligatoria.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad entregada debe ser mayor a cero.");
    }
}

public class CreateUniformIssuanceOrderValidator : AbstractValidator<CreateUniformIssuanceOrderRequest>
{
    public CreateUniformIssuanceOrderValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.");

        RuleFor(x => x.DeliveryYard)
            .NotEmpty().WithMessage("El patio de entrega es obligatorio.");

        RuleFor(x => x.DeliveredByUserId)
            .NotEmpty().WithMessage("El usuario que realiza la entrega es obligatorio.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El ID de empresa debe ser válido.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("La orden de dotación debe contener al menos una prenda o EPP.");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateUniformIssuanceItemValidator());
    }
}

public class CreateUniformReturnRecordValidator : AbstractValidator<CreateUniformReturnRecordRequest>
{
    public CreateUniformReturnRecordValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.EmployeeName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.");

        RuleFor(x => x.TotalItemsExpected)
            .GreaterThanOrEqualTo(0).WithMessage("El total de prendas esperadas no puede ser negativo.");

        RuleFor(x => x.TotalItemsReturned)
            .GreaterThanOrEqualTo(0).WithMessage("El total de prendas devueltas no puede ser negativo.");

        RuleFor(x => x.TotalItemsMissingOrDamaged)
            .GreaterThanOrEqualTo(0).WithMessage("El total de prendas faltantes no puede ser negativo.");

        RuleFor(x => x.MissingItemsCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de prendas faltantes no puede ser negativo.");

        RuleFor(x => x.InspectorUserId)
            .NotEmpty().WithMessage("El inspector o almacenista que recibe la devolución es obligatorio.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El ID de empresa debe ser válido.");
    }
}
