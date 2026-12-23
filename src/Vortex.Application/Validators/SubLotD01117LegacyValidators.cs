using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class GenerateDeathBenefitSupportLegacyRequestValidator : AbstractValidator<GenerateDeathBenefitSupportLegacyRequest>
{
    public GenerateDeathBenefitSupportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TotalAmount).GreaterThan(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        When(x => x.OperatorsCountOverride.HasValue, () =>
            RuleFor(x => x.OperatorsCountOverride!.Value).GreaterThan(0));
    }
}

public class CancelDeathBenefitSupportLegacyRequestValidator : AbstractValidator<CancelDeathBenefitSupportLegacyRequest>
{
    public CancelDeathBenefitSupportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class StartCyclicAuditCountLegacyRequestValidator : AbstractValidator<StartCyclicAuditCountLegacyRequest>
{
    public StartCyclicAuditCountLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AuditId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateCyclicAuditSingleLineLegacyRequestValidator : AbstractValidator<UpdateCyclicAuditSingleLineLegacyRequest>
{
    public UpdateCyclicAuditSingleLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AuditId).GreaterThan(0);
        RuleFor(x => x.LineId).GreaterThan(0);
        RuleFor(x => x.CountedQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class BulkImportCyclicAuditCountsLegacyRequestValidator : AbstractValidator<BulkImportCyclicAuditCountsLegacyRequest>
{
    public BulkImportCyclicAuditCountsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AuditId).GreaterThan(0);
        RuleFor(x => x.Items).NotNull().NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Count1).GreaterThanOrEqualTo(0m);
            item.RuleFor(i => i.Count2).GreaterThanOrEqualTo(0m);
            item.RuleFor(i => i.CountedQuantity).GreaterThanOrEqualTo(0m);
        });
    }
}

public class CloseCyclicAuditLegacyRequestValidator : AbstractValidator<CloseCyclicAuditLegacyRequest>
{
    public CloseCyclicAuditLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AuditId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SimulateAltaPrestamoLegacyRequestValidator : AbstractValidator<SimulateAltaPrestamoLegacyRequest>
{
    public SimulateAltaPrestamoLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
        RuleFor(x => x.InstallmentsCount).GreaterThan(0).LessThanOrEqualTo(260);
        RuleFor(x => x.Frequency).NotEmpty().Must(f =>
            string.Equals(f.Trim(), "QUINCENAL", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(f.Trim(), "SEMANAL", StringComparison.OrdinalIgnoreCase))
            .WithMessage("La frecuencia debe ser QUINCENAL o SEMANAL.");
        When(x => x.InterestRatePercentageOverride.HasValue, () =>
            RuleFor(x => x.InterestRatePercentageOverride!.Value).GreaterThanOrEqualTo(0m));
    }
}

public class SaveAltaPrestamoLegacyRequestValidator : AbstractValidator<SaveAltaPrestamoLegacyRequest>
{
    public SaveAltaPrestamoLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.RequestedAmount).GreaterThan(0m);
        RuleFor(x => x.InstallmentsCount).GreaterThan(0).LessThanOrEqualTo(260);
        RuleFor(x => x.Frequency).NotEmpty().Must(f =>
            string.Equals(f.Trim(), "QUINCENAL", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(f.Trim(), "SEMANAL", StringComparison.OrdinalIgnoreCase))
            .WithMessage("La frecuencia debe ser QUINCENAL o SEMANAL.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class AuthorizeOrCancelTrafficExpensesLegacyRequestValidator : AbstractValidator<AuthorizeOrCancelTrafficExpensesLegacyRequest>
{
    public AuthorizeOrCancelTrafficExpensesLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Items).NotNull().NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.Id).GreaterThan(0);
            item.RuleFor(i => i.OriginCode).NotEmpty().Must(o =>
                o == "GC" || o == "AT" || o == "AA")
                .WithMessage("El origen debe ser GC, AT o AA.");
        });
    }
}
