using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L974 & L975: brwPlanCargaGeneraPedidos[_v2].aspx
public record LoadPlanOrderGenerationLegacyDto(
    int Id,
    int CompanyId,
    string BatchToken,
    int AgreementId,
    string AgreementCode,
    int ClientId,
    string ClientName,
    string OriginName,
    string DestinationName,
    string TrailerCode,
    string UnitCode,
    DateTime LoadAppointmentUtc,
    DateTime UnloadAppointmentUtc,
    DateTime? CrossDateUtc,
    string BookingRef,
    string SealLow,
    string SealHigh,
    string SealUltra,
    string PurchaseOrderRef,
    string FolioOtm,
    string Status);

public record GenerateLoadPlanOrdersLegacyRequest(
    int CompanyId,
    int AgreementId,
    string AgreementCode,
    int ClientId,
    string ClientName,
    string OriginName,
    string DestinationName,
    string? TrailerCode,
    string? UnitCode,
    DateTime LoadAppointmentUtc,
    DateTime UnloadAppointmentUtc,
    int ReplicaCount,
    string IntervalUnit,
    int IntervalStep,
    string? ExcludedDaysCsv,
    bool SameDayMode,
    bool ValidateEquipmentCatalog = false,
    bool IsEquipmentDispatchable = true,
    string? DispatchWarningMessage = null,
    bool ValidateClientCredit = false,
    bool ClientCreditValid = true,
    string? CreditValidationMessage = null,
    string? PerformedBy = null);

public record GenerateLoadPlanOrdersResultLegacyDto(
    string BatchToken,
    int GeneratedCount,
    IReadOnlyList<LoadPlanOrderGenerationLegacyDto> Orders);

public record SaveLoadPlanOrderInlineLegacyRequest(
    int CompanyId,
    int Id,
    DateTime LoadAppointmentUtc,
    DateTime UnloadAppointmentUtc,
    DateTime? CrossDateUtc,
    string? BookingRef,
    string? SealLow,
    string? SealHigh,
    string? SealUltra,
    string? PurchaseOrderRef,
    string? FolioOtm,
    string? TrailerCode,
    string? UnitCode,
    bool ValidateLoadRequired = false,
    bool IsEquipmentDispatchable = true,
    string? DispatchBlockingMessage = null,
    string? PerformedBy = null);

public record SaveLoadPlanOrdersBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<SaveLoadPlanOrderInlineLegacyRequest> Items,
    string? PerformedBy = null);

// L976 & L977: brwPlanDeCarga[_v2].aspx
public record LoadPlanCalendarEntryLegacyDto(
    int Id,
    int CompanyId,
    DateTime ScheduledDateUtc,
    string TripType,
    string ClientName,
    string BusinessLine,
    string SubBusinessLine,
    string OriginName,
    string DestinationName,
    string TrailerCode,
    string LoadConfirmation,
    string PickUpNumber,
    string TractorCode,
    string OperatorName,
    string Status,
    string RowColor);

public record SaveLoadPlanCalendarEntryLegacyRequest(
    int? Id,
    int CompanyId,
    DateTime ScheduledDateUtc,
    string TripType,
    string ClientName,
    string? BusinessLine,
    string? SubBusinessLine,
    string OriginName,
    string DestinationName,
    string? TrailerCode,
    string? LoadConfirmation,
    string? PickUpNumber,
    string? TractorCode,
    string? OperatorName,
    string Status,
    string? RowColor,
    string? PerformedBy);

public record LoadPlanCalendarDayAggregateLegacyDto(
    DateTime DateUtc,
    int TotalCount,
    int ActiveCount);

public record LoadPlanCalendarSummaryLegacyDto(
    DateTime MonthAnchorDateUtc,
    IReadOnlyList<string> TripTypes,
    IReadOnlyList<LoadPlanCalendarDayAggregateLegacyDto> Days);

// L978: brwpolizascontables.aspx
public record AccountingPolicyBrowseItemLegacyDto(
    int Id,
    int FiscalYear,
    int PeriodNumber,
    string VoucherType,
    string Series,
    int Folio,
    string Concept,
    DateTime VoucherDateUtc,
    decimal TotalDebits,
    decimal TotalCredits,
    bool IsBalanced,
    string Status,
    string? Beneficiary,
    string SourceModule);

public record AccountingPolicyBrowseSummaryLegacyDto(
    int TotalCount,
    int BalancedCount,
    int UnbalancedCount,
    decimal TotalDebitsSum,
    decimal TotalCreditsSum,
    IReadOnlyList<AccountingPolicyBrowseItemLegacyDto> Policies);

// L979: BrwPosicionDeActivos.aspx
public record AvlAssetLastPositionLegacyDto(
    int Id,
    int CompanyId,
    int MobileAssetId,
    string AssetName,
    bool IgnitionOn,
    string LocationDescription,
    decimal Latitude,
    decimal Longitude,
    string RowColor,
    int PanicButtonCount,
    int GsmSignalLevel,
    decimal DistanceKm,
    DateTime PositionTimestampUtc,
    string AlertSeverity);

public record SaveAvlAssetLastPositionLegacyRequest(
    int? Id,
    int CompanyId,
    int MobileAssetId,
    string AssetName,
    bool IgnitionOn,
    string LocationDescription,
    decimal Latitude,
    decimal Longitude,
    string? RowColor,
    int PanicButtonCount,
    int GsmSignalLevel,
    decimal DistanceKm,
    DateTime? PositionTimestampUtc,
    string? PerformedBy);
