using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AutomaticReportCatalogItemDto(string Value, string Label);

public record AutomaticReportV2CatalogsDto(
    IReadOnlyList<AutomaticReportCatalogItemDto> Statuses,
    IReadOnlyList<AutomaticReportCatalogItemDto> ReportTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> GenericReports,
    IReadOnlyList<string> ReservedWords);

public record AutomaticReportRelationDto(
    int Id,
    string TableType,
    int ReferenceId,
    string ReferenceName,
    string EmailAddress);

public record AutomaticReportScheduleSlotDto(
    int Id,
    string DayOfWeekName,
    int ExecutionHour,
    int ExecutionMinute);

public record AutomaticReportColumnSettingDto(
    int Id,
    string ReportType,
    string ColumnName,
    string ColumnAlias,
    int DisplayOrder,
    bool ShowColumn);

public record AutomaticReportGenericParamValueDto(
    string ParameterName,
    string ParameterType,
    string ParameterValue);

public record AutomaticReportScheduleLegacyDto(
    int Id,
    int CompanyId,
    string VersionTag,
    string ReportName,
    string ReportViewType,
    string SubReportType,
    string Frequency,
    string Status,
    string SenderEmail,
    string MailServerHost,
    int MailServerPort,
    string MailUsername,
    bool InternetAccessEnabled,
    string PortalUsername,
    bool NotifyByWhatsApp,
    int? IntervalDays,
    bool ReportByStatus,
    bool IncludeUnassigned,
    string DayMaskFlags,
    DateTime? NextExecutionUtc,
    int? GenericReportDefinitionId,
    string Message,
    IReadOnlyList<AutomaticReportRelationDto> Relations,
    IReadOnlyList<AutomaticReportScheduleSlotDto> TimeSlots,
    IReadOnlyList<AutomaticReportColumnSettingDto> Columns,
    IReadOnlyList<AutomaticReportGenericParamValueDto> GenericParameters);

public record SaveAutomaticReportV1Request(
    int? Id,
    string ReportName,
    string SenderEmail,
    string? ToRecipients,
    string? CcRecipients,
    string? BccRecipients,
    DateTime? NextExecutionUtc,
    string? Status,
    bool InternetAccessEnabled,
    string? PortalUsername,
    string? PortalPassword,
    int? IntervalDays,
    bool ReportByStatus,
    bool IncludeUnassigned,
    string? DayMaskFlags);

public record AddAutomaticReportRelationRequest(
    int ScheduleId,
    string TableType,
    int ReferenceId,
    string ReferenceName,
    string? EmailAddress);

public record AddAutomaticReportSlotRequest(
    int ScheduleId,
    string DayOfWeekName,
    int ExecutionHour,
    int ExecutionMinute);

public record SaveAutomaticReportV2Request(
    int? Id,
    string ReportName,
    string ReportViewType,
    string SubReportType,
    string? Status,
    string? Frequency,
    string? SenderEmail,
    string? MailServerHost,
    int? MailServerPort,
    string? MailUsername,
    string? MailPassword,
    bool InternetAccessEnabled,
    string? PortalUsername,
    string? PortalPassword,
    bool NotifyByWhatsApp,
    string? DayMaskFlags,
    int? GenericReportDefinitionId);

public record MoveReportColumnOrderRequest(int ColumnSettingId, bool MoveUp);
public record UpdateReportColumnShowRequest(int ColumnSettingId, bool ShowColumn);
public record UpdateReportColumnAliasRequest(int ColumnSettingId, string Alias);
public record LinkGenericReportRequest(int ScheduleId, int? GenericReportDefinitionId);

public record SaveGenericReportParamValueRequest(
    int ScheduleId,
    string ParameterName,
    string ParameterType,
    string ParameterValue);

public record MaterialRequisitionWarehouseProductDto(
    int SupplyItemId,
    string ItemCode,
    string Description,
    long WarehouseId,
    string WarehouseName,
    string UnitOfMeasure,
    decimal CurrentStock,
    decimal UnitPrice);

