using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FuelDiesel.DTOs;

public record FuelDispatchVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    string VehicleCode,
    int DriverId,
    string DriverFullName,
    string TripFolio,
    int GasStationId,
    string GasStationName,
    string FuelType,
    decimal RequestedLiters,
    decimal ConfirmedLiters,
    decimal UnitPrice,
    decimal SubtotalAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal IepsAmount,
    decimal TotalAmount,
    decimal OdometerReading,
    decimal? OdometerEcm,
    string Status,
    bool IsExternalPermit,
    string ExternalCarrierName,
    string Notes,
    DateTime ValidityStartDateUtc,
    DateTime? ValidityEndDateUtc,
    DateTime? AuthorizedAtUtc,
    string AuthorizedBy,
    DateTime CreatedAtUtc
);

public record FuelLoadingEventDto(
    int Id,
    int CompanyId,
    int? VoucherId,
    string LoadingFolio,
    string VehicleCode,
    int DriverId,
    string DriverFullName,
    string TripFolio,
    string FuelCardNumber,
    string TicketNumber,
    string AuthorizationCode,
    int GasStationId,
    string GasStationName,
    DateTime FuelDateUtc,
    decimal LitersLoaded,
    decimal CostPerLiter,
    decimal TotalCost,
    decimal OdometerAtLoading,
    decimal? PreviousOdometer,
    decimal? KilometersTraveled,
    decimal? EfficiencyKmL,
    string Status,
    bool IsFullTank,
    string Notes,
    DateTime CreatedAtUtc
);

public record FuelGasStationDispensaryDto(
    int Id,
    int CompanyId,
    string StationCode,
    string StationName,
    string SupplierRfc,
    string SupplierCommercialName,
    string CrePermitNumber,
    string HighwayLocation,
    string State,
    decimal Latitude,
    decimal Longitude,
    bool HasDirectCreditAgreement,
    bool AcceptsElectronicCard,
    bool AcceptsVoucherPaper,
    string ContactPhone,
    string ContactEmail,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record FuelPriceAgreementDto(
    int Id,
    int CompanyId,
    int GasStationId,
    string AgreementCode,
    string FuelType,
    decimal ContractedPricePerLiter,
    decimal WholesaleDiscountPerLiter,
    decimal NetPricePerLiter,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    bool IsActive,
    string Notes,
    DateTime CreatedAtUtc
);

public record FuelInvoiceConciliationMatchDto(
    int Id,
    int CompanyId,
    int FuelLoadingEventId,
    string SupplierInvoiceFolio,
    string FiscalUuid,
    string SupplierRfc,
    DateTime InvoiceDateUtc,
    decimal InvoicedLiters,
    decimal InvoicedAmount,
    decimal DispatchedLiters,
    decimal DispatchedAmount,
    decimal VarianceLiters,
    decimal VarianceAmount,
    string MatchStatus,
    bool PassedToAccountsPayable,
    string CxpFolio,
    DateTime? ConciliatedAtUtc,
    string ConciliatedBy,
    string Observations,
    DateTime CreatedAtUtc
);

public record FuelTelemetryEcmComparisonDto(
    int Id,
    int CompanyId,
    string VehicleCode,
    string TripFolio,
    int DriverId,
    string DriverFullName,
    decimal EcmFuelConsumedLiters,
    decimal ActualPumpLoadedLiters,
    decimal VarianceLiters,
    decimal VariancePercentage,
    decimal EcmEfficiencyKmL,
    decimal CalculatedEfficiencyKmL,
    string DeviationSeverity,
    DateTime ComparisonDateUtc,
    string DiagnosticNotes,
    DateTime CreatedAtUtc
);

public record FuelDieselSummaryKpisDto(
    int ActiveVouchersCount,
    int PendingConciliationLoadingsCount,
    decimal TotalLitersLoadedMonth,
    decimal TotalFuelExpenditureMonth,
    decimal AverageFleetEfficiencyKmL,
    int EcmAnomaliesCount,
    int ApprovedStationsCount
);

public record CreateFuelDispatchVoucherRequest(
    string VehicleCode,
    int DriverId,
    string DriverFullName,
    string TripFolio,
    int GasStationId,
    string GasStationName,
    string FuelType,
    decimal RequestedLiters,
    decimal UnitPrice,
    decimal OdometerReading,
    decimal? OdometerEcm,
    bool IsExternalPermit,
    string? ExternalCarrierName,
    string? Notes
);

public record AuthorizeFuelVoucherRequest(
    int VoucherId,
    decimal ApprovedLiters,
    string AuthorizedBy,
    string? Notes
);

public record RegisterFuelLoadingEventRequest(
    int? VoucherId,
    string VehicleCode,
    int DriverId,
    string DriverFullName,
    string TripFolio,
    string FuelCardNumber,
    string TicketNumber,
    string AuthorizationCode,
    int GasStationId,
    string GasStationName,
    DateTime FuelDateUtc,
    decimal LitersLoaded,
    decimal CostPerLiter,
    decimal OdometerAtLoading,
    decimal? PreviousOdometer,
    bool IsFullTank,
    string? Notes
);

public record CreateGasStationRequest(
    string StationCode,
    string StationName,
    string SupplierRfc,
    string SupplierCommercialName,
    string CrePermitNumber,
    string HighwayLocation,
    string State,
    decimal Latitude,
    decimal Longitude,
    bool HasDirectCreditAgreement,
    bool AcceptsElectronicCard,
    bool AcceptsVoucherPaper,
    string? ContactPhone,
    string? ContactEmail
);

public record CreatePriceAgreementRequest(
    int GasStationId,
    string AgreementCode,
    string FuelType,
    decimal ContractedPricePerLiter,
    decimal WholesaleDiscountPerLiter,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    string? Notes
);

public record ConciliateFuelInvoiceRequest(
    int FuelLoadingEventId,
    string SupplierInvoiceFolio,
    string FiscalUuid,
    string SupplierRfc,
    DateTime InvoiceDateUtc,
    decimal InvoicedLiters,
    decimal InvoicedAmount,
    string ConciliatedBy,
    string? Observations
);

public record PassToAccountsPayableRequest(
    int ConciliationMatchId,
    string CxpFolio,
    string ApprovedBy
);

public record RegisterEcmTelemetryComparisonRequest(
    string VehicleCode,
    string TripFolio,
    int DriverId,
    string DriverFullName,
    decimal EcmFuelConsumedLiters,
    decimal ActualPumpLoadedLiters,
    decimal EcmEfficiencyKmL,
    string? DiagnosticNotes
);
