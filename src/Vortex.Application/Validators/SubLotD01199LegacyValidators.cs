using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class ChangeDispatchShipmentDateLegacyRequestValidator : AbstractValidator<ChangeDispatchShipmentDateLegacyRequest>
{
    public ChangeDispatchShipmentDateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AdvanceId).GreaterThan(0).WithMessage("Ocurrió un error al obtener información, contacte a soporte.");
        RuleFor(x => x.OriginType).NotEmpty().WithMessage("Ocurrió un error al obtener información, contacte a soporte.");
    }
}

public class GenerateUnitDepreciationPolicyLegacyRequestValidator : AbstractValidator<GenerateUnitDepreciationPolicyLegacyRequest>
{
    public GenerateUnitDepreciationPolicyLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.AssetId).GreaterThan(0).WithMessage("AssetId debe ser mayor a 0.");
        RuleFor(x => x.AssetIdentifier).NotEmpty().MaximumLength(80);
        RuleFor(x => x.AcquisitionCostMoi).GreaterThan(0m);
        RuleFor(x => x.AnnualRatePercentage).GreaterThan(0m).LessThanOrEqualTo(100m);
    }
}

public class GenerateReorderRequisitionLegacyRequestValidator : AbstractValidator<GenerateReorderRequisitionLegacyRequest>
{
    public GenerateReorderRequisitionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("CompanyId debe ser mayor a 0.");
        RuleFor(x => x.RequesterId).GreaterThan(0).WithMessage("Seleccione un solicitante");
        RuleFor(x => x.DestinationType).NotEmpty().WithMessage("Seleccione un destino");
        RuleFor(x => x.Lines).NotNull().NotEmpty().WithMessage("Debe seleccionar al menos un artículo.");
    }
}
