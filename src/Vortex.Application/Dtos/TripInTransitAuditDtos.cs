using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record TripInTransitModificationDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    int? OrderId,
    int? PreviousTractorId,
    string PreviousTractorCode,
    int? PreviousTrailerId,
    string PreviousTrailerCode,
    int? PreviousSecondaryTrailerId,
    string? PreviousSecondaryTrailerCode,
    int? PreviousOperatorId,
    string PreviousOperatorName,
    int? PreviousRouteId,
    string PreviousRouteName,
    int? NewTractorId,
    string NewTractorCode,
    int? NewTrailerId,
    string NewTrailerCode,
    int? NewSecondaryTrailerId,
    string? NewSecondaryTrailerCode,
    int? NewOperatorId,
    string NewOperatorName,
    int? NewRouteId,
    string NewRouteName,
    string ModificationType,
    string Reason,
    string OperationalStatus,
    bool RequiresSupervisorAuthorization,
    bool IsAuthorized,
    string? AuthorizedBy,
    DateTime? AuthorizationTimestampUtc,
    string? RejectionReason,
    string AuditDigestSha256,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripInTransitModificationRequest(
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    int? OrderId,
    int? PreviousTractorId,
    string PreviousTractorCode,
    int? PreviousTrailerId,
    string PreviousTrailerCode,
    int? PreviousSecondaryTrailerId,
    string? PreviousSecondaryTrailerCode,
    int? PreviousOperatorId,
    string PreviousOperatorName,
    int? PreviousRouteId,
    string PreviousRouteName,
    int? NewTractorId,
    string NewTractorCode,
    int? NewTrailerId,
    string NewTrailerCode,
    int? NewSecondaryTrailerId,
    string? NewSecondaryTrailerCode,
    int? NewOperatorId,
    string NewOperatorName,
    int? NewRouteId,
    string NewRouteName,
    string ModificationType,
    string Reason,
    bool HasCustomsClearance,
    bool IsUnderActiveGpsEscort
);

public class CreateTripInTransitModificationValidator : AbstractValidator<CreateTripInTransitModificationRequest>
{
    public CreateTripInTransitModificationValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de asignación de viaje es obligatorio.");
        RuleFor(x => x.WaybillNumber).NotEmpty().MaximumLength(50).WithMessage("El folio o carta porte es requerido.");
        RuleFor(x => x.ModificationType).NotEmpty().MaximumLength(50).WithMessage("El tipo de modificación es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(5).MaximumLength(500).WithMessage("La justificación operativa debe tener entre 5 y 500 caracteres.");
    }
}

public record AuthorizeTripModificationRequest(
    int ModificationId,
    bool Approve,
    string PerformedBy,
    string? RejectionReason
);

public class AuthorizeTripModificationValidator : AbstractValidator<AuthorizeTripModificationRequest>
{
    public AuthorizeTripModificationValidator()
    {
        RuleFor(x => x.ModificationId).GreaterThan(0).WithMessage("El ID de modificación es obligatorio.");
        RuleFor(x => x.PerformedBy).NotEmpty().MaximumLength(100).WithMessage("El usuario que autoriza o rechaza es obligatorio.");
        RuleFor(x => x.RejectionReason)
            .NotEmpty()
            .When(x => !x.Approve)
            .WithMessage("Debe especificar el motivo de rechazo de la modificación.");
    }
}

public record ReopenTripRequest(
    int TripAssignmentId,
    string WaybillNumber,
    int DaysSinceCompletion,
    bool IsSettledOrInvoiced,
    string Reason,
    string PerformedBy
);

public class ReopenTripValidator : AbstractValidator<ReopenTripRequest>
{
    public ReopenTripValidator()
    {
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de asignación es obligatorio.");
        RuleFor(x => x.WaybillNumber).NotEmpty().WithMessage("El folio de viaje es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(10).WithMessage("El motivo de reapertura debe ser detallado.");
        RuleFor(x => x.PerformedBy).NotEmpty().WithMessage("El usuario solicitante es obligatorio.");
    }
}

public record TripInTransitSummaryDto(
    int TotalTripsInTransit,
    int PendingModificationsCount,
    int AuthorizedModificationsCount,
    int ScheduleAdjustmentsCount,
    int DelaysOver4HoursCount,
    int ActiveSealsDispersedCount,
    int UnassignedUnitsCount,
    string ActivePolicyName,
    decimal MaxScheduleDeviationTolerated,
    bool RequiresCtpatProtocol
);
