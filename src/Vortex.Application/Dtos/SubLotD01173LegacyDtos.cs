using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.173 DTOs & Requests (PARITY_MATRIX L920-L925)
// =================================================================================================

public record WorkshopMasterBitacoraReportLegacyDto(
    int Id,
    int CompanyId,
    string WorkOrderFolio,
    string WorkshopName,
    string UnitEconomicNumber,
    string TaskName,
    string MaintenanceType,
    string TimeBucket,
    decimal QuantityCount,
    decimal TotalCostAmount,
    DateTime ExecutionDateUtc);

public record WorkshopMasterBitacoraSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    string ReportMode,
    string GroupByField,
    decimal GrandTotalQuantity,
    decimal GrandTotalCostAmount,
    IReadOnlyList<WorkshopMasterBitacoraReportLegacyDto> Items);

public record SaveWorkshopMasterBitacoraRecordLegacyRequest(
    int CompanyId,
    string WorkOrderFolio,
    string WorkshopName,
    string UnitEconomicNumber,
    string TaskName,
    string MaintenanceType,
    string TimeBucket,
    decimal QuantityCount,
    decimal TotalCostAmount,
    DateTime? ExecutionDateUtc,
    string? User);

public record OpenMaintenanceOrderMonitorLegacyDto(
    int Id,
    int CompanyId,
    int WorkOrderId,
    string UnitEconomicNumber,
    string WorkshopName,
    string FailureSummary,
    DateTime OpenedAtUtc,
    int OpenDaysCount,
    string RowBackColorName,
    string RowForeColorName,
    int FontSizePoints);

public record SaveOpenMaintenanceOrderMonitorLegacyRequest(
    int CompanyId,
    int WorkOrderId,
    string UnitEconomicNumber,
    string WorkshopName,
    string FailureSummary,
    DateTime? OpenedAtUtc,
    int OpenDaysCount,
    string RowBackColorName,
    string RowForeColorName,
    int FontSizePoints,
    string? User);

public record VinTripConsolidationMonitorLegacyDto(
    int Id,
    int CompanyId,
    int VinId,
    int VinSeriesNumber,
    string BitacoraFolio,
    string AssignmentFolio,
    string CustomerName,
    string OriginName,
    string DestinationName,
    decimal FreightAmount,
    string ConsolidationStatus,
    DateTime DispatchedAtUtc);

public record SaveVinTripConsolidationMonitorLegacyRequest(
    int CompanyId,
    int VinId,
    int VinSeriesNumber,
    string BitacoraFolio,
    string AssignmentFolio,
    string CustomerName,
    string OriginName,
    string DestinationName,
    decimal FreightAmount,
    string ConsolidationStatus,
    DateTime? DispatchedAtUtc,
    string? User);

public record ClientVendorNettingLineLegacyDto(
    int Id,
    string DocumentSide,
    int SourceDocumentId,
    string DocumentFolio,
    int PartyId,
    decimal RemainingBalanceBefore,
    decimal AppliedAmount);

public record ClientVendorNettingHeaderLegacyDto(
    int Id,
    int CompanyId,
    string NettingToken,
    int ClientId,
    string ClientName,
    string SatPaymentForm,
    decimal ExchangeRate,
    DateTime NettingDateUtc,
    string Status,
    decimal TotalCustomerApplied,
    decimal TotalVendorApplied,
    string CfdiUuid,
    int PolicyId,
    string CancellationMotivo,
    bool CanModifyOrApply,
    bool CanUnapply,
    bool CanStamp,
    IReadOnlyList<ClientVendorNettingLineLegacyDto> Lines);

public record CreateClientVendorNettingHeaderLegacyRequest(
    int CompanyId,
    int ClientId,
    string ClientName,
    decimal ExchangeRate,
    DateTime? NettingDateUtc,
    string? User);

public record AddClientVendorNettingLineLegacyRequest(
    int CompanyId,
    int NettingHeaderId,
    string DocumentSide,
    int SourceDocumentId,
    string DocumentFolio,
    int PartyId,
    decimal RemainingBalanceBefore,
    decimal AppliedAmount,
    string? User);

public record PayrollSalarySimulationLegacyDto(
    int Id,
    int CompanyId,
    string WorkerName,
    string PeriodType,
    int PeriodDays,
    decimal UmaValue,
    decimal AguinaldoDays,
    decimal VacationDays,
    decimal VacationBonusPercent,
    decimal DailySalary,
    decimal IntegrationFactor,
    decimal IntegratedDailySalary,
    decimal GrossPeriodIncome,
    decimal WithheldIsrAmount,
    decimal ImssWorkerQuota,
    decimal NetPeriodIncome);

public record CalculatePayrollSalarySimulationLegacyRequest(
    int CompanyId,
    string WorkerName,
    string PeriodType,
    int PeriodDays,
    decimal UmaValue,
    decimal AguinaldoDays,
    decimal VacationDays,
    decimal VacationBonusPercent,
    decimal? GrossPeriodIncome,
    decimal? TargetNetPeriodIncome,
    decimal WithheldIsrRatePercent,
    string? User);

public record PayrollReceiptCostCenterLegacyDto(
    int Id,
    int CompanyId,
    int ReceiptId,
    string PayrollNumber,
    int PayrollCatalogId,
    int PeriodId,
    string OperatorName,
    decimal ReceiptNetAmount,
    int CostCenterId,
    string CostCenterCode,
    string CostCenterName);

public record SavePayrollReceiptCostCenterLegacyRequest(
    int CompanyId,
    int ReceiptId,
    string PayrollNumber,
    int PayrollCatalogId,
    int PeriodId,
    string OperatorName,
    decimal ReceiptNetAmount,
    int CostCenterId,
    string CostCenterCode,
    string CostCenterName,
    string? User);

public record BatchAssignReceiptCostCenterLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> RecordIds,
    int CostCenterId,
    string CostCenterCode,
    string CostCenterName,
    string? User);
