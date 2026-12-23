using FluentValidation;
using Vortex.Application.Features.OperatorCompensation.Dtos;

namespace Vortex.Application.Features.OperatorCompensation.Validators;

public class CreateWageCategoryValidator : AbstractValidator<CreateWageCategoryRequest>
{
    public CreateWageCategoryValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.CategoryCode).NotEmpty().MaximumLength(50).WithMessage("El código de categoría es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre de la categoría es obligatorio.");
    }
}

public class CreateWageScaleValidator : AbstractValidator<CreateWageScaleRequest>
{
    public CreateWageScaleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50).WithMessage("El código del tabulador es obligatorio.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre del tabulador es obligatorio.");
        RuleFor(x => x.ScaleType).NotEmpty().Must(t => t is "KILOMETER" or "TRIP_FIXED" or "PERCENTAGE_REVENUE" or "COMBINED")
            .WithMessage("Tipo de tabulador inválido.");
    }
}

public class CreateMatrixRuleValidator : AbstractValidator<CreateMatrixRuleRequest>
{
    public CreateMatrixRuleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.WageScaleId).GreaterThan(0).WithMessage("Debe asociarse a un tabulador válido.");
        RuleFor(x => x.RuleName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la regla es obligatorio.");
        RuleFor(x => x.MinKilometers).GreaterThanOrEqualTo(0).WithMessage("El kilometraje mínimo no puede ser negativo.");
        RuleFor(x => x.MaxKilometers).GreaterThan(x => x.MinKilometers).WithMessage("El kilometraje máximo debe ser superior al mínimo.");
        RuleFor(x => x.LoadedRatePerKmPrimaryOperator).GreaterThanOrEqualTo(0).WithMessage("La tarifa cargada no puede ser negativa.");
        RuleFor(x => x.EmptyRatePerKmPrimaryOperator).GreaterThanOrEqualTo(0).WithMessage("La tarifa vacía no puede ser negativa.");
    }
}

public class CreateAgreementCompensationRuleValidator : AbstractValidator<CreateAgreementCompensationRuleRequest>
{
    public CreateAgreementCompensationRuleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.AgreementId).GreaterThan(0).WithMessage("El convenio debe ser válido.");
        RuleFor(x => x.PrimaryPaymentMethod).NotEmpty().Must(m => m is "PERCENTAGE" or "FIXED_AMOUNT" or "RATE_PER_KM")
            .WithMessage("Método de pago primario no válido.");
        RuleFor(x => x.PrimaryPaymentValue).GreaterThanOrEqualTo(0).WithMessage("El valor de pago primario no puede ser negativo.");
    }
}

public class UpdateBaseSalaryConfigValidator : AbstractValidator<UpdateBaseSalaryConfigRequest>
{
    public UpdateBaseSalaryConfigValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.WorkerType).NotEmpty().WithMessage("El tipo de trabajador es obligatorio.");
        RuleFor(x => x.TripType).NotEmpty().WithMessage("El tipo de viaje es obligatorio.");
        RuleFor(x => x.GuaranteedWeeklySalary).GreaterThanOrEqualTo(0).WithMessage("El sueldo semanal garantizado no puede ser negativo.");
        RuleFor(x => x.MinimumDailyWage).GreaterThan(0).WithMessage("El salario mínimo diario debe ser mayor a 0.");
    }
}

public class RegisterSuaMovementValidator : AbstractValidator<RegisterSuaMovementRequest>
{
    public RegisterSuaMovementValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El trabajador debe ser válido.");
        RuleFor(x => x.MovementType).NotEmpty().Must(t => t is "HIRE" or "TERMINATION" or "WAGE_MODIFICATION")
            .WithMessage("Tipo de movimiento SUA inválido.");
        RuleFor(x => x.NewContributionWageSbc).GreaterThan(0).WithMessage("El nuevo salario base de cotización (SBC) debe ser mayor a 0.");
        RuleFor(x => x.SocialSecurityNumber).NotEmpty().Length(11).WithMessage("El NSS debe contener exactamente 11 dígitos.");
    }
}

public class RegisterOperatorDebtValidator : AbstractValidator<RegisterOperatorDebtRequest>
{
    public RegisterOperatorDebtValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El colaborador es obligatorio.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El monto del adeudo debe ser estrictamente mayor a 0.");
        RuleFor(x => x.FolioReference).NotEmpty().MaximumLength(100).WithMessage("La referencia de folio del adeudo es obligatoria.");
    }
}

public class ApplyDebtPaymentValidator : AbstractValidator<ApplyDebtPaymentRequest>
{
    public ApplyDebtPaymentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.DebtId).GreaterThan(0).WithMessage("El adeudo debe ser válido.");
        RuleFor(x => x.PaymentAmount).GreaterThan(0).WithMessage("El importe de abono debe ser mayor a cero.");
    }
}

public class MassiveSalaryUpdateValidator : AbstractValidator<MassiveSalaryUpdateRequest>
{
    public MassiveSalaryUpdateValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.EmployeeIds).NotEmpty().WithMessage("Debe seleccionar al menos un colaborador.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El usuario autorizador es obligatorio para trazabilidad.");
    }
}

public class CalculateOperatorTripPayValidator : AbstractValidator<CalculateOperatorTripPayRequest>
{
    public CalculateOperatorTripPayValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa debe ser válida.");
        RuleFor(x => x.WageScaleId).GreaterThan(0).WithMessage("El tabulador de sueldo es obligatorio.");
        RuleFor(x => x.LoadedKilometers).GreaterThanOrEqualTo(0).WithMessage("Los kilómetros cargados no pueden ser negativos.");
        RuleFor(x => x.EmptyKilometers).GreaterThanOrEqualTo(0).WithMessage("Los kilómetros vacíos no pueden ser negativos.");
    }
}
