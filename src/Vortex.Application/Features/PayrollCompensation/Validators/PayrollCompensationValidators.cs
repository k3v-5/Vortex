using System;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using FluentValidation;

namespace Vortex.Application.Features.PayrollCompensation.Validators;

public class CalculateBonusBatchRequestValidator : AbstractValidator<CalculateBonusBatchRequest>
{
    public CalculateBonusBatchRequestValidator()
    {
        RuleFor(x => x.FiscalYear)
            .InclusiveBetween(2000, 2100)
            .WithMessage("El ejercicio fiscal debe estar comprendido entre 2000 y 2100.");

        RuleFor(x => x.CutoffDate)
            .NotEmpty()
            .WithMessage("La fecha de corte de días trabajados es obligatoria.");
    }
}

public class AdjustBonusReceiptRequestValidator : AbstractValidator<AdjustBonusReceiptRequest>
{
    public AdjustBonusReceiptRequestValidator()
    {
        RuleFor(x => x.ReceiptId)
            .GreaterThan(0)
            .WithMessage("El identificador del recibo debe ser mayor a cero.");

        RuleFor(x => x.AdjustmentReason)
            .NotEmpty()
            .MaximumLength(250)
            .WithMessage("El motivo de ajuste es obligatorio y no debe exceder 250 caracteres.");
    }
}

public class CalculateSeveranceRequestValidator : AbstractValidator<CalculateSeveranceRequest>
{
    public CalculateSeveranceRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("El colaborador debe ser especificado válidamente.");

        RuleFor(x => x.EmployeeNumber)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("La clave de colaborador es obligatoria.");

        RuleFor(x => x.BaseDailySalary)
            .GreaterThan(0)
            .WithMessage("El salario diario base debe ser mayor a cero.");

        RuleFor(x => x.IntegratedDailySalary)
            .GreaterThanOrEqualTo(x => x.BaseDailySalary)
            .WithMessage("El salario diario integrado (SDI) no puede ser menor al salario diario base.");

        RuleFor(x => x.TerminationDate)
            .GreaterThanOrEqualTo(x => x.HireDate)
            .WithMessage("La fecha de baja no puede ser anterior a la fecha de ingreso.");
    }
}

public class ApproveSeveranceRequestValidator : AbstractValidator<ApproveSeveranceRequest>
{
    public ApproveSeveranceRequestValidator()
    {
        RuleFor(x => x.SettlementId)
            .GreaterThan(0)
            .WithMessage("El identificador del finiquito debe ser válido.");

        RuleFor(x => x.ApprovedBy)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El usuario aprobador o apoderado legal es obligatorio.");
    }
}

public class CreateAlimonyRetentionRequestValidator : AbstractValidator<CreateAlimonyRetentionRequest>
{
    public CreateAlimonyRetentionRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("El colaborador es obligatorio.");

        RuleFor(x => x.BeneficiaryName)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("El nombre de la persona beneficiaria es obligatorio.");

        RuleFor(x => x.BeneficiaryClabe)
            .NotEmpty()
            .Length(18)
            .WithMessage("La CLABE interbancaria de dispersión debe tener exactamente 18 dígitos numéricos.");

        RuleFor(x => x.PercentageOrAmount)
            .GreaterThan(0)
            .WithMessage("El monto o porcentaje de retención debe ser mayor a cero.");

        RuleFor(x => x.CourtCaseNumber)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("El número de expediente judicial familiar es obligatorio.");
    }
}

public class ImportFonacotLayoutRequestValidator : AbstractValidator<ImportFonacotLayoutRequest>
{
    public ImportFonacotLayoutRequestValidator()
    {
        RuleFor(x => x.LayoutBatchNumber)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("El número de lote del archivo FONACOT es obligatorio.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("El lote debe contener al menos una partida de crédito FONACOT.");
    }
}
