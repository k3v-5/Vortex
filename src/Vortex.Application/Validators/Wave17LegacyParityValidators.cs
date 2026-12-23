using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class JournalVoucherImportWave17RequestValidator : AbstractValidator<JournalVoucherImportWave17Request>
{
    public JournalVoucherImportWave17RequestValidator()
    {
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TotalDebits).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalCredits).Equal(x => x.TotalDebits).WithMessage("Cargos y abonos de poliza deben cuadrar.");
    }
}

public sealed class PhysicalCyclicAuditWave17RequestValidator : AbstractValidator<PhysicalCyclicAuditWave17Request>
{
    public PhysicalCyclicAuditWave17RequestValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.CountedPhysicalStock).GreaterThanOrEqualTo(0m).WithMessage("Ingrese una cantidad Correcta!");
    }
}

public sealed class TreasuryIncomeExpenseWave17RequestValidator : AbstractValidator<TreasuryIncomeExpenseWave17Request>
{
    public TreasuryIncomeExpenseWave17RequestValidator()
    {
        RuleFor(x => x.BankAccountId).GreaterThan(0);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(80);
    }
}

public sealed class DriverLiquidationGuardWave17RequestValidator : AbstractValidator<DriverLiquidationGuardWave17Request>
{
    public DriverLiquidationGuardWave17RequestValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.SelectedPolicyIds).NotEmpty().WithMessage("Debe seleccionar al menos una poliza para mandar imprimir");
        RuleFor(x => x.RealKmCaptured).GreaterThan(0m).WithMessage("No se tiene Capturados KMS Reales de la(s) bitacora(s) a liquidar.");
    }
}

public sealed class PortalLoginKpiAuditWave17RequestValidator : AbstractValidator<PortalLoginKpiAuditWave17Request>
{
    public PortalLoginKpiAuditWave17RequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MaximumLength(100);
    }
}
