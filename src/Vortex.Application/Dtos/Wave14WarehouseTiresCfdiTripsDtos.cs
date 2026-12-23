using System;

namespace Vortex.Application.Dtos;

public record CompanionViaticosWave14Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    string CompanionEmployeeName,
    decimal AdditionalAmount);

public record CalculateViaticosTaxWave14Request(
    int CompanyId,
    int TravelExpenseAdvanceId,
    decimal BaseAmount,
    decimal TaxPercentage);

public record ViaticosTaxResultWave14Dto(
    int TravelExpenseAdvanceId,
    decimal BaseAmount,
    decimal TaxAmount,
    decimal TotalAuthorizedAmount);

public record UpdateProductLocationWave14Request(
    int CompanyId,
    long StockItemId,
    string Aisle,
    string Rack,
    string Shelf,
    string BinLocation);

public record TireInspectionWave14Request(
    int CompanyId,
    int TireAssetId,
    string InspectorName,
    decimal MeasuredTreadDepthMm,
    decimal MeasuredPressurePsi,
    bool HasDamage,
    string? DamageDescription = null);

public record TireInspectionItemWave14Dto(
    int InspectionId,
    int TireAssetId,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal MeasuredTreadDepthMm,
    decimal MeasuredPressurePsi,
    bool HasDamage);

public record RelateInvoiceCfdiWave14Request(
    int CompanyId,
    int InvoiceId,
    string FiscalUuid,
    string? RelationNotes = null);

public record TripLookupItemWave14Dto(
    int AssignmentOrderId,
    string Folio,
    string TripType,
    string Origin,
    string Destination,
    string Status);

public record RegisterYardVinDamageWave14Request(
    int CompanyId,
    int ParkingTerminalId,
    string Vin,
    string? EconomicNumber,
    bool HasDamage,
    string? DamageNotes = null);
