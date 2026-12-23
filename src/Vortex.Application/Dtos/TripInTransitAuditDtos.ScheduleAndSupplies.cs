using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record TripScheduleAdjustmentDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    int? TripLogId,
    int? SegmentId,
    string WaybillNumber,
    string ScheduleEventType,
    DateTime? OriginalDateTimeUtc,
    DateTime AdjustedDateTimeUtc,
    decimal DeviationHours,
    string AdjustmentLocationType,
    string Justification,
    string DelayReasonCode,
    bool ClientNotified,
    string? ClientNotificationMethod,
    bool IsCancelledArrival,
    string? CancellationReason,
    string AuditDigestSha256,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripScheduleAdjustmentRequest(
    int CompanyId,
    int TripAssignmentId,
    int? TripLogId,
    int? SegmentId,
    string WaybillNumber,
    string ScheduleEventType,
    DateTime? OriginalDateTimeUtc,
    DateTime AdjustedDateTimeUtc,
    string AdjustmentLocationType,
    string Justification,
    string DelayReasonCode,
    bool ClientNotified,
    string? ClientNotificationMethod
);

public class CreateTripScheduleAdjustmentValidator : AbstractValidator<CreateTripScheduleAdjustmentRequest>
{
    public CreateTripScheduleAdjustmentValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de viaje es obligatorio.");
        RuleFor(x => x.WaybillNumber).NotEmpty().MaximumLength(50).WithMessage("El folio es obligatorio.");
        RuleFor(x => x.ScheduleEventType).NotEmpty().MaximumLength(50).WithMessage("El tipo de evento de horario es obligatorio.");
        RuleFor(x => x.Justification).NotEmpty().MinimumLength(5).MaximumLength(500).WithMessage("La justificación del ajuste debe contener entre 5 y 500 caracteres.");
        RuleFor(x => x.DelayReasonCode).NotEmpty().WithMessage("El código de causa de demora es obligatorio.");
    }
}

public record CancelRealArrivalRequest(
    int TripAssignmentId,
    int? TripLogId,
    string WaybillNumber,
    string Reason,
    string PerformedBy
);

public class CancelRealArrivalValidator : AbstractValidator<CancelRealArrivalRequest>
{
    public CancelRealArrivalValidator()
    {
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de viaje es obligatorio.");
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(10).WithMessage("La justificación de cancelación de llegada debe tener al menos 10 caracteres.");
        RuleFor(x => x.PerformedBy).NotEmpty().WithMessage("El usuario es requerido.");
    }
}

public record TripRequiredSupplyDto(
    int Id,
    int CompanyId,
    int? ProductId,
    string ItemCode,
    string ItemName,
    decimal DefaultRequiredQuantity,
    string UnitOfMeasure,
    string ItemCategory,
    bool RequiresSerialNumberAudit,
    bool IsActive,
    string? Remarks,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record CreateTripRequiredSupplyRequest(
    int CompanyId,
    int? ProductId,
    string ItemCode,
    string ItemName,
    decimal DefaultRequiredQuantity,
    string UnitOfMeasure,
    string ItemCategory,
    bool RequiresSerialNumberAudit,
    string? Remarks
);

public class CreateTripRequiredSupplyValidator : AbstractValidator<CreateTripRequiredSupplyRequest>
{
    public CreateTripRequiredSupplyValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.ItemCode).NotEmpty().MaximumLength(50).WithMessage("El código del artículo es obligatorio.");
        RuleFor(x => x.ItemName).NotEmpty().MaximumLength(150).WithMessage("El nombre del artículo es obligatorio.");
        RuleFor(x => x.DefaultRequiredQuantity).GreaterThan(0).WithMessage("La cantidad requerida debe ser mayor a cero.");
        RuleFor(x => x.UnitOfMeasure).NotEmpty().MaximumLength(20).WithMessage("La unidad de medida es requerida.");
        RuleFor(x => x.ItemCategory).NotEmpty().MaximumLength(50).WithMessage("La categoría del artículo es requerida.");
    }
}

public record TripSupplyDispersionDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    int RequiredSupplyId,
    string SupplyName,
    decimal DispersedQuantity,
    string UnitOfMeasure,
    string? SerialNumbersOrTags,
    int? DispersedToOperatorId,
    string? DispersedToOperatorName,
    int? DispersedToSubcontractorVendorId,
    string? SubcontractorVendorName,
    string DispersionStatus,
    DateTime DispersionDateUtc,
    string DispersedBy,
    string? AuditNotes,
    DateTime CreatedAtUtc,
    string CreatedBy
);

public record DisperseSupplyToTripRequest(
    int CompanyId,
    int TripAssignmentId,
    string WaybillNumber,
    int RequiredSupplyId,
    string SupplyName,
    decimal DispersedQuantity,
    string UnitOfMeasure,
    string? SerialNumbersOrTags,
    int? DispersedToOperatorId,
    string? DispersedToOperatorName,
    int? DispersedToSubcontractorVendorId,
    string? SubcontractorVendorName,
    string DispersedBy,
    string? AuditNotes
);

public class DisperseSupplyToTripValidator : AbstractValidator<DisperseSupplyToTripRequest>
{
    public DisperseSupplyToTripValidator()
    {
        RuleFor(x => x.CompanyId).GreaterThan(0).WithMessage("La empresa es obligatoria.");
        RuleFor(x => x.TripAssignmentId).GreaterThan(0).WithMessage("El ID de viaje es obligatorio.");
        RuleFor(x => x.WaybillNumber).NotEmpty().WithMessage("El folio es obligatorio.");
        RuleFor(x => x.RequiredSupplyId).GreaterThan(0).WithMessage("El artículo a dispersar es obligatorio.");
        RuleFor(x => x.DispersedQuantity).GreaterThan(0).WithMessage("La cantidad dispersada debe ser mayor a cero.");
        RuleFor(x => x.DispersedBy).NotEmpty().WithMessage("El despachador es requerido.");
    }
}
