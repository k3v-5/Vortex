using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;

namespace Vortex.Application.Validators;

public sealed class ToggleFinancialAccountMappingWave07RequestValidator : AbstractValidator<ToggleFinancialAccountMappingWave07Request>
{
    public ToggleFinancialAccountMappingWave07RequestValidator()
    {
        RuleFor(x => x.AccountId).GreaterThan(0);
        RuleFor(x => x.StatementType).NotEmpty();
    }
}

public sealed class AttachBankDepositComplementWave07RequestValidator : AbstractValidator<AttachBankDepositComplementWave07Request>
{
    public AttachBankDepositComplementWave07RequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.AmountPaid).GreaterThan(0m);
        RuleFor(x => x.Folio).NotEmpty().MaximumLength(64);
    }
}

public sealed class ApplyInvoicesToDepositWave07RequestValidator : AbstractValidator<ApplyInvoicesToDepositWave07Request>
{
    public ApplyInvoicesToDepositWave07RequestValidator()
    {
        RuleFor(x => x.CustomerId).GreaterThan(0);
        RuleFor(x => x.InvoiceId).GreaterThan(0);
        RuleFor(x => x.AmountToApply).GreaterThan(0m);
    }
}

public sealed class AttachOrDeleteUnitDocWave07RequestValidator : AbstractValidator<AttachOrDeleteUnitDocWave07Request>
{
    public AttachOrDeleteUnitDocWave07RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
    }
}

public sealed class AssignOrDismountTireWave07RequestValidator : AbstractValidator<AssignOrDismountTireWave07Request>
{
    public AssignOrDismountTireWave07RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.TireAssetId).GreaterThan(0);
    }
}

public sealed class ManageOrderAttachmentWave07RequestValidator : AbstractValidator<ManageOrderAttachmentWave07Request>
{
    public ManageOrderAttachmentWave07RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
    }
}

public sealed class AssignTrailerToOrderWave07RequestValidator : AbstractValidator<AssignTrailerToOrderWave07Request>
{
    public AssignTrailerToOrderWave07RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.TrailerCode).NotEmpty().MaximumLength(64);
    }
}

public sealed class UpsertVendorExternalInvoiceWave07RequestValidator : AbstractValidator<UpsertVendorExternalInvoiceWave07Request>
{
    public UpsertVendorExternalInvoiceWave07RequestValidator()
    {
        RuleFor(x => x.BeneficiaryId).GreaterThan(0);
    }
}

public sealed class EnrollSavingsWorkerWave07RequestValidator : AbstractValidator<EnrollSavingsWorkerWave07Request>
{
    public EnrollSavingsWorkerWave07RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.ScheduledDeductionAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class AddCourseAttendeeWave07RequestValidator : AbstractValidator<AddCourseAttendeeWave07Request>
{
    public AddCourseAttendeeWave07RequestValidator()
    {
        RuleFor(x => x.TrainingCourseId).GreaterThan(0);
        RuleFor(x => x.EmployeeId).GreaterThan(0);
    }
}
