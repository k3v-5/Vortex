using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateToolEquipmentCategoryRequestValidator : AbstractValidator<CreateToolEquipmentCategoryRequest>
{
    public CreateToolEquipmentCategoryRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("La clave de categoría es obligatoria.")
            .MaximumLength(30).WithMessage("La clave de categoría no puede exceder 30 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.InspectionFrequencyDays)
            .GreaterThan(0).WithMessage("La frecuencia de inspección debe ser al menos de 1 día.");
    }
}

public class UpdateToolEquipmentCategoryRequestValidator : AbstractValidator<UpdateToolEquipmentCategoryRequest>
{
    public UpdateToolEquipmentCategoryRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El identificador de categoría es inválido.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la categoría es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CreateToolEquipmentItemRequestValidator : AbstractValidator<CreateToolEquipmentItemRequest>
{
    public CreateToolEquipmentItemRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Debe seleccionar una categoría válida.");

        RuleFor(x => x.ItemCode)
            .NotEmpty().WithMessage("El código del artículo o herramienta es obligatorio.")
            .MaximumLength(50).WithMessage("El código no puede exceder 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del artículo o equipo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.CommercialValue)
            .GreaterThanOrEqualTo(0).WithMessage("El valor comercial no puede ser negativo.");

        RuleFor(x => x.ReplacementCost)
            .GreaterThanOrEqualTo(0).WithMessage("El costo de reposición no puede ser negativo.");

        When(x => !string.IsNullOrEmpty(x.ImeiNumber), () =>
        {
            RuleFor(x => x.ImeiNumber)
                .Matches(@"^\d{15}$").WithMessage("El número IMEI debe contener exactamente 15 dígitos numéricos.");
        });

        When(x => !string.IsNullOrEmpty(x.PhoneNumber), () =>
        {
            RuleFor(x => x.PhoneNumber)
                .Matches(@"^\d{10}$").WithMessage("El número telefónico debe constar de 10 dígitos.");
        });
    }
}

public class UpdateToolEquipmentItemRequestValidator : AbstractValidator<UpdateToolEquipmentItemRequest>
{
    public UpdateToolEquipmentItemRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El identificador del artículo es inválido.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("La categoría es obligatoria.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del equipo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CreateToolEquipmentAssignmentRequestValidator : AbstractValidator<CreateToolEquipmentAssignmentRequest>
{
    public CreateToolEquipmentAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.AssignmentDate)
            .NotEmpty().WithMessage("La fecha de asignación es obligatoria.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Debe especificar al menos un artículo o herramienta para asignar.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ToolEquipmentItemId)
                .GreaterThan(0).WithMessage("El identificador del artículo es inválido.");

            item.RuleFor(i => i.QuantityAssigned)
                .GreaterThan(0).WithMessage("La cantidad asignada debe ser mayor a 0.");

            item.RuleFor(i => i.UnitCost)
                .GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        });
    }
}

public class ReturnToolEquipmentAssignmentRequestValidator : AbstractValidator<ReturnToolEquipmentAssignmentRequest>
{
    public ReturnToolEquipmentAssignmentRequestValidator()
    {
        RuleFor(x => x.AssignmentId)
            .GreaterThan(0).WithMessage("El identificador del resguardo es inválido.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.ActualReturnDate)
            .NotEmpty().WithMessage("La fecha de devolución es obligatoria.");

        RuleFor(x => x.ReturnedItems)
            .NotEmpty().WithMessage("Debe especificar los artículos recibidos.");
    }
}

public class TransferCustodyRequestValidator : AbstractValidator<TransferCustodyRequest>
{
    public TransferCustodyRequestValidator()
    {
        RuleFor(x => x.AssignmentId)
            .GreaterThan(0).WithMessage("El identificador del resguardo es obligatorio.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo del cambio de responsable es obligatorio.")
            .MaximumLength(300).WithMessage("El motivo no puede exceder 300 caracteres.");
    }
}

public class CreateVehicleAccessoryAuditRequestValidator : AbstractValidator<CreateVehicleAccessoryAuditRequest>
{
    public CreateVehicleAccessoryAuditRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("El identificador de la unidad es obligatorio.");

        RuleFor(x => x.InspectorEmployeeId)
            .GreaterThan(0).WithMessage("El inspector responsable de la auditoría es obligatorio.");

        RuleFor(x => x.AuditDate)
            .NotEmpty().WithMessage("La fecha de auditoría es obligatoria.");
    }
}
