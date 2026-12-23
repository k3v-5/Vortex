using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateOrResumeAiAgentSessionRequestValidator : AbstractValidator<CreateOrResumeAiAgentSessionRequest>
{
    public CreateOrResumeAiAgentSessionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.OriginScreen).MaximumLength(80);
    }
}

public class SendAiAgentMessageRequestValidator : AbstractValidator<SendAiAgentMessageRequest>
{
    public SendAiAgentMessageRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.SessionId).GreaterThan(0).WithMessage("El identificador de la sesión de chat es obligatorio.");
        RuleFor(x => x.MessageText).NotEmpty().WithMessage("El mensaje no puede estar vacío.").MaximumLength(4000);
    }
}

public class ClearAiAgentChatRequestValidator : AbstractValidator<ClearAiAgentChatRequest>
{
    public ClearAiAgentChatRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
    }
}

public class AnnualAdjustmentRecalcRequestValidator : AbstractValidator<AnnualAdjustmentRecalcRequest>
{
    public AnnualAdjustmentRecalcRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
    }
}

public class UpdateAnnualAdjustmentAppliesRequestValidator : AbstractValidator<UpdateAnnualAdjustmentAppliesRequest>
{
    public UpdateAnnualAdjustmentAppliesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
    }
}

public class UpdateAnnualAdjustmentCauseRequestValidator : AbstractValidator<UpdateAnnualAdjustmentCauseRequest>
{
    public UpdateAnnualAdjustmentCauseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.CauseCode).GreaterThanOrEqualTo(0).WithMessage("El código de causa es inválido.");
    }
}

public class UpdateAnnualAdjustmentTaxableBaseRequestValidator : AbstractValidator<UpdateAnnualAdjustmentTaxableBaseRequest>
{
    public UpdateAnnualAdjustmentTaxableBaseRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.TaxableBaseAmount).GreaterThanOrEqualTo(0m).WithMessage("La base gravada acumulada no puede ser negativa.");
    }
}

public class WarehouseProductAuthorizationRequestValidator : AbstractValidator<WarehouseProductAuthorizationRequest>
{
    public WarehouseProductAuthorizationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
    }
}
