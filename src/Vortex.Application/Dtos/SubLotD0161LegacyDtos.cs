using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. abcInsumosTarea.aspx
public sealed record MaintenanceTaskActionSupplyItemDto(
    int Id,
    int TaskId,
    int ActionTaskId,
    string TaskGroupName,
    int PartId,
    string PartItemCode,
    string PartDescription,
    int WarehouseId,
    int MeasurementUnitId,
    string UnitOfMeasure,
    decimal Quantity,
    bool IsMandatoryReplacement,
    bool IsActive);

public sealed record MaintenanceTaskActionSupplyHeaderDto(
    int TaskId,
    int ActionTaskId,
    string TaskCode,
    string TaskGroupName,
    string Description,
    IReadOnlyList<MaintenanceTaskActionSupplyItemDto> Supplies);

public sealed record SaveMaintenanceTaskActionSupplyLegacyRequest(
    int? Id,
    int? CompanyId,
    int TaskId,
    int ActionTaskId,
    string? TaskGroupName,
    int PartId,
    string? PartItemCode,
    string? PartDescription,
    int? WarehouseId,
    int MeasurementUnitId,
    string? UnitOfMeasure,
    decimal Quantity,
    bool IsMandatoryReplacement,
    string? User);

public sealed record SaveMaintenanceTaskActionSupplyLegacyResultDto(
    int Id,
    string Message,
    MaintenanceTaskActionSupplyItemDto Detail);

// 2. abcInventarioContenedores.aspx
public sealed record ContainerLegacyCatalogItemDto(
    int Id,
    string CatalogType,
    string Code,
    string Name,
    int DisplayOrder);

public sealed record ContainerLegacyCatalogsDto(
    IReadOnlyList<ContainerLegacyCatalogItemDto> Sizes,
    IReadOnlyList<ContainerLegacyCatalogItemDto> TripTypes,
    IReadOnlyList<ContainerLegacyCatalogItemDto> SubStatuses);

public sealed record ContainerInventoryLegacyDetailDto(
    int Id,
    int CompanyId,
    string ContainerNumber,
    string ContainerType,
    string ShippingLineOwner,
    DateTime EntryDateUtc,
    string EntryCondition,
    bool HasStructuralDamage,
    string DamageDescription,
    string YardBayLocation,
    string Status,
    string InspectedBy,
    int? UnitReceiveId,
    string UnitReceiveNumber,
    int? DeliveryUnitId,
    string DeliveryUnitNumber,
    int? ClientId,
    string ClientName,
    int? SubClientId,
    string SubClientName,
    string CpFolio,
    string TripType,
    string BookingReference,
    string SealCode,
    string OriginLocality,
    string SubStatus,
    bool IsDelivery,
    string ContainerSize,
    string MeasureType,
    string Observations,
    DateTime? ArrivalDateUtc,
    DateTime? ManeuverRequestDateUtc,
    DateTime? ManeuverPerceptionDateUtc,
    DateTime? AppointmentTimeUtc,
    DateTime? DischargeDateUtc);

public sealed record SearchContainerInventoryLegacyRequest(
    string? ContainerNumber,
    int? UnitReceiveId,
    int? DeliveryUnitId,
    int? ClientId,
    int? SubClientId,
    string? Observations,
    string? CpFolio,
    string? TripType,
    string? BookingReference,
    string? SealCode,
    string? OriginLocality,
    string? Status,
    string? SubStatus,
    string? YardBayLocation,
    bool? IsDelivery,
    string? ContainerSize,
    string? MeasureType,
    DateTime? ArrivalFromUtc,
    DateTime? ArrivalToUtc,
    DateTime? DischargeFromUtc,
    DateTime? DischargeToUtc);

public sealed record SaveContainerInventoryLegacyRequest(
    int? Id,
    int? CompanyId,
    string ContainerNumber,
    string? ContainerType,
    string? ShippingLineOwner,
    DateTime? EntryDateUtc,
    string? EntryCondition,
    bool HasStructuralDamage,
    string? DamageDescription,
    string? YardBayLocation,
    string? Status,
    string? InspectedBy,
    int? UnitReceiveId,
    string? UnitReceiveNumber,
    int? DeliveryUnitId,
    string? DeliveryUnitNumber,
    int? ClientId,
    string? ClientName,
    int? SubClientId,
    string? SubClientName,
    string? CpFolio,
    string? TripType,
    string? BookingReference,
    string? SealCode,
    string? OriginLocality,
    string? SubStatus,
    bool IsDelivery,
    string? ContainerSize,
    string? MeasureType,
    string? Observations,
    DateTime? ArrivalDateUtc,
    DateTime? ManeuverRequestDateUtc,
    DateTime? ManeuverPerceptionDateUtc,
    DateTime? AppointmentTimeUtc,
    DateTime? DischargeDateUtc,
    string? User);

