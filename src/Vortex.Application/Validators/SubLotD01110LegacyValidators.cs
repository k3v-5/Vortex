using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveEmployeeTypeLegacyRequestValidator : AbstractValidator<SaveEmployeeTypeLegacyRequest>
{
    public SaveEmployeeTypeLegacyRequestValidator()
    {
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La descripción es requerida.")
            .MaximumLength(50).WithMessage("La descripción no puede superar 50 caracteres.");

        RuleFor(x => x.Estatus)
            .Must(s => string.IsNullOrWhiteSpace(s) || s.Trim().ToUpperInvariant() is "ACTIVO" or "ELIMINADO" or "CANCELADO")
            .WithMessage("El estatus permitido es ACTIVO, ELIMINADO o CANCELADO.");
    }
}

public sealed class SaveExternalWorkerLegacyRequestValidator : AbstractValidator<SaveExternalWorkerLegacyRequest>
{
    public SaveExternalWorkerLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del trabajador externo es requerido.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");
        RuleFor(x => x.Empresa)
            .NotEmpty().WithMessage("La empresa externa es requerida.")
            .MaximumLength(100).WithMessage("La empresa no puede superar 100 caracteres.");
        RuleFor(x => x.Clave)
            .MaximumLength(25).WithMessage("La clave no puede superar 25 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Clave));
    }
}

public sealed class SaveWorkerTravelExpensePolicyRequestValidator : AbstractValidator<SaveWorkerTravelExpensePolicyRequest>
{
    public SaveWorkerTravelExpensePolicyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.MaxDailyFoodAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MaxDailyLodgingAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MaxDailyTollAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MaxDailyFuelAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MaxDailyOtherAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveEmployeeExtendedLegacyProfileRequestValidator : AbstractValidator<SaveEmployeeExtendedLegacyProfileRequest>
{
    public SaveEmployeeExtendedLegacyProfileRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.WeeklyGuaranteedWage).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.NfWeeklySalary).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LoadedPrimaryMileRate).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EmptyPrimaryMileRate).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.LoadedTeamMileRate).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.EmptyTeamMileRate).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.UnionFee).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveEmployeeBankAccountStrictRequestValidator : AbstractValidator<SaveEmployeeBankAccountStrictRequest>
{
    public SaveEmployeeBankAccountStrictRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.BankName).NotEmpty().WithMessage("El banco es requerido.");
        RuleFor(x => x.AccountNumber)
            .NotEmpty().WithMessage("La cuenta bancaria es requerida.")
            .Matches(@"^\d{1,20}$").WithMessage("La cuenta debe tener solo números y puede incluir ceros a la izquierda.");
        RuleFor(x => x.ClabeInterbancaria)
            .NotEmpty().WithMessage("La CLABE interbancaria es requerida.")
            .Matches(@"^\d{1,20}$").WithMessage("La CLABE debe tener solo números y puede incluir ceros a la izquierda.");
    }
}

public sealed class AddEmployeeInfonavitScheduleRequestValidator : AbstractValidator<AddEmployeeInfonavitScheduleRequest>
{
    public AddEmployeeInfonavitScheduleRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Trabajador requerido.");
        RuleFor(x => x.RetentionType).NotEmpty().WithMessage("El tipo de retención INFONAVIT es requerido.");
        RuleFor(x => x.RetentionValue).GreaterThan(0m).WithMessage("El importe/valor de retención debe ser mayor a 0.");
        RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc)
            .WithMessage("La fecha final debe ser mayor o igual a la fecha inicial.");
    }
}

public sealed class SaveRouteLegCompleteLegacyRequestValidator : AbstractValidator<SaveRouteLegCompleteLegacyRequest>
{
    public SaveRouteLegCompleteLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.DistanceKm).GreaterThan(0m).WithMessage("Debe capturar la cantidad de kilómetros.");
        RuleFor(x => x.OriginLocationName).NotEmpty().WithMessage("La localidad de origen es requerida.");
        RuleFor(x => x.DestinationLocationName).NotEmpty().WithMessage("La localidad de destino es requerida.");
    }
}

public sealed class SaveRouteLegOperatorPayRateRequestValidator : AbstractValidator<SaveRouteLegOperatorPayRateRequest>
{
    public SaveRouteLegOperatorPayRateRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.RouteLegId).GreaterThan(0).WithMessage("Tramo requerido.");
        RuleFor(x => x.PaymentAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.PaymentPercentage).GreaterThanOrEqualTo(0m).LessThanOrEqualTo(100m);
        RuleFor(x => x.FreightRate).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveRouteLegTollBoothRequestValidator : AbstractValidator<SaveRouteLegTollBoothRequest>
{
    public SaveRouteLegTollBoothRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.RouteLegId).GreaterThan(0).WithMessage("Tramo requerido.");
        RuleFor(x => x.BoothName).NotEmpty().WithMessage("El nombre de la caseta es requerido.");
        RuleFor(x => x.TagOrAgreedCost).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CashCost).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.AxleCount).InclusiveBetween(2, 9).WithMessage("El número de ejes debe estar entre 2 y 9.");
    }
}
