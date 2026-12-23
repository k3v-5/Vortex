using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CalculateSeveranceSettlementDtoValidator : AbstractValidator<CalculateSeveranceSettlementDto>
{
    public CalculateSeveranceSettlementDtoValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser mayor a cero.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El identificador de colaborador es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo del empleado es obligatorio.");
        RuleFor(x => x.Department).NotEmpty().MaximumLength(100).WithMessage("El departamento es obligatorio.");
        RuleFor(x => x.JobPosition).NotEmpty().MaximumLength(100).WithMessage("El puesto de trabajo es obligatorio.");
        RuleFor(x => x.HireDateUtc).NotEmpty().WithMessage("La fecha de ingreso es requerida.");
        RuleFor(x => x.TerminationDateUtc).GreaterThanOrEqualTo(x => x.HireDateUtc)
            .WithMessage("La fecha de baja debe ser posterior o igual a la fecha de ingreso.");
        RuleFor(x => x.DailyBaseSalary).GreaterThan(0).WithMessage("El salario diario base debe ser mayor a cero.");
        RuleFor(x => x.IntegratedDailySalarySdi).GreaterThanOrEqualTo(x => x.DailyBaseSalary)
            .WithMessage("El salario diario integrado (SDI) debe ser mayor o igual al salario diario base.");
        RuleFor(x => x.TerminationType).InclusiveBetween(1, 6)
            .WithMessage("El tipo de terminación laboral no es válido (valores permitidos 1 a 6).");
        RuleFor(x => x.WorkedDaysPendingAmount).GreaterThanOrEqualTo(0)
            .WithMessage("El importe de días laborados pendientes no puede ser negativo.");
    }
}

public class ApproveSeveranceSettlementDtoValidator : AbstractValidator<ApproveSeveranceSettlementDto>
{
    public ApproveSeveranceSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El identificador de liquidación/finiquito es obligatorio.");
        RuleFor(x => x.ApproverUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class DisburseSeveranceSettlementDtoValidator : AbstractValidator<DisburseSeveranceSettlementDto>
{
    public DisburseSeveranceSettlementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El identificador de liquidación/finiquito es obligatorio.");
        RuleFor(x => x.DisbursedBy).NotEmpty().MaximumLength(100).WithMessage("El responsable de dispersión es obligatorio.");
        RuleFor(x => x.BankDisbursementReference).NotEmpty().MaximumLength(100).WithMessage("La referencia bancaria o clave de rastreo SPEI es obligatoria.");
    }
}

public class AddSeveranceDeductionDtoValidator : AbstractValidator<AddSeveranceDeductionDto>
{
    public AddSeveranceDeductionDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El identificador de liquidación/finiquito es obligatorio.");
        RuleFor(x => x.DeductionConceptCode).NotEmpty().MaximumLength(30).WithMessage("El código de concepto de deducción es obligatorio.");
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(200).WithMessage("La descripción del concepto de deducción es obligatoria.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe de deducción debe ser mayor a cero.");
    }
}

public class ScheduleCfcrlAgreementDtoValidator : AbstractValidator<ScheduleCfcrlAgreementDto>
{
    public ScheduleCfcrlAgreementDtoValidator()
    {
        RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El identificador de liquidación/finiquito es obligatorio.");
        RuleFor(x => x.CfcrlBranchOffice).NotEmpty().MaximumLength(150).WithMessage("La sede o delegación del CFCRL es obligatoria.");
        RuleFor(x => x.ConciliatorOfficialName).NotEmpty().MaximumLength(200).WithMessage("El nombre del funcionario conciliador o notario es obligatorio.");
        RuleFor(x => x.ScheduledAudienciaUtc).NotEmpty().WithMessage("La fecha de cita o audiencia de ratificación es requerida.");
    }
}

public class UpdateCfcrlAgreementStatusDtoValidator : AbstractValidator<UpdateCfcrlAgreementStatusDto>
{
    public UpdateCfcrlAgreementStatusDtoValidator()
    {
        RuleFor(x => x.AgreementId).GreaterThan(0).WithMessage("El identificador del convenio es obligatorio.");
        RuleFor(x => x.RatificationStatus).InclusiveBetween(1, 4)
            .WithMessage("El estado de ratificación no es válido (valores permitidos 1 a 4).");
    }
}