public sealed record SaveContainerInventoryLegacyResultDto(
    int Id,
    string Message,
    ContainerInventoryLegacyDetailDto Detail);

public sealed record UpdateContainerEntryDateLegacyRequest(
    DateTime EntryDateUtc,
    string? User);

public sealed record ContainerInventoryAttachmentDto(
    int Id,
    int YardContainerInventoryId,
    string FileName,
    string FileUrl,
    string ContentType,
    long SizeBytes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public sealed record AddContainerAttachmentLegacyRequest(
    string FileName,
    string FileUrl,
    string? ContentType,
    long SizeBytes,
    string? User);

// 3. abcItemsChkListDocumentacionReqPersonal.aspx
public sealed record RequisitionChecklistCatalogOptionDto(
    int Id,
    string Code,
    string Name);

public sealed record RequisitionChecklistItemCatalogsDto(
    IReadOnlyList<RequisitionChecklistCatalogOptionDto> Sections,
    IReadOnlyList<RequisitionChecklistCatalogOptionDto> WorkerApplicabilities);

public sealed record RequisitionChecklistItemLegacyDto(
    int Id,
    int CompanyId,
    int SectionId,
    string SectionName,
    int ApplicabilityTypeId,
    string ApplicabilityName,
    string ItemCode,
    string ConceptDescription,
    string DocumentType,
    int Order,
    bool IsMandatory,
    bool RequiresFileAttachment,
    bool ExpiryValidationRequired,
    string Status);

public sealed record SaveRequisitionChecklistItemLegacyRequest(
    int? Id,
    int? CompanyId,
    int SectionId,
    int ApplicabilityTypeId,
    string? ItemCode,
    string ConceptDescription,
    string? DocumentType,
    int Order,
    bool IsMandatory,
    bool RequiresFileAttachment,
    bool ExpiryValidationRequired,
    string? User);

public sealed record SaveRequisitionChecklistItemLegacyResultDto(
    int Id,
    string Message,
    RequisitionChecklistItemLegacyDto Item);

// 4. abcKilometrosSemanales.aspx
public sealed record WeeklyCalendarWeekOptionDto(
    int Id,
    int CalendarYear,
    int WeekNumber,
    string Label,
    DateTime StartDateUtc,
    DateTime EndDateUtc);

public sealed record WeeklyKilometerLegacyDto(
    int Id,
    int CompanyId,
    int WeekCatalogId,
    int CalendarYear,
    int CalendarWeekNumber,
    string WeekLabel,
    DateTime WeekStartDateUtc,
    DateTime WeekEndDateUtc,
    string TractorEconomicNumber,
    decimal TotalTraveledKm,
    string RouteCorridor,
    string Status);

public sealed record SaveWeeklyKilometerLegacyRequest(
    int? Id,
    int? CompanyId,
    int WeekCatalogId,
    decimal? TotalTraveledKm,
    string? TractorEconomicNumber,
    string? RouteCorridor,
    string? User);

public sealed record SaveWeeklyKilometerLegacyResultDto(
    int Id,
    string Message,
    WeeklyKilometerLegacyDto Item);

// 5. abcKitProductos.aspx
public sealed record ProductKitItemLegacyDto(
    int Id,
    int KitId,
    int ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal UnitCost,
    bool IsRequired,
    string Status);

public sealed record ProductKitLegacyDto(
    int Id,
    int CompanyId,
    string KitCode,
    string Name,
    string Description,
    decimal EstimatedTotalCost,
    string Status,
    IReadOnlyList<ProductKitItemLegacyDto> Items);

public sealed record SaveProductKitHeaderLegacyRequest(
    int? Id,
    int? CompanyId,
    string? KitCode,
    string Name,
    string? Description,
    string? User);

public sealed record SaveProductKitHeaderLegacyResultDto(
    int Id,
    string Message,
    ProductKitLegacyDto Kit);

public sealed record SaveProductKitItemLegacyRequest(
    int? Id,
    int? CompanyId,
    int KitId,
    int ProductId,
    string? ProductCode,
    string? ProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string? MeasurementUnitCode,
    decimal UnitCost,
    bool IsRequired,
    string? User);
