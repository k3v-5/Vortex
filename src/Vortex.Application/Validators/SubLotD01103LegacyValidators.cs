using System;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class SaveMobileTelephonyCorporateAccountLegacyRequestValidator
    : AbstractValidator<SaveMobileTelephonyCorporateAccountLegacyRequest>
{
    public SaveMobileTelephonyCorporateAccountLegacyRequestValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AccountDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CreditLimitAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SaveMobileTelephonyDeviceLegacyRequestValidator
    : AbstractValidator<SaveMobileTelephonyDeviceLegacyRequest>
{
    public SaveMobileTelephonyDeviceLegacyRequestValidator()
    {
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Imei).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CommercialValue).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.BatteryHealthPercentage).InclusiveBetween(0, 100);
        RuleFor(x => x.PurchaseDateUtc.Date)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.Date)
            .WithMessage("La fecha de compra no puede ser mayor a la fecha actual.");
    }
}

public sealed class SaveMobileTelephonyDataPlanLegacyRequestValidator
    : AbstractValidator<SaveMobileTelephonyDataPlanLegacyRequest>
{
    public SaveMobileTelephonyDataPlanLegacyRequestValidator()
    {
        RuleFor(x => x.PlanName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.MonthlyRentPrice).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.SpeedThrottleAfterCapKbps).GreaterThanOrEqualTo(0);
    }
}

public sealed class UpdateReeferUnitAssetLegacyRequestValidator
    : AbstractValidator<UpdateReeferUnitAssetLegacyRequest>
{
    public UpdateReeferUnitAssetLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.EquipmentCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.SerialNumber).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SupportedZonesCount).GreaterThan(0);
        RuleFor(x => x.AuxiliaryTankCapacityLiters).GreaterThan(0m);
    }
}

public sealed class SaveFleetUnitSubTypeClassLegacyRequestValidator
    : AbstractValidator<SaveFleetUnitSubTypeClassLegacyRequest>
{
    public SaveFleetUnitSubTypeClassLegacyRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}

public sealed class SaveReeferUnitSubTypeLegacyRequestValidator
    : AbstractValidator<SaveReeferUnitSubTypeLegacyRequest>
{
    public SaveReeferUnitSubTypeLegacyRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.VehicleLoadCapacity).GreaterThanOrEqualTo(0);
    }
}

public sealed class SaveTreasuryLayoutTemplateLegacyRequestValidator
    : AbstractValidator<SaveTreasuryLayoutTemplateLegacyRequest>
{
    public SaveTreasuryLayoutTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.BankId).GreaterThan(0);
        RuleFor(x => x.BankName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.LayoutName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TreasuryType).NotEmpty().MaximumLength(50);
    }
}

public sealed class StageTreasuryLayoutDepositItemRequestValidator
    : AbstractValidator<StageTreasuryLayoutDepositItemRequest>
{
    public StageTreasuryLayoutDepositItemRequestValidator()
    {
        RuleFor(x => x.TreasuryScope).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.DepositKind).NotEmpty().MaximumLength(40);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.ExchangeRate).GreaterThan(0m);
    }
}

public sealed class ValidateTreasuryLayoutRequestValidator
    : AbstractValidator<ValidateTreasuryLayoutRequest>
{
    public ValidateTreasuryLayoutRequestValidator()
    {
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
        RuleFor(x => x.DepositItemIds).NotEmpty();
    }
}

public sealed class GenerateTreasuryLayoutBatchLegacyRequestValidator
    : AbstractValidator<GenerateTreasuryLayoutBatchLegacyRequest>
{
    public GenerateTreasuryLayoutBatchLegacyRequestValidator()
    {
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
        RuleFor(x => x.DepositItemIds).NotEmpty();
    }
}

public sealed class SaveTreasuryDepositReferencesLegacyRequestValidator
    : AbstractValidator<SaveTreasuryDepositReferencesLegacyRequest>
{
    public SaveTreasuryDepositReferencesLegacyRequestValidator()
    {
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.DepositItemId).GreaterThan(0);
            item.RuleFor(i => i.ReferenceNumber).NotEmpty().MaximumLength(100);
            item.RuleFor(i => i.PaymentMethodCode).NotEmpty().MaximumLength(30);
            item.RuleFor(i => i.CheckNumber)
                .NotNull()
                .GreaterThan(0)
                .When(i => string.Equals(i.PaymentMethodCode, "02", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(i.PaymentMethodCode, "CHEQUE", StringComparison.OrdinalIgnoreCase))
                .WithMessage("El folio de cheque es obligatorio cuando la forma de pago es Cheque (02).");
        });
    }
}

public sealed class GenerateTreasuryPolicyWithoutReferenceRequestValidator
    : AbstractValidator<GenerateTreasuryPolicyWithoutReferenceRequest>
{
    public GenerateTreasuryPolicyWithoutReferenceRequestValidator()
    {
        RuleFor(x => x.DepositItemId).GreaterThan(0);
        RuleFor(x => x.WithdrawalBankAccountId).GreaterThan(0);
    }
}

public sealed class CancelTreasuryDepositReferenceRequestValidator
    : AbstractValidator<CancelTreasuryDepositReferenceRequest>
{
    public CancelTreasuryDepositReferenceRequestValidator()
    {
        RuleFor(x => x.DepositItemId).GreaterThan(0);
    }
}

public sealed class CancelTreasuryLayoutDepositRequestValidator
    : AbstractValidator<CancelTreasuryLayoutDepositRequest>
{
    public CancelTreasuryLayoutDepositRequestValidator()
    {
        RuleFor(x => x.DepositItemId).GreaterThan(0);
    }
}

public sealed class UndoTreasuryLayoutByTokenRequestValidator
    : AbstractValidator<UndoTreasuryLayoutByTokenRequest>
{
    public UndoTreasuryLayoutByTokenRequestValidator()
    {
        RuleFor(x => x.BatchToken).NotEmpty().MaximumLength(60);
    }
}
