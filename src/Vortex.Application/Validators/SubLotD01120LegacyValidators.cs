using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateActionPlanKanbanCardRequestValidator : AbstractValidator<CreateActionPlanKanbanCardRequest>
{
    public CreateActionPlanKanbanCardRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(250);
        RuleFor(x => x.Status)
            .Must(s => s is "Por Desarrollar" or "Desarrollando" or "Finalizado")
            .WithMessage("Estatus Kanban inválido.");
    }
}

public class TransitionActionPlanKanbanCardRequestValidator : AbstractValidator<TransitionActionPlanKanbanCardRequest>
{
    public TransitionActionPlanKanbanCardRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Direction)
            .Must(d => !string.IsNullOrWhiteSpace(d))
            .WithMessage("Dirección requerida.");
    }
}

public class SaveFixedAssetTemplateRequestValidator : AbstractValidator<SaveFixedAssetTemplateRequest>
{
    public SaveFixedAssetTemplateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(10);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(50);
        RuleFor(x => x.AccountingTemplate).MaximumLength(100);
        RuleFor(x => x.AnnualDepreciationRate).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OriginalAcquisitionCost).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ResidualValue).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AccumulatedDepreciation).GreaterThanOrEqualTo(0m);
    }
}

public class SaveIdleUnitWithoutTripStatusRequestValidator : AbstractValidator<SaveIdleUnitWithoutTripStatusRequest>
{
    public SaveIdleUnitWithoutTripStatusRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.UnitStatus).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Observations).MaximumLength(1000);
    }
}

public class ToggleHideOperatorIdleUnitRequestValidator : AbstractValidator<ToggleHideOperatorIdleUnitRequest>
{
    public ToggleHideOperatorIdleUnitRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
    }
}

public class BulkUpdateExternalImportConceptRequestValidator : AbstractValidator<BulkUpdateExternalImportConceptRequest>
{
    public BulkUpdateExternalImportConceptRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ConceptId).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DetailIds).NotNull();
    }
}

public class StageMassiveWorkerSalariesRequestValidator : AbstractValidator<StageMassiveWorkerSalariesRequest>
{
    public StageMassiveWorkerSalariesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FileName).MaximumLength(260);
        RuleFor(x => x.Rows).NotNull();
    }
}

public class ApplyMassiveWorkerSalariesRequestValidator : AbstractValidator<ApplyMassiveWorkerSalariesRequest>
{
    public ApplyMassiveWorkerSalariesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Token).NotEmpty().MaximumLength(600);
    }
}
