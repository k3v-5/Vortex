using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// L866: brwinspeccionesfrenosaire.aspx
// =================================================================================================

public record TrailerAirBrakeInspectionLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string TrailerNumber,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal StrokeMeasurementMmAxle1,
    decimal StrokeMeasurementMmAxle2,
    decimal LiningThicknessMmAxle1,
    decimal LiningThicknessMmAxle2,
    decimal AirPressureLeakPsiPerMin,
    bool Nom068Compliant,
    string Verdict);

public record UpsertTrailerAirBrakeInspectionLegacyRequest(
    int Id,
    int CompanyId,
    string Folio,
    string TrailerNumber,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal StrokeMeasurementMmAxle1,
    decimal StrokeMeasurementMmAxle2,
    decimal LiningThicknessMmAxle1,
    decimal LiningThicknessMmAxle2,
    decimal AirPressureLeakPsiPerMin,
    string User = "SYSTEM");

// =================================================================================================
// L867: brwinspeccionfisicomecanica.aspx
// =================================================================================================

public record ChecklistInspectionSummaryLegacyDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    string UnitNumber,
    string OperatorName,
    string InspectorName,
    DateTime InspectionDateUtc,
    int PassedItemsCount,
    int FailedItemsCount,
    string OverallVerdict,
    string Observations);

public record UpsertChecklistInspectionSummaryLegacyRequest(
    int Id,
    int CompanyId,
    string InspectionFolio,
    string UnitNumber,
    string OperatorName,
    string InspectorName,
    DateTime InspectionDateUtc,
    int PassedItemsCount,
    int FailedItemsCount,
    string Observations,
    string User = "SYSTEM");

// =================================================================================================
// L868: brwInspeccionUnidadPreviaViaje.aspx
// =================================================================================================

public record PreTripInspectionFollowUpOrderLegacyDto(
    int Id,
    int CompanyId,
    int InspectionId,
    string EconomicNumber,
    int UnitId,
    int OperatorId,
    int WorkshopId,
    string OrderType,
    string SelectedConceptHeaders,
    string GeneratedMaintenanceOrderFolio,
    string OrderStatus,
    int TaskDisablingStatus,
    string Comments);

public record UpsertPreTripInspectionFollowUpLegacyRequest(
    int Id,
    int CompanyId,
    int InspectionId,
    string EconomicNumber,
    int UnitId,
    int OperatorId,
    string SelectedConceptHeaders,
    string Comments,
    string User = "SYSTEM");

public record GeneratePreTripMaintenanceOrderLegacyRequest(
    int CompanyId,
    int FollowUpRecordId,
    List<string> ConceptHeaders,
    string User = "SYSTEM");

// =================================================================================================
// L869: brwinventariotermografos.aspx
// =================================================================================================

public record ReeferThermographInventoryLegacyDto(
    int Id,
    int CompanyId,
    string EquipmentCode,
    string SerialNumber,
    string Brand,
    string Model,
    string AssignedTrailerEconomicNumber,
    int SupportedZonesCount,
    decimal EngineHoursAccumulated,
    decimal AuxiliaryTankCapacityLiters,
    string OperationalStatus);

public record ReeferThermographInventorySummaryLegacyDto(
    int TotalUnits,
    int ActiveUnitsCount,
    int AssignedUnitsCount,
    decimal TotalEngineHours,
    List<ReeferThermographInventoryLegacyDto> Items);

public record UpsertReeferThermographInventoryLegacyRequest(
    int Id,
    int CompanyId,
    string EquipmentCode,
    string SerialNumber,
    string Brand,
    string Model,
    string AssignedTrailerEconomicNumber,
    int SupportedZonesCount,
    decimal EngineHoursAccumulated,
    decimal AuxiliaryTankCapacityLiters,
    string OperationalStatus,
    string User = "SYSTEM");

// =================================================================================================
// L870: brwinventariouniformespatio.aspx
// =================================================================================================

public record YardUniformInventoryLegacyDto(
    int Id,
    int CompanyId,
    string ItemCode,
    string Name,
    string Category,
    string StandardNorm,
    string YardLocation,
    decimal StockQuantity,
    decimal ReorderPoint,
    bool NeedsReorder,
    decimal UnitCost,
    decimal TotalValuation);

public record YardUniformInventorySummaryLegacyDto(
    int TotalItems,
    int LowStockCount,
    decimal TotalValuation,
    List<YardUniformInventoryLegacyDto> Items);

public record UpsertYardUniformInventoryLegacyRequest(
    int Id,
    int CompanyId,
    string ItemCode,
    string Name,
    string Category,
    string StandardNorm,
    string YardLocation,
    decimal StockQuantity,
    decimal ReorderPoint,
    decimal UnitCost,
    string User = "SYSTEM");

// =================================================================================================
// L871: BrwKardexProducto.aspx
// =================================================================================================

public record WarehouseProductKardexLegacyDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    int ProductId,
    string ProductCode,
    string ProductName,
    string MovementType,
    DateTime MovementDateUtc,
    decimal StockBefore,
    decimal QuantityDelta,
    decimal StockAfter,
    decimal UnitCost,
    string ReferenceFolio);

public record WarehouseProductKardexSummaryLegacyDto(
    int TotalMovements,
    decimal TotalEntryQty,
    decimal TotalExitQty,
    decimal TotalInventoryAdjustmentsQty,
    string ExportFileName,
    List<WarehouseProductKardexLegacyDto> Items);

public record RecordWarehouseProductKardexLegacyRequest(
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    int ProductId,
    string ProductCode,
    string ProductName,
    string MovementType,
    DateTime MovementDateUtc,
    decimal StockBefore,
    decimal QuantityDelta,
    decimal UnitCost,
    string ReferenceFolio,
    string User = "SYSTEM");
