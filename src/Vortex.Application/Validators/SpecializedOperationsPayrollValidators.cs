using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateOperatorSchoolPeriodValidator : AbstractValidator<CreateOperatorSchoolPeriodRequest>
{
    public CreateOperatorSchoolPeriodValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 53);
        RuleFor(x => x.PeriodName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("La fecha de fin de periodo debe ser mayor o igual a la fecha de inicio.");
    }
}

public class UpsertOperatorSchoolTariffValidator : AbstractValidator<UpsertOperatorSchoolTariffRequest>
{
    public UpsertOperatorSchoolTariffValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.TariffCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ProgramLevel).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DailyStipendAmount).GreaterThan(0)
            .WithMessage("El apoyo diario al cadete debe ser mayor a 0.");
        RuleFor(x => x.GuaranteedMinimumDailyWage).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DailyImssWithholding).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DailyUnionFeeWithholding).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MealAllowanceDaily).GreaterThanOrEqualTo(0);
    }
}

public class CalculateCadetPayrollValidator : AbstractValidator<CalculateCadetPayrollRequest>
{
    public CalculateCadetPayrollValidator()
    {
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.OperatorId).GreaterThan(0);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DaysAttended).GreaterThanOrEqualTo(0).LessThanOrEqualTo(7)
            .WithMessage("Los días asistidos no pueden exceder 7 días semanales.");
        RuleFor(x => x.DaysAbsentUnjustified).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SimulatorEvaluationScore).InclusiveBetween(0, 100);
    }
}

public class CreateCargoLashingPeriodValidator : AbstractValidator<CreateCargoLashingPeriodRequest>
{
    public CreateCargoLashingPeriodValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.PeriodNumber).InclusiveBetween(1, 53);
        RuleFor(x => x.PeriodName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate);
    }
}

public class UpsertCargoLashingTariffValidator : AbstractValidator<UpsertCargoLashingTariffRequest>
{
    public UpsertCargoLashingTariffValidator()
    {
        RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035);
        RuleFor(x => x.TariffCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PlatformType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DayShiftRate).GreaterThan(0)
            .WithMessage("La tarifa por turno diurno de trincado debe ser mayor a 0.");
        RuleFor(x => x.NightShiftRate).GreaterThan(0);
        RuleFor(x => x.MinimumWeeklyGuaranteedWage).GreaterThan(0);
    }
}

public class CalculateCargoLashingPayrollValidator : AbstractValidator<CalculateCargoLashingPayrollRequest>
{
    public CalculateCargoLashingPayrollValidator()
    {
        RuleFor(x => x.PeriodId).GreaterThan(0);
        RuleFor(x => x.WorkerId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DayShiftsCompleted).GreaterThanOrEqualTo(0);
        RuleFor(x => x.NightShiftsCompleted).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HolidayShiftsCompleted).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HazmatLashingsCompleted).GreaterThanOrEqualTo(0);
    }
}

public class UpsertProductivityBonusValidator : AbstractValidator<UpsertProductivityBonusRequest>
{
    public UpsertProductivityBonusValidator()
    {
        RuleFor(x => x.BonusCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BonusName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PositionCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CalculationMetric).NotEmpty().MaximumLength(50);
        RuleFor(x => x.BaseBonusAmount).GreaterThan(0);
    }
}

public class UpsertBenefitPackageValidator : AbstractValidator<UpsertBenefitPackageRequest>
{
    public UpsertBenefitPackageValidator()
    {
        RuleFor(x => x.PackageCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.PackageName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ApplicableCategory).NotEmpty().MaximumLength(50);
        RuleFor(x => x.GroceryVoucherMonthlyAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SavingsFundEmployerMatchPercentage).InclusiveBetween(0, 100);
    }
}

public class UpsertFleetGroupDeductionValidator : AbstractValidator<UpsertFleetGroupDeductionRequest>
{
    public UpsertFleetGroupDeductionValidator()
    {
        RuleFor(x => x.DeductionCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DeductionName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TargetGroup).NotEmpty().MaximumLength(50);
        RuleFor(x => x.DeductionType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.AmountOrPercentage).GreaterThan(0);
        RuleFor(x => x.SatDeductionKey).NotEmpty().MaximumLength(10);
    }
}

public class CreateExtraordinaryReceiptValidator : AbstractValidator<CreateExtraordinaryReceiptRequest>
{
    public CreateExtraordinaryReceiptValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.EmployeeName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ReceiptType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TotalPerceptions).GreaterThan(0)
            .WithMessage("El importe de percepciones del recibo extraordinario debe ser mayor a 0.");
        RuleFor(x => x.TotalDeductions).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ReasonDescription).NotEmpty().MaximumLength(500);
    }
}
