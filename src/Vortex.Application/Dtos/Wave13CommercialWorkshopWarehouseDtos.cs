using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ManageQuoteRouteWave13Request(
    int CompanyId,
    int FreightPricingQuoteId,
    int FreightSalesQuotationProfileId,
    string ActionType,
    string OriginName,
    string DestinationName,
    decimal Subtotal,
    decimal DiscountPercent = 0m,
    string Currency = "MXN",
    string? Notes = null,
    int? RouteId = null);

public record QuoteRouteResultWave13Dto(
    int RouteId,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal Total,
    string Status);

public record SuspendOrReactivateAgreementWave13Request(
    int CompanyId,
    int AgreementId,
    bool Suspend,
    string Reason);

public record ManageAgreementTariffWave13Request(
    int CompanyId,
    int AgreementId,
    string RouteCode,
    string OriginCity,
    string DestinationCity,
    string VehicleConfiguration,
    decimal BaseFreightRate,
    decimal VatPercentage,
    decimal VatRetentionPercentage,
    string Currency = "MXN",
    bool IsExpenseTariff = false);

public record AgreementTariffResultWave13Dto(
    int RouteRateItemId,
    decimal BaseFreightRate,
    decimal VatAmount,
    decimal VatRetentionAmount,
    decimal NetTotal,
    string Currency);

public record RegisterTypedAttachmentWave13Request(
    int CompanyId,
    int EntityId,
    string DocumentTypeName,
    string FileName,
    string? Folio = null,
    DateTime? ExpirationDateUtc = null,
    string? Notes = null);

public record ManageWorkshopIncidentWave13Request(
    int CompanyId,
    int? IncidentId,
    int UnitId,
    string UnitEconomicNumber,
    string SystemCategory,
    string IncidentDescription,
    bool CloseIncident = false,
    string? ResolutionNotes = null);

public record AuthorizeWorkshopTripWave13Request(
    int CompanyId,
    int AppointmentId,
    bool Authorize,
    string? Notes = null);

public record SerialOutboundTempWave13Request(
    int CompanyId,
    int WarehouseStoreId,
    string ProductCode,
    string TrackingToken,
    IReadOnlyList<string> SerialNumbers);
