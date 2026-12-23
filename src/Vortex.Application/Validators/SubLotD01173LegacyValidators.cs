using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.173 FluentValidation Validators (PARITY_MATRIX L920-L925)
// =================================================================================================

public class SaveWorkshopMasterBitacoraRecordLegacyRequestValidator : AbstractValidator<SaveWorkshopMasterBitacoraRecordLegacyRequest>
{
    public SaveWorkshopMasterBitacoraRecordLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WorkOrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.QuantityCount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.TotalCostAmount).GreaterThanOrEqualTo(0m);
    }
}

public class SaveOpenMaintenanceOrderMonitorLegacyRequestValidator : AbstractValidator<SaveOpenMaintenanceOrderMonitorLegacyRequest>
{
    public SaveOpenMaintenanceOrderMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.OpenDaysCount).GreaterThanOrEqualTo(0);
    }
}

public class SaveVinTripConsolidationMonitorLegacyRequestValidator : AbstractValidator<SaveVinTripConsolidationMonitorLegacyRequest>
{
    public SaveVinTripConsolidationMonitorLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VinId).GreaterThan(0);
        RuleFor(x => x.BitacoraFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.FreightAmount).GreaterThanOrEqualTo(0m);
    }
}

public class CreateClientVendorNettingHeaderLegacyRequestValidator : AbstractValidator<CreateClientVendorNettingHeaderLegacyRequest>
{
    public CreateClientVendorNettingHeaderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ExchangeRate).GreaterThan(0m);
    }
}

public class AddClientVendorNettingLineLegacyRequestValidator : AbstractValidator<AddClientVendorNettingLineLegacyRequest>
{
    public AddClientVendorNettingLineLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.NettingHeaderId).GreaterThan(0);
        RuleFor(x => x.SourceDocumentId).GreaterThan(0);
        RuleFor(x => x.PartyId).GreaterThan(0);
        RuleFor(x => x.AppliedAmount)
            .GreaterThan(0m)
            .WithMessage("El monto a aplicar debe ser mayor a 0.");
        RuleFor(x => x.AppliedAmount)
            .LessThanOrEqualTo(x => x.RemainingBalanceBefore)
            .WithMessage("El monto a aplicar excede el saldo pendiente de la factura.");
        RuleFor(x => x.DocumentSide)
            .Must(s => s is "COMPROBANTE_FISCAL" or "FACTURA_COMPRA")
            .WithMessage("El lado documental debe ser COMPROBANTE_FISCAL o FACTURA_COMPRA.");
    }
}

public class CalculatePayrollSalarySimulationLegacyRequestValidator : AbstractValidator<CalculatePayrollSalarySimulationLegacyRequest>
{
    public CalculatePayrollSalarySimulationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.WorkerName).NotEmpty().MaximumLength(140);
        RuleFor(x => x.PeriodDays).GreaterThan(0).LessThanOrEqualTo(366);
        RuleFor(x => x.UmaValue).GreaterThan(0m);
        RuleFor(x => x.AguinaldoDays).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.VacationDays).GreaterThanOrEqualTo(0m);
        RuleFor(x => x)
            .Must(x => (x.GrossPeriodIncome ?? 0m) > 0m || (x.TargetNetPeriodIncome ?? 0m) > 0m)
            .WithMessage("Debe especificar Ingreso Bruto o Sueldo Neto objetivo positivo.");
    }
}

public class SavePayrollReceiptCostCenterLegacyRequestValidator : AbstractValidator<SavePayrollReceiptCostCenterLegacyRequest>
{
    public SavePayrollReceiptCostCenterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptId).GreaterThan(0);
        RuleFor(x => x.PayrollNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(140);
    }
}

public class BatchAssignReceiptCostCenterLegacyRequestValidator : AbstractValidator<BatchAssignReceiptCostCenterLegacyRequest>
{
    public BatchAssignReceiptCostCenterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RecordIds).NotEmpty();
        RuleFor(x => x.CostCenterId).GreaterThan(0);
        RuleFor(x => x.CostCenterCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CostCenterName).NotEmpty().MaximumLength(140);
    }
}
