using System.Globalization;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreatePettyCashFundValidator : AbstractValidator<CreatePettyCashFundDto>
{
    public CreatePettyCashFundValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.FundCode).NotEmpty().MaximumLength(50).WithMessage("El código del fondo fijo es obligatorio.");
        RuleFor(x => x.FundName).NotEmpty().MaximumLength(150).WithMessage("El nombre descriptivo del fondo es obligatorio.");
        RuleFor(x => x.CustodianEmployeeId).GreaterThan(0).WithMessage("Debe asignar un empleado custodio responsable.");
        RuleFor(x => x.CustodianFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del custodio es obligatorio.");
        RuleFor(x => x.AssignedLimitAmount).GreaterThan(0).WithMessage("El límite asignado de caja chica debe ser mayor a cero.");
        RuleFor(x => x.GeneralLedgerAccount).NotEmpty().MaximumLength(50).WithMessage("La cuenta contable es obligatoria.");
    }
}

public class UpdatePettyCashFundValidator : AbstractValidator<UpdatePettyCashFundDto>
{
    public UpdatePettyCashFundValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de fondo inválido.");
        RuleFor(x => x.FundName).NotEmpty().MaximumLength(150).WithMessage("El nombre descriptivo del fondo es obligatorio.");
        RuleFor(x => x.CustodianEmployeeId).GreaterThan(0).WithMessage("Debe asignar un empleado custodio responsable.");
        RuleFor(x => x.CustodianFullName).NotEmpty().MaximumLength(200).WithMessage("El nombre del custodio es obligatorio.");
        RuleFor(x => x.AssignedLimitAmount).GreaterThan(0).WithMessage("El límite asignado debe ser mayor a cero.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El estatus del fondo es obligatorio.");
        RuleFor(x => x.GeneralLedgerAccount).NotEmpty().MaximumLength(50).WithMessage("La cuenta contable es obligatoria.");
    }
}

public class RegisterPettyCashTransactionValidator : AbstractValidator<RegisterPettyCashTransactionDto>
{
    public RegisterPettyCashTransactionValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.PettyCashFundId).GreaterThan(0).WithMessage("Debe especificar el fondo fijo de caja chica.");
        RuleFor(x => x.TransactionType).NotEmpty().WithMessage("El tipo de movimiento es obligatorio.");
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200).WithMessage("El nombre del beneficiario o proveedor es obligatorio.");
        RuleFor(x => x.ConceptDescription).NotEmpty().MaximumLength(500).WithMessage("El concepto o justificación del gasto es obligatorio.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El importe total del movimiento debe ser mayor a cero.");

        When(x => !string.IsNullOrEmpty(x.CfdiUuid), () =>
        {
            RuleFor(x => x.CfdiUuid).Length(36).WithMessage("El folio fiscal UUID SAT debe contener exactamente 36 caracteres.");
        });

        When(x => !string.IsNullOrEmpty(x.SupplierRfc), () =>
        {
            RuleFor(x => x.SupplierRfc).MinimumLength(12).MaximumLength(13).WithMessage("El RFC del proveedor debe tener entre 12 y 13 caracteres.");
        });
    }
}

public class AuthorizePettyCashTransactionValidator : AbstractValidator<AuthorizePettyCashTransactionDto>
{
    public AuthorizePettyCashTransactionValidator()
    {
        RuleFor(x => x.TransactionId).GreaterThan(0).WithMessage("ID de movimiento inválido.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El usuario autorizador es obligatorio.");
        RuleFor(x => x.Action).Must(a => a == "AUTORIZAR" || a == "RECHAZAR").WithMessage("La acción debe ser AUTORIZAR o RECHAZAR.");
    }
}

public class RequestPettyCashReplenishmentValidator : AbstractValidator<RequestPettyCashReplenishmentDto>
{
    public RequestPettyCashReplenishmentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.PettyCashFundId).GreaterThan(0).WithMessage("Debe especificar el fondo fijo a reponer.");
        RuleFor(x => x.RequestedBy).NotEmpty().WithMessage("El usuario solicitante de reposición es obligatorio.");
        RuleFor(x => x.TransactionIdsToInclude).NotEmpty().WithMessage("Debe seleccionar al menos un comprobante para el paquete de reposición.");
    }
}

public class DisbursePettyCashReplenishmentValidator : AbstractValidator<DisbursePettyCashReplenishmentDto>
{
    public DisbursePettyCashReplenishmentValidator()
    {
        RuleFor(x => x.ReplenishmentId).GreaterThan(0).WithMessage("ID de reposición inválido.");
        RuleFor(x => x.AuthorizedBy).NotEmpty().WithMessage("El usuario tesorero autorizador es obligatorio.");
        RuleFor(x => x.BankDisbursementReference).NotEmpty().MaximumLength(100).WithMessage("La referencia de dispersión bancaria es obligatoria.");
    }
}

public class CreatePettyCashExpenseCategoryValidator : AbstractValidator<CreatePettyCashExpenseCategoryDto>
{
    public CreatePettyCashExpenseCategoryValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.CategoryCode).NotEmpty().MaximumLength(50).WithMessage("El código del concepto de gasto es obligatorio.");
        RuleFor(x => x.CategoryName).NotEmpty().MaximumLength(150).WithMessage("El nombre del concepto de gasto es obligatorio.");
        RuleFor(x => x.GeneralLedgerAccount).NotEmpty().MaximumLength(50).WithMessage("La cuenta contable es obligatoria.");
        RuleFor(x => x.MaximumAmountAllowed).GreaterThan(0).WithMessage("El importe máximo permitido debe ser mayor a cero.");
    }
}

