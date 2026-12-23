using FluentValidation;
using Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;

namespace Vortex.Application.Features.ExtraordinaryExpensesAudit.Validators;

public class CreateExtraordinaryExpenseReceiptRequestValidator : AbstractValidator<CreateExtraordinaryExpenseReceiptRequest>
{
    public CreateExtraordinaryExpenseReceiptRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.DriverEmployeeId).GreaterThan(0).WithMessage("El operador receptor es obligatorio.");
        RuleFor(x => x.DriverFullName).NotEmpty().WithMessage("El nombre del operador no puede estar vacío.");
        RuleFor(x => x.TractorUnitCode).NotEmpty().WithMessage("La unidad tractocamión es obligatoria.");
        RuleFor(x => x.Details).NotEmpty().WithMessage("Debe incluir al menos una partida de gasto extraordinario.");
        RuleForEach(x => x.Details).SetValidator(new CreateExtraordinaryExpenseReceiptDetailRequestValidator());
    }
}

public class CreateExtraordinaryExpenseReceiptDetailRequestValidator : AbstractValidator<CreateExtraordinaryExpenseReceiptDetailRequest>
{
    public CreateExtraordinaryExpenseReceiptDetailRequestValidator()
    {
        RuleFor(x => x.ExpenseConceptId).GreaterThan(0).WithMessage("El concepto de gasto es obligatorio.");
        RuleFor(x => x.AmountMxn).GreaterThan(0).WithMessage("El importe de la partida debe ser mayor a cero.");
        RuleFor(x => x.ConceptName).NotEmpty().WithMessage("El nombre del concepto es obligatorio.");
    }
}

public class CreateTripSettlementAuditLogRequestValidator : AbstractValidator<CreateTripSettlementAuditLogRequest>
{
    public CreateTripSettlementAuditLogRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El viaje de asignación es obligatorio.");
        RuleFor(x => x.TripFolio).NotEmpty().WithMessage("El folio de viaje no puede estar vacío.");
        RuleFor(x => x.EventType).NotEmpty().WithMessage("El tipo de evento de auditoría es obligatorio.");
        RuleFor(x => x.PerformedByUser).NotEmpty().WithMessage("El usuario que ejecuta el evento es obligatorio.");
        RuleFor(x => x.JustificationReason).NotEmpty().WithMessage("La justificación del evento es obligatoria.");
    }
}

public class CreateTripSettlementCommentRequestValidator : AbstractValidator<CreateTripSettlementCommentRequest>
{
    public CreateTripSettlementCommentRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El viaje de asignación es obligatorio.");
        RuleFor(x => x.CommentText).NotEmpty().WithMessage("El comentario o nota no puede estar vacío.");
        RuleFor(x => x.AuthorUserName).NotEmpty().WithMessage("El usuario autor es obligatorio.");
    }
}

public class CreateOperationCancellationReasonRequestValidator : AbstractValidator<CreateOperationCancellationReasonRequest>
{
    public CreateOperationCancellationReasonRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).WithMessage("El código de motivo es obligatorio (máx 30 caracteres).");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150).WithMessage("El nombre del motivo es obligatorio (máx 150 caracteres).");
        RuleFor(x => x.ModuleCategory).NotEmpty().WithMessage("La categoría de módulo es obligatoria.");
    }
}

public class CreateAutomaticReplenishmentMovementRequestValidator : AbstractValidator<CreateAutomaticReplenishmentMovementRequest>
{
    public CreateAutomaticReplenishmentMovementRequestValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("El identificador de empresa es obligatorio.");
        RuleFor(x => x.CashFundId).GreaterThan(0).WithMessage("El fondo de caja es obligatorio.");
        RuleFor(x => x.CustodianEmployeeId).GreaterThan(0).WithMessage("El custodio responsable es obligatorio.");
        RuleFor(x => x.RequestedAmountMxn).GreaterThan(0).WithMessage("El importe solicitado debe ser mayor a cero.");
    }
}

public class DisapproveReplenishmentRequestValidator : AbstractValidator<DisapproveReplenishmentRequest>
{
    public DisapproveReplenishmentRequestValidator()
    {
        RuleFor(x => x.ReplenishmentId).GreaterThan(0).WithMessage("El identificador de reposición es obligatorio.");
        RuleFor(x => x.DisapprovedByUser).NotEmpty().WithMessage("El usuario que desautoriza es obligatorio.");
        RuleFor(x => x.DisapprovalReason).NotEmpty().WithMessage("El motivo de desautorización es obligatorio.");
    }
}
