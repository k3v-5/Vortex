using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators
{
    public class AuthorizePensionAlimonyRequestValidator : AbstractValidator<AuthorizePensionAlimonyRequest>
    {
        public AuthorizePensionAlimonyRequestValidator()
        {
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Type).NotEmpty().Must(t => t == "DETALLE" || t == "RESUMEN");
        }
    }

    public class CancelPensionAlimonyRequestValidator : AbstractValidator<CancelPensionAlimonyRequest>
    {
        public CancelPensionAlimonyRequestValidator()
        {
            RuleFor(x => x.CanceledBy).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Type).NotEmpty().Must(t => t == "DETALLE" || t == "RESUMEN");
        }
    }

    public class AuthorizeChristmasBonusRequestValidator : AbstractValidator<AuthorizeChristmasBonusRequest>
    {
        public AuthorizeChristmasBonusRequestValidator()
        {
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Type).NotEmpty().Must(t => t == "DETALLE" || t == "RESUMEN");
        }
    }

    public class CancelChristmasBonusRequestValidator : AbstractValidator<CancelChristmasBonusRequest>
    {
        public CancelChristmasBonusRequestValidator()
        {
            RuleFor(x => x.CanceledBy).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Type).NotEmpty().Must(t => t == "DETALLE" || t == "RESUMEN");
        }
    }

    public class AuthorizeSavingsBankContributionRequestValidator : AbstractValidator<AuthorizeSavingsBankContributionRequest>
    {
        public AuthorizeSavingsBankContributionRequestValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class RejectSavingsBankContributionRequestValidator : AbstractValidator<RejectSavingsBankContributionRequest>
    {
        public RejectSavingsBankContributionRequestValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
            RuleFor(x => x.RejectedBy).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }

    public class AuthorizeYardFuelSelfConsumptionRequestValidator : AbstractValidator<AuthorizeYardFuelSelfConsumptionRequest>
    {
        public AuthorizeYardFuelSelfConsumptionRequestValidator()
        {
            RuleFor(x => x.ChargeId).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class BatchAuthorizeYardFuelSelfConsumptionRequestValidator : AbstractValidator<BatchAuthorizeYardFuelSelfConsumptionRequest>
    {
        public BatchAuthorizeYardFuelSelfConsumptionRequestValidator()
        {
            RuleFor(x => x.ChargeIds).NotEmpty();
            RuleForEach(x => x.ChargeIds).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class DeauthorizeYardFuelSelfConsumptionRequestValidator : AbstractValidator<DeauthorizeYardFuelSelfConsumptionRequest>
    {
        public DeauthorizeYardFuelSelfConsumptionRequestValidator()
        {
            RuleFor(x => x.ChargeId).GreaterThan(0);
            RuleFor(x => x.DeauthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class DeleteYardFuelSelfConsumptionRequestValidator : AbstractValidator<DeleteYardFuelSelfConsumptionRequest>
    {
        public DeleteYardFuelSelfConsumptionRequestValidator()
        {
            RuleFor(x => x.ChargeId).GreaterThan(0);
            RuleFor(x => x.DeletedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class AuthorizeCommercialFreightAgreementRequestValidator : AbstractValidator<AuthorizeCommercialFreightAgreementRequest>
    {
        public AuthorizeCommercialFreightAgreementRequestValidator()
        {
            RuleFor(x => x.AgreementId).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class BatchAuthorizeCommercialFreightAgreementRequestValidator : AbstractValidator<BatchAuthorizeCommercialFreightAgreementRequest>
    {
        public BatchAuthorizeCommercialFreightAgreementRequestValidator()
        {
            RuleFor(x => x.AgreementIds).NotEmpty();
            RuleForEach(x => x.AgreementIds).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }

    public class AuthorizeSalesAgreementRateChangeRequestValidator : AbstractValidator<AuthorizeSalesAgreementRateChangeRequest>
    {
        public AuthorizeSalesAgreementRateChangeRequestValidator()
        {
            RuleFor(x => x.RateChangeId).GreaterThan(0);
            RuleFor(x => x.AuthorizedBy).NotEmpty().MaximumLength(100);
        }
    }
}
