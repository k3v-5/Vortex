using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveAccountingCxpApplicationRequestValidator : AbstractValidator<SaveAccountingCxpApplicationRequest>
{
    public SaveAccountingCxpApplicationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.AppliedAmount).GreaterThan(0m);
        RuleFor(x => x.ApplicationType).NotEmpty().MaximumLength(50);
    }
}

public sealed class BatchApplyCxpAccountingRequestValidator : AbstractValidator<BatchApplyCxpAccountingRequest>
{
    public BatchApplyCxpAccountingRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ApplicationIds).NotNull();
    }
}

public sealed class ApplyCxpToOrderRequestValidator : AbstractValidator<ApplyCxpToOrderRequest>
{
    public ApplyCxpToOrderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ServiceOrderId).GreaterThan(0).WithMessage("Se debe seleccionar el pedido antes de relacionar una CXP.");
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0).WithMessage("Favor de seleccionar una CXP.");
        RuleFor(x => x.AppliedAmount).GreaterThan(0m).WithMessage("El monto debe de ser mayor a 0.");
    }
}

public sealed class RemoveCxpOrderApplicationRequestValidator : AbstractValidator<RemoveCxpOrderApplicationRequest>
{
    public RemoveCxpOrderApplicationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ApplicationId).GreaterThan(0);
    }
}

public sealed class SaveToolAccessoryTypeRequestValidator : AbstractValidator<SaveToolAccessoryTypeRequest>
{
    public SaveToolAccessoryTypeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(180);
    }
}

public sealed class SaveToolAccessoryHeaderRequestValidator : AbstractValidator<SaveToolAccessoryHeaderRequest>
{
    public SaveToolAccessoryHeaderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TypeId).GreaterThan(0).WithMessage("Es necesario elegir un Tipo y SubTipo");
        RuleFor(x => x.SubTypeId).GreaterThan(0).WithMessage("Es necesario elegir un Tipo y SubTipo");
    }
}

public sealed class AddToolAccessoryDetailRequestValidator : AbstractValidator<AddToolAccessoryDetailRequest>
{
    public AddToolAccessoryDetailRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.HeaderId).GreaterThan(0);
        RuleFor(x => x.WorkerId).GreaterThan(0).WithMessage("Selecciona un Trabajador y una Unidad");
        RuleFor(x => x.UnitId).GreaterThan(0).WithMessage("Selecciona un Trabajador y una Unidad");
    }
}

public sealed class SetToolAccessoryProductQuantityRequestValidator : AbstractValidator<SetToolAccessoryProductQuantityRequest>
{
    public SetToolAccessoryProductQuantityRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0m);
    }
}

public sealed class ApplyToolAccessoryDetailRequestValidator : AbstractValidator<ApplyToolAccessoryDetailRequest>
{
    public ApplyToolAccessoryDetailRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
    }
}

public sealed class ReturnToolAccessoryProductRequestValidator : AbstractValidator<ReturnToolAccessoryProductRequest>
{
    public ReturnToolAccessoryProductRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
    }
}

public sealed class GroupToolAccessoriesRequestValidator : AbstractValidator<GroupToolAccessoriesRequest>
{
    public GroupToolAccessoriesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailIds)
            .NotNull()
            .Must(ids => ids != null && ids.Count >= 2)
            .WithMessage("Selecciona al menos 2 asignaciones");
        RuleFor(x => x.TargetWorkerId).GreaterThan(0).WithMessage("Debe seleccionar un responsable para agrupar las asignaciones");
    }
}

public sealed class ChangeToolAccessoryResponsibleRequestValidator : AbstractValidator<ChangeToolAccessoryResponsibleRequest>
{
    public ChangeToolAccessoryResponsibleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DetailId).GreaterThan(0);
        RuleFor(x => x.NewWorkerId).GreaterThan(0).WithMessage("Debe seleccionar un nuevo responsable");
    }
}
