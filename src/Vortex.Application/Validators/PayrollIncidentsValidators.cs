using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreatePayrollIncidentTypeRequestValidator : AbstractValidator<CreatePayrollIncidentTypeRequest>
{
    public CreatePayrollIncidentTypeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código del tipo de incidencia es obligatorio.")
            .MaximumLength(20).WithMessage("El código no puede exceder 20 caracteres.")
            .Matches("^[A-Za-z0-9_-]+$").WithMessage("El código contiene caracteres inválidos.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la incidencia es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría de incidencia es obligatoria.")
            .Must(c => c is "Absence" or "PermissionWithPay" or "PermissionWithoutPay" or "HolidayWorked" or "Disability" or "Suspension" or "Overtime")
            .WithMessage("Categoría de incidencia no válida.");
    }
}

public class UpdatePayrollIncidentTypeRequestValidator : AbstractValidator<UpdatePayrollIncidentTypeRequest>
{
    public UpdatePayrollIncidentTypeRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de la incidencia es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("La categoría de incidencia es obligatoria.");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estatus es obligatorio.")
            .Must(s => s is "ACTIVE" or "INACTIVE" or "SUSPENDED")
            .WithMessage("Estatus inválido.");
    }
}

public class CreateClientOperationalIncidentTypeRequestValidator : AbstractValidator<CreateClientOperationalIncidentTypeRequest>
{
    public CreateClientOperationalIncidentTypeRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("El código de incidencia cliente es obligatorio.")
            .MaximumLength(20);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción es obligatoria.")
            .MaximumLength(150);

        RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage("El nombre del cliente es obligatorio.")
            .MaximumLength(120);
    }
}

public class UpsertIncidentAuthorizationEmailRuleRequestValidator : AbstractValidator<UpsertIncidentAuthorizationEmailRuleRequest>
{
    public UpsertIncidentAuthorizationEmailRuleRequestValidator()
    {
        RuleFor(x => x.PositionOrRole)
            .NotEmpty().WithMessage("El puesto o rol de autorización es obligatorio.")
            .MaximumLength(80);

        RuleFor(x => x.RecipientEmails)
            .NotEmpty().WithMessage("Las direcciones de correo de destino son obligatorias.")
            .MaximumLength(300);

        RuleFor(x => x.ApprovalThresholdHours)
            .GreaterThan(0).WithMessage("El tiempo de umbral de aprobación debe ser mayor a 0 horas.")
            .LessThanOrEqualTo(168).WithMessage("El umbral no puede superar 168 horas (1 semana).");
    }
}

public class UpsertAguinaldoIncidentImpactConfigRequestValidator : AbstractValidator<UpsertAguinaldoIncidentImpactConfigRequest>
{
    public UpsertAguinaldoIncidentImpactConfigRequestValidator()
    {
        RuleFor(x => x.IncidentTypeId)
            .GreaterThan(0).WithMessage("El identificador del tipo de incidencia debe ser mayor a 0.");

        RuleFor(x => x.IncidentTypeCode)
            .NotEmpty().WithMessage("El código de incidencia es obligatorio.");

        RuleFor(x => x.MaxForgivableAbsencesPerYear)
            .GreaterThanOrEqualTo(0).WithMessage("Las faltas perdonables no pueden ser negativas.");
    }
}

public class CreateIndividualScheduledBonusDeductionRequestValidator : AbstractValidator<CreateIndividualScheduledBonusDeductionRequest>
{
    public CreateIndividualScheduledBonusDeductionRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("El identificador del empleado debe ser válido.");

        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("El código del empleado es obligatorio.");

        RuleFor(x => x.EmployeeFullName)
            .NotEmpty().WithMessage("El nombre completo del empleado es obligatorio.");

        RuleFor(x => x.ConceptName)
            .NotEmpty().WithMessage("El nombre del concepto es obligatorio.");

        RuleFor(x => x.ConceptType)
            .NotEmpty().WithMessage("El tipo de concepto es obligatorio.")
            .Must(t => t is "BonusPerception" or "LoanDeduction" or "ToolDeduction" or "SavingsDeduction" or "UniformDeduction")
            .WithMessage("Tipo de concepto no válido.");

        RuleFor(x => x.TotalOriginalAmount)
            .GreaterThan(0).WithMessage("El monto total original debe ser estrictamente mayor a 0.");

        RuleFor(x => x.InstallmentAmount)
            .GreaterThan(0).WithMessage("El monto de amortización periódica debe ser mayor a 0.")
            .LessThanOrEqualTo(x => x.TotalOriginalAmount).WithMessage("El abono periódico no puede exceder el monto total original.");

        RuleFor(x => x.InstallmentsTotal)
            .GreaterThan(0).WithMessage("El número de amortizaciones debe ser al menos 1.");
    }
}

public class ApplyIndividualAdjustmentRequestValidator : AbstractValidator<ApplyIndividualAdjustmentRequest>
{
    public ApplyIndividualAdjustmentRequestValidator()
    {
        RuleFor(x => x.ScheduledBonusDeductionId)
            .GreaterThan(0).WithMessage("El identificador del registro programado es obligatorio.");

        RuleFor(x => x.AdjustmentType)
            .NotEmpty().WithMessage("El tipo de ajuste es obligatorio.")
            .Must(t => t is "Credit" or "Debit" or "Pardon" or "ManualOverride")
            .WithMessage("Tipo de ajuste no reconocido.");

        RuleFor(x => x.AdjustmentAmount)
            .GreaterThan(0).WithMessage("Debe ingresar un abono mayor a 0 para poder continuar.");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("El motivo o justificación del ajuste es obligatorio.")
            .MaximumLength(250).WithMessage("El motivo no puede exceder 250 caracteres.");

        RuleFor(x => x.AuthorizedBy)
            .NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class ProcessPayrollLayoutRequestValidator : AbstractValidator<ProcessPayrollLayoutRequest>
{
    public ProcessPayrollLayoutRequestValidator()
    {
        RuleFor(x => x.PayrollPeriodId)
            .GreaterThan(0).WithMessage("El identificador del periodo de nómina es obligatorio.");

        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("El código del periodo es obligatorio.");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("El nombre de archivo layout es obligatorio.");

        RuleFor(x => x.Rows)
            .NotNull().WithMessage("La lista de filas no puede ser nula.")
            .Must(r => r != null && r.Count > 0).WithMessage("El layout debe contener al menos 1 fila de datos.");
    }
}

public class CreateNonFiscalTreasuryDisbursementRequestValidator : AbstractValidator<CreateNonFiscalTreasuryDisbursementRequest>
{
    public CreateNonFiscalTreasuryDisbursementRequestValidator()
    {
        RuleFor(x => x.PayrollPeriodId)
            .GreaterThan(0).WithMessage("El periodo de nómina es obligatorio.");

        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("El código de periodo es obligatorio.");

        RuleFor(x => x.TotalAmount)
            .GreaterThan(0).WithMessage("El importe a dispersar debe ser estrictamente positivo.");

        RuleFor(x => x.BankAccountNumber)
            .NotEmpty().WithMessage("El número de cuenta bancaria o referencia es obligatorio.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("El método de pago es obligatorio.");

        RuleFor(x => x.DisbursedBy)
            .NotEmpty().WithMessage("El usuario o tesorero responsable es obligatorio.");
    }
}
