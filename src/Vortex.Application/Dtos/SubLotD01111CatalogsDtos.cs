using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record UnitAccessoryItemLineDto(
    int Id,
    int HeaderId,
    int UnitId,
    int ArticleId,
    string ArticleCode,
    string ArticleName,
    int? WarehouseId,
    bool IsEco,
    bool IsFlatbed1,
    bool IsFlatbed2,
    bool IsExtraEquipment,
    int QtyEco,
    int QtyFlatbed1,
    int QtyFlatbed2,
    int QtyExtraEquipment,
    int OriginalRequestedEco,
    int OriginalRequestedFlatbed1,
    int OriginalRequestedFlatbed2,
    int OriginalRequestedExtra,
    int OriginalRequestedTotal,
    int TotalProcessQty,
    string ProcessStatus,
    string ProcessToken);

public record UnitAccessoryHistoryLogDto(
    int Id,
    int HeaderId,
    int ItemId,
    int ArticleId,
    string ProcessStage,
    string ProcessToken,
    int QtyEco,
    int QtyFlatbed1,
    int QtyFlatbed2,
    int QtyExtraEquipment,
    int TotalProcessQty,
    DateTime SnapshotAtUtc,
    string RecordedBy);

public record UnitAccessoryAssignmentHeaderDto(
    int Id,
    int CompanyId,
    int? BitacoraId,
    bool IsBitacoraMode,
    int UnitId,
    string UnitEconomicNumber,
    int? DollyId,
    int? ResponsibleId,
    int? OperatorId,
    int? DistributorDestinationId,
    DateTime SurveyDateUtc,
    string LoanExitType,
    int? Flatbed1Id,
    int? Flatbed2Id,
    string Status,
    bool CanEditOrDelete,
    bool CanRegisterReview,
    bool CanRegisterReturn,
    bool CanPrintReceipt,
    IReadOnlyList<UnitAccessoryItemLineDto> Items);

public record SaveUnitAccessoryItemInput(
    int Id,
    int ArticleId,
    string ArticleCode,
    string ArticleName,
    int? WarehouseId,
    int QtyEco,
    int QtyFlatbed1,
    int QtyFlatbed2,
    int QtyExtraEquipment);

public record SaveUnitAccessoryAssignmentRequest(
    int Id,
    int CompanyId,
    int? BitacoraId,
    int UnitId,
    int? DollyId,
    int? ResponsibleId,
    int? OperatorId,
    int? DistributorDestinationId,
    DateTime SurveyDateUtc,
    string LoanExitType,
    int? Flatbed1Id,
    int? Flatbed2Id,
    IReadOnlyList<SaveUnitAccessoryItemInput>? Items = null,
    string? User = null);

public record ProcessUnitAccessoryStageRequest(
    int HeaderId,
    int CompanyId,
    string ProcessType,
    IReadOnlyList<SaveUnitAccessoryItemInput> Items,
    bool AdvanceToReturnStage = false,
    string? User = null);

public record LegacyMeasurementUnitDto(
    int Id,
    int? CompanyId,
    bool IsGlobalCatalog,
    bool IsReadOnly,
    string Code,
    string Description,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveLegacyMeasurementUnitRequest(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    bool CreateAsGlobalCatalog = false,
    string? User = null);

public record ForeignUnitLegacyDto(
    int Id,
    int CompanyId,
    int? UnitId,
    string EconomicNumber,
    int? BrandId,
    string BrandName,
    string ModelName,
    string ModelYear,
    string Vin,
    string FrontPlate,
    string AssetType,
    string VehicleType,
    string UnitSubType,
    string TrailerSize,
    decimal HourMeter,
    string OriginState,
    int? AmericanCarrierLineId,
    string AmericanCarrierLineName,
    string SctConfiguration,
    string UsDotNumber,
    string McNumber,
    string Status,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record SaveForeignUnitLegacyRequest(
    int Id,
    int CompanyId,
    int? UnitId,
    string EconomicNumber,
    int? BrandId,
    string? BrandName,
    string? ModelName,
    string? ModelYear,
    string? Vin,
    string? FrontPlate,
    string? VehicleType,
    string? UnitSubType,
    string? TrailerSize,
    decimal HourMeter = 0m,
    string? OriginState = null,
    int? AmericanCarrierLineId = null,
    string? AmericanCarrierLineName = null,
    string SctConfiguration = "",
    string? UsDotNumber = null,
    string? McNumber = null,
    string? User = null);

public record UnitExternalGpsLinkDto(
    int UnitId,
    int CompanyId,
    string EconomicNumber,
    string Vin,
    string ExternalCopilotGpsId,
    string? UpdatedBy,
    DateTime? UpdatedAtUtc);

public record SaveUnitExternalGpsLinkRequest(
    int CompanyId,
    int UnitId,
    string ExternalCopilotGpsId,
    string? User = null);

public record ExternalGpsSatelliteOptionDto(
    int Id,
    string Alias,
    string Name,
    string Provider,
    int? UnitId,
    string EconomicNumber,
    DateTime? LastPingUtc);
