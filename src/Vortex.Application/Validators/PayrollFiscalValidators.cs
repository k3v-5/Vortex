using System;
using System.Linq;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators
{
    public class UpsertTaxBracketRequestValidator : AbstractValidator<UpsertTaxBracketRequest>
    {
        private static readonly string[] AllowedTypes = { "ISR", "EMPLOYMENT_SUBSIDY" };
        private static readonly string[] AllowedPeriodicities = { "Weekly", "Biweekly", "Monthly", "Annual" };

        public UpsertTaxBracketRequestValidator()
        {
            RuleFor(x => x.FiscalYear)
                .InclusiveBetween(2020, 2035)
                .WithMessage("El ejercicio fiscal debe encontrarse entre 2020 y 2035.");

            RuleFor(x => x.BracketType)
                .Must(t => AllowedTypes.Contains(t))
                .WithMessage("El tipo de rango debe ser 'ISR' o 'EMPLOYMENT_SUBSIDY'.");

            RuleFor(x => x.Periodicity)
                .Must(p => AllowedPeriodicities.Contains(p))
                .WithMessage("La periodicidad debe ser 'Weekly', 'Biweekly', 'Monthly' o 'Annual'.");

            RuleFor(x => x.LowerLimit)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El límite inferior no puede ser negativo.");

            RuleFor(x => x.UpperLimit)
                .GreaterThanOrEqualTo(x => x.LowerLimit)
                .WithMessage("El límite superior debe ser mayor o igual al límite inferior.");

            RuleFor(x => x.OverLimitPercentage)
                .InclusiveBetween(0, 100)
                .WithMessage("El porcentaje sobre el excedente debe estar entre 0% y 100%.");
        }
    }

    public class UpdateSocialSecurityRateRequestValidator : AbstractValidator<UpdateSocialSecurityRateRequest>
    {
        public UpdateSocialSecurityRateRequestValidator()
        {
            RuleFor(x => x.EmployerRatePercentage)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El porcentaje patronal no puede ser negativo.");

            RuleFor(x => x.EmployeeRatePercentage)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El porcentaje obrero no puede ser negativo.");

            RuleFor(x => x.RiskPremiumRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("La prima de riesgo de trabajo no puede ser negativa.");
        }
    }

    public class UpsertStatutoryReferenceRequestValidator : AbstractValidator<UpsertStatutoryReferenceRequest>
    {
        public UpsertStatutoryReferenceRequestValidator()
        {
            RuleFor(x => x.FiscalYear)
                .InclusiveBetween(2020, 2035)
                .WithMessage("El ejercicio fiscal debe encontrarse entre 2020 y 2035.");

            RuleFor(x => x.ReferenceTypeCode)
                .NotEmpty()
                .WithMessage("El código de referencia legal es obligatorio.");

            RuleFor(x => x.DailyAmount)
                .GreaterThan(0)
                .WithMessage("El monto diario de referencia debe ser mayor a 0.");
        }
    }

    public class CalculateBimonthlyVariabilityRequestValidator : AbstractValidator<CalculateBimonthlyVariabilityRequest>
    {
        public CalculateBimonthlyVariabilityRequestValidator()
        {
            RuleFor(x => x.FiscalYear)
                .InclusiveBetween(2020, 2035)
                .WithMessage("El ejercicio fiscal debe encontrarse entre 2020 y 2035.");

            RuleFor(x => x.BimesterNumber)
                .InclusiveBetween(1, 6)
                .WithMessage("El número de bimestre debe ser del 1 al 6.");
        }
    }

    public class GenerateSuaMovementBatchRequestValidator : AbstractValidator<GenerateSuaMovementBatchRequest>
    {
        private static readonly string[] AllowedMovements = { "07", "02", "08" };

        public GenerateSuaMovementBatchRequestValidator()
        {
            RuleFor(x => x.MovementTypeCode)
                .Must(m => AllowedMovements.Contains(m))
                .WithMessage("El código de movimiento SUA debe ser '07' (Alta), '02' (Baja) o '08' (Modificación de Salario).");

            RuleFor(x => x.EmployeeIds)
                .NotEmpty()
                .WithMessage("Debe especificar al menos un trabajador para generar el lote SUA.");
        }
    }

    public class SalaryCalculatorRequestValidator : AbstractValidator<SalaryCalculatorRequest>
    {
        private static readonly string[] AllowedPeriodicities = { "Weekly", "Biweekly", "Monthly" };

        public SalaryCalculatorRequestValidator()
        {
            RuleFor(x => x.Periodicity)
                .Must(p => AllowedPeriodicities.Contains(p))
                .WithMessage("La periodicidad debe ser 'Weekly', 'Biweekly' o 'Monthly'.");

            When(x => x.CalculateGrossUp, () =>
            {
                RuleFor(x => x.TargetNetSalary)
                    .GreaterThan(0)
                    .WithMessage("Para calcular Gross-Up se requiere un sueldo neto meta mayor a 0.");
            }).Otherwise(() =>
            {
                RuleFor(x => x.GrossSalary)
                    .GreaterThan(0)
                    .WithMessage("El sueldo bruto debe ser mayor a 0.");
            });
        }
    }
}
