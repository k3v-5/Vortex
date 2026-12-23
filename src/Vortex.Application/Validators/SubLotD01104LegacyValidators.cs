using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class StageSettlementTreasuryItemRequestValidator : AbstractValidator<StageSettlementTreasuryItemRequest>
{
    public StageSettlementTreasuryItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Scope).NotEmpty().Must(s =>
            s == SettlementTreasuryScopes.Fiscal ||
            s == SettlementTreasuryScopes.NonFiscal ||
            s == SettlementTreasuryScopes.Socios)
            .WithMessage("Alcance de layout de liquidaciones inválido.");
        RuleFor(x => x.SettlementId).GreaterThan(0);
        RuleFor(x => x.OriginType).NotEmpty().Must(t => t == "LI" || t == "GE")
            .WithMessage("El origen de liquidación debe ser LI o GE.");
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Amount).GreaterThan(0m).WithMessage("El monto debe ser mayor a cero.");
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(10);
    }
}

public class GenerateSettlementLayoutBatchRequestValidator : AbstractValidator<GenerateSettlementLayoutBatchRequest>
{
    public GenerateSettlementLayoutBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Scope).NotEmpty();
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0).WithMessage("Debe seleccionar una cuenta bancaria propia.");
        RuleFor(x => x.DepositItemIds).NotEmpty().WithMessage("No se Generó ningún depósito.");
    }
}

public class SaveSettlementDepositReferenceRequestValidator : AbstractValidator<SaveSettlementDepositReferenceRequest>
{
    public SaveSettlementDepositReferenceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Scope).NotEmpty();
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
        RuleFor(x => x.DepositItemId).GreaterThan(0);
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(100)
            .WithMessage("La referencia bancaria es obligatoria.");
        RuleFor(x => x.CheckNumber).GreaterThan(0)
            .When(x => x.PaymentMethodCode != null &&
                       (x.PaymentMethodCode.Trim() == "02" ||
                        x.PaymentMethodCode.Trim().Equals("CHEQUE", System.StringComparison.OrdinalIgnoreCase)))
            .WithMessage("El número de cheque es obligatorio cuando el tipo de pago es Cheque (02).");
    }
}

public class SaveSettlementMassiveReferencesRequestValidator : AbstractValidator<SaveSettlementMassiveReferencesRequest>
{
    public SaveSettlementMassiveReferencesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Scope).NotEmpty();
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
        RuleFor(x => x.DepositItemIds).NotEmpty().WithMessage("No se seleccionó ninguna liquidación.");
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(100);
    }
}

public class StageAlimonyTreasuryDepositRequestValidator : AbstractValidator<StageAlimonyTreasuryDepositRequest>
{
    public StageAlimonyTreasuryDepositRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptId).GreaterThan(0);
        RuleFor(x => x.Trabajador).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NombrePensionado).NotEmpty().MaximumLength(200);
        RuleFor(x => x.BancoNombre).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Periodo).NotEmpty().MaximumLength(60);
        RuleFor(x => x.ImporteNeto).GreaterThan(0m);
    }
}

public class GenerateAlimonyTreasuryLayoutRequestValidator : AbstractValidator<GenerateAlimonyTreasuryLayoutRequest>
{
    public GenerateAlimonyTreasuryLayoutRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.IdCuentaRetiro).GreaterThan(0).WithMessage("Debe seleccionar una cuenta de retiro.");
        RuleFor(x => x.ReceiptIds).NotEmpty().WithMessage("Debe seleccionar al menos un recibo de pensión alimenticia.");
    }
}

public class SaveAlimonyTreasuryReferencesRequestValidator : AbstractValidator<SaveAlimonyTreasuryReferencesRequest>
{
    public SaveAlimonyTreasuryReferencesRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.DepositIds).NotEmpty().WithMessage("Debe seleccionar al menos un registro para agregar la referencia.");
        RuleFor(x => x.Referencia).NotEmpty().MaximumLength(100).WithMessage("Debe capturar la referencia para continuar.");
    }
}

public class CreateLegacySupportTicketRequestValidator : AbstractValidator<CreateLegacySupportTicketRequest>
{
    public CreateLegacySupportTicketRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100).WithMessage("Nombre es Requerido y no debe exceder 100 caracteres.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(3000).WithMessage("Descripcion es Requerida y no debe exceder 3000 caracteres.");
        RuleFor(x => x.ClientPriorityId).InclusiveBetween(1, 4)
            .WithMessage("Es Necesario Seleccionar la Prioridad del Impacto.");
    }
}

public class CreateLegacyTiTicketRequestValidator : AbstractValidator<CreateLegacyTiTicketRequest>
{
    public CreateLegacyTiTicketRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(1000).WithMessage("Título del ticket TI requerido.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(8000).WithMessage("Descripción requerida.");
        RuleFor(x => x.RequesterName).NotEmpty().MaximumLength(150).WithMessage("Nombre del solicitante requerido.");
        RuleFor(x => x.Area).NotEmpty().MaximumLength(150).WithMessage("Área requerida.");
        RuleFor(x => x.EquipmentName).NotEmpty().MaximumLength(200).WithMessage("Nombre del equipo requerido.");
    }
}
