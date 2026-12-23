using FluentValidation;
using Vortex.Application.Features.OperatorTripSettlements.Dtos;

namespace Vortex.Application.Features.OperatorTripSettlements.Validators
{
    public class CreateOperatorTripSettlementRequestValidator : AbstractValidator<CreateOperatorTripSettlementRequest>
    {
        public CreateOperatorTripSettlementRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.SettlementPeriodId).GreaterThan(0).WithMessage("El periodo de liquidación es obligatorio.");
            RuleFor(x => x.OperatorId).GreaterThan(0).WithMessage("El operador es obligatorio.");
            RuleFor(x => x.OperatorName).NotEmpty().MaximumLength(150).WithMessage("El nombre del operador es obligatorio.");
            RuleFor(x => x.TractorEconomicNumber).NotEmpty().MaximumLength(30).WithMessage("El número económico del tractor es obligatorio.");
            RuleFor(x => x.Lines).NotEmpty().WithMessage("Debe incluir al menos un viaje o bitácora para liquidar.");
            RuleFor(x => x.Currency).NotEmpty().Must(c => c == "MXN" || c == "USD").WithMessage("Moneda no válida (MXN o USD).");
            RuleFor(x => x.ExchangeRate).GreaterThan(0).WithMessage("El tipo de cambio debe ser mayor a cero.");
        }
    }

    public class AuthorizeOperatorTripSettlementRequestValidator : AbstractValidator<AuthorizeOperatorTripSettlementRequest>
    {
        public AuthorizeOperatorTripSettlementRequestValidator()
        {
            RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("El ID de liquidación es obligatorio.");
            RuleFor(x => x.AuthorizingUser).NotEmpty().MaximumLength(100).WithMessage("El usuario autorizador es obligatorio.");
        }
    }

    public class MassSettlementProcessRequestValidator : AbstractValidator<MassSettlementProcessRequest>
    {
        public MassSettlementProcessRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.SettlementPeriodId).GreaterThan(0).WithMessage("El periodo de liquidación es obligatorio.");
            RuleFor(x => x.AssignmentOrderIds).NotEmpty().WithMessage("Debe proporcionar al menos una orden de viaje para procesar.");
            RuleFor(x => x.ProcessedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario procesador es obligatorio.");
        }
    }

    public class CreateSettlementPeriodRequestValidator : AbstractValidator<CreateSettlementPeriodRequest>
    {
        public CreateSettlementPeriodRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.FiscalYear).InclusiveBetween(2020, 2035).WithMessage("El ejercicio fiscal debe ser válido (2020-2035).");
            RuleFor(x => x.Month).InclusiveBetween(1, 12).WithMessage("El mes debe estar entre 1 y 12.");
            RuleFor(x => x.PeriodNumber).GreaterThan(0).WithMessage("El número de periodo debe ser mayor a cero.");
            RuleFor(x => x.PeriodName).NotEmpty().MaximumLength(100).WithMessage("El nombre del periodo es obligatorio.");
            RuleFor(x => x.EndDateUtc).GreaterThanOrEqualTo(x => x.StartDateUtc).WithMessage("La fecha de fin debe ser posterior o igual a la de inicio.");
        }
    }

    public class AddSettlementCommentRequestValidator : AbstractValidator<AddSettlementCommentRequest>
    {
        public AddSettlementCommentRequestValidator()
        {
            RuleFor(x => x.SettlementId).GreaterThan(0).WithMessage("La liquidación es obligatoria.");
            RuleFor(x => x.CommentText).NotEmpty().MinimumLength(5).MaximumLength(2000).WithMessage("El comentario debe tener entre 5 y 2000 caracteres.");
            RuleFor(x => x.AuthorUserName).NotEmpty().MaximumLength(100).WithMessage("El autor es obligatorio.");
        }
    }

    public class ReleaseDocumentHoldRequestValidator : AbstractValidator<ReleaseDocumentHoldRequest>
    {
        public ReleaseDocumentHoldRequestValidator()
        {
            RuleFor(x => x.DocumentHoldId).GreaterThan(0).WithMessage("El registro de retención documental es obligatorio.");
            RuleFor(x => x.ReleasedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario liberador es obligatorio.");
        }
    }

    public class GenerateNonFiscalLayoutRequestValidator : AbstractValidator<GenerateNonFiscalLayoutRequest>
    {
        public GenerateNonFiscalLayoutRequestValidator()
        {
            RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
            RuleFor(x => x.SettlementPeriodId).GreaterThan(0).WithMessage("El periodo de liquidación es obligatorio.");
            RuleFor(x => x.BankName).NotEmpty().MaximumLength(50).WithMessage("El banco es obligatorio.");
            RuleFor(x => x.GeneratedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario generador es obligatorio.");
        }
    }
}
