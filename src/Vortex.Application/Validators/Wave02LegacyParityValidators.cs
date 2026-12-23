using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using Vortex.Application.Features.Payroll.Dtos;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;

namespace Vortex.Application.Validators;

public sealed class LinkOrderToInvoiceWave02RequestValidator : AbstractValidator<LinkOrderToInvoiceWave02Request>
{
    public LinkOrderToInvoiceWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId debe ser mayor a 0.");
        RuleFor(x => x.InvoiceId).GreaterThan(0).WithMessage("InvoiceId debe ser mayor a 0.");
    }
}

public sealed class ReleaseOrderCartaPorteWave02RequestValidator : AbstractValidator<ReleaseOrderCartaPorteWave02Request>
{
    public ReleaseOrderCartaPorteWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId debe ser mayor a 0.");
    }
}

public sealed class UpdateOrderInvoicedAmountWave02RequestValidator : AbstractValidator<UpdateOrderInvoicedAmountWave02Request>
{
    public UpdateOrderInvoicedAmountWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("Ocurrió un error al actualizar el pedido, llame a soporte por favor");
        RuleFor(x => x.FreightRateAmount).GreaterThan(0m).WithMessage("Ocurrió un error al actualizar el pedido, llame a soporte por favor");
    }
}

public sealed class RelateOrderCarrierWave02RequestValidator : AbstractValidator<RelateOrderCarrierWave02Request>
{
    public RelateOrderCarrierWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId debe ser mayor a 0.");
        RuleFor(x => x.SubcontractorCarrierId).GreaterThan(0).WithMessage("Para relacionar, debe de seleccionar primero un transportista.");
        RuleFor(x => x.OrderAmount).GreaterThan(0m).WithMessage("Para relacionar, debe de agregar un importe mayor a cero.");
    }
}

public sealed class ExportDiotBatchLayoutWave02RequestValidator : AbstractValidator<ExportDiotBatchLayoutWave02Request>
{
    public ExportDiotBatchLayoutWave02RequestValidator()
    {
        RuleFor(x => x.FiscalYear).GreaterThan(0).WithMessage("Debe seleccionar un año para la consulta");
        RuleFor(x => x.FiscalMonth).InclusiveBetween(1, 12).WithMessage("Debe seleccionar un mes para la consulta");
    }
}

public sealed class StampPayrollReceiptsWave02RequestValidator : AbstractValidator<StampPayrollReceiptsWave02Request>
{
    public StampPayrollReceiptsWave02RequestValidator()
    {
        RuleFor(x => x.ReceiptIds).NotNull().Must(x => x.Count > 0).WithMessage("Debe seleccionar al menos un recibo de nómina.");
    }
}

public sealed class SaveMachineryDayTaskWave02RequestValidator : AbstractValidator<SaveMachineryDayTaskWave02Request>
{
    public SaveMachineryDayTaskWave02RequestValidator()
    {
        RuleFor(x => x.MachineryUnitId).GreaterThan(0).WithMessage("Favor de llenar todos los datos.");
        RuleFor(x => x.TaskCode).NotEmpty().WithMessage("Favor de llenar todos los datos.");
        RuleFor(x => x.InitialHourMeter).GreaterThanOrEqualTo(0m).WithMessage("Favor de llenar todos los datos.");
        RuleFor(x => x.FinalHourMeter).GreaterThanOrEqualTo(x => x.InitialHourMeter).WithMessage("Favor de llenar todos los datos.");
    }
}

public sealed class MachineryOperationalCloseWave02RequestValidator : AbstractValidator<MachineryOperationalCloseWave02Request>
{
    public MachineryOperationalCloseWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId debe ser mayor a 0.");
    }
}

public sealed class ReopenMachineryOrderWave02RequestValidator : AbstractValidator<ReopenMachineryOrderWave02Request>
{
    public ReopenMachineryOrderWave02RequestValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("OrderId debe ser mayor a 0.");
    }
}

public sealed class ExecuteGenericReportChartWave02RequestValidator : AbstractValidator<ExecuteGenericReportChartWave02Request>
{
    public ExecuteGenericReportChartWave02RequestValidator()
    {
        RuleFor(x => x.ReportId).GreaterThan(0).WithMessage("Favor de seleccionar primero el reporte a graficar");
    }
}

public sealed class ExecuteAiReportQueryWave02RequestValidator : AbstractValidator<ExecuteAiReportQueryWave02Request>
{
    public ExecuteAiReportQueryWave02RequestValidator()
    {
        RuleFor(x => x.Prompt).NotEmpty().WithMessage("Debe capturar una consulta para el reporte IA.");
    }
}

public sealed class StampCartaPorteOrdersWave02RequestValidator : AbstractValidator<StampCartaPorteOrdersWave02Request>
{
    public StampCartaPorteOrdersWave02RequestValidator()
    {
        RuleFor(x => x.OrderIds).NotNull().Must(x => x.Count > 0).WithMessage("¡Es necesario seleccionar un Pedido para Timbrar!");
    }
}

public sealed class BulkDownloadCartaPorteWave02RequestValidator : AbstractValidator<BulkDownloadCartaPorteWave02Request>
{
    public BulkDownloadCartaPorteWave02RequestValidator()
    {
        RuleFor(x => x.ComprobanteIds).NotNull().Must(x => x!.Count > 0).WithMessage("No fue seleccionado ningun archivo!.");
    }
}

public sealed class UpdateCartaPorteCarrierInfoWave02RequestValidator : AbstractValidator<UpdateCartaPorteCarrierInfoWave02Request>
{
    public UpdateCartaPorteCarrierInfoWave02RequestValidator()
    {
        RuleFor(x => x.TractorLicensePlate).NotEmpty().WithMessage("La placa del tractocamión es obligatoria.");
        RuleFor(x => x.SctPermitNumber).NotEmpty().WithMessage("El número de permiso SCT es obligatorio.");
    }
}

public sealed class CancelStampedInvoiceWave02RequestValidator : AbstractValidator<CancelStampedInvoiceWave02Request>
{
    public CancelStampedInvoiceWave02RequestValidator()
    {
        RuleFor(x => x.DocumentId).GreaterThan(0).WithMessage("DocumentId debe ser mayor a 0.");
        RuleFor(x => x.CancellationReason).NotEmpty().WithMessage("El motivo de cancelación es obligatorio.");
    }
}

public sealed class ExportStampedDocumentsPackageWave02RequestValidator : AbstractValidator<ExportStampedDocumentsPackageWave02Request>
{
    public ExportStampedDocumentsPackageWave02RequestValidator()
    {
        RuleFor(x => x.DocumentIds).NotNull().Must(x => x.Count > 0).WithMessage("No fue seleccionado ningun archivo!.");
    }
}
