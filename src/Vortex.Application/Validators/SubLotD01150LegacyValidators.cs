using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// L782 Validators
public class UpsertBatchCxpQueueItemLegacyRequestValidator : AbstractValidator<UpsertBatchCxpQueueItemLegacyRequest>
{
    public UpsertBatchCxpQueueItemLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.SupplierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ProcessBatchCxpAccountingLegacyRequestValidator : AbstractValidator<ProcessBatchCxpAccountingLegacyRequest>
{
    public ProcessBatchCxpAccountingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.QueueItemIds).NotEmpty().WithMessage("No se seleccionó ninguna factura para procesar.");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L783 Validators
public class SaveCrmContactDirectoryLegacyRequestValidator : AbstractValidator<SaveCrmContactDirectoryLegacyRequest>
{
    public SaveCrmContactDirectoryLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CrmCompanyId).GreaterThan(0);
        RuleFor(x => x.CrmCompanyName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ContactName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CreateCrmContactTaskOrNoteLegacyRequestValidator : AbstractValidator<CreateCrmContactTaskOrNoteLegacyRequest>
{
    public CreateCrmContactTaskOrNoteLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.CrmContactId).GreaterThan(0);
        RuleFor(x => x.EntryKind).NotEmpty().Must(k => k.Trim().ToUpperInvariant() is "TAREA" or "NOTA");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CloseCrmContactTaskLegacyRequestValidator : AbstractValidator<CloseCrmContactTaskLegacyRequest>
{
    public CloseCrmContactTaskLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TaskId).GreaterThan(0);
        RuleFor(x => x.DurationMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ClosingComment).NotEmpty().MaximumLength(500);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L784 Validator
public class UpsertVendorInvoiceReceiptVoucherLegacyRequestValidator : AbstractValidator<UpsertVendorInvoiceReceiptVoucherLegacyRequest>
{
    public UpsertVendorInvoiceReceiptVoucherLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ReceiptFolio).NotEmpty().MaximumLength(60);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.InvoiceCount).GreaterThan(0);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L785 Validators
public class RegisterYardGateCheckInLegacyRequestValidator : AbstractValidator<RegisterYardGateCheckInLegacyRequest>
{
    public RegisterYardGateCheckInLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.YardName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.GateNumber).NotEmpty().MaximumLength(40);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class RegisterYardGateCheckOutLegacyRequestValidator : AbstractValidator<RegisterYardGateCheckOutLegacyRequest>
{
    public RegisterYardGateCheckOutLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.MovementId).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L786 Validators
public class AddAgreementRouteSegmentLegacyRequestValidator : AbstractValidator<AddAgreementRouteSegmentLegacyRequest>
{
    public AddAgreementRouteSegmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.SegmentId).GreaterThan(0);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.LoadType).NotEmpty().Must(t => t.Trim().ToUpperInvariant() is "VACIO" or "CARGADO");
        RuleFor(x => x.Kilometers).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TollAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ReorderAgreementRouteSegmentLegacyRequestValidator : AbstractValidator<ReorderAgreementRouteSegmentLegacyRequest>
{
    public ReorderAgreementRouteSegmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RouteSegmentRecordId).GreaterThan(0);
        RuleFor(x => x.Direction).NotEmpty().Must(d => d.Trim().ToUpperInvariant() is "UP" or "DOWN");
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

// L787 Validator
public class UpsertAllyCarrierAgreementLegacyRequestValidator : AbstractValidator<UpsertAllyCarrierAgreementLegacyRequest>
{
    public UpsertAllyCarrierAgreementLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AgreementCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.AllyCarrierName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.OriginName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DestinationName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.UnitCategory).NotEmpty().MaximumLength(80);
        RuleFor(x => x.AgreedFreightRate).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
