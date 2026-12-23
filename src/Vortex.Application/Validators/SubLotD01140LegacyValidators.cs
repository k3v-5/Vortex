using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class WorkshopCalendarFilterLegacyRequestValidator : AbstractValidator<WorkshopCalendarFilterLegacyRequest>
{
    public WorkshopCalendarFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
    }
}

public class SaveWorkshopCalendarAppointmentLegacyRequestValidator : AbstractValidator<SaveWorkshopCalendarAppointmentLegacyRequest>
{
    public SaveWorkshopCalendarAppointmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.WorkshopId).GreaterThan(0);
        RuleFor(x => x.WorkshopName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.OdometerKm).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.Observations).MaximumLength(250);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteWorkshopCalendarAppointmentLegacyRequestValidator : AbstractValidator<DeleteWorkshopCalendarAppointmentLegacyRequest>
{
    public DeleteWorkshopCalendarAppointmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class BatchCloneFreightOrderLegacyRequestValidator : AbstractValidator<BatchCloneFreightOrderLegacyRequest>
{
    public BatchCloneFreightOrderLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.CopyCount).GreaterThan(0);
        RuleFor(x => x.BookingReference).NotEmpty().MaximumLength(80);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class ClonedOrderSearchFilterLegacyRequestValidator : AbstractValidator<ClonedOrderSearchFilterLegacyRequest>
{
    public ClonedOrderSearchFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class UpdateClonedOrderBookingContainerLegacyRequestValidator : AbstractValidator<UpdateClonedOrderBookingContainerLegacyRequest>
{
    public UpdateClonedOrderBookingContainerLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ClonedOrderId).GreaterThan(0);
        RuleFor(x => x.BookingReference).NotEmpty().WithMessage("El Booking es obligatorio.").MaximumLength(80);
        RuleFor(x => x.ContainerNumber).NotEmpty().WithMessage("El Contenedor es obligatorio.").MaximumLength(50);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CollectionVsPayableComparisonFilterLegacyRequestValidator : AbstractValidator<CollectionVsPayableComparisonFilterLegacyRequest>
{
    public CollectionVsPayableComparisonFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.IntervalDays).InclusiveBetween(1, 90);
    }
}

public class ValidatePayablePaymentSelectionLegacyRequestValidator : AbstractValidator<ValidatePayablePaymentSelectionLegacyRequest>
{
    public ValidatePayablePaymentSelectionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.VendorInvoiceId).GreaterThan(0);
        RuleFor(x => x.ProposedPaymentAmount).GreaterThan(0m);
    }
}

public class PaymentComplementBrowserFilterLegacyRequestValidator : AbstractValidator<PaymentComplementBrowserFilterLegacyRequest>
{
    public PaymentComplementBrowserFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class UpdatePaymentComplementSatCheckStatusLegacyRequestValidator : AbstractValidator<UpdatePaymentComplementSatCheckStatusLegacyRequest>
{
    public UpdatePaymentComplementSatCheckStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.FiscalUuid).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RegistrationStatus).NotEmpty().MaximumLength(100);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdatePaymentComplementRelDocSatFieldsLegacyRequestValidator : AbstractValidator<UpdatePaymentComplementRelDocSatFieldsLegacyRequest>
{
    public UpdatePaymentComplementRelDocSatFieldsLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.RelatedDocId).GreaterThan(0);
        RuleFor(x => x.DocumentUuid).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CurrencyCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.TaxObjectCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class PaymentComplementMonitorFilterLegacyRequestValidator : AbstractValidator<PaymentComplementMonitorFilterLegacyRequest>
{
    public PaymentComplementMonitorFilterLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
    }
}

public class SaveChecklistDraftProgressLegacyRequestValidator : AbstractValidator<SaveChecklistDraftProgressLegacyRequest>
{
    public SaveChecklistDraftProgressLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ChecklistTemplateId).GreaterThan(0);
        RuleFor(x => x.FormDataJson).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class CompleteChecklistInteractiveLegacyRequestValidator : AbstractValidator<CompleteChecklistInteractiveLegacyRequest>
{
    public CompleteChecklistInteractiveLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ChecklistTemplateId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.CompletedDataJson).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
