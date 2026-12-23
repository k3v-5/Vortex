using FluentValidation;
using Vortex.Application.Features.SavingsAndLoans.DTOs;

namespace Vortex.Application.Features.SavingsAndLoans.Validators;

public class CreateOrUpdateSavingsPeriodValidator : AbstractValidator<CreateOrUpdateSavingsPeriodRequest>
{
    public CreateOrUpdateSavingsPeriodValidator()
    {
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("El código del periodo es obligatorio.")
            .MaximumLength(50).WithMessage("El código del periodo no debe exceder 50 caracteres.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(150).WithMessage("La descripción no debe exceder 150 caracteres.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

        RuleFor(x => x.MaxMonthlySavingsAmount)
            .GreaterThan(0)
            .WithMessage("El monto máximo mensual de ahorro debe ser mayor a cero.");
    }
}

public class EnrollWorkerSavingsValidator : AbstractValidator<EnrollWorkerSavingsRequest>
{
    public EnrollWorkerSavingsValidator()
    {
        RuleFor(x => x.SavingsPeriodId)
            .GreaterThan(0).WithMessage("El periodo de caja de ahorro es obligatorio.");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("El identificador del trabajador es obligatorio.");

        RuleFor(x => x.WorkerFullName)
            .NotEmpty().WithMessage("El nombre del colaborador es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no debe exceder 200 caracteres.");

        RuleFor(x => x.BiweeklyContributionAmount)
            .GreaterThan(0).WithMessage("La aportación quincenal debe ser mayor a cero.");
    }
}

public class RegisterSavingsContributionValidator : AbstractValidator<RegisterSavingsContributionRequest>
{
    public RegisterSavingsContributionValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0).WithMessage("La cuenta de ahorro es obligatoria.");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("El identificador del trabajador es obligatorio.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("El monto de la aportación debe ser mayor a cero.");

        RuleFor(x => x.ContributionType)
            .NotEmpty().WithMessage("El tipo de aportación es obligatorio.");
    }
}

public class ApplySavingsLoanValidator : AbstractValidator<ApplySavingsLoanRequest>
{
    public ApplySavingsLoanValidator()
    {
        RuleFor(x => x.AccountId)
            .GreaterThan(0).WithMessage("La cuenta de ahorro es obligatoria.");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("El trabajador es obligatorio.");

        RuleFor(x => x.PrincipalAmount)
            .GreaterThan(0).WithMessage("El monto del préstamo debe ser mayor a cero.");

        RuleFor(x => x.NumberOfInstallments)
            .InclusiveBetween(2, 48).WithMessage("El número de quincenas debe estar entre 2 y 48.");
    }
}

public class AuthorizeSavingsLoanRequestValidator : AbstractValidator<AuthorizeSavingsLoanRequest>
{
    public AuthorizeSavingsLoanRequestValidator()
    {
        RuleFor(x => x.LoanId)
            .GreaterThan(0).WithMessage("El identificador del préstamo es obligatorio.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El nombre o usuario que dictamina es obligatorio.");
    }
}

public class RegisterLoanPaymentValidator : AbstractValidator<RegisterLoanPaymentRequest>
{
    public RegisterLoanPaymentValidator()
    {
        RuleFor(x => x.LoanId)
            .GreaterThan(0).WithMessage("El préstamo es obligatorio.");

        RuleFor(x => x.AmountPaid)
            .GreaterThan(0).WithMessage("El monto pagado debe ser mayor a cero.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("El método de pago es obligatorio.");
    }
}

public class CreateEconomicSupportValidator : AbstractValidator<CreateEconomicSupportRequest>
{
    public CreateEconomicSupportValidator()
    {
        RuleFor(x => x.SupportCode)
            .NotEmpty().WithMessage("El código del apoyo es obligatorio.")
            .MaximumLength(50).WithMessage("El código del apoyo no debe superar 50 caracteres.");

        RuleFor(x => x.WorkerId)
            .GreaterThan(0).WithMessage("El trabajador beneficiario es obligatorio.");

        RuleFor(x => x.SupportType)
            .NotEmpty().WithMessage("El tipo de apoyo es obligatorio.");

        RuleFor(x => x.TotalAmountApproved)
            .GreaterThan(0).WithMessage("El monto aprobado debe ser mayor a cero.");
    }
}

public class CreateOrUpdateSupplierAgreementValidator : AbstractValidator<CreateOrUpdateSupplierAgreementRequest>
{
    public CreateOrUpdateSupplierAgreementValidator()
    {
        RuleFor(x => x.AgreementCode)
            .NotEmpty().WithMessage("El código del convenio es obligatorio.")
            .MaximumLength(50).WithMessage("El código no debe exceder 50 caracteres.");

        RuleFor(x => x.SupplierName)
            .NotEmpty().WithMessage("El nombre del proveedor es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre del proveedor no debe exceder 200 caracteres.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate).WithMessage("La fecha de vencimiento debe ser posterior a la de inicio.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría del convenio es obligatoria.");
    }
}
