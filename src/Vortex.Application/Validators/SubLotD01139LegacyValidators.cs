using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class SaveTrailerNom068InspectionCertificateLegacyRequestValidator : AbstractValidator<SaveTrailerNom068InspectionCertificateLegacyRequest>
{
    public SaveTrailerNom068InspectionCertificateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TrailerNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TrailerVin).NotEmpty().MaximumLength(40);
        RuleFor(x => x.Plates).NotEmpty().MaximumLength(30);
        RuleFor(x => x.AuthorizedInspectionUnit).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TechnicianLicense).NotEmpty().MaximumLength(60);
        RuleFor(x => x.StickerNumber).NotEmpty().MaximumLength(60);
        RuleFor(x => x.BrakesScore).InclusiveBetween(0m, 100m);
        RuleFor(x => x.SuspensionScore).InclusiveBetween(0m, 100m);
        RuleFor(x => x.TiresScore).InclusiveBetween(0m, 100m);
        RuleFor(x => x.LightsAndElectricalScore).InclusiveBetween(0m, 100m);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SaveYardPreCoolingCertificateLegacyRequestValidator : AbstractValidator<SaveYardPreCoolingCertificateLegacyRequest>
{
    public SaveYardPreCoolingCertificateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.TrailerEconomicNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.ReeferEquipmentCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.InspectionYardLocation).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PreCoolingDurationMinutes).GreaterThanOrEqualTo(0);
        RuleFor(x => x.InspectorFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SaveDynamicChecklistTemplateLegacyRequestValidator : AbstractValidator<SaveDynamicChecklistTemplateLegacyRequest>
{
    public SaveDynamicChecklistTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ElementsJson).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteDynamicChecklistTemplateLegacyRequestValidator : AbstractValidator<DeleteDynamicChecklistTemplateLegacyRequest>
{
    public DeleteDynamicChecklistTemplateLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SaveDynamicChecklistCompletionLegacyRequestValidator : AbstractValidator<SaveDynamicChecklistCompletionLegacyRequest>
{
    public SaveDynamicChecklistCompletionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.ChecklistTemplateId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
        RuleFor(x => x.CompletedDataJson).NotEmpty();
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class DeleteDynamicChecklistCompletionLegacyRequestValidator : AbstractValidator<DeleteDynamicChecklistCompletionLegacyRequest>
{
    public DeleteDynamicChecklistCompletionLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class SaveYardDockAppointmentLegacyRequestValidator : AbstractValidator<SaveYardDockAppointmentLegacyRequest>
{
    public SaveYardDockAppointmentLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.YardName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.AppointmentType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.AssignedDockDoor).NotEmpty().MaximumLength(40);
        RuleFor(x => x.VehiclePlates).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DriverName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ScheduledEndUtc).GreaterThan(x => x.ScheduledStartUtc);
        RuleFor(x => x.PalletsOrPackagesCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}

public class UpdateYardDockAppointmentStatusLegacyRequestValidator : AbstractValidator<UpdateYardDockAppointmentStatusLegacyRequest>
{
    public UpdateYardDockAppointmentStatusLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0);
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NewStatus).NotEmpty().MaximumLength(30);
        RuleFor(x => x.User).NotEmpty().MaximumLength(100);
    }
}
