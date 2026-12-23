using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ── L950 brwPanelMonitoreo3.aspx ──

public sealed record MonitoringPanelV3SlotDto(
    string Title,
    string Value,
    bool Visible,
    string ThemeTone,
    string DrillDownUrl);

public sealed record MonitoringPanelV3CardRowLegacyDto(
    int Id,
    MonitoringPanelV3SlotDto Slot1,
    MonitoringPanelV3SlotDto Slot2,
    MonitoringPanelV3SlotDto Slot3,
    MonitoringPanelV3SlotDto Slot4,
    int SortOrder);

public sealed record MonitoringPanelV3SummaryRowLegacyDto(
    int Id,
    string SummaryCategory,
    int SummaryCount,
    int SortOrder);

public sealed record MonitoringPanelV3DashboardLegacyDto(
    int RefreshTimerIntervalMs,
    DateTime RefreshedAtUtc,
    List<MonitoringPanelV3CardRowLegacyDto> PanelCards,
    List<MonitoringPanelV3SummaryRowLegacyDto> SummaryRows);

public sealed record SaveMonitoringPanelV3IndicatorLegacyRequest(
    int CompanyId,
    string SectionType,
    string SlotTitle1,
    string SlotValue1,
    string SlotTitle2 = "",
    string SlotValue2 = "",
    string SlotTitle3 = "",
    string SlotValue3 = "",
    string SlotTitle4 = "",
    string SlotValue4 = "",
    string SummaryCategory = "",
    int SummaryCount = 0,
    int TimerRefreshIntervalMs = 30000,
    int SortOrder = 0,
    string? User = null);

public sealed record MonitoringPanelV3IndicatorRecordDto(
    int Id,
    int CompanyId,
    string SectionType,
    string SlotTitle1,
    string SlotValue1,
    string SummaryCategory,
    int SummaryCount,
    int TimerRefreshIntervalMs,
    int SortOrder);

// ── L951 brwParametrizacionCompatibilidad.aspx ──

public sealed record AccountingParameterConfigLegacyDto(
    int Id,
    int CompanyId,
    string GroupName,
    string ParameterKey,
    string Description,
    bool CaptureParameterValue,
    List<string> PossibleValuesOptions,
    string SelectedValue,
    bool AccountRequired,
    int? AccountId,
    string AccountCode,
    string AccountName,
    string AccountStatus);

public sealed record SaveAccountingParameterConfigLegacyRequest(
    int? Id,
    int CompanyId,
    string GroupName,
    string ParameterKey,
    string? SelectedValue = null,
    int? AccountId = null,
    string? AccountCode = null,
    string? AccountName = null,
    string? Description = null,
    bool? CaptureParameterValue = null,
    string? PossibleValuesCsv = null,
    bool? AccountRequired = null,
    string? AccountStatus = null,
    string? User = null);

// ── L952 brwParametrosControlesVolumetricos.aspx ──

public sealed record VolumetricControlSatProductLegacyDto(
    int Id,
    int CompanyId,
    int ParameterId,
    string SatProductCode,
    string ProductDescription);

public sealed record VolumetricControlConfigLegacyDto(
    int Id,
    int CompanyId,
    decimal AverageUnitFreightCostPerKm,
    string ContemplatedDestinationValue,
    List<VolumetricControlSatProductLegacyDto> Products);

public sealed record SaveVolumetricControlHeaderLegacyRequest(
    int CompanyId,
    decimal AverageUnitFreightCostPerKm,
    string ContemplatedDestinationValue,
    string? User = null);

public sealed record AddVolumetricControlSatProductLegacyRequest(
    int CompanyId,
    int ParameterId,
    string SatProductCode,
    string ProductDescription,
    string? User = null);

// ── L953 brwParcialidadCxP.aspx ──

public sealed record CxpInvoiceInstallmentLegacyDto(
    int Id,
    int CompanyId,
    int CxpInvoiceId,
    int InstallmentNumber,
    decimal DeferredAmount,
    DateTime PolicyDateUtc,
    int DebitAccountId,
    string DebitAccountCode,
    int CreditAccountId,
    string CreditAccountCode,
    bool IsAutomaticInstallments,
    int NumberOfInstallments,
    int? AccountingPolicyId,
    bool ShowGeneratePolicyButton,
    bool ShowPolicyPdfLink);

public sealed record SaveCxpInvoiceInstallmentLegacyRequest(
    int? Id,
    int CompanyId,
    int CxpInvoiceId,
    decimal DeferredAmount,
    DateTime PolicyDateUtc,
    int DebitAccountId,
    string DebitAccountCode,
    int CreditAccountId,
    string CreditAccountCode,
    bool IsAutomaticInstallments = false,
    int NumberOfInstallments = 1,
    string? User = null);

public sealed record DeleteCxpInvoiceInstallmentsLegacyRequest(
    int CompanyId,
    int CxpInvoiceId,
    List<int> InstallmentIds,
    string? User = null);

// ── L954 brwparodemotorlog.aspx ──

public sealed record RemoteEngineCutLogItemLegacyDto(
    int Id,
    int CompanyId,
    int ProtocolId,
    string Imei,
    string DeviceModel,
    string DevicePhone,
    string ActionType,
    string CommandText,
    string Voltage,
    string GpsSignal,
    int SpeedKmH,
    string Latitude,
    string Longitude,
    DateTime PositionTimestampUtc,
    string AuthorizedBy,
    string DispatchStatus,
    string Notes,
    DateTime CreatedAtUtc);

public sealed record RemoteEngineCutLogSummaryLegacyDto(
    int TotalLogs,
    int ActivateCommandsCount,
    int RestoreCommandsCount,
    int MaxSpeedRecordedKmH,
    List<RemoteEngineCutLogItemLegacyDto> Items);

// ── L955 brwPartidasOrdenesdeCompra.aspx ──

public sealed record PurchaseOrderLineReportRowLegacyDto(
    int Id,
    int CompanyId,
    int OrderNumber,
    DateTime OrderDateUtc,
    string SupplierName,
    string ProductName,
    string ProductCode,
    string UnitOfMeasure,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineAmount,
    string OrderInvoiceFolio,
    string EntryInvoiceFolio);

public sealed record PurchaseOrderLineReportSummaryLegacyDto(
    DateTime DefaultStartDateUtc,
    DateTime DefaultEndDateUtc,
    int RowCount,
    decimal TotalQuantity,
    decimal SumUnitPrices,
    decimal TotalAmount,
    List<PurchaseOrderLineReportRowLegacyDto> Items);

public sealed record SavePurchaseOrderLineReportLegacyRequest(
    int CompanyId,
    int OrderNumber,
    DateTime OrderDateUtc,
    string SupplierName,
    string ProductName,
    string ProductCode,
    string UnitOfMeasure,
    decimal Quantity,
    decimal UnitPrice,
    decimal? LineAmount = null,
    string? OrderInvoiceFolio = null,
    string? EntryInvoiceFolio = null,
    string? User = null);
