using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TripOperationalIncidentDto(
    int Id,
    int CompanyId,
    string IncidentFolio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int UnitId,
    string UnitEconomicNumber,
    int? TrailerId,
    string? TrailerEconomicNumber,
    int OperatorId,
    string OperatorFullName,
    int CustomerId,
    string CustomerName,
    DateTime IncidentDateUtc,
    DateTime ReportedDateUtc,
    string IncidentLocation,
    decimal? Latitude,
    decimal? Longitude,
    int IncidentTypeId,
    string IncidentTypeCode,
    string SeverityLevel,
    int EstimatedDelayMinutes,
    decimal EstimatedEconomicCost,
    string Description,
    string ImmediateActionTaken,
    string Status,
    bool IsResolved,
    DateTime? ResolvedDateUtc,
    string? ResolutionSummary,
    string? RootCauseCategory,
    DateTime CreatedAtUtc
);

public record CreateTripOperationalIncidentDto(
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int UnitId,
    string UnitEconomicNumber,
    int? TrailerId,
    string? TrailerEconomicNumber,
    int OperatorId,
    string OperatorFullName,
    int CustomerId,
    string CustomerName,
    DateTime IncidentDateUtc,
    string IncidentLocation,
    decimal? Latitude,
    decimal? Longitude,
    int IncidentTypeId,
    string IncidentTypeCode,
    int EstimatedDelayMinutes,
    decimal EstimatedEconomicCost,
    string Description,
    string ImmediateActionTaken
);

public record UpdateTripOperationalIncidentStatusDto(
    int IncidentId,
    string NewStatus,
    string Notes
);

public record ResolveTripOperationalIncidentDto(
    int IncidentId,
    string ResolutionSummary,
    string RootCauseCategory
);

public record CustomerIncidentNotificationDto(
    int Id,
    int CompanyId,
    string NotificationFolio,
    int IncidentId,
    string IncidentFolio,
    int CustomerId,
    string CustomerName,
    string CustomerContactName,
    string CustomerContactEmail,
    DateTime NotificationDateUtc,
    string NotificationMethod,
    DateTime OriginalDeliveryEtaUtc,
    DateTime RescheduledDeliveryEtaUtc,
    int DelayImpactMinutes,
    string JustificationReason,
    string ClientAcknowledgmentStatus,
    string? ClientAcknowledgmentNotes,
    DateTime? AcknowledgedDateUtc,
    string? AcknowledgedByContact,
    DateTime CreatedAtUtc
);

public record CreateCustomerIncidentNotificationDto(
    int IncidentId,
    string IncidentFolio,
    int CustomerId,
    string CustomerName,
    string CustomerContactName,
    string CustomerContactEmail,
    string NotificationMethod,
    DateTime OriginalDeliveryEtaUtc,
    DateTime RescheduledDeliveryEtaUtc,
    int DelayImpactMinutes,
    string JustificationReason
);

public record AcknowledgeCustomerNotificationDto(
    int NotificationId,
    string AcknowledgmentStatus,
    string AcknowledgedByContact,
    string? Notes
);

public record CustomerSlaIncidentDto(
    int Id,
    int CompanyId,
    string AgreementFolio,
    int CustomerId,
    string CustomerName,
    string IncidentTypeCode,
    int AllowedGracePeriodMinutes,
    decimal PenaltyPerHourExcessAmount,
    decimal MaxPenaltyCapAmount,
    bool RequiresPoliceReportForForceMajeure,
    bool AllowDeductionFromFreightInvoice,
    bool IsActive,
    string Description,
    DateTime CreatedAtUtc
);

public record CreateCustomerSlaIncidentDto(
    int CustomerId,
    string CustomerName,
    string IncidentTypeCode,
    int AllowedGracePeriodMinutes,
    decimal PenaltyPerHourExcessAmount,
    decimal MaxPenaltyCapAmount,
    bool RequiresPoliceReportForForceMajeure,
    bool AllowDeductionFromFreightInvoice,
    string Description
);

public record TripIncidentTypeCatalogDto(
    int Id,
    int CompanyId,
    string TypeCode,
    string TypeName,
    string Category,
    string DefaultSeverityLevel,
    bool RequiresImmediateCustomerAlert,
    bool RequiresSupervisorIntervention,
    string Description
);

public record CreateTripIncidentTypeCatalogDto(
    string TypeCode,
    string TypeName,
    string Category,
    string DefaultSeverityLevel,
    bool RequiresImmediateCustomerAlert,
    bool RequiresSupervisorIntervention,
    string Description
);

public record TripIncidentsDashboardSummaryDto(
    int TotalIncidents,
    int ActiveOpenIncidents,
    int CriticalSeverityIncidents,
    int HighSeverityIncidents,
    int AverageDelayMinutes,
    int CustomerNotificationsPendingAck,
    decimal TotalEstimatedEconomicCost,
    int ResolvedIncidentsCount
);
