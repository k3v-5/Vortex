using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.CommercialAgreementsPricing.Dtos;

public record CommercialAgreementSaleChargeB1Dto(
    int Id,
    string Side,
    int ConceptId,
    string ConceptName,
    int? GroupedConceptId,
    string? UnitCategory,
    decimal Subtotal,
    decimal VatPercent,
    decimal VatAmount,
    decimal RetentionVatPercent,
    decimal RetentionAmount,
    decimal TotalAmount,
    string Currency,
    decimal ExchangeRate,
    int SortOrder
);

public record CommercialAgreementVehicleCategoryPayDto(
    int Id,
    int VehicleCategoryId,
    string CategoryName,
    decimal OperatorPayAmount,
    string Currency,
    decimal ExchangeRate,
    decimal Reembark1Pay,
    decimal Reembark2Pay
);

public record CommercialAgreementCategoryExtraPayDto(
    int Id,
    int ExpenseConceptId,
    int VehicleCategoryId,
    string CategoryName,
    decimal AdditionalPayAmount
);

public record CommercialAgreementStretchDto(
    int Id,
    int StretchId,
    string StretchName,
    int SortOrder,
    bool IsTariff2,
    bool IsUnbilledKm,
    bool IsConfirmed,
    bool IsReturn
);

public record CommercialAgreementPickupDto(
    int Id,
    int PickupClientId,
    string PickupClientName,
    int? DistributorId,
    decimal Amount,
    int SortOrder
);

public record CommercialAgreementB1LegacyDto(
    int AgreementId,
    int CompanyId,
    string AgreementFolio,
    string AgreementName,
    int CustomerId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string Status,
    string BusinessUnitCode,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    int? PositioningLocationId,
    string? PositioningLocationName,
    decimal RouteDistanceKm,
    decimal BilledKm,
    decimal OperatingKm,
    decimal KmVariancePercentage,
    bool HasKmVarianceWarning,
    bool IsFullDouble,
    bool IsDedicated,
    bool IsReturnTrip,
    string TripType,
    string CargoType,
    string TrailerType,
    bool StampCartaPorteIngreso,
    bool StampCartaPorteTraslado,
    bool NoStampEmptyDispatch,
    string? ThirdPartyDepositCurrency,
    int? MexicoCarrierCompanyId,
    int? B1BeneficiaryId,
    decimal TotalQuotedTollsMxn,
    decimal EstimatedTripHours,
    decimal DieselCostMxn,
    bool HasUnbilledPendingOrders,
    List<CommercialAgreementSaleChargeB1Dto> SaleCharges,
    List<CommercialAgreementVehicleCategoryPayDto> CategoryPays,
    List<CommercialAgreementCategoryExtraPayDto> CategoryExtraPays,
    List<CommercialAgreementStretchDto> Stretches,
    List<CommercialAgreementPickupDto> Pickups,
    string Message = ""
);

public record SaveCommercialAgreementB1SaleChargeInput(
    string Side,
    int ConceptId,
    string ConceptName,
    int? GroupedConceptId,
    string? UnitCategory,
    decimal Subtotal,
    decimal VatPercent,
    decimal RetentionVatPercent,
    string Currency,
    decimal ExchangeRate,
    int SortOrder
);

public record SaveCommercialAgreementB1CategoryPayInput(
    int VehicleCategoryId,
    string CategoryName,
    decimal OperatorPayAmount,
    string Currency,
    decimal ExchangeRate,
    decimal Reembark1Pay,
    decimal Reembark2Pay
);

public record SaveCommercialAgreementB1ExtraPayInput(
    int ExpenseConceptId,
    int VehicleCategoryId,
    string CategoryName,
    decimal AdditionalPayAmount
);

public record SaveCommercialAgreementB1StretchInput(
    int StretchId,
    string StretchName,
    int SortOrder,
    bool IsTariff2,
    bool IsUnbilledKm,
    bool IsConfirmed,
    bool IsReturn
);

public record SaveCommercialAgreementB1PickupInput(
    int PickupClientId,
    string PickupClientName,
    int? DistributorId,
    decimal Amount,
    int SortOrder
);

public record SaveCommercialAgreementB1LegacyRequest(
    int AgreementId,
    string Clave,
    string Nombre,
    int CustomerId,
    string? CustomerName,
    DateTime FechaAlta,
    DateTime VigenciaHasta,
    string BusinessUnitCode,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    int? PositioningLocationId,
    string? PositioningLocationName,
    decimal RouteDistanceKm,
    decimal BilledKm,
    decimal OperatingKm,
    bool IsFullDouble,
    bool IsDedicated,
    bool IsReturnTrip,
    string TripType,
    string CargoType,
    string TrailerType,
    bool StampCartaPorteIngreso,
    bool StampCartaPorteTraslado,
    bool NoStampEmptyDispatch,
    bool HasThirdPartyDeposits,
    string? ThirdPartyDepositCurrency,
    int? MexicoCarrierCompanyId,
    int? B1BeneficiaryId,
    decimal TotalQuotedTollsMxn,
    decimal EstimatedTripHours,
    bool HasUnbilledPendingOrders = false,
    List<SaveCommercialAgreementB1SaleChargeInput>? SaleCharges = null,
    List<SaveCommercialAgreementB1CategoryPayInput>? CategoryPays = null,
    List<SaveCommercialAgreementB1ExtraPayInput>? CategoryExtraPays = null,
    List<SaveCommercialAgreementB1StretchInput>? Stretches = null,
    List<SaveCommercialAgreementB1PickupInput>? Pickups = null,
    string? User = null,
    int? CompanyId = null
);

public record CloneCommercialAgreementB1Request(
    int SourceAgreementId,
    string NewClave,
    string NewNombre,
    int? TargetCompanyId = null,
    string? User = null
);

public record DeleteCommercialAgreementB1Request(
    int AgreementId,
    string Comment,
    string? User = null,
    int? CompanyId = null
);

public record RecalculateAgreementDieselB1Request(
    int AgreementId,
    decimal Liters,
    decimal CurrentDieselPricePerLiter,
    string? User = null,
    int? CompanyId = null
);
