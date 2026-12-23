using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateLoanAgreementTypeValidator : AbstractValidator<CreateLoanAgreementTypeDto>
{
    public CreateLoanAgreementTypeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código del convenio es obligatorio y no debe superar 30 caracteres.");
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(150).WithMessage("El concepto es obligatorio y no debe superar 150 caracteres.");
        RuleFor(x => x.MaxAmount).GreaterThan(0).WithMessage("El monto máximo debe ser mayor a cero.");
        RuleFor(x => x.MaxInstallments).InclusiveBetween(1, 104).WithMessage("El número máximo de parcialidades debe ser entre 1 y 104.");
        RuleFor(x => x.DefaultAnnualInterestRatePercentage).GreaterThanOrEqualTo(0).WithMessage("La tasa de interés no puede ser negativa.");
    }
}

public class CreatePersonalLoanRequestValidator : AbstractValidator<CreatePersonalLoanRequestDto>
{
    public CreatePersonalLoanRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeDailySalary).GreaterThan(0).WithMessage("El salario diario del colaborador debe ser mayor a cero.");
        RuleFor(x => x.LoanAgreementTypeId).GreaterThan(0).WithMessage("Debe seleccionar un tipo de convenio o crédito.");
        RuleFor(x => x.PrincipalAmount).GreaterThan(0).WithMessage("El monto de capital solicitado debe ser mayor a cero.");
        RuleFor(x => x.TotalInstallments).InclusiveBetween(1, 104).WithMessage("El número de parcialidades debe estar entre 1 y 104.");
        RuleFor(x => x.CreatedBy).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}

public class SimulateLoanScheduleValidator : AbstractValidator<SimulateLoanScheduleDto>
{
    public SimulateLoanScheduleValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.PrincipalAmount).GreaterThan(0).WithMessage("El monto de capital debe ser mayor a cero.");
        RuleFor(x => x.TotalInstallments).InclusiveBetween(1, 104).WithMessage("El número de parcialidades debe estar entre 1 y 104.");
    }
}

public class ApprovePersonalLoanValidator : AbstractValidator<ApprovePersonalLoanDto>
{
    public ApprovePersonalLoanValidator()
    {
        RuleFor(x => x.LoanId).GreaterThan(0).WithMessage("El ID del préstamo es obligatorio.");
        RuleFor(x => x.ApprovalStage).Must(s => s == "Supervisor" || s == "Finance")
            .WithMessage("La etapa de aprobación debe ser 'Supervisor' o 'Finance'.");
        RuleFor(x => x.ApproverUserId).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class RejectPersonalLoanValidator : AbstractValidator<RejectPersonalLoanDto>
{
    public RejectPersonalLoanValidator()
    {
        RuleFor(x => x.LoanId).GreaterThan(0).WithMessage("El ID del préstamo es obligatorio.");
        RuleFor(x => x.RejectorUserId).NotEmpty().WithMessage("El usuario que rechaza es obligatorio.");
        RuleFor(x => x.RejectionReason).NotEmpty().MaximumLength(500)
            .WithMessage("Debe especificar un motivo de rechazo claro (máximo 500 caracteres).");
    }
}

public class RecordInstallmentPaymentValidator : AbstractValidator<RecordInstallmentPaymentDto>
{
    public RecordInstallmentPaymentValidator()
    {
        RuleFor(x => x.InstallmentId).GreaterThan(0).WithMessage("El ID de la cuota o parcialidad es obligatorio.");
        RuleFor(x => x.PaymentAmount).GreaterThan(0).WithMessage("El monto de amortización debe ser mayor a cero.");
        RuleFor(x => x.RecordedBy).NotEmpty().WithMessage("El usuario que registra el abono es obligatorio.");
    }
}

public class CreateSalaryAdvanceValidator : AbstractValidator<CreateSalaryAdvanceDto>
{
    public CreateSalaryAdvanceValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del colaborador es obligatorio.");
        RuleFor(x => x.EmployeeDailySalary).GreaterThan(0).WithMessage("El salario diario del colaborador debe ser mayor a cero.");
        RuleFor(x => x.AdvanceAmount).GreaterThan(0).WithMessage("El monto del anticipo debe ser mayor a cero.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(300).WithMessage("El motivo o justificación del anticipo es obligatorio.");
        RuleFor(x => x.CreatedBy).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}

public class ExecuteLoanSettlementValidator : AbstractValidator<ExecuteLoanSettlementDto>
{
    public ExecuteLoanSettlementValidator()
    {
        RuleFor(x => x.LoanId).GreaterThan(0).WithMessage("El ID del préstamo a liquidar es obligatorio.");
        RuleFor(x => x.DiscountOrForgivenAmount).GreaterThanOrEqualTo(0).WithMessage("El descuento o condonación no puede ser negativo.");
        RuleFor(x => x.PaymentMethod).NotEmpty().WithMessage("El método de pago o descuento es obligatorio.");
        RuleFor(x => x.ExecutedBy).NotEmpty().WithMessage("El usuario que ejecuta el finiquito es obligatorio.");
    }
}
