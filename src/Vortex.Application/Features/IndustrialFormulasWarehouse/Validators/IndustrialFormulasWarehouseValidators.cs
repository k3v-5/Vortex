using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.IndustrialFormulasWarehouse.Validators;

public class CreateIndustrialFormulaRequestValidator : AbstractValidator<CreateIndustrialFormulaRequest>
{
    public CreateIndustrialFormulaRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de la fórmula es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe superar 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre o descripción de la fórmula es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no debe superar 200 caracteres.");

        RuleFor(x => x.OutputProductId)
            .GreaterThan(0).WithMessage("Debe seleccionar un producto terminado o compuesto válido.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad base de producción debe ser mayor a cero.");

        RuleFor(x => x.Details)
            .NotEmpty().WithMessage("La fórmula debe contener al menos un insumo en su composición (BOM).");

        RuleForEach(x => x.Details).ChildRules(detail =>
        {
            detail.RuleFor(d => d.IngredientProductId)
                .GreaterThan(0).WithMessage("El insumo seleccionado debe ser válido.");
            detail.RuleFor(d => d.RequiredQuantity)
                .GreaterThan(0).WithMessage("La cantidad requerida del insumo debe ser mayor a cero.");
            detail.RuleFor(d => d.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("El precio unitario no puede ser negativo.");
            detail.RuleFor(d => d.ConversionFactor)
                .GreaterThan(0).WithMessage("El factor de conversión debe ser mayor a cero.");
        });
    }
}

public class CreateProductionBatchMixRequestValidator : AbstractValidator<CreateProductionBatchMixRequest>
{
    public CreateProductionBatchMixRequestValidator()
    {
        RuleFor(x => x.FormulaId)
            .GreaterThan(0).WithMessage("Debe seleccionar una fórmula de producción válida.");

        RuleFor(x => x.TargetProductId)
            .GreaterThan(0).WithMessage("Debe especificar el producto a producir.");

        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("Debe seleccionar el almacén donde se procesará la revoltura.");

        RuleFor(x => x.ScheduledQuantity)
            .GreaterThan(0).WithMessage("La cantidad programada para mezcla debe ser mayor a cero.");

        RuleFor(x => x.PreparationDate)
            .NotEmpty().WithMessage("La fecha programada de preparación es obligatoria.");
    }
}

public class ConfirmMixPreparationRequestValidator : AbstractValidator<ConfirmMixPreparationRequest>
{
    public ConfirmMixPreparationRequestValidator()
    {
        RuleFor(x => x.ConfirmedQuantity)
            .GreaterThan(0).WithMessage("La cantidad confirmada final debe ser mayor a cero.");
    }
}

public class CreateProductKitMasterRequestValidator : AbstractValidator<CreateProductKitMasterRequest>
{
    public CreateProductKitMasterRequestValidator()
    {
        RuleFor(x => x.KitCode)
            .NotEmpty().WithMessage("El código del kit es obligatorio.")
            .MaximumLength(50).WithMessage("El código del kit no debe superar 50 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del kit es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe superar 150 caracteres.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("El kit debe tener al menos un artículo o componente.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .GreaterThan(0).WithMessage("Debe seleccionar un producto válido para el kit.");
            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("La cantidad del artículo en el kit debe ser mayor a cero.");
            item.RuleFor(i => i.UnitCost)
                .GreaterThanOrEqualTo(0).WithMessage("El costo unitario no puede ser negativo.");
        });
    }
}

public class CreateWarrantyCardCgiRequestValidator : AbstractValidator<CreateWarrantyCardCgiRequest>
{
    public CreateWarrantyCardCgiRequestValidator()
    {
        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("El número de tarjeta o certificado CGI es obligatorio.")
            .MaximumLength(50).WithMessage("El número de tarjeta no debe exceder 50 caracteres.");

        RuleFor(x => x.ActivationDate)
            .NotEmpty().WithMessage("La fecha de activación es obligatoria.");
    }
}

public class CreateLabelThermalTemplateRequestValidator : AbstractValidator<CreateLabelThermalTemplateRequest>
{
    public CreateLabelThermalTemplateRequestValidator()
    {
        RuleFor(x => x.TemplateName)
            .NotEmpty().WithMessage("El nombre de la plantilla de etiqueta es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe superar 150 caracteres.");

        RuleFor(x => x.LabelType)
            .NotEmpty().WithMessage("El tipo de etiqueta es obligatorio (ZPL, EPL, PDF, BARCODE).");

        RuleFor(x => x.WidthMm)
            .GreaterThan(0).WithMessage("El ancho de la etiqueta debe ser mayor a cero.");

        RuleFor(x => x.HeightMm)
            .GreaterThan(0).WithMessage("El alto de la etiqueta debe ser mayor a cero.");
    }
}

public class UpdateReorderParametersRequestValidator : AbstractValidator<UpdateReorderParametersRequest>
{
    public UpdateReorderParametersRequestValidator()
    {
        RuleFor(x => x.MinimumStock)
            .GreaterThanOrEqualTo(0).WithMessage("El stock mínimo no puede ser negativo.");

        RuleFor(x => x.MaximumStock)
            .GreaterThan(x => x.MinimumStock).WithMessage("El stock máximo debe ser mayor al stock mínimo.");

        RuleFor(x => x.ReorderPoint)
            .GreaterThanOrEqualTo(x => x.MinimumStock).WithMessage("El punto de reorden no puede ser inferior al stock mínimo.")
            .LessThanOrEqualTo(x => x.MaximumStock).WithMessage("El punto de reorden no puede ser superior al stock máximo.");
    }
}


public class SaveLegacyWarrantyCardCgiRequestValidator : AbstractValidator<SaveLegacyWarrantyCardCgiRequest>
{
    public SaveLegacyWarrantyCardCgiRequestValidator()
    {
        RuleFor(x => x.CardNumber)
            .NotEmpty().WithMessage("El número de tarjeta o certificado CGI es obligatorio.")
            .MaximumLength(50).WithMessage("El número de tarjeta no debe exceder 50 caracteres.");
    }
}