public record SupplyRequisitionItemLegacyDto(
    int Id,
    int SupplyItemId,
    string ItemCode,
    string Description,
    decimal QuantityRequested,
    decimal QuantityDispensed,
    decimal EstimatedUnitPrice,
    long WarehouseId,
    string WarehouseName,
    string UnitOfMeasure,
    bool RequiresSupplierQuote,
    string Observations,
    string Status);

public record SupplyRequisitionAttachmentLegacyDto(
    int Id,
    string FileName,
    string FileExtension,
    string ContentType,
    long FileSizeBytes,
    string ContentSha256);

public record SupplyRequisitionLegacyDetailDto(
    int Id,
    int CompanyId,
    string Folio,
    int BaseId,
    string BaseName,
    string DestinationType,
    int? DestinationId,
    string DestinationName,
    int RequestedByWorkerId,
    string RequestedByWorkerName,
    bool WithOperatorCharge,
    long? OriginWarehouseId,
    bool LinkedToQuote,
    DateTime RequestDate,
    DateTime RequiredDate,
    string Observations,
    string Status,
    string Message,
    IReadOnlyList<SupplyRequisitionItemLegacyDto> Items,
    IReadOnlyList<SupplyRequisitionAttachmentLegacyDto> Attachments);

public record SaveMaterialRequisitionHeaderRequest(
    int? Id,
    int BaseId,
    string DestinationType,
    int? DestinationId,
    string? DestinationName,
    int? RequestedByWorkerId,
    string? RequestedByWorkerName,
    bool WithOperatorCharge,
    long? OriginWarehouseId,
    DateTime? RequiredDate,
    string? Observations);

public record SaveMaterialRequisitionItemRequest(
    int RequisitionId,
    int? ItemId,
    int? SupplyItemId,
    string Description,
    decimal Quantity,
    long WarehouseId,
    string? WarehouseName,
    string? UnitOfMeasure,
    decimal EstimatedUnitPrice,
    bool RequiresSupplierQuote,
    string? Observations);

public record UploadMaterialRequisitionAttachmentRequest(
    int RequisitionId,
    string FileName,
    string ContentBase64);

public record PersonnelRequisitionLegacyCatalogsDto(
    IReadOnlyList<AutomaticReportCatalogItemDto> Departments,
    IReadOnlyList<AutomaticReportCatalogItemDto> DirectBosses,
    IReadOnlyList<AutomaticReportCatalogItemDto> JobPositions,
    IReadOnlyList<AutomaticReportCatalogItemDto> JobPositionTypes,
    IReadOnlyList<AutomaticReportCatalogItemDto> Bases);

public record PersonnelRequisitionLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    int DepartmentId,
    int JobPositionId,
    int JobPositionTypeId,
    int DirectBossEmployeeId,
    string DirectBossName,
    int BaseId,
    int DurationMonths,
    string RequisitionReason,
    string CandidateReason,
    string Observations,
    string RequestedByName,
    string? HrApproverName,
    string? DirectorApproverName,
    decimal MinSalaryMxn,
    decimal MaxSalaryMxn,
    bool IsNewlyCreated,
    bool IsPermanent,
    bool IsReplacement,
    bool IsHonorarium,
    bool IsTemporary,
    bool IsFixedTerm,
    bool InternalCandidatePreferred,
    bool IsCandidateHired,
    bool IsRequisitionCancelled,
    string Status,
    string Message);

public record SavePersonnelRequisitionLegacyRequest(
    int? Id,
    int DepartmentId,
    int JobPositionId,
    int JobPositionTypeId,
    int DirectBossEmployeeId,
    string? DirectBossName,
    int BaseId,
    int PositionsRequestedCount,
    int DurationMonths,
    string? RequisitionReason,
    string? CandidateReason,
    string? Observations,
    string? RequestedByName,
    string? HrApproverName,
    string? DirectorApproverName,
    decimal MinSalaryMxn,
    decimal MaxSalaryMxn,
    bool IsNewlyCreated,
    bool IsPermanent,
    bool IsReplacement,
    bool IsHonorarium,
    bool IsTemporary,
    bool IsFixedTerm,
    bool InternalCandidatePreferred,
    bool IsCandidateHired,
    bool IsRequisitionCancelled);
