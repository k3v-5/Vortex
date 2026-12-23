using FluentValidation;

namespace Vortex.Application.Features.SubcontractorCarriers;

public class CreateSubcontractorCarrierRequestValidator : AbstractValidator<CreateSubcontractorCarrierRequest>
{
    public CreateSubcontractorCarrierRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de transportista permisionario es obligatorio.");
        RuleFor(x => x.LegalName).NotEmpty().MaximumLength(200).WithMessage("La razón social es obligatoria.");
        RuleFor(x => x.Rfc).NotEmpty().MinimumLength(12).MaximumLength(13).WithMessage("El RFC debe contener entre 12 y 13 caracteres.");
        RuleFor(x => x.PostalCode).NotEmpty().Length(5).WithMessage("El código postal debe ser de 5 caracteres.");
        RuleFor(x => x.Street).NotEmpty().WithMessage("La calle del domicilio fiscal es obligatoria.");
        RuleFor(x => x.Municipality).NotEmpty().WithMessage("El municipio es obligatorio.");
        RuleFor(x => x.State).NotEmpty().WithMessage("El estado es obligatorio.");
    }
}

public class UpdateSubcontractorCarrierRequestValidator : AbstractValidator<UpdateSubcontractorCarrierRequest>
{
    public UpdateSubcontractorCarrierRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El identificador es obligatorio.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.LegalName).NotEmpty().MaximumLength(200).WithMessage("La razón social es obligatoria.");
        RuleFor(x => x.Rfc).NotEmpty().MinimumLength(12).MaximumLength(13).WithMessage("El RFC debe contener entre 12 y 13 caracteres.");
    }
}

public class CreateSubcontractorBankAccountRequestValidator : AbstractValidator<CreateSubcontractorBankAccountRequest>
{
    public CreateSubcontractorBankAccountRequestValidator()
    {
        RuleFor(x => x.SubcontractorCarrierId).GreaterThan(0).WithMessage("El transportista permisionario es obligatorio.");
        RuleFor(x => x.BankName).NotEmpty().WithMessage("La institución bancaria es obligatoria.");
        RuleFor(x => x.Clabe).NotEmpty().Length(18).WithMessage("La clave bancaria estandarizada (CLABE) debe ser exactamente de 18 dígitos.");
        RuleFor(x => x.BeneficiaryName).NotEmpty().WithMessage("El nombre del beneficiario es obligatorio.");
    }
}

public class AssignSubcontractorVehicleRequestValidator : AbstractValidator<AssignSubcontractorVehicleRequest>
{
    public AssignSubcontractorVehicleRequestValidator()
    {
        RuleFor(x => x.SubcontractorCarrierId).GreaterThan(0).WithMessage("El transportista permisionario es obligatorio.");
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0).WithMessage("La orden de asignación es obligatoria.");
        RuleFor(x => x.UnitEconomicNumber).NotEmpty().WithMessage("El número económico de la unidad es obligatorio.");
        RuleFor(x => x.UnitPlate).NotEmpty().WithMessage("La placa del tractocamión es obligatoria.");
        RuleFor(x => x.OperatorFullName).NotEmpty().WithMessage("El nombre del operador es obligatorio.");
    }
}

public class CreateSubcontractorTripAgreementRequestValidator : AbstractValidator<CreateSubcontractorTripAgreementRequest>
{
    public CreateSubcontractorTripAgreementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.SubcontractorCarrierId).GreaterThan(0).WithMessage("El transportista permisionario es obligatorio.");
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("El identificador del pedido es obligatorio.");
        RuleFor(x => x.OrderFolio).NotEmpty().WithMessage("El folio del pedido es obligatorio.");
        RuleFor(x => x.FreightSubtotal).GreaterThan(0).WithMessage("El subtotal pactado del flete debe ser mayor a cero.");
        RuleFor(x => x.VatRate).GreaterThanOrEqualTo(0).WithMessage("La tasa de IVA debe ser mayor o igual a cero.");
        RuleFor(x => x.VatRetentionRate).Equal(0.04m).WithMessage("La tasa de retención de IVA para fletes subcontratados debe ser del 4% (0.04).");
    }
}

public class RequestSubcontractorAdvanceRequestValidator : AbstractValidator<RequestSubcontractorAdvanceRequest>
{
    public RequestSubcontractorAdvanceRequestValidator()
    {
        RuleFor(x => x.SubcontractorTripAgreementId).GreaterThan(0).WithMessage("El convenio de flete es obligatorio.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("El importe del anticipo debe ser mayor a cero.");
        RuleFor(x => x.Concept).NotEmpty().WithMessage("El concepto del anticipo es obligatorio.");
        RuleFor(x => x.DisbursementMethod).NotEmpty().WithMessage("El método de dispersión es obligatorio.");
    }
}

public class ReconcileTripInvoiceRequestValidator : AbstractValidator<ReconcileTripInvoiceRequest>
{
    public ReconcileTripInvoiceRequestValidator()
    {
        RuleFor(x => x.AgreementId).GreaterThan(0).WithMessage("El convenio de viaje es obligatorio.");
        RuleFor(x => x.ProviderInvoiceUuid).NotEmpty().Length(36).WithMessage("El UUID fiscal del SAT debe contener exactamente 36 caracteres.");
        RuleFor(x => x.ProviderInvoiceAmount).GreaterThan(0).WithMessage("El importe facturado por el transportista debe ser mayor a cero.");
    }
}