public class ExecutePettyCashAuditCountValidator : AbstractValidator<ExecutePettyCashAuditCountDto>
{
    public ExecutePettyCashAuditCountValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.PettyCashFundId).GreaterThan(0).WithMessage("Debe especificar el fondo fijo a auditar.");
        RuleFor(x => x.AuditorName).NotEmpty().MaximumLength(200).WithMessage("El nombre del auditor responsable es obligatorio.");
        RuleFor(x => x.CashCountedAmount).GreaterThanOrEqualTo(0).WithMessage("El conteo de efectivo no puede ser negativo.");
        RuleFor(x => x.PendingVouchersAmount).GreaterThanOrEqualTo(0).WithMessage("El importe de vales no puede ser negativo.");
        RuleFor(x => x.PendingInvoicesAmount).GreaterThanOrEqualTo(0).WithMessage("El importe de facturas no puede ser negativo.");
    }
}

public class VerifyExpenseProofValidator : AbstractValidator<VerifyExpenseProofDto>
{
    public VerifyExpenseProofValidator()
    {
        RuleFor(x => x.TransactionId).GreaterThan(0).WithMessage("ID de movimiento inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.VerifiedBy).NotEmpty().WithMessage("El usuario revisor es obligatorio.");
        RuleFor(x => x.CfdiUuid).NotEmpty().Length(36).WithMessage("El folio fiscal UUID SAT debe tener exactamente 36 caracteres.");
        RuleFor(x => x.SupplierRfc).NotEmpty().MinimumLength(12).MaximumLength(13).WithMessage("El RFC debe contener entre 12 y 13 caracteres.");
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200).WithMessage("La razón social del emisor es obligatoria.");
        RuleFor(x => x.TotalAmount).GreaterThan(0).WithMessage("El importe comprobado debe ser mayor a cero.");
    }
}

public class ReviewComprobacionValidator : AbstractValidator<ReviewComprobacionDto>
{
    public ReviewComprobacionValidator()
    {
        RuleFor(x => x.TransactionId).GreaterThan(0).WithMessage("ID de movimiento inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.Reviewer).NotEmpty().WithMessage("El usuario auditor/contralor es obligatorio.");
        RuleFor(x => x.Decision).Must(d => d == "ACEPTAR" || d == "RECHAZAR").WithMessage("La decisión debe ser ACEPTAR o RECHAZAR.");
        When(x => x.Decision == "RECHAZAR", () =>
        {
            RuleFor(x => x.RejectionReason).NotEmpty().WithMessage("Debe indicar el motivo de rechazo de la comprobación.");
        });
    }
}

public class GeneratePettyCashBankLayoutValidator : AbstractValidator<GeneratePettyCashBankLayoutDto>
{
    public GeneratePettyCashBankLayoutValidator()
    {
        RuleFor(x => x.ReplenishmentId).GreaterThan(0).WithMessage("ID de reposición inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.BankCode).NotEmpty().Must(b => b == "BANORTE" || b == "BBVA" || b == "SANTANDER")
            .WithMessage("El banco para dispersión debe ser BANORTE, BBVA o SANTANDER.");
        RuleFor(x => x.GeneratedBy).NotEmpty().WithMessage("El usuario generador es obligatorio.");
    }
}

public class UploadPettyCashEvidenceValidator : AbstractValidator<UploadPettyCashEvidenceDto>
{
    public UploadPettyCashEvidenceValidator()
    {
        RuleFor(x => x.PettyCashTransactionId).GreaterThan(0).WithMessage("ID de movimiento de caja chica inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255).WithMessage("El nombre del archivo es obligatorio.");
        RuleFor(x => x.FileType).NotEmpty().MaximumLength(20).WithMessage("El tipo de archivo es obligatorio.");
        RuleFor(x => x.FilePath).NotEmpty().MaximumLength(500).WithMessage("La ruta del archivo es obligatoria.");
    }
}

public class SavePettyCashFundLegacyRequestValidator : AbstractValidator<SavePettyCashFundLegacyRequest>
{
    public SavePettyCashFundLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.FundName).NotEmpty().MaximumLength(150).WithMessage("El nombre descriptivo del fondo es obligatorio.");
        RuleFor(x => x)
            .Must(x => x.CustodianEmployeeId > 0 || x.ResponsibleBeneficiaryId > 0)
            .WithMessage("Se requiere al menos un Responsable (Trabajador o Beneficiario).");
        RuleFor(x => x)
            .Must(x => !(x.CustodianEmployeeId > 0 && x.ResponsibleBeneficiaryId > 0))
            .WithMessage("No puedes seleccionar operador y beneficiario a la vez.");
    }
}

public class IncreasePettyCashFundAmountRequestValidator : AbstractValidator<IncreasePettyCashFundAmountRequest>
{
    public IncreasePettyCashFundAmountRequestValidator()
    {
        RuleFor(x => x.FundId).GreaterThan(0).WithMessage("ID de fondo inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El ID de empresa debe ser mayor a cero.");
        RuleFor(x => x.AmountText)
            .Must(t => !string.IsNullOrWhiteSpace(t))
            .WithMessage("Favor de capturar un importe");
        RuleFor(x => x.AmountText)
            .Must(t => decimal.TryParse(t?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.AmountText))
            .WithMessage("Favor de capturar un importe numérico válido");
        RuleFor(x => x.AmountText)
            .Must(t => decimal.TryParse(t?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var val) && val != 0m)
            .When(x => !string.IsNullOrWhiteSpace(x.AmountText) && decimal.TryParse(x.AmountText?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out _))
            .WithMessage("El importe no puede ser cero");
    }
}
