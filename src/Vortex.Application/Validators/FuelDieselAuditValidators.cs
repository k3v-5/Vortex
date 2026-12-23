using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class CreateFuelVoucherRequestValidator : AbstractValidator<CreateFuelVoucherRequest>
{
    public CreateFuelVoucherRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitTractorId).GreaterThan(0).WithMessage("El tractocamión es obligatorio.");
        RuleFor(x => x.TractorPlate).NotEmpty().WithMessage("La placa del tractocamión es obligatoria.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
        RuleFor(x => x.DriverLicenseNumber).NotEmpty().WithMessage("La licencia del operador es obligatoria.");
        RuleFor(x => x.AuthorizedLiters).GreaterThan(0).WithMessage("Los litros autorizados deben ser mayores a cero.");
        RuleFor(x => x.EstimatedPricePerLiter).GreaterThan(0).WithMessage("El precio estimado por litro debe ser mayor a cero.");
        RuleFor(x => x.PreviousOdometerKm).GreaterThanOrEqualTo(0).WithMessage("El odómetro previo no puede ser negativo.");
        RuleFor(x => x.EstimatedTargetOdometerKm).GreaterThanOrEqualTo(x => x.PreviousOdometerKm)
            .WithMessage("El odómetro estimado meta debe ser mayor o igual al odómetro previo.");
        RuleFor(x => x.ExpectedKmPerLiter).GreaterThan(0).WithMessage("El rendimiento esperado km/L debe ser mayor a cero.");
    }
}

public class RegisterFuelDispensationRequestValidator : AbstractValidator<RegisterFuelDispensationRequest>
{
    public RegisterFuelDispensationRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.FuelVoucherId).GreaterThan(0).WithMessage("El vale de combustible es obligatorio.");
        RuleFor(x => x.DispensationTicketFolio).NotEmpty().MaximumLength(50).WithMessage("El folio de ticket o despacho es obligatorio.");
        RuleFor(x => x.DispensedLiters).GreaterThan(0).WithMessage("Los litros despachados deben ser mayores a cero.");
        RuleFor(x => x.PricePerLiter).GreaterThan(0).WithMessage("El precio por litro debe ser mayor a cero.");
        RuleFor(x => x.CurrentOdometerKm).GreaterThan(0).WithMessage("La lectura de odómetro actual es obligatoria y debe ser mayor a cero.");
        RuleFor(x => x.RegisteredByUsername).NotEmpty().WithMessage("El usuario que registra el despacho es obligatorio.");
    }
}

public class AuditEcmPerformanceRequestValidator : AbstractValidator<AuditEcmPerformanceRequest>
{
    public AuditEcmPerformanceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.UnitTractorId).GreaterThan(0).WithMessage("El tractocamión es obligatorio.");
        RuleFor(x => x.TargetKmPerLiter).GreaterThan(0).WithMessage("El rendimiento objetivo de ruta debe ser mayor a cero.");
        RuleFor(x => x.EcmMeasuredKmPerLiter).GreaterThan(0).WithMessage("El rendimiento medido por computadora ECM debe ser mayor a cero.");
        RuleFor(x => x.DispensedLiters).GreaterThan(0).WithMessage("Los litros despachados deben ser mayores a cero.");
        RuleFor(x => x.PerformedByUsername).NotEmpty().WithMessage("El usuario auditor es obligatorio.");
    }
}

public class InvestigateFuelAnomalyRequestValidator : AbstractValidator<InvestigateFuelAnomalyRequest>
{
    public InvestigateFuelAnomalyRequestValidator()
    {
        RuleFor(x => x.AuditRecordId).GreaterThan(0).WithMessage("El registro de auditoría es obligatorio.");
        RuleFor(x => x.InvestigationNotes).NotEmpty().MaximumLength(1000).WithMessage("Las notas de investigación son obligatorias (máximo 1,000 caracteres).");
        RuleFor(x => x.NewClassification).NotEmpty().WithMessage("La clasificación de auditoría es obligatoria.");
        RuleFor(x => x.InvestigatedByUsername).NotEmpty().WithMessage("El auditor que concluye la investigación es obligatorio.");
    }
}

public class ReconcileFuelWithVendorInvoiceRequestValidator : AbstractValidator<ReconcileFuelWithVendorInvoiceRequest>
{
    public ReconcileFuelWithVendorInvoiceRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0).WithMessage("La factura del proveedor es obligatoria.");
        RuleFor(x => x.VendorInvoiceFolio).NotEmpty().WithMessage("El folio de la factura fiscal es obligatorio.");
        RuleFor(x => x.FuelDispensationIds).NotEmpty().WithMessage("Debe incluir al menos un despacho de combustible para conciliar.");
        RuleFor(x => x.InvoiceTotalAmount).GreaterThan(0).WithMessage("El importe total de la factura debe ser mayor a cero.");
        RuleFor(x => x.ReconciledByUsername).NotEmpty().WithMessage("El usuario conciliador es obligatorio.");
    }
}

public class ImportExternalCardBatchRequestValidator : AbstractValidator<ImportExternalCardBatchRequest>
{
    public ImportExternalCardBatchRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ProviderCardType).NotEmpty().WithMessage("El proveedor de monedero/tarjeta es obligatorio.");
        RuleFor(x => x.Transactions).NotEmpty().WithMessage("El lote debe contener al menos una transacción de tarjeta.");
    }
}

public class UpsertFuelPricingRequestValidator : AbstractValidator<UpsertFuelPricingRequest>
{
    public UpsertFuelPricingRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TerminalZoneCode).NotEmpty().MaximumLength(20).WithMessage("El código de zona de terminal TAR es obligatorio.");
        RuleFor(x => x.TerminalZoneName).NotEmpty().MaximumLength(150).WithMessage("El nombre de la terminal de almacenamiento es obligatorio.");
        RuleFor(x => x.FuelBrand).NotEmpty().MaximumLength(100).WithMessage("La marca o distribuidor de combustible es obligatorio.");
        RuleFor(x => x.BasePricePerLiterExTax).GreaterThan(0).WithMessage("El precio base por litro sin impuestos debe ser mayor a cero.");
    }
}
