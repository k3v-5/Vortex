using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class UpdateOrderRequiredEquipmentWave10RequestValidator : AbstractValidator<UpdateOrderRequiredEquipmentWave10Request>
{
    public UpdateOrderRequiredEquipmentWave10RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.RequiredEquipmentSpec).NotEmpty().MaximumLength(150);
    }
}

public sealed class UpdatePermisionarioUnitEcoWave10RequestValidator : AbstractValidator<UpdatePermisionarioUnitEcoWave10Request>
{
    public UpdatePermisionarioUnitEcoWave10RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.NewEconomicNumber).NotEmpty().MaximumLength(40);
    }
}

public sealed class UpdateScheduledDeductionWave10RequestValidator : AbstractValidator<UpdateScheduledDeductionWave10Request>
{
    public UpdateScheduledDeductionWave10RequestValidator()
    {
        RuleFor(x => x.EmployeeSavingsAccountId).GreaterThan(0);
        RuleFor(x => x.NewScheduledAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class EditBankMovementWave10RequestValidator : AbstractValidator<EditBankMovementWave10Request>
{
    public EditBankMovementWave10RequestValidator()
    {
        RuleFor(x => x.BankMovementId).GreaterThan(0);
        RuleFor(x => x.NewAmount).GreaterThan(0m);
        RuleFor(x => x.Concept).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateRelatedWarehouseProductWave10RequestValidator : AbstractValidator<UpdateRelatedWarehouseProductWave10Request>
{
    public UpdateRelatedWarehouseProductWave10RequestValidator()
    {
        RuleFor(x => x.StockItemId).GreaterThan(0);
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AssignItAccessoriesWave10RequestValidator : AbstractValidator<AssignItAccessoriesWave10Request>
{
    public AssignItAccessoriesWave10RequestValidator()
    {
        RuleFor(x => x.ComputerAssignmentId).GreaterThan(0);
        RuleFor(x => x.AccessoryLabels).NotEmpty();
    }
}

public sealed class ComputeVendorInvoiceTaxesWave10RequestValidator : AbstractValidator<ComputeVendorInvoiceTaxesWave10Request>
{
    public ComputeVendorInvoiceTaxesWave10RequestValidator()
    {
        RuleFor(x => x.VendorPayableInvoiceId).GreaterThan(0);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AddInvoicesToCounterReceiptWave10RequestValidator : AbstractValidator<AddInvoicesToCounterReceiptWave10Request>
{
    public AddInvoicesToCounterReceiptWave10RequestValidator()
    {
        RuleFor(x => x.CounterReceiptId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceIds).NotEmpty();
    }
}

public sealed class UpdateCounterReceiptReviewDateWave10RequestValidator : AbstractValidator<UpdateCounterReceiptReviewDateWave10Request>
{
    public UpdateCounterReceiptReviewDateWave10RequestValidator()
    {
        RuleFor(x => x.CounterReceiptId).GreaterThan(0);
    }
}

public sealed class ApplyInvoicesToFactoringWave10RequestValidator : AbstractValidator<ApplyInvoicesToFactoringWave10Request>
{
    public ApplyInvoicesToFactoringWave10RequestValidator()
    {
        RuleFor(x => x.FactoringContractId).GreaterThan(0);
        RuleFor(x => x.InvoiceIds).NotEmpty();
    }
}
