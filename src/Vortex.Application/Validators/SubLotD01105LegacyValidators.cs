using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveLegacyTiTicketDetailRequestValidator : AbstractValidator<SaveLegacyTiTicketDetailRequest>
{
    public SaveLegacyTiTicketDetailRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TicketId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().WithMessage("Es necesario agregar un Título.").MaximumLength(1000);
        RuleFor(x => x.Description).NotEmpty().WithMessage("Es necesario agregar una Descripción.").MaximumLength(8000);
        RuleFor(x => x.EstimatedHours).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ServiceLevelCode)
            .Must(s => string.IsNullOrWhiteSpace(s) ||
                       s.Trim().ToUpperInvariant() is "N1" or "N2" or "N3" or "N4")
            .WithMessage("Nivel de servicio inválido. Valores permitidos: N1, N2, N3 o N4.");
    }
}

public class UploadLegacyTiTicketAttachmentRequestValidator : AbstractValidator<UploadLegacyTiTicketAttachmentRequest>
{
    public UploadLegacyTiTicketAttachmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TicketId).GreaterThan(0);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ContentBase64).NotEmpty().WithMessage("Debe proporcionar el archivo en Base64.");
    }
}

public class SaveTimeOffLegacyRequestValidator : AbstractValidator<SaveTimeOffLegacyRequest>
{
    public SaveTimeOffLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0).WithMessage("Seleccione un trabajador.");
        RuleFor(x => x.StartHour).InclusiveBetween(0, 23).WithMessage("Ingrese una hora válida (00 a 23)");
        RuleFor(x => x.EndHour).InclusiveBetween(0, 23).WithMessage("El valor ingresado no debe ser mayor a 23.");
        RuleFor(x => x.EndHour).GreaterThan(x => x.StartHour)
            .WithMessage("La hora de fin debe ser mayor a la hora de inicio.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("Ingrese el motivo del permiso Time OFF.").MaximumLength(500);
    }
}

public class SaveUnitAssetTypeCatalogRequestValidator : AbstractValidator<SaveUnitAssetTypeCatalogRequest>
{
    public SaveUnitAssetTypeCatalogRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().WithMessage("Código requerido.").MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nombre requerido.").MaximumLength(150);
        RuleFor(x => x.SubType).NotEmpty()
            .Must(s => s.Trim().ToUpperInvariant() is "CONMOTOR" or "ARRASTRE")
            .WithMessage("SubTipo inválido. Valores permitidos: CONMOTOR o ARRASTRE.");
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class SaveSettlementSupportTypeRequestValidator : AbstractValidator<SaveSettlementSupportTypeRequest>
{
    public SaveSettlementSupportTypeRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().WithMessage("Código requerido.").MaximumLength(50);
        RuleFor(x => x.ConceptDescription).NotEmpty().WithMessage("Concepto requerido.").MaximumLength(250);
    }
}

public class SaveDailyCurrencyRateLegacyRequestValidator : AbstractValidator<SaveDailyCurrencyRateLegacyRequest>
{
    public SaveDailyCurrencyRateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.PesosPerDollar).GreaterThan(0m);
        RuleFor(x => x.SaleRate).GreaterThan(0m);
        RuleFor(x => x.PurchaseRate).GreaterThan(0m);
        RuleFor(x => x.OperatorPayRate).GreaterThan(0m);
        RuleFor(x => x.FixRate).GreaterThan(0m);
        RuleFor(x => x.FlRate).GreaterThan(0m);
    }
}

public class SaveAverageExchangeRateHeaderRequestValidator : AbstractValidator<SaveAverageExchangeRateHeaderRequest>
{
    public SaveAverageExchangeRateHeaderRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().WithMessage("Código requerido.").MaximumLength(150);
    }
}

public class SaveExchangeHouseRateItemRequestValidator : AbstractValidator<SaveExchangeHouseRateItemRequest>
{
    public SaveExchangeHouseRateItemRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AverageExchangeRateHeaderId).GreaterThan(0);
        RuleFor(x => x.ExchangeHouseName).NotEmpty().WithMessage("Casa de cambio requerida.").MaximumLength(200);
        RuleFor(x => x.ExchangeRate).GreaterThan(0m).WithMessage("El tipo de cambio debe ser mayor a cero.");
    }
}
