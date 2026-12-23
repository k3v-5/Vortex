using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class AssociateVendorInvoiceTripWave11RequestValidator : AbstractValidator<AssociateVendorInvoiceTripWave11Request>
{
    public AssociateVendorInvoiceTripWave11RequestValidator()
    {
        RuleFor(x => x.VendorPayableInvoiceId).GreaterThan(0);
        RuleFor(x => x.TripId).GreaterThan(0);
        RuleFor(x => x.AllocatedAmount).GreaterThanOrEqualTo(0m);
    }
}

public sealed class BatchGenerateAddendaWave11RequestValidator : AbstractValidator<BatchGenerateAddendaWave11Request>
{
    public BatchGenerateAddendaWave11RequestValidator()
    {
        RuleFor(x => x.FreightInvoiceIds).NotEmpty();
        RuleFor(x => x.AddendaFormat).NotEmpty().MaximumLength(60);
    }
}

public sealed class UpdateCourseScheduledDateWave11RequestValidator : AbstractValidator<UpdateCourseScheduledDateWave11Request>
{
    public UpdateCourseScheduledDateWave11RequestValidator()
    {
        RuleFor(x => x.TrainingCourseId).GreaterThan(0);
        RuleFor(x => x.ScheduledEndDateUtc).GreaterThanOrEqualTo(x => x.ScheduledStartDateUtc);
    }
}

public sealed class AddMedicalPrescriptionWave11RequestValidator : AbstractValidator<AddMedicalPrescriptionWave11Request>
{
    public AddMedicalPrescriptionWave11RequestValidator()
    {
        RuleFor(x => x.ClinicalHistoryId).GreaterThan(0);
        RuleFor(x => x.MedicationName).NotEmpty().MaximumLength(150);
    }
}

public sealed class ManageOrderChargeWave11RequestValidator : AbstractValidator<ManageOrderChargeWave11Request>
{
    public ManageOrderChargeWave11RequestValidator()
    {
        RuleFor(x => x.FreightOrderId).GreaterThan(0);
        RuleFor(x => x.Subtotal).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SelectUsedTireForRetreadWave11RequestValidator : AbstractValidator<SelectUsedTireForRetreadWave11Request>
{
    public SelectUsedTireForRetreadWave11RequestValidator()
    {
        RuleFor(x => x.TireAssetId).GreaterThan(0);
        RuleFor(x => x.RetreadSupplierId).GreaterThan(0);
    }
}

public sealed class UpdateUnitModemGpsWave11RequestValidator : AbstractValidator<UpdateUnitModemGpsWave11Request>
{
    public UpdateUnitModemGpsWave11RequestValidator()
    {
        RuleFor(x => x.UnitId).GreaterThan(0);
        RuleFor(x => x.GpsDeviceId).NotEmpty().MaximumLength(80);
    }
}

public sealed class UpdateWorkerContactWave11RequestValidator : AbstractValidator<UpdateWorkerContactWave11Request>
{
    public UpdateWorkerContactWave11RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
    }
}
