using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

// =================================================================================================
// Sub-lot D-01.169 FluentValidation Validators (PARITY_MATRIX L896-L901)
// =================================================================================================

public class ReassignImportedInvoiceClientLegacyRequestValidator : AbstractValidator<ReassignImportedInvoiceClientLegacyRequest>
{
    public ReassignImportedInvoiceClientLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.InvoiceSerie).NotEmpty().MaximumLength(10);
        RuleFor(x => x.InvoiceFolio).GreaterThan(0);
        RuleFor(x => x.ReassignedClientId).GreaterThan(0);
        RuleFor(x => x.ReassignedClientRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.ReassignedClientName).NotEmpty().MaximumLength(180);
        RuleFor(x => x.ReassignmentReason).NotEmpty().MaximumLength(250);
    }
}

public class UpsertLogisticsTripTrackingLegacyRequestValidator : AbstractValidator<UpsertLogisticsTripTrackingLegacyRequest>
{
    public UpsertLogisticsTripTrackingLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripId).GreaterThan(0);
        RuleFor(x => x.AssignmentId).GreaterThan(0);
        RuleFor(x => x.CartaPorteFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TripStatus).NotEmpty().MaximumLength(40);
    }
}

public class ReopenLogisticsTripLegacyRequestValidator : AbstractValidator<ReopenLogisticsTripLegacyRequest>
{
    public ReopenLogisticsTripLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TripId).GreaterThan(0);
    }
}

public class UpdatePermisionarioEquipmentLegacyRequestValidator : AbstractValidator<UpdatePermisionarioEquipmentLegacyRequest>
{
    public UpdatePermisionarioEquipmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.Comments)
            .NotEmpty()
            .WithMessage("Capture el comentario de justificación para actualizar equipo de permisionario.");
    }
}

public class SaveAssignmentOrderContainerEditLegacyRequestValidator : AbstractValidator<SaveAssignmentOrderContainerEditLegacyRequest>
{
    public SaveAssignmentOrderContainerEditLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentId).GreaterThan(0);
        RuleFor(x => x.OrderId).GreaterThan(0);
        RuleFor(x => x.ContainerNumber)
            .NotEmpty()
            .WithMessage("Debe capturar un número de contenedor.")
            .MaximumLength(40);
        RuleFor(x => x.CargoWeightKg).GreaterThanOrEqualTo(0m);
    }
}

public class SaveAssignmentRouteDeviationLegacyRequestValidator : AbstractValidator<SaveAssignmentRouteDeviationLegacyRequest>
{
    public SaveAssignmentRouteDeviationLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentId).GreaterThan(0);
        RuleFor(x => x.TripFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.OriginalRouteName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DeviatedRouteName).NotEmpty().MaximumLength(120);
        RuleFor(x => x.DeviationReason).NotEmpty().MaximumLength(250);
        RuleFor(x => x.AdditionalKilometers).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.ExtraTollsAmount).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.Slot1ContainerFeet + x.Slot2ContainerFeet)
            .LessThanOrEqualTo(40)
            .WithMessage("La capacidad del primer par de slots (1+2) no puede superar 40 pies.");
        RuleFor(x => x.Slot3ContainerFeet + x.Slot4ContainerFeet)
            .LessThanOrEqualTo(40)
            .WithMessage("La capacidad del segundo par de slots (3+4) no puede superar 40 pies.");
        RuleFor(x => x.Slot1ContainerFeet + x.Slot2ContainerFeet + x.Slot3ContainerFeet + x.Slot4ContainerFeet)
            .LessThanOrEqualTo(80)
            .WithMessage("La capacidad total de contenedores supera el límite de 80 pies.");
    }
}

public class RecordColdChainTemperatureLegacyRequestValidator : AbstractValidator<RecordColdChainTemperatureLegacyRequest>
{
    public RecordColdChainTemperatureLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.AssignmentOrderFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.ReeferEquipmentCode).NotEmpty().MaximumLength(40);
        RuleFor(x => x.TargetSetPointCelsius).InclusiveBetween(-40m, 40m);
        RuleFor(x => x.CurrentReturnAirTempCelsius).InclusiveBetween(-50m, 60m);
        RuleFor(x => x.CurrentFuelLevelPercent).InclusiveBetween(0m, 100m);
    }
}

public class RecordCfdiStampingAttemptLegacyRequestValidator : AbstractValidator<RecordCfdiStampingAttemptLegacyRequest>
{
    public RecordCfdiStampingAttemptLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TransactionReference).NotEmpty().MaximumLength(64);
        RuleFor(x => x.VoucherFolio).NotEmpty().MaximumLength(40);
        RuleFor(x => x.PacCertifierName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.PacLatencyMs).GreaterThanOrEqualTo(0);
    }
}
