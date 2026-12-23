using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SavePayrollSeveranceRayaLineLegacyRequestValidator : AbstractValidator<SavePayrollSeveranceRayaLineLegacyRequest>
{
    public SavePayrollSeveranceRayaLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalScheme).InclusiveBetween(1, 3);
        RuleFor(x => x.PeriodEndUtc).GreaterThanOrEqualTo(x => x.PeriodStartUtc);
        RuleFor(x => x.OrdinaryPerceptions).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.IndemnityPerceptions).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OrdinaryIsrRetained).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.IndemnityIsrRetained).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OtherDeductions).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollSeveranceEmployerObligationLegacyRequestValidator : AbstractValidator<SavePayrollSeveranceEmployerObligationLegacyRequest>
{
    public SavePayrollSeveranceEmployerObligationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalScheme).InclusiveBetween(1, 3);
        RuleFor(x => x.PeriodEndUtc).GreaterThanOrEqualTo(x => x.PeriodStartUtc);
        RuleFor(x => x.ImssEmployerAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InfonavitEmployerAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.StatePayrollTaxAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.SarRetirementAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OtherEmployerObligations).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollSeveranceConceptByDeptPeriodLegacyRequestValidator : AbstractValidator<SavePayrollSeveranceConceptByDeptPeriodLegacyRequest>
{
    public SavePayrollSeveranceConceptByDeptPeriodLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodTypeId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
    }
}

public sealed class SavePayrollSeveranceConceptByDateLegacyRequestValidator : AbstractValidator<SavePayrollSeveranceConceptByDateLegacyRequest>
{
    public SavePayrollSeveranceConceptByDateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.MonthNumber).InclusiveBetween(1, 12);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(160);
    }
}

public sealed class SavePayrollRegularListaRayaLineLegacyRequestValidator : AbstractValidator<SavePayrollRegularListaRayaLineLegacyRequest>
{
    public SavePayrollRegularListaRayaLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalScheme).InclusiveBetween(1, 3);
        RuleFor(x => x.RegularSalaryPerceptions).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.OtherPerceptions).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.WithheldIsrAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ImssEmployeeAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollProvisionReportLineLegacyRequestValidator : AbstractValidator<SavePayrollProvisionReportLineLegacyRequest>
{
    public SavePayrollProvisionReportLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalScheme).InclusiveBetween(1, 3);
        RuleFor(x => x.ChristmasBonusProvision).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VacationProvision).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VacationBonusProvision).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.SeniorityPremiumProvision).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EmployerImssProvision).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InfonavitAndIsnProvision).GreaterThanOrEqualTo(0m);
    }
}
