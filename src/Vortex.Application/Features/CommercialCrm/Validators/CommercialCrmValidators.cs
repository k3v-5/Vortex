using System;
using Vortex.Application.Features.CommercialCrm.Dtos;
using FluentValidation;

namespace Vortex.Application.Features.CommercialCrm.Validators;

public class CreateCrmCompanyAccountValidator : AbstractValidator<CreateCrmCompanyAccountRequest>
{
    public CreateCrmCompanyAccountValidator()
    {
        RuleFor(x => x.AccountCode).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TaxIdRfc).NotEmpty().MinimumLength(12).MaximumLength(13);
        RuleFor(x => x.LegalName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MainEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.MainPhoneNumber).NotEmpty().MinimumLength(8).MaximumLength(25);
        RuleFor(x => x.CreditTermsDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CreditLimitAmount).GreaterThanOrEqualTo(0m);
    }
}

public class UpdateCrmCompanyAccountValidator : AbstractValidator<UpdateCrmCompanyAccountRequest>
{
    public UpdateCrmCompanyAccountValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.LegalName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MainEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.AccountStatus).NotEmpty();
        RuleFor(x => x.CreditTermsDays).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CreditLimitAmount).GreaterThanOrEqualTo(0m);
    }
}

public class RegisterCrmContactValidator : AbstractValidator<RegisterCrmContactRequest>
{
    public RegisterCrmContactValidator()
    {
        RuleFor(x => x.CrmCompanyAccountId).GreaterThan(0);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EmailAddress).NotEmpty().EmailAddress();
        RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(25);
        RuleFor(x => x.DecisionLevel).NotEmpty();
    }
}

public class RegisterCrmExecutiveValidator : AbstractValidator<RegisterCrmExecutiveRequest>
{
    public RegisterCrmExecutiveValidator()
    {
        RuleFor(x => x.EmployeeNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CorporateEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.MonthlySalesQuota).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.CommissionPercentage).InclusiveBetween(0m, 100m);
    }
}

public class CreateFreightQuotationValidator : AbstractValidator<CreateFreightQuotationRequest>
{
    public CreateFreightQuotationValidator()
    {
        RuleFor(x => x.CrmCompanyAccountId).GreaterThan(0);
        RuleFor(x => x.OriginCity).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DestinationCity).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DistanceKm).GreaterThan(0m);
        RuleFor(x => x.BaseFreightCharge).GreaterThan(0m);
        RuleFor(x => x.MarginPercentage).InclusiveBetween(-100m, 200m);
    }
}

public class AuthorizeQuotationValidator : AbstractValidator<AuthorizeQuotationRequest>
{
    public AuthorizeQuotationValidator()
    {
        RuleFor(x => x.QuotationId).GreaterThan(0);
        RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
    }
}

public class SimulateFreightPricingValidator : AbstractValidator<SimulateFreightPricingRequest>
{
    public SimulateFreightPricingValidator()
    {
        RuleFor(x => x.DistanceKm).GreaterThan(0m);
        RuleFor(x => x.VehicleConfiguration).NotEmpty();
        RuleFor(x => x.TargetMarginPercentage).InclusiveBetween(0m, 100m);
    }
}

public class CreateSalesAgreementValidator : AbstractValidator<CreateSalesAgreementRequest>
{
    public CreateSalesAgreementValidator()
    {
        RuleFor(x => x.CrmCompanyAccountId).GreaterThan(0);
        RuleFor(x => x.AgreementTitle).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ValidFrom).NotEmpty();
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom)
            .WithMessage("La fecha de vencimiento debe ser posterior a la fecha de inicio.");
        RuleFor(x => x.AgreedFreightRate).GreaterThan(0m);
        RuleFor(x => x.RateType).NotEmpty();
    }
}

public class AuthorizeSalesAgreementValidator : AbstractValidator<AuthorizeSalesAgreementRequest>
{
    public AuthorizeSalesAgreementValidator()
    {
        RuleFor(x => x.AgreementId).GreaterThan(0);
        RuleFor(x => x.ApprovedBy).NotEmpty().MaximumLength(100);
    }
}

public class ScheduleCrmActivityValidator : AbstractValidator<ScheduleCrmActivityRequest>
{
    public ScheduleCrmActivityValidator()
    {
        RuleFor(x => x.CrmCompanyAccountId).GreaterThan(0);
        RuleFor(x => x.ActivityType).NotEmpty();
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ScheduledStartUtc).NotEmpty();
        RuleFor(x => x.ScheduledEndUtc).GreaterThan(x => x.ScheduledStartUtc)
            .WithMessage("La hora de término debe ser posterior a la de inicio.");
    }
}
