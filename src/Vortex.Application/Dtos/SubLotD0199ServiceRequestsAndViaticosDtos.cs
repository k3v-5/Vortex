using System;
using System.Collections.Generic;
using FluentValidation;

namespace Vortex.Application.Dtos;

public record FleetUnitSubTypeItemDto(
    int Id,
    int CompanyId,
    string Name,
    int VehicleLoadCapacity,
    int? SubTypeClassId,
    string SubTypeClassName,
    bool IsRefrigerated,
    bool ShowInServiceRequest,
    string Status
);

public record SaveFleetUnitSubTypeRequest(
    int Id,
    int? CompanyId,
    string Name,
    int VehicleLoadCapacity,
    int? SubTypeClassId,
    string? SubTypeClassName,
    bool IsRefrigerated,
    bool ShowInServiceRequest,
    string? User
);

public record TrailerBoxLineItemDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Status
);

public record SaveTrailerBoxLineRequest(
    int Id,
    int? CompanyId,
    string Code,
    string Name,
    string? User
);

public record AvailableTrailerPickDto(
    int TrailerId,
    string EconomicNumber,
    string UnitType,
    string Brand,
    int? OriginLocationId,
    int? TransferProviderId,
    string Status
);

public record SaveServicePlacementRequestLegacy(
    int Id,
    int? CompanyId,
    DateTime PlacementDateUtc,
    string EquipmentRequired,
    string RequestedBy,
    string? ContainerLine,
    string? Observations,
    int PlacementLocationId,
    string? PlacementLocationName,
    int? TrailerId,
    string? TrailerEconomicNumber,
    int? ClientId,
    int? DestinationId,
    int? ShippingOrderId,
    int? TrailerOriginId,
    int? TransferProviderId,
    string? User
);

public record ServicePlacementRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime PlacementDateUtc,
    DateTime? PlacedAtUtc,
    string? PlacedBy,
    string EquipmentRequired,
    string RequestedBy,
    string ContainerLine,
    string Observations,
    int PlacementLocationId,
    string PlacementLocationName,
    int? TrailerId,
    string TrailerEconomicNumber,
    int? ClientId,
    int? DestinationId,
    int? ShippingOrderId,
    int? TrailerOriginId,
    int? TransferProviderId,
    int? ReplicatedFromRequestId,
    string Status
);

public record PlaceServiceRequestPayload(
    int? TrailerId,
    string? TrailerEconomicNumber,
    int? TrailerOriginId,
    int? TransferProviderId,
    string? Observations,
    string? User
);

public record ReplicateServicePlacementRequestPayload(
    int ReplicaCount,
    DateTime? TargetPlacementDateUtc,
    string? User
);

public record SaveTravelAllowanceRateScheduleRequest(
    int Id,
    int? CompanyId,
    string ConceptCode,
    string ConceptName,
    string ApplicationType,
    string? RateType,
    decimal DailyAmount,
    DateTime? EffectiveDateUtc,
    bool IsActive,
    string? User
);

public record TravelAllowanceRateScheduleDto(
    int Id,
    int CompanyId,
    string ConceptCode,
    string ConceptName,
    string ApplicationType,
    string RateType,
    decimal DailyAmount,
    DateTime EffectiveDateUtc,
    bool IsActive
);

public record RecalculateViaticoBalanceRequest(
    int DriverTravelAdvanceId,
    string Mode,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    string? User
);

public record DriverTravelAdvanceAllowanceLineDto(
    int Id,
    int DriverTravelAdvanceId,
    string ConceptName,
    string ApplicationType,
    string RateType,
    decimal UnitRateAmount,
    int MultiplierDays,
    decimal LineAmount,
    DateTime EffectiveDateUtc,
    string Status
);

public record RecalculatedViaticoBalanceResultDto(
    int DriverTravelAdvanceId,
    string Mode,
    int NumDays,
    decimal TotalRequestedAmount,
    IReadOnlyList<DriverTravelAdvanceAllowanceLineDto> Lines
);

public record GenerateReimbursementOrViaticoRequestV3(
    int Id,
    int? CompanyId,
    int EmployeeId,
    string EmployeeName,
    int? UnitId,
    string? UnitEconomicNumber,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    DateTime? ReimbursementDateUtc,
    string? Observations,
    int? ConceptId,
    int? BeneficiaryCompanyId,
    string RequestType,
    string? TripReason,
    int? RelatedViaticoId,
    int Flag,
    bool HasRouteExpenses,
    string? User
);

public record GenerateReimbursementOrViaticoResultDto(
    int Id,
    string Folio,
    string RequestType,
    decimal RequestedAmount,
    string ModeApplied,
    int AllowanceLinesCreated,
    string Status
);

public record PendingViaticoForUnionDto(
    int Id,
    string Folio,
    int OperatorEmployeeId,
    string OperatorName,
    DateTime RequestDateUtc,
    decimal RequestedAmount,
    decimal AuthorizedAmount,
    decimal DisbursedAmount,
    decimal VerifiedAmount,
    decimal BalanceAmount,
    decimal CompensationDelta,
    string Status,
    bool IsConsolidated,
    int? ParentAdvanceId
);

public record JoinedViaticoUnionItemDto(
    int LinkId,
    int MasterAdvanceId,
    int JoinedAdvanceId,
    string JoinedFolio,
    decimal JoinedRequestedAmount,
    decimal JoinedDisbursedAmount,
    decimal JoinedVerifiedAmount,
    decimal JoinedBalanceAmount,
    string Notes,
    DateTime LinkedAtUtc,
    string LinkedBy
);

public record SaveViaticosUnionRequest(
    int MasterAdvanceId,
    List<int> ChildAdvanceIds,
    string? Notes,
    string? User
);

public record ViaticosUnionResultDto(
    int MasterAdvanceId,
    int LinkedCount,
    decimal ConsolidatedRequestedAmount,
    decimal ConsolidatedDisbursedAmount,
    decimal ConsolidatedVerifiedAmount,
    decimal ConsolidatedBalanceAmount,
    IReadOnlyList<JoinedViaticoUnionItemDto> Links
);

public class SaveServicePlacementRequestLegacyValidator : AbstractValidator<SaveServicePlacementRequestLegacy>
{
    public SaveServicePlacementRequestLegacyValidator()
    {
        RuleFor(x => x.EquipmentRequired).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RequestedBy).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PlacementLocationId).GreaterThan(0).WithMessage("El lugar de colocación es requerido.");
    }
}

public class RecalculateViaticoBalanceRequestValidator : AbstractValidator<RecalculateViaticoBalanceRequest>
{
    public RecalculateViaticoBalanceRequestValidator()
    {
        RuleFor(x => x.DriverTravelAdvanceId).GreaterThan(0);
        RuleFor(x => x.Mode).NotEmpty().Must(m => m is "CON_RUTA" or "SIN_RUTA")
            .WithMessage("El modo debe ser CON_RUTA o SIN_RUTA.");
    }
}
