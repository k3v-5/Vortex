using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.169 DTOs & Requests (PARITY_MATRIX L896-L901)
// =================================================================================================

public record ImportedInvoiceClientReassignLegacyDto(
    int Id,
    int CompanyId,
    string InvoiceSerie,
    int InvoiceFolio,
    string CfdiUuid,
    int PreviousClientId,
    string PreviousClientRfc,
    string PreviousClientName,
    int ReassignedClientId,
    string ReassignedClientRfc,
    string ReassignedClientName,
    string ReassignmentReason,
    bool IsApplied,
    DateTime? AppliedAtUtc);

public record ReassignImportedInvoiceClientLegacyRequest(
    int CompanyId,
    string InvoiceSerie,
    int InvoiceFolio,
    string CfdiUuid,
    int PreviousClientId,
    string PreviousClientRfc,
    string PreviousClientName,
    int ReassignedClientId,
    string ReassignedClientRfc,
    string ReassignedClientName,
    string ReassignmentReason,
    string? User);

public record LogisticsTripModificationLegacyDto(
    int Id,
    int CompanyId,
    int TripId,
    int AssignmentId,
    int OrderId,
    string BitacoraNumber,
    string CartaPorteFolio,
    string UnitEconomicNumber,
    string OperatorName,
    string OriginName,
    string DestinationName,
    string TripStatus,
    bool IsInvoiced,
    int ReopenCount,
    string PermisionarioOperatorName,
    string PermisionarioUnitCode,
    string PermisionarioTrailer1Code,
    string PermisionarioTrailer2Code,
    string LastActionComments);

public record UpsertLogisticsTripTrackingLegacyRequest(
    int CompanyId,
    int TripId,
    int AssignmentId,
    int OrderId,
    string BitacoraNumber,
    string CartaPorteFolio,
    string UnitEconomicNumber,
    string OperatorName,
    string OriginName,
    string DestinationName,
    string TripStatus,
    bool IsInvoiced,
    string? User);

public record ReopenLogisticsTripLegacyRequest(
    int CompanyId,
    int TripId,
    string? Comments,
    string? User);

public record UpdatePermisionarioEquipmentLegacyRequest(
    int CompanyId,
    int AssignmentId,
    int OrderId,
    string PermisionarioOperatorName,
    string PermisionarioUnitCode,
    string PermisionarioTrailer1Code,
    string PermisionarioTrailer2Code,
    string Comments,
    string? User);

public record AssignmentOrderContainerEditLegacyDto(
    int Id,
    int CompanyId,
    int AssignmentId,
    int OrderId,
    string UnitEconomicNumber,
    string DollyCode,
    string Trailer1Code,
    string Trailer2Code,
    bool IsTrailer2TandemJoined,
    string ContainerNumber,
    string ContainerSizeCode,
    string SealNumber,
    string PedimentoNumber,
    decimal CargoWeightKg,
    string OrderStatus,
    bool HasStatusModifyPermission,
    string ObservationLogNote,
    int CartaPortePdfRebuildCount,
    string RebuiltByUser);

public record SaveAssignmentOrderContainerEditLegacyRequest(
    int CompanyId,
    int AssignmentId,
    int OrderId,
    string UnitEconomicNumber,
    string DollyCode,
    string Trailer1Code,
    string Trailer2Code,
    bool IsTrailer2TandemJoined,
    string ContainerNumber,
    string ContainerSizeCode,
    string SealNumber,
    string PedimentoNumber,
    decimal CargoWeightKg,
    string OrderStatus,
    bool GrantModifyPermission,
    string ObservationLogNote,
    string? User);

public record AssignmentRouteDeviationLegacyDto(
    int Id,
    int CompanyId,
    int AssignmentId,
    string TripFolio,
    string OriginalRouteName,
    string DeviatedRouteName,
    string DeviationReason,
    decimal AdditionalKilometers,
    decimal ExtraTollsAmount,
    int Slot1ContainerFeet,
    int Slot2ContainerFeet,
    int Slot3ContainerFeet,
    int Slot4ContainerFeet,
    string ContainerCapacityLockFlag,
    bool IsBitacoraClosed,
    string AuthorizedBy,
    DateTime DeviationDateUtc);

public record SaveAssignmentRouteDeviationLegacyRequest(
    int CompanyId,
    int AssignmentId,
    string TripFolio,
    string OriginalRouteName,
    string DeviatedRouteName,
    string DeviationReason,
    decimal AdditionalKilometers,
    decimal ExtraTollsAmount,
    int Slot1ContainerFeet,
    int Slot2ContainerFeet,
    int Slot3ContainerFeet,
    int Slot4ContainerFeet,
    bool IsBitacoraClosed,
    string AuthorizedBy,
    DateTime? DeviationDateUtc,
    string? User);

public record ColdChainTemperatureMonitorLegacyDto(
    int Id,
    int CompanyId,
    string AssignmentOrderFolio,
    string ReeferEquipmentCode,
    string UnitEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string CargoType,
    string TemperatureZone,
    decimal TargetSetPointCelsius,
    decimal CurrentReturnAirTempCelsius,
    decimal ThermalDeviationCelsius,
    decimal CurrentFuelLevelPercent,
    bool HasActiveThermalExcursion,
    string ColdChainStatus);

public record ColdChainMonitorSummaryLegacyDto(
    int TotalMonitoredUnits,
    int ActiveExcursionCount,
    IReadOnlyList<ColdChainTemperatureMonitorLegacyDto> Items);

public record RecordColdChainTemperatureLegacyRequest(
    int CompanyId,
    string AssignmentOrderFolio,
    string ReeferEquipmentCode,
    string UnitEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string CargoType,
    string TemperatureZone,
    decimal TargetSetPointCelsius,
    decimal CurrentReturnAirTempCelsius,
    decimal CurrentFuelLevelPercent,
    decimal ToleranceCelsius,
    string? User);

public record CfdiPacStampingMonitorLegacyDto(
    int Id,
    int CompanyId,
    string TransactionReference,
    string VoucherFolio,
    string PacCertifierName,
    DateTime PacSentAtUtc,
    int PacLatencyMs,
    string PacResponseCode,
    string SealingStatus,
    string ErrorDetail);

public record CfdiPacStampingMonitorSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    int TotalTransactions,
    int StampedCount,
    int ErrorCount,
    decimal AverageLatencyMs,
    IReadOnlyList<CfdiPacStampingMonitorLegacyDto> Items);

public record RecordCfdiStampingAttemptLegacyRequest(
    int CompanyId,
    string TransactionReference,
    string VoucherFolio,
    string PacCertifierName,
    DateTime? PacSentAtUtc,
    int PacLatencyMs,
    string PacResponseCode,
    string SealingStatus,
    string ErrorDetail,
    string? User);
