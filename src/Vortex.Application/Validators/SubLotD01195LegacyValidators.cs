using System.Linq;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class GenerateCommissionPayableLegacyRequestValidator : AbstractValidator<GenerateCommissionPayableLegacyRequest>
{
    private static string NormalizeLegacyCurrency(string? currency)
    {
        var raw = (currency ?? string.Empty).Trim().ToUpperInvariant();
        return raw is "DOLA" or "USD" ? "USD" : "MXN";
    }

    public GenerateCommissionPayableLegacyRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .GreaterThan(0)
            .WithMessage("CompanyId debe ser mayor a 0.");

        RuleFor(x => x.Items)
            .NotNull()
            .NotEmpty()
            .WithMessage("Por favor seleccione al menos un elemento para crear la CXP.");

        RuleFor(x => x.Items)
            .Must(items => items == null || items.Count == 0 || items.Select(i => NormalizeLegacyCurrency(i.Currency)).Distinct().Count() == 1)
            .WithMessage("No se pueden agrupar comisionistas con diferente moneda en una misma CXP.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.CommissionAgentId).GreaterThan(0).WithMessage("CommissionAgentId inválido.");
            item.RuleFor(i => i.Amount).GreaterThan(0m).WithMessage("El monto por comisionista debe ser mayor a 0.");
        });
    }
}
