using Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.IndustrialMachineryWeighing.Validators;

public class CreateWeighingScaleTicketRequestValidator : AbstractValidator<CreateWeighingScaleTicketRequest>
{
    public CreateWeighingScaleTicketRequestValidator()
    {
        RuleFor(x => x.TicketFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.WeighingType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.GrossWeightKg).GreaterThan(0);
        RuleFor(x => x.TareWeightKg).GreaterThanOrEqualTo(0)
            .LessThan(x => x.GrossWeightKg).WithMessage("El peso tara debe ser menor al peso bruto.");
        RuleFor(x => x.PricePerTon).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VehiclePlates).NotEmpty().MaximumLength(20);
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(150);
    }
}

public class CreateMaterialCollectionOrderRequestValidator : AbstractValidator<CreateMaterialCollectionOrderRequest>
{
    public CreateMaterialCollectionOrderRequestValidator()
    {
        RuleFor(x => x.CollectionFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ClientId).GreaterThan(0);
        RuleFor(x => x.ClientName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.CollectionAddress).NotEmpty().MaximumLength(500);
        RuleFor(x => x.EstimatedWeightKg).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AgreedAmount).GreaterThanOrEqualTo(0);
    }
}

public class RegisterMachineryUnitRequestValidator : AbstractValidator<RegisterMachineryUnitRequest>
{
    public RegisterMachineryUnitRequestValidator()
    {
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.MachineryType).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ModelYear).InclusiveBetween(1970, 2035);
        RuleFor(x => x.CurrentHourMeter).GreaterThanOrEqualTo(0);
        RuleFor(x => x.HourlyRentalRate).GreaterThanOrEqualTo(0);
    }
}

public class LogMachineryWorkTaskRequestValidator : AbstractValidator<LogMachineryWorkTaskRequest>
{
    public LogMachineryWorkTaskRequestValidator()
    {
        RuleFor(x => x.MachineryUnitId).GreaterThan(0);
        RuleFor(x => x.TaskCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TaskDescription).NotEmpty().MaximumLength(250);
        RuleFor(x => x.InitialHourMeter).GreaterThanOrEqualTo(0);
        RuleFor(x => x.FinalHourMeter).GreaterThan(x => x.InitialHourMeter)
            .WithMessage("El horómetro final debe ser estrictamente mayor al horómetro inicial.");
        RuleFor(x => x.HourlyRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OperatorEmployeeId).GreaterThan(0);
    }
}

public class RegisterFerryCrossingRequestValidator : AbstractValidator<RegisterFerryCrossingRequest>
{
    public RegisterFerryCrossingRequestValidator()
    {
        RuleFor(x => x.CrossingFolio).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FerryShippingLine).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RoutePath).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TractorPlates).NotEmpty().MaximumLength(20);
        RuleFor(x => x.CrossingFareAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.BookingConfirmationCode).NotEmpty().MaximumLength(50);
    }
}

public class RegisterLandfillUnitRequestValidator : AbstractValidator<RegisterLandfillUnitRequest>
{
    public RegisterLandfillUnitRequestValidator()
    {
        RuleFor(x => x.EconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VehiclePlates).NotEmpty().MaximumLength(20);
        RuleFor(x => x.EnvironmentalPermitNumber).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LandfillFacilityName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.AuthorizedVolumeCapacityM3).GreaterThan(0);
        RuleFor(x => x.MaxGrossPayloadTons).GreaterThan(0);
    }
}

public class SetCofeprisProfileRequestValidator : AbstractValidator<SetCofeprisProfileRequest>
{
    public SetCofeprisProfileRequestValidator()
    {
        RuleFor(x => x.ShippingOrderId).GreaterThan(0);
        RuleFor(x => x.SectorCofeprisCode).NotEmpty().MaximumLength(10);
        RuleFor(x => x.SectorDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ActiveIngredientName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.SanitaryRegistrationFolio).NotEmpty().MaximumLength(100);
    }
}

public class AssignSpecializedTankerRequestValidator : AbstractValidator<AssignSpecializedTankerRequest>
{
    public AssignSpecializedTankerRequestValidator()
    {
        RuleFor(x => x.ShippingOrderId).GreaterThan(0);
        RuleFor(x => x.TankerEconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CapacityLiters).GreaterThan(0);
        RuleFor(x => x.TankMaterialGrade).NotEmpty().MaximumLength(100);
        RuleFor(x => x.WashoutCertificateFolio).NotEmpty().MaximumLength(100);
    }
}
