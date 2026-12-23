using System;
using Vortex.Application.Dtos;
using FluentValidation;

namespace Vortex.Application.Validators;

public class CreateOrUpdateVacationLeaveBalanceRequestValidator : AbstractValidator<CreateOrUpdateVacationLeaveBalanceRequest>
{
    public CreateOrUpdateVacationLeaveBalanceRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El colaborador es obligatorio.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty().WithMessage("El número de empleado es obligatorio.");

        RuleFor(x => x.DailySalary)
            .GreaterThan(0).WithMessage("El salario diario debe ser mayor a 0.");
    }
}

public class CreateVacationLeaveRequestDtoValidator : AbstractValidator<CreateVacationLeaveRequestDto>
{
    public CreateVacationLeaveRequestDtoValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El colaborador es obligatorio.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("La fecha de inicio de vacaciones es obligatoria.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("La fecha de fin de vacaciones es obligatoria.")
            .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("La fecha de fin debe ser igual o posterior a la fecha de inicio.");

        RuleFor(x => x.RequestedDays)
            .GreaterThan(0).WithMessage("Los días solicitados deben ser mayores a 0.");
    }
}

public class ApproveVacationLeaveRequestDtoValidator : AbstractValidator<ApproveVacationLeaveRequestDto>
{
    public ApproveVacationLeaveRequestDtoValidator()
    {
        RuleFor(x => x.RequestId)
            .GreaterThan(0).WithMessage("El identificador de solicitud es inválido.");

        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.ApproverRole)
            .NotEmpty().WithMessage("El rol autorizador ('JEFE' o 'RH') es obligatorio.");
    }
}

public class RejectVacationLeaveRequestDtoValidator : AbstractValidator<RejectVacationLeaveRequestDto>
{
    public RejectVacationLeaveRequestDtoValidator()
    {
        RuleFor(x => x.RequestId)
            .GreaterThan(0).WithMessage("El identificador de solicitud es inválido.");

        RuleFor(x => x.RejectionReason)
            .NotEmpty().WithMessage("El motivo de rechazo es obligatorio.")
            .MaximumLength(300).WithMessage("El motivo no puede exceder 300 caracteres.");
    }
}

public class CreateVacationNonTakenSettlementRequestValidator : AbstractValidator<CreateVacationNonTakenSettlementRequest>
{
    public CreateVacationNonTakenSettlementRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El colaborador es obligatorio.");

        RuleFor(x => x.DaysSettledCount)
            .GreaterThan(0).WithMessage("Los días a finiquitar deben ser mayores a 0.");

        RuleFor(x => x.DailySalaryRate)
            .GreaterThan(0).WithMessage("La cuota de salario diario debe ser mayor a 0.");
    }
}

public class CreateWorkIncidentTypeRequestValidator : AbstractValidator<CreateWorkIncidentTypeRequest>
{
    public CreateWorkIncidentTypeRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del tipo de incidencia es obligatorio.")
            .MaximumLength(20).WithMessage("El código no puede exceder 20 caracteres.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del tipo de incidencia es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");
    }
}

public class CreateEmployeeWorkIncidentRequestValidator : AbstractValidator<CreateEmployeeWorkIncidentRequest>
{
    public CreateEmployeeWorkIncidentRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El colaborador es obligatorio.");

        RuleFor(x => x.IncidentTypeId)
            .GreaterThan(0).WithMessage("El tipo de incidencia es obligatorio.");

        RuleFor(x => x.IncidentDate)
            .NotEmpty().WithMessage("La fecha de incidencia es obligatoria.");

        RuleFor(x => x.DaysCount)
            .GreaterThan(0).WithMessage("La cantidad de días debe ser mayor a 0.");
    }
}

public class CreateOfficialHolidayRequestValidator : AbstractValidator<CreateOfficialHolidayRequest>
{
    public CreateOfficialHolidayRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");

        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2020, 2035).WithMessage("El año fiscal debe estar entre 2020 y 2035.");

        RuleFor(x => x.HolidayDate)
            .NotEmpty().WithMessage("La fecha festiva es obligatoria.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del día festivo es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede exceder 150 caracteres.");

        RuleFor(x => x.OvertimePremiumMultiplier)
            .GreaterThanOrEqualTo(1.0m).WithMessage("El multiplicador de pago festivo debe ser al menos 1.0.");
    }
}
