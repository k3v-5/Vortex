using FluentValidation;
using Vortex.Application.Features.ScreenControl.DTOs;

namespace Vortex.Application.Features.ScreenControl.Validators;

public class RagSearchRequestValidator : AbstractValidator<RagSearchRequest>
{
    public RagSearchRequestValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty().WithMessage("La consulta de búsqueda no puede estar vacía.")
            .MaximumLength(600);
        RuleFor(x => x.TopK)
            .InclusiveBetween(1, 20);
        RuleFor(x => x.ActiveScreenKey)
            .MaximumLength(120);
    }
}
