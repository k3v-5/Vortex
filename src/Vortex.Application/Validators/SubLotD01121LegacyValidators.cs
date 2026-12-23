using System.Collections.Generic;
using FluentValidation;
using Vortex.Application.Dtos;

namespace Vortex.Application.Validators;

public class ProcessMassiveAddendaUploadRequestValidator : AbstractValidator<ProcessMassiveAddendaUploadRequest>
{
    public ProcessMassiveAddendaUploadRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.TemplateConfigId).GreaterThan(0).WithMessage("Favor de seleccionar una addenda.");
        RuleFor(x => x.ClientId).GreaterThan(0).WithMessage("Favor de seleccionar un cliente.");
        RuleFor(x => x.Rows).NotNull().Must(r => r.Count > 0)
            .WithMessage("Debe proporcionar al menos un registro para procesar la addenda masiva.");
    }
}

public class SaveGraphicGroupAdminRequestValidator : AbstractValidator<SaveGraphicGroupAdminRequest>
{
    public SaveGraphicGroupAdminRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("El nombre del grupo es obligatorio.")
            .MaximumLength(150);
    }
}

public class BatchGraphicGroupAssignmentRequestValidator : AbstractValidator<BatchGraphicGroupAssignmentRequest>
{
    public BatchGraphicGroupAssignmentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.GroupId).GreaterThan(0).WithMessage("Debe seleccionar un grupo primero");
    }
}

public class AccountingPeriodStatusActionRequestValidator : AbstractValidator<AccountingPeriodStatusActionRequest>
{
    public AccountingPeriodStatusActionRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
    }
}

public class ToggleAccountingPeriodModuleStatusRequestValidator : AbstractValidator<ToggleAccountingPeriodModuleStatusRequest>
{
    private static readonly HashSet<string> AllowedActions = new(System.StringComparer.OrdinalIgnoreCase)
    {
        "CERRAR",
        "ABRIR"
    };

    public ToggleAccountingPeriodModuleStatusRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("Empresa requerida.");
        RuleFor(x => x.ModulePeriodId).GreaterThan(0).WithMessage("El identificador del módulo de período es requerido.");
        RuleFor(x => x.Action).Must(a => !string.IsNullOrWhiteSpace(a) && AllowedActions.Contains(a.Trim()))
            .WithMessage("La acción debe ser CERRAR o ABRIR.");
        RuleFor(x => x.Justification).NotEmpty()
            .WithMessage("Es necesario agregar una justificación para realizar la modificación.");
        RuleFor(x => x.PasswordConfirmation).NotEmpty()
            .WithMessage("Es necesario validar la contraseña de su usuario para realizar la modificación.");
    }
}
