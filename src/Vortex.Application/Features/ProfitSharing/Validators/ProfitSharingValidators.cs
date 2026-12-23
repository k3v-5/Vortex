using FluentValidation;
using Vortex.Application.Features.ProfitSharing.Dtos;

namespace Vortex.Application.Features.ProfitSharing.Validators;

public class CalculatePtuPreviewRequestValidator : AbstractValidator<CalculatePtuPreviewRequest>
{
    public CalculatePtuPreviewRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa debe ser válido.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal debe ser válido.");
        RuleFor(x => x.TotalPtuPoolToDistribute).GreaterThan(0).WithMessage("La bolsa total a repartir debe ser mayor a cero.");
        RuleFor(x => x.TotalDaysWorkedAllEmployees).GreaterThan(0).WithMessage("Los días totales trabajados de la empresa deben ser mayores a cero.");
        RuleFor(x => x.TotalSalariesEarnedAllEmployees).GreaterThan(0).WithMessage("La masa salarial total de la empresa debe ser mayor a cero.");
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario diario del trabajador debe ser mayor a cero.");
        RuleFor(x => x.DaysWorked).GreaterThan(0).WithMessage("Los días laborados del trabajador deben ser mayores a cero.");
        RuleFor(x => x.SalariesEarned).GreaterThan(0).WithMessage("Los salarios devengados del trabajador deben ser mayores a cero.");
        RuleFor(x => x.UmaValue).GreaterThan(0).WithMessage("El valor de la UMA debe ser mayor a cero.");
    }
}

public class CreateProfitSharingReceiptRequestValidator : AbstractValidator<CreateProfitSharingReceiptRequest>
{
    public CreateProfitSharingReceiptRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID de empleado es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50).WithMessage("El número de nómina es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre completo del empleado es obligatorio.");
        RuleFor(x => x.DailyWage).GreaterThan(0).WithMessage("El salario diario debe ser mayor a cero.");
        RuleFor(x => x.DaysWorkedInYear).GreaterThan(0).WithMessage("Los días trabajados deben ser mayores a cero.");
        RuleFor(x => x.SalariesEarnedInYear).GreaterThan(0).WithMessage("Los salarios devengados deben ser mayores a cero.");
        RuleFor(x => x.UmaValue).GreaterThan(0).WithMessage("El valor de la UMA debe ser positivo.");
    }
}

public class AuthorizePtuReceiptRequestValidator : AbstractValidator<AuthorizePtuReceiptRequest>
{
    public AuthorizePtuReceiptRequestValidator()
    {
        RuleFor(x => x.ReceiptId).GreaterThan(0).WithMessage("El ID de recibo es obligatorio.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
    }
}

public class EditPtuConceptRequestValidator : AbstractValidator<EditPtuConceptRequest>
{
    public EditPtuConceptRequestValidator()
    {
        RuleFor(x => x.ReceiptId).GreaterThan(0).WithMessage("El ID de recibo es obligatorio.");
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50).WithMessage("El código de concepto es obligatorio.");
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(200).WithMessage("La descripción del concepto es obligatoria.");
        RuleFor(x => x.ItemType).Must(t => t == "PERCEPTION" || t == "DEDUCTION").WithMessage("El tipo de concepto debe ser PERCEPTION o DEDUCTION.");
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0).WithMessage("El importe no puede ser negativo.");
        RuleFor(x => x.AdjustmentReason).NotEmpty().MaximumLength(500).WithMessage("Debe justificarse el motivo del ajuste.");
    }
}

public class RegisterMarbeteCaptureRequestValidator : AbstractValidator<RegisterMarbeteCaptureRequest>
{
    public RegisterMarbeteCaptureRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal es obligatorio.");
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("El ID de empleado es obligatorio.");
        RuleFor(x => x.EmployeeNumber).NotEmpty().WithMessage("El número de empleado es obligatorio.");
        RuleFor(x => x.EmployeeFullName).NotEmpty().WithMessage("El nombre completo es obligatorio.");
        RuleFor(x => x.AmountPaid).GreaterThan(0).WithMessage("El importe pagado debe ser mayor a cero.");
        RuleFor(x => x.PhysicalReceiptBatchCode).NotEmpty().WithMessage("El lote o marbete físico es obligatorio.");
        RuleFor(x => x.BoxArchiveLocation).NotEmpty().WithMessage("La ubicación de archivo físico es obligatoria.");
    }
}

public class CreatePayrollProvisionRequestValidator : AbstractValidator<CreatePayrollProvisionRequest>
{
    public CreatePayrollProvisionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.ProvisionCode).NotEmpty().MaximumLength(50).WithMessage("El código de provisión es obligatorio.");
        RuleFor(x => x.ProvisionName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la provisión es obligatorio.");
        RuleFor(x => x.DebitAccountingAccount).NotEmpty().MaximumLength(100).WithMessage("La cuenta contable de cargo es obligatoria.");
        RuleFor(x => x.CreditAccountingAccount).NotEmpty().MaximumLength(100).WithMessage("La cuenta contable de abono es obligatoria.");
    }
}

public class UpsertEmployerLiabilityRequestValidator : AbstractValidator<UpsertEmployerLiabilityRequest>
{
    public UpsertEmployerLiabilityRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.LiabilityCode).NotEmpty().MaximumLength(50).WithMessage("El código de obligación patronal es obligatorio.");
        RuleFor(x => x.ConceptName).NotEmpty().MaximumLength(150).WithMessage("El concepto de obligación patronal es obligatorio.");
        RuleFor(x => x.RatePercentage).GreaterThanOrEqualTo(0).WithMessage("El porcentaje no puede ser negativo.");
    }
}

public class DispersePtuTreasuryLayoutRequestValidator : AbstractValidator<DispersePtuTreasuryLayoutRequest>
{
    public DispersePtuTreasuryLayoutRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa es obligatorio.");
        RuleFor(x => x.FiscalYear).InclusiveBetween(2000, 2100).WithMessage("El ejercicio fiscal es obligatorio.");
        RuleFor(x => x.BankCode).NotEmpty().WithMessage("El código de banco es obligatorio.");
        RuleFor(x => x.DispersedBy).NotEmpty().WithMessage("El usuario de dispersión es obligatorio.");
    }
}
