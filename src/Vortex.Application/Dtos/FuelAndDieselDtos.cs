using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record FuelVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    int StationId,
    string StationName,
    string FuelType,
    decimal AuthorizedLiters,
    decimal UnitPrice,
    decimal SubtotalAmount,
    decimal IepsAmount,
    decimal IvaAmount,
    decimal EstimatedTotalAmount,
    decimal Odometer,
    bool IsFullTankAllowed,
    bool RequiresApproval,
    string? ApprovalReason,
    string? ApprovedBy,
    DateTime? ApprovedAtUtc,
    FuelVoucherStatus Status,
    string? CancellationReason,
    string? Notes,
    string? DigitalSecurityHashSha256,
    DateTime CreatedAtUtc,
    List<FuelChargeDto>? Charges = null
);

public record CreateFuelVoucherDto(
    int CompanyId,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    int StationId,
    string StationName,
    string FuelType,
    decimal AuthorizedLiters,
    decimal UnitPrice,
    decimal Odometer,
    bool IsFullTankAllowed,
    string? Notes
);

public record AuthorizeFuelVoucherDto(
    int VoucherId,
    bool Approved,
    string AuthorizedBy,
    string? Reason
);

public record CancelFuelVoucherDto(
    int VoucherId,
    string CancellationReason,
    string User
);

public record FuelChargeDto(
    int Id,
    int CompanyId,
    string Folio,
    int? FuelVoucherId,
    string? FuelVoucherFolio,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    int StationId,
    string StationName,
    string TicketNumber,
    string? CardNumber,
    string FuelType,
    decimal LitersCharged,
    decimal UnitPrice,
    decimal SubtotalAmount,
    decimal IepsAmount,
    decimal IvaAmount,
    decimal TotalAmount,
    decimal Odometer,
    string? SourceLayoutBatchFolio,
    FuelChargeStatus Status,
    DateTime DispatchedAtUtc,
    string? SettlementFolio,
    DateTime? DispersedAtUtc,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RegisterFuelChargeDto(
    int CompanyId,
    int? FuelVoucherId,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    int StationId,
    string StationName,
    string TicketNumber,
    string? CardNumber,
    string FuelType,
    decimal LitersCharged,
    decimal UnitPrice,
    decimal Odometer,
    DateTime DispatchedAtUtc,
    string? Notes
);

public record ImportFuelLayoutBatchDto(
    int CompanyId,
    FuelProviderType ProviderType,
    string OriginalFileName,
    List<RegisterFuelChargeDto> Records,
    string ProcessedBy
);

public record FuelLayoutImportBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    FuelProviderType ProviderType,
    string OriginalFileName,
    int TotalRecords,
    decimal TotalLiters,
    decimal TotalAmount,
    int MatchedRecords,
    int UnmatchedRecords,
    string Status,
    string ProcessedBy,
    DateTime ProcessedAtUtc,
    string? ErrorSummary
);

public record ReconcileFuelChargeDto(
    int CompanyId,
    int FuelVoucherId,
    int FuelChargeId,
    bool ChargeExcessToDriver,
    string? DiscrepancyReason,
    string EvaluatedBy
);

public record FuelVoucherChargeReconciliationDto(
    int Id,
    int CompanyId,
    string ReconciliationFolio,
    int FuelVoucherId,
    string FuelVoucherFolio,
    int FuelChargeId,
    string FuelChargeFolio,
    decimal VoucherLiters,
    decimal ChargedLiters,
    decimal LiterVariance,
    decimal VoucherAmount,
    decimal ChargedAmount,
    decimal AmountVariance,
    FuelReconciliationStatus Status,
    bool ChargeToDriver,
    decimal AmountChargedToDriver,
    string? DiscrepancyReason,
    string EvaluatedBy,
    DateTime EvaluatedAtUtc
);

public record DisperseFuelToSettlementDto(
    int CompanyId,
    List<int> FuelChargeIds,
    string SettlementFolio,
    string DispersedBy
);

public record FuelStationConvenioDto(
    int Id,
    int CompanyId,
    string StationCode,
    string Name,
    FuelProviderType ProviderType,
    string CorporateName,
    string TaxIdRfc,
    string Address,
    string City,
    string State,
    string? ContactPhone,
    string? ContactEmail,
    decimal AgreedDieselPrice,
    decimal AgreedUreaPrice,
    decimal CorporateDiscountPerLiter,
    decimal Latitude,
    decimal Longitude,
    bool IsActive,
    string? OperatingHours,
    string? Notes
);

public record CreateFuelStationDto(
    int CompanyId,
    string StationCode,
    string Name,
    FuelProviderType ProviderType,
    string CorporateName,
    string TaxIdRfc,
    string Address,
    string City,
    string State,
    string? ContactPhone,
    string? ContactEmail,
    decimal AgreedDieselPrice,
    decimal AgreedUreaPrice,
    decimal CorporateDiscountPerLiter,
    decimal Latitude,
    decimal Longitude,
    string? OperatingHours,
    string? Notes
);

public record FuelVoucherFilterDto(
    string? Filtro = null,
    string? UnitCode = null,
    int? DriverId = null,
    FuelVoucherStatus? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null
);

public record FuelChargeFilterDto(
    string? Filtro = null,
    string? UnitCode = null,
    int? StationId = null,
    FuelChargeStatus? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null
);

public record FuelSummaryKpiDto(
    int TotalVouchersIssued,
    decimal TotalLitersAuthorized,
    int PendingApprovalCount,
    int TotalChargesRecorded,
    decimal TotalLitersCharged,
    decimal TotalAmountCharged,
    int ReconciledChargesCount,
    int UnmatchedChargesCount,
    int DispersedChargesCount,
    decimal TotalLitersVariance
);
