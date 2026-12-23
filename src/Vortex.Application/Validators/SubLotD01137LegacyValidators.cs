using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveHighwayTollBoothLegacyRequestValidator : AbstractValidator<SaveHighwayTollBoothLegacyRequest>
{
    public SaveHighwayTollBoothLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.TollBoothCode).NotEmpty().WithMessage("El código de caseta es obligatorio.");
        RuleFor(x => x.TollBoothName).NotEmpty().WithMessage("El nombre de la caseta es obligatorio.");
        RuleFor(x => x.HighwayName).NotEmpty().WithMessage("El nombre de la autopista es obligatorio.");
        RuleFor(x => x.ConcessionaireName).NotEmpty().WithMessage("El nombre de la concesionaria es obligatorio.");
        RuleFor(x => x.BaseTollAmount).GreaterThanOrEqualTo(0).WithMessage("La tarifa base no puede ser negativa.");
        RuleFor(x => x.TagType).NotEmpty().WithMessage("El tipo de TAG es obligatorio.");
        RuleFor(x => x.Status).NotEmpty().WithMessage("El estatus es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class SaveTollBoothTicketFolioLegacyRequestValidator : AbstractValidator<SaveTollBoothTicketFolioLegacyRequest>
{
    public SaveTollBoothTicketFolioLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de gasto de caseta inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.TicketFolio).NotEmpty().WithMessage("El folio de ticket es obligatorio.");
        RuleFor(x => x.NetAmount).GreaterThanOrEqualTo(0).WithMessage("El importe neto no puede ser negativo.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class RequestTollBoothAuthorizationLegacyRequestValidator : AbstractValidator<RequestTollBoothAuthorizationLegacyRequest>
{
    public RequestTollBoothAuthorizationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("ID de bitácora requerido.");
        RuleFor(x => x.TripLogFolio).NotEmpty().WithMessage("El folio de bitácora es obligatorio.");
        RuleFor(x => x.RecipientEmail).NotEmpty().EmailAddress().WithMessage("El correo electrónico del destinatario es inválido.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class LinkTollCfdiExpenseLegacyRequestValidator : AbstractValidator<LinkTollCfdiExpenseLegacyRequest>
{
    public LinkTollCfdiExpenseLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.TripLogId).GreaterThan(0).WithMessage("ID de bitácora requerido.");
        RuleFor(x => x.TollExpenseId).GreaterThan(0).WithMessage("ID de gasto de caseta requerido.");
        RuleFor(x => x.CfdiInvoiceId).GreaterThan(0).WithMessage("ID de factura CFDI requerido.");
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal es obligatorio.");
        RuleFor(x => x.Series).NotEmpty().WithMessage("La serie es obligatoria.");
        RuleFor(x => x.Folio).NotEmpty().WithMessage("El folio es obligatorio.");
        RuleFor(x => x.ConcessionaireRfc).NotEmpty().WithMessage("El RFC de la concesionaria es obligatorio.");
        RuleFor(x => x.ExpenseAmount).GreaterThanOrEqualTo(0).WithMessage("El importe del gasto no puede ser negativo.");
        RuleFor(x => x.CfdiAmount).GreaterThanOrEqualTo(0).WithMessage("El importe del CFDI no puede ser negativo.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class DeleteTollCfdiRelationLegacyRequestValidator : AbstractValidator<DeleteTollCfdiRelationLegacyRequest>
{
    public DeleteTollCfdiRelationLegacyRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("ID de relación inválido.");
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class AuthorizeTollCfdiReconciliationBatchLegacyRequestValidator : AbstractValidator<AuthorizeTollCfdiReconciliationBatchLegacyRequest>
{
    public AuthorizeTollCfdiReconciliationBatchLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.ReconciliationIds).NotEmpty().WithMessage("Debe seleccionar al menos una conciliación para autorizar.");
        RuleFor(x => x.AuthorizeAction).Must(a => a == 0 || a == 1).WithMessage("Acción inválida (1: Autorizar, 0: Rechazar).");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class UploadTollCfdiEvidenceLegacyRequestValidator : AbstractValidator<UploadTollCfdiEvidenceLegacyRequest>
{
    public UploadTollCfdiEvidenceLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.ReconciliationId).GreaterThan(0).WithMessage("ID de conciliación requerido.");
        RuleFor(x => x.TripLogFolio).NotEmpty().WithMessage("El folio de bitácora es obligatorio.");
        RuleFor(x => x.TicketFolio).NotEmpty().WithMessage("El folio de ticket es obligatorio.");
        RuleFor(x => x.FiscalUuid).NotEmpty().WithMessage("El UUID fiscal es obligatorio.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class RegisterTollElectronicTagCrossingLegacyRequestValidator : AbstractValidator<RegisterTollElectronicTagCrossingLegacyRequest>
{
    public RegisterTollElectronicTagCrossingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("ID de empresa requerido.");
        RuleFor(x => x.TagIdentifier).NotEmpty().WithMessage("El identificador del TAG es obligatorio.");
        RuleFor(x => x.UnitCode).NotEmpty().WithMessage("El código de unidad es obligatorio.");
        RuleFor(x => x.TollPlazaCode).NotEmpty().WithMessage("El código de caseta/plaza es obligatorio.");
        RuleFor(x => x.TollPlazaName).NotEmpty().WithMessage("El nombre de la plaza es obligatorio.");
        RuleFor(x => x.ChargedAmount).GreaterThanOrEqualTo(0).WithMessage("El importe cobrado no puede ser negativo.");
        RuleFor(x => x.User).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}
