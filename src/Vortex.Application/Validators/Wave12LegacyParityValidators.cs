using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public sealed class CancelTripLiquidationWave12RequestValidator : AbstractValidator<CancelTripLiquidationWave12Request>
{
    public CancelTripLiquidationWave12RequestValidator()
    {
        RuleFor(x => x.TripAdvanceRequestId).GreaterThan(0);
        RuleFor(x => x.CancellationReason).NotEmpty().MaximumLength(250);
    }
}

public sealed class VendorInvoiceUnlinkReasonWave12RequestValidator : AbstractValidator<VendorInvoiceUnlinkReasonWave12Request>
{
    public VendorInvoiceUnlinkReasonWave12RequestValidator()
    {
        RuleFor(x => x.VendorPayableInvoiceId).GreaterThan(0);
        RuleFor(x => x.UnlinkReason).NotEmpty().MaximumLength(200);
    }
}

public sealed class ManagePayrollMultiIncidentsWave12RequestValidator : AbstractValidator<ManagePayrollMultiIncidentsWave12Request>
{
    public ManagePayrollMultiIncidentsWave12RequestValidator()
    {
        RuleFor(x => x.EmployeeId).GreaterThan(0);
        RuleFor(x => x.IncidentType).NotEmpty().MaximumLength(80);
    }
}

public sealed class AssignOperatorToOrderWave12RequestValidator : AbstractValidator<AssignOperatorToOrderWave12Request>
{
    public AssignOperatorToOrderWave12RequestValidator()
    {
        RuleFor(x => x.AssignmentOrderId).GreaterThan(0);
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
    }
}

public sealed class AssignWorkshopBaseStaffWave12RequestValidator : AbstractValidator<AssignWorkshopBaseStaffWave12Request>
{
    public AssignWorkshopBaseStaffWave12RequestValidator()
    {
        RuleFor(x => x.WorkOrderId).GreaterThan(0);
        RuleFor(x => x.MechanicFullName).NotEmpty().MaximumLength(150);
    }
}

public sealed class RegisterWarehouseProductOrSerialWave12RequestValidator : AbstractValidator<RegisterWarehouseProductOrSerialWave12Request>
{
    public RegisterWarehouseProductOrSerialWave12RequestValidator()
    {
        RuleFor(x => x.ProductCode).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200);
    }
}

public sealed class ConfigurePartnerAgreementUnitsWave12RequestValidator : AbstractValidator<ConfigurePartnerAgreementUnitsWave12Request>
{
    public ConfigurePartnerAgreementUnitsWave12RequestValidator()
    {
        RuleFor(x => x.UnitIds).NotEmpty();
        RuleFor(x => x.CommissionOrRatePercent).InclusiveBetween(0m, 100m);
    }
}

public sealed class TruncateTripRouteWave12RequestValidator : AbstractValidator<TruncateTripRouteWave12Request>
{
    public TruncateTripRouteWave12RequestValidator()
    {
        RuleFor(x => x.TripLogId).GreaterThan(0);
        RuleFor(x => x.ReasonComment).NotEmpty().MaximumLength(250);
    }
}
