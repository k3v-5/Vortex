using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ReeferDieselLogLegacyDto(
    int Id,
    int CompanyId,
    int AssignmentOrderId,
    int? TrailerId,
    string TrailerEconomicNumber,
    int? ReeferUnitAssetId,
    string TripStatus,
    decimal InitialEngineHours,
    decimal FinalEngineHours,
    decimal LastSettlementEngineHours,
    decimal LoadedLiters,
    decimal HoursDelta,
    decimal LitersPerHourRate,
    decimal FuelUnitPrice,
    decimal TotalFuelAmount,
    int? SettlementId,
    bool IsSettled,
    DateTime? LoadingStartedAtUtc,
    DateTime? UnloadingStartedAtUtc,
    DateTime? RouteEndedAtUtc,
    decimal? ActualTemperatureCelsius,
    string Notes,
    DateTime CreatedAtUtc);

public record QueryThermoTripMonitoringLegacyRequest(
    int CompanyId,
    int? AssignmentOrderId = null,
    string? TrailerEconomicNumber = null,
    string? Status = null,
    bool? OnlyUnsettled = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null);

public record SaveDieselThermoHoursLegacyRequest(
    int CompanyId,
    int AssignmentOrderId,
    int? TrailerId,
    string TrailerEconomicNumber,
    int? ReeferUnitAssetId,
    decimal InitialEngineHours,
    decimal FinalEngineHours,
    decimal LastSettlementEngineHours,
    decimal LoadedLiters,
    decimal FuelUnitPrice,
    decimal? ActualTemperatureCelsius,
    string? Notes,
    string? ActorUser);

public record UpdateThermoTripMilestoneLegacyRequest(
    int CompanyId,
    int AssignmentOrderId,
    int? TrailerId,
    string Action,
    decimal? ActualTemperatureCelsius,
    decimal? MaxExpectedTemperatureCelsius,
    int? MaxStartEditHoursWindow,
    string? ActorUser);

public record SettleDieselThermoLogsLegacyRequest(
    int CompanyId,
    int SettlementId,
    IReadOnlyList<int> LogIds,
    decimal StandardExpectedLitersPerHour,
    decimal FuelUnitPrice,
    string? ActorUser);

public record SettleDieselThermoResultLegacyDto(
    int SettlementId,
    int SettledLogsCount,
    decimal TotalHoursDelta,
    decimal TotalLoadedLiters,
    decimal ExpectedLiters,
    decimal VarianceLiters,
    decimal ExcessDeductionAmount);

public record SavePneumaticValveLegacyRequest(
    long Id,
    long CompanyId,
    string ValveCode,
    string ValveType,
    string Manufacturer,
    string PartNumber,
    decimal OperatingPressurePsi,
    decimal RelayCrackPressurePsi,
    string? AbsBlinkCode,
    string? Status,
    DateTime? LastServiceDate,
    string? Notes,
    string? ActorUser);

public record InternalSalePaymentMethodDto(
    int Id,
    int CompanyId,
    string MethodKind,
    string Code,
    string Description,
    string Status);

public record SaveInternalSalePaymentMethodRequest(
    int Id,
    int CompanyId,
    string MethodKind,
    string Code,
    string Description,
    string? ActorUser);

public record InternalSparePartsSaleDetailDto(
    int Id,
    int CompanyId,
    int InternalSparePartsSaleId,
    int WarehouseId,
    int PartItemId,
    string PartCode,
    string PartDescription,
    decimal Quantity,
    decimal UnitPrice,
    decimal MarkupPercentage,
    decimal NetAmount,
    bool RequiresSerialNumber,
    string SerialNumbersCsv,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc);

public record InternalSparePartsSaleDocumentDto(
    int Id,
    int InternalSparePartsSaleId,
    string FileName,
    string ContentType,
    string Sha256Hash,
    long FileSizeBytes,
    DateTime CreatedAtUtc);

public record InternalSparePartsSaleDto(
    int Id,
    int CompanyId,
    string Folio,
    DateTime RequestDateUtc,
    DateTime SaleDateUtc,
    string RequisitionStatus,
    int WarehouseId,
    int? EmployeeId,
    int? OwnerPartnerId,
    int? LoanAgreementId,
    int? PartnerDeductionId,
    string PaymentMethod,
    string PaymentForm,
    string Observations,
    string Notes,
    decimal SubtotalAmount,
    decimal TotalNetAmount,
    bool IsSettledInPayroll,
    DateTime? ClosedAtUtc,
    string? ClosedBy,
    IReadOnlyList<InternalSparePartsSaleDetailDto> Items,
    IReadOnlyList<InternalSparePartsSaleDocumentDto> Documents);

public record SaveInternalSparePartsSaleRequest(
    int Id,
    int CompanyId,
    DateTime RequestDateUtc,
    DateTime SaleDateUtc,
    int WarehouseId,
    int? EmployeeId,
    int? OwnerPartnerId,
    string? PaymentMethod,
    string? PaymentForm,
    string? Observations,
    string? Notes,
    string? ActorUser);

public record AddInternalSparePartsSaleItemRequest(
    int Id,
    int CompanyId,
    int InternalSparePartsSaleId,
    int PartItemId,
    decimal Quantity,
    decimal UnitPrice,
    decimal MarkupPercentage,
    string? SerialNumbersCsv,
    string? ActorUser);

public record CloseInternalSparePartsSaleRequest(
    int CompanyId,
    int InternalSparePartsSaleId,
    string? SerialStagingToken,
    int InstallmentsCount,
    string? DocumentFileName,
    string? ActorUser);

public record CloseInternalSparePartsSaleResultDto(
    bool IsClosed,
    bool RequiresSerialSelection,
    IReadOnlyList<int> PendingSerialPartItemIds,
    string? SerialStagingToken,
    int? LoanAgreementId,
    int? PartnerDeductionId,
    InternalSparePartsSaleDto? Sale,
    string Message);
