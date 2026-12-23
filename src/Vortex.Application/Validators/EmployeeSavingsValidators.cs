using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateSavingsFundCycleValidator : AbstractValidator<CreateSavingsFundCycleDto>
{
    public CreateSavingsFundCycleValidator()
    {
        RuleFor(x => x.CycleCode)
            .NotEmpty().WithMessage("El código del ciclo es obligatorio.")
            .MaximumLength(30).WithMessage("El código no debe exceder 30 caracteres.");

        RuleFor(x => x.CycleName)
            .NotEmpty().WithMessage("El nombre del ciclo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.StartDateUtc)
            .LessThan(x => x.EndDateUtc).WithMessage("La fecha de inicio debe ser anterior a la fecha de fin.");

        RuleFor(x => x.MaxMonthlySavingsAmount)
            .GreaterThan(0).WithMessage("El monto máximo mensual de ahorro debe ser mayor a cero.");

        RuleFor(x => x.AnnualLoanInterestRatePercentage)
            .GreaterThanOrEqualTo(0).WithMessage("La tasa anual de interés no puede ser negativa.");
    }
}

public class UpdateSavingsFundCycleValidator : AbstractValidator<UpdateSavingsFundCycleDto>
{
    public UpdateSavingsFundCycleValidator()
    {
        RuleFor(x => x.CycleName)
            .NotEmpty().WithMessage("El nombre del ciclo es obligatorio.");

        RuleFor(x => x.MaxMonthlySavingsAmount)
            .GreaterThan(0).WithMessage("El monto máximo mensual de ahorro debe ser mayor a cero.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus del ciclo es obligatorio.");
    }
}

public class EnrollEmployeeSavingsAccountValidator : AbstractValidator<EnrollEmployeeSavingsAccountDto>
{
    public EnrollEmployeeSavingsAccountValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El trabajador es obligatorio.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre del trabajador es obligatorio.");

        RuleFor(x => x.SavingsCycleId)
            .GreaterThan(0).WithMessage("El ciclo de caja de ahorro es obligatorio.");

        RuleFor(x => x.SavingsDeductionType)
            .Must(t => t == "MONTO_FIJO" || t == "PORCENTAJE_SUELDO")
            .WithMessage("El tipo de deducción debe ser MONTO_FIJO o PORCENTAJE_SUELDO.");

        RuleFor(x => x.ScheduledDeductionAmount)
            .GreaterThan(0).WithMessage("La cuota programada de ahorro debe ser mayor a cero.");
    }
}

public class UpdateEmployeeSavingsAccountValidator : AbstractValidator<UpdateEmployeeSavingsAccountDto>
{
    public UpdateEmployeeSavingsAccountValidator()
    {
        RuleFor(x => x.SavingsDeductionType)
            .Must(t => t == "MONTO_FIJO" || t == "PORCENTAJE_SUELDO")
            .WithMessage("El tipo de deducción debe ser MONTO_FIJO o PORCENTAJE_SUELDO.");

        RuleFor(x => x.ScheduledDeductionAmount)
            .GreaterThanOrEqualTo(0).WithMessage("La cuota programada de ahorro no puede ser negativa.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus de la cuenta es obligatorio.");
    }
}

public class CreateSavingsBeneficiaryValidator : AbstractValidator<CreateSavingsBeneficiaryDto>
{
    public CreateSavingsBeneficiaryValidator()
    {
        RuleFor(x => x.SavingsAccountId)
            .GreaterThan(0).WithMessage("La cuenta de ahorro es obligatoria.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("El nombre del beneficiario es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no debe exceder 150 caracteres.");

        RuleFor(x => x.Relationship)
            .NotEmpty().WithMessage("El parentesco es obligatorio.");

        RuleFor(x => x.AllocationPercentage)
            .InclusiveBetween(1, 100).WithMessage("El porcentaje de asignación debe estar entre 1% y 100%.");
    }
}

public class CreateSavingsContributionValidator : AbstractValidator<CreateSavingsContributionDto>
{
    public CreateSavingsContributionValidator()
    {
        RuleFor(x => x.SavingsAccountId)
            .GreaterThan(0).WithMessage("La cuenta de ahorro es obligatoria.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El trabajador es obligatorio.");

        RuleFor(x => x.ContributionAmount)
            .GreaterThan(0).WithMessage("El monto de la aportación debe ser mayor a cero.");

        RuleFor(x => x.ContributionType)
            .NotEmpty().WithMessage("El tipo de aportación es obligatorio.");

        RuleFor(x => x.PaymentModule)
            .NotEmpty().WithMessage("El módulo de pago es obligatorio.");
    }
}

public class RequestSavingsLoanValidator : AbstractValidator<RequestSavingsLoanDto>
{
    public RequestSavingsLoanValidator()
    {
        RuleFor(x => x.SavingsAccountId)
            .GreaterThan(0).WithMessage("La cuenta de ahorro es obligatoria.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El trabajador es obligatorio.");

        RuleFor(x => x.PrincipalAmount)
            .GreaterThan(0).WithMessage("El monto solicitado debe ser mayor a cero.");

        RuleFor(x => x.TermInstallmentsCount)
            .GreaterThan(0).WithMessage("El número de amortizaciones debe ser mayor a cero.");

        RuleFor(x => x.DeductionPeriodicity)
            .NotEmpty().WithMessage("La periodicidad de descuento es obligatoria.");

        RuleFor(x => x.LoanType)
            .NotEmpty().WithMessage("El tipo de préstamo es obligatorio.");
    }
}

public class AuthorizeSavingsLoanValidator : AbstractValidator<AuthorizeSavingsLoanDto>
{
    public AuthorizeSavingsLoanValidator()
    {
        RuleFor(x => x.CommitteeRole)
            .Must(r => r == "PRESIDENTE" || r == "TESORERO" || r == "COMISARIO")
            .WithMessage("El rol del comité debe ser PRESIDENTE, TESORERO o COMISARIO.");

        RuleFor(x => x.ApproverUserId)
            .NotEmpty().WithMessage("El identificador del firmante es obligatorio.");

        RuleFor(x => x.Decision)
            .Must(d => d == "APROBADO" || d == "RECHAZADO")
            .WithMessage("La decisión debe ser APROBADO o RECHAZADO.");
    }
}

public class DisburseSavingsLoanValidator : AbstractValidator<DisburseSavingsLoanDto>
{
    public DisburseSavingsLoanValidator()
    {
        RuleFor(x => x.DisbursementMethod)
            .NotEmpty().WithMessage("El método de dispersión es obligatorio.");
    }
}

public class RecordSavingsLoanPaymentValidator : AbstractValidator<RecordSavingsLoanPaymentDto>
{
    public RecordSavingsLoanPaymentValidator()
    {
        RuleFor(x => x.SavingsLoanId)
            .GreaterThan(0).WithMessage("El préstamo es obligatorio.");

        RuleFor(x => x.PrincipalAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El monto de capital no puede ser negativo.");

        RuleFor(x => x.InterestAmount)
            .GreaterThanOrEqualTo(0).WithMessage("El monto de interés no puede ser negativo.");

        RuleFor(x => x.PaymentSource)
            .NotEmpty().WithMessage("La fuente de pago es obligatoria.");
    }
}
