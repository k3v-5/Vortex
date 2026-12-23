using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class TreasuryComplementReconcileAccountingWave23RequestValidator : AbstractValidator<TreasuryComplementReconcileAccountingWave23Request>
{
    public TreasuryComplementReconcileAccountingWave23RequestValidator()
    {
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.OperationKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AllyTollAgreementConfigWave23RequestValidator : AbstractValidator<AllyTollAgreementConfigWave23Request>
{
    public AllyTollAgreementConfigWave23RequestValidator()
    {
        RuleFor(x => x.AllyId).NotNull().GreaterThan(0)
            .WithMessage("Es necesario seleccionar un Aliado.");
        RuleFor(x => x.AgreementId).NotNull().GreaterThan(0)
            .WithMessage("Es necesario seleccionar un convenio.");
        RuleFor(x => x.TollBoothCode).NotEmpty()
            .WithMessage("El campo caseta es obligatorio.");
        RuleFor(x => x.Amount).GreaterThan(0m)
            .WithMessage("El importe debe ser mayor a cero.");
    }
}

public sealed class TireEntryConditionDamageWave23RequestValidator : AbstractValidator<TireEntryConditionDamageWave23Request>
{
    public TireEntryConditionDamageWave23RequestValidator()
    {
        RuleFor(x => x.ActionType).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SelectedRecordId).NotNull().GreaterThan(0)
            .When(x => string.Equals(x.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Debe seleccionar un registro para poder eliminarlo");
    }
}

public sealed class YardConfigGateEntryExitWave23RequestValidator : AbstractValidator<YardConfigGateEntryExitWave23Request>
{
    public YardConfigGateEntryExitWave23RequestValidator()
    {
        RuleFor(x => x.YardLocationId).GreaterThan(0);
        RuleFor(x => x.MovementKind).NotEmpty().MaximumLength(40);
    }
}

public sealed class WorkshopEcmDieselWarehouseEntryWave23RequestValidator : AbstractValidator<WorkshopEcmDieselWarehouseEntryWave23Request>
{
    public WorkshopEcmDieselWarehouseEntryWave23RequestValidator()
    {
        RuleFor(x => x.ModuleKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ReferenceCode).NotEmpty().MaximumLength(60);
    }
}

public sealed class PayrollCafeteriaUniformSchoolWave23RequestValidator : AbstractValidator<PayrollCafeteriaUniformSchoolWave23Request>
{
    public PayrollCafeteriaUniformSchoolWave23RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.ConceptKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0m);
    }
}
