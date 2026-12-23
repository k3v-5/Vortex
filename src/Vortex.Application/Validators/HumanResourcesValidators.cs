using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateEmployeeVacationBalanceDtoValidator : AbstractValidator<CreateEmployeeVacationBalanceDto>
{
    public CreateEmployeeVacationBalanceDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo del empleado es obligatorio.");
        RuleFor(x => x.DailyBaseSalary).GreaterThan(0).WithMessage("El salario diario base debe ser mayor a cero.");
        RuleFor(x => x.HireDateUtc).LessThanOrEqualTo(DateTime.UtcNow.AddDays(1)).WithMessage("La fecha de ingreso no puede ser futura.");
    }
}

public class SubmitVacationRequestDtoValidator : AbstractValidator<SubmitVacationRequestDto>
{
    public SubmitVacationRequestDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.VacationBalanceId).GreaterThan(0).WithMessage("El identificador de saldo de vacaciones es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.DaysRequested).GreaterThan(0).WithMessage("Los días solicitados deben ser al menos 1.");
        RuleFor(x => x.StartDateUtc).NotEmpty().WithMessage("La fecha de inicio de vacaciones es requerida.");
        RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc)
            .WithMessage("La fecha de fin de vacaciones debe ser posterior o igual a la fecha de inicio.");
        RuleFor(x => x.ReturnToWorkDateUtc).GreaterThanOrEqualTo(x => x.EndDateUtc)
            .WithMessage("La fecha de regreso a labores debe ser posterior o igual a la fecha de término.");
    }
}

public class ApproveVacationRequestDtoValidator : AbstractValidator<ApproveVacationRequestDto>
{
    public ApproveVacationRequestDtoValidator()
    {
        RuleFor(x => x.RequestId).GreaterThan(0).WithMessage("El identificador de solicitud es obligatorio.");
        RuleFor(x => x.ApproverName).NotEmpty().WithMessage("El nombre del autorizador es obligatorio.");
        RuleFor(x => x.Action).Must(a => a == "APROBAR" || a == "RECHAZAR")
            .WithMessage("La acción debe ser APROBAR o RECHAZAR.");
    }
}

public class RegisterLaborIncidentDtoValidator : AbstractValidator<RegisterLaborIncidentDto>
{
    public RegisterLaborIncidentDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.IncidentType).NotEmpty().WithMessage("El tipo de incidencia es obligatorio.");
        RuleFor(x => x.IncidentDateUtc).NotEmpty().WithMessage("La fecha de la incidencia es requerida.");
        RuleFor(x => x.TotalDays).GreaterThanOrEqualTo(0).WithMessage("Los días de incidencia no pueden ser negativos.");
        RuleFor(x => x.TotalHours).GreaterThanOrEqualTo(0).WithMessage("Las horas de incidencia no pueden ser negativas.");
        RuleFor(x => x.ReasonOrCause).NotEmpty().WithMessage("La causa o justificación de la incidencia es obligatoria.");
    }
}

public class RegisterMedicalDisabilityDtoValidator : AbstractValidator<RegisterMedicalDisabilityDto>
{
    public RegisterMedicalDisabilityDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.NssNumber).NotEmpty().Length(11).WithMessage("El Número de Seguridad Social (NSS) debe contener exactamente 11 dígitos.");
        RuleFor(x => x.ImssCertificateFolio).NotEmpty().MaximumLength(30).WithMessage("El folio de certificado médico IMSS es obligatorio.");
        RuleFor(x => x.DaysAuthorized).GreaterThan(0).WithMessage("Los días autorizados de incapacidad deben ser mayores a cero.");
        RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc)
            .WithMessage("La fecha de fin de incapacidad debe ser posterior o igual a la fecha de inicio.");
    }
}

public class CalculateAnnualBonusDtoValidator : AbstractValidator<CalculateAnnualBonusDto>
{
    public CalculateAnnualBonusDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal es inválido.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.DailyBaseSalary).GreaterThan(0).WithMessage("El salario diario base debe ser mayor a cero.");
        RuleFor(x => x.DaysWorkedInYear).InclusiveBetween(1, 366).WithMessage("Los días laborados en el ejercicio deben estar entre 1 y 366.");
        RuleFor(x => x.UmaDailyValue).GreaterThan(0).WithMessage("El valor diario de la UMA es obligatorio.");
    }
}

public class CalculateProfitSharingDtoValidator : AbstractValidator<CalculateProfitSharingDto>
{
    public CalculateProfitSharingDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal es inválido.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de empleado es obligatorio.");
        RuleFor(x => x.AnnualWagesEarned).GreaterThanOrEqualTo(0).WithMessage("Los salarios anuales no pueden ser negativos.");
        RuleFor(x => x.TotalDistributablePool).GreaterThan(0).WithMessage("La bolsa de PTU a repartir debe ser mayor a cero.");
        RuleFor(x => x.TotalCompanyDaysWorked).GreaterThan(0).WithMessage("El total de días trabajados en la empresa debe ser mayor a cero.");
        RuleFor(x => x.TotalCompanyWagesEarned).GreaterThan(0).WithMessage("El total de salarios devengados en la empresa debe ser mayor a cero.");
    }
}
