using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record TripMovementTypeDto(
    int Id,
    int CompanyId,
    string MovementCode,
    string Description,
    decimal OperatorRateAmount,
    bool IsLoaded,
    bool RequiresCustomerOrder,
    bool IsActive,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripMovementTypeRequest(
    int CompanyId,
    string MovementCode,
    string Description,
    decimal OperatorRateAmount,
    bool IsLoaded,
    bool RequiresCustomerOrder
);

public class CreateTripMovementTypeValidator : AbstractValidator<CreateTripMovementTypeRequest>
{
    public CreateTripMovementTypeValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.MovementCode).NotEmpty().MaximumLength(50).WithMessage("El código de movimiento es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(150).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x.OperatorRateAmount).GreaterThanOrEqualTo(0).WithMessage("La tarifa de operador debe ser mayor o igual a cero.");
    }
}

public record TripEmptyConceptDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string Description,
    bool IsPayableToDriver,
    bool IsBillableToCustomer,
    decimal DefaultRate,
    bool IsActive,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripEmptyConceptRequest(
    int CompanyId,
    string ConceptCode,
    string Description,
    bool IsPayableToDriver,
    bool IsBillableToCustomer,
    decimal DefaultRate
);

public class CreateTripEmptyConceptValidator : AbstractValidator<CreateTripEmptyConceptRequest>
{
    public CreateTripEmptyConceptValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ConceptCode).NotEmpty().MaximumLength(50).WithMessage("El código del concepto es obligatorio.");
        RuleFor(x => x.Description).NotEmpty().MaximumLength(150).WithMessage("La descripción es obligatoria.");
        RuleFor(x => x.DefaultRate).GreaterThanOrEqualTo(0).WithMessage("La cuota debe ser mayor o igual a cero.");
    }
}

public record TripInTransitAuditLogDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    string FieldName,
    string? PreviousValue,
    string? NewValue,
    string ActionType,
    string PerformedBy,
    DateTime EventTimestampUtc,
    string Comments,
    string IntegrityHash
);

public record RecordTripAuditLogRequest(
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    string FieldName,
    string? PreviousValue,
    string? NewValue,
    string ActionType,
    string PerformedBy,
    string Comments
);

public class RecordTripAuditLogValidator : AbstractValidator<RecordTripAuditLogRequest>
{
    public RecordTripAuditLogValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de viaje es obligatorio.");
        RuleFor(x => x.FieldName).NotEmpty().WithMessage("El nombre del campo auditado es requerido.");
        RuleFor(x => x.ActionType).NotEmpty().WithMessage("El tipo de acción es requerido.");
        RuleFor(x => x.PerformedBy).NotEmpty().WithMessage("El usuario es requerido.");
        RuleFor(x => x.Comments).NotEmpty().WithMessage("Los comentarios son requeridos.");
    }
}

public record ReleaseTripResourceRequest(
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    string ResourceType, 
    int ResourceId,
    string ResourceCode,
    string Reason,
    string PerformedBy
);

public record TripEmptyConceptLegacyDto(
    int Id,
    int CompanyId,
    string Concepto,
    string Message
);

public record SaveTripEmptyConceptLegacyRequest(
    int Id,
    string Concepto,
    string? User
);
