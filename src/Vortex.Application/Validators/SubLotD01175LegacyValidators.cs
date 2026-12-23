using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SavePayrollAnnualProvisionReportLegacyRequestValidator : AbstractValidator<SavePayrollAnnualProvisionReportLegacyRequest>
{
    public SavePayrollAnnualProvisionReportLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Rfc).NotEmpty().MaximumLength(20);
        RuleFor(x => x.FiscalScheme).InclusiveBetween(1, 3);
        RuleFor(x => x.ChristmasBonusAnnualTotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VacationAnnualTotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VacationBonusAnnualTotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.SeniorityPremiumAnnualTotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EmployerImssAnnualTotal).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InfonavitIsnAnnualTotal).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollOrdinaryStampRecordLegacyRequestValidator : AbstractValidator<SavePayrollOrdinaryStampRecordLegacyRequest>
{
    public SavePayrollOrdinaryStampRecordLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.LiquidationId).GreaterThan(0);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.NetTotalAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollAguinaldoStampRecordLegacyRequestValidator : AbstractValidator<SavePayrollAguinaldoStampRecordLegacyRequest>
{
    public SavePayrollAguinaldoStampRecordLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.LiquidationId).GreaterThan(0);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AguinaldoAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SavePayrollDepartmentConceptLegacyRequestValidator : AbstractValidator<SavePayrollDepartmentConceptLegacyRequest>
{
    public SavePayrollDepartmentConceptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodTypeId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.PayrollConceptName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
    }
}

public sealed class SavePayrollWorkerDeptConceptLegacyRequestValidator : AbstractValidator<SavePayrollWorkerDeptConceptLegacyRequest>
{
    public SavePayrollWorkerDeptConceptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PeriodTypeId).GreaterThan(0);
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.DepartmentName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(160);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
    }
}

public sealed class SavePayrollVariabilityImssLegacyRequestValidator : AbstractValidator<SavePayrollVariabilityImssLegacyRequest>
{
    public SavePayrollVariabilityImssLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100);
        RuleFor(x => x.BimesterNumber).InclusiveBetween(1, 6);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SocialSecurityNumberNss).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CurrentSbc).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AdjustedSbc).GreaterThanOrEqualTo(0m);
    }
}

public sealed class ApplyPayrollVariabilityBatchLegacyRequestValidator : AbstractValidator<ApplyPayrollVariabilityBatchLegacyRequest>
{
    public ApplyPayrollVariabilityBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.BimesterNumber).InclusiveBetween(1, 6);
    }
}
