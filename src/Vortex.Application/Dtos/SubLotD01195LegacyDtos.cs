using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1052: brwReporteCedula.aspx (stp_ConsultaReporteCedula)
// ============================================================================

public record TripCostCedulaReportItemLegacyDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int? AssignmentOrderId,
    int? FreightOrderId,
    string CustomerName,
    string Origin,
    string Destination,
    string TractorUnitCode,
    string DriverFullName,
    decimal TotalDistanceKm,
    decimal SubTotal,
    decimal CostoBase,
    decimal CostoDiesel,
    decimal CostoCasetas,
    decimal CostoStops,
    decimal CostoMantenimiento,
    decimal TotalOperatingCost,
    decimal ContributionMargin,
    decimal NetProfitMarginPercentage,
    string ClosureStatus,
    DateTime CreatedAtUtc);

public record TripCostCedulaReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalSubTotal,
    decimal TotalCostoBase,
    decimal TotalCostoDiesel,
    decimal TotalCostoCasetas,
    decimal TotalCostoStops,
    IReadOnlyList<TripCostCedulaReportItemLegacyDto> Items);

// ============================================================================
// L1053: brwReporteCFDISTimbrado.aspx (stp_ReporteCFDIS_Timbrados_Select)
// ============================================================================

public record StampedCfdiReportItemLegacyDto(
    long Id,
    long CompanyId,
    string Serie,
    string Folio,
    string TipoComprobante,
    string VersionCfdi,
    string Uuid,
    string RfcReceptor,
    string RazonSocialReceptor,
    string RfcEmisor,
    string NombreEmisor,
    DateTime FechaEmision,
    DateTime? CfdFechaTimbrado,
    string Estatus,
    DateTime? FechaEnvioCancelacion,
    decimal Subtotal,
    decimal Total,
    string Moneda);

public record StampedCfdisReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalCount,
    int StampedCount,
    int CancelledCount,
    decimal TotalSubtotal,
    decimal TotalAmount,
    IReadOnlyList<StampedCfdiReportItemLegacyDto> Items);

// ============================================================================
// L1054: brwReporteCobranzaCorteMensual.aspx
// L1055: brwReporteCobranzaCorteSemanal.aspx
// ============================================================================

public record CollectionMonthlyCutoffRowLegacyDto(
    int ClientId,
    string ClientName,
    string BankName,
    decimal Week1Amount,
    decimal Week2Amount,
    decimal Week3Amount,
    decimal Week4Amount,
    decimal Week5Amount,
    decimal CobradoMes,
    decimal DepositadoMes,
    decimal PendienteMes);

public record CollectionMonthlyCutoffReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal AccumulatedAppliedTotal,
    decimal AccumulatedDepositedTotal,
    decimal PendingBalanceTotal,
    decimal TotalWeek1,
    decimal TotalWeek2,
    decimal TotalWeek3,
    decimal TotalWeek4,
    decimal TotalWeek5,
    int ClientRowsCount,
    IReadOnlyList<CollectionMonthlyCutoffRowLegacyDto> Items);

public record CollectionWeeklyCutoffItemLegacyDto(
    int ApplicationId,
    int DepositId,
    string ApplicationFolio,
    string DepositFolio,
    int ClientId,
    string ClientName,
    string BankName,
    DateTime FechaAplicacionUtc,
    string DayBucketLabel,
    decimal MontoAplicado,
    decimal SaldoRestanteDeposito,
    string Estatus);

public record CollectionWeeklyCutoffReportResultLegacyDto(
    int CompanyId,
    DateTime WeekStartUtc,
    DateTime WeekEndUtc,
    decimal TotalCollected,
    int RowCount,
    IReadOnlyList<CollectionWeeklyCutoffItemLegacyDto> Items);

// ============================================================================
// L1056: brwReporteColocacion.aspx
// ============================================================================

public record EquipmentPlacementReportItemLegacyDto(
    int Id,
    int CompanyId,
    string PlacementFolio,
    int CustomerId,
    string CustomerName,
    int? OriginLocationId,
    string OriginLocationName,
    string DestinationLocationName,
    string UnitCode,
    string TrailerCode,
    string OperatorName,
    DateTime PlacementDateUtc,
    DateTime TargetLoadingDateUtc,
    string Status,
    decimal TariffAmount,
    string Currency,
    string Observations);

public record EquipmentPlacementSummaryItemLegacyDto(
    string CustomerName,
    string OriginLocationName,
    int TotalPlacements,
    int ProgrammedCount,
    int DispatchedCount,
    decimal TotalTariffAmount);

public record EquipmentPlacementReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalCount,
    int DispatchedCount,
    decimal TotalTariffAmount,
    IReadOnlyList<EquipmentPlacementReportItemLegacyDto> Items,
    IReadOnlyList<EquipmentPlacementSummaryItemLegacyDto> Summary);

public record DispatchEquipmentPlacementResultLegacyDto(
    int PlacementId,
    string NewStatus,
    string Message);

// ============================================================================
// L1057: brwReporteComisionistas.aspx
// ============================================================================

public record CommissionAgentOptionLegacyDto(
    int Id,
    string AgentCode,
    string AgentFullName,
    string TaxIdRfc,
    decimal BalanceOutstandingMxn);

public record CommissionAgentReportItemLegacyDto(
    int CommissionAgentId,
    string AgentCode,
    string AgentFullName,
    string TaxIdRfc,
    string BankClabe,
    string RawCurrency,
    string NormalizedCurrency,
    decimal TotalSalesAttributed,
    decimal CommissionAccrued,
    decimal CommissionPaid,
    decimal PendingAmount,
    string Status);

public record CommissionAgentReportResultLegacyDto(
    int CompanyId,
    int CommissionAgentId,
    string RequestedCurrency,
    string NormalizedCurrency,
    int RowCount,
    decimal TotalPendingAmount,
    int ExistingPayableInvoicesCount,
    IReadOnlyList<CommissionAgentReportItemLegacyDto> Items);

public record CommissionAgentPayableSelectionItemLegacyRequest(
    int CommissionAgentId,
    string Currency,
    decimal Amount);

public record GenerateCommissionPayableLegacyRequest(
    int CompanyId,
    decimal ExchangeRate,
    IReadOnlyList<CommissionAgentPayableSelectionItemLegacyRequest> Items,
    string? PerformedBy = null);

public record GenerateCommissionPayableResultLegacyDto(
    int PayableInvoiceId,
    string InvoiceFolio,
    string Currency,
    decimal TotalAmount,
    int ItemsProcessed,
    string Message);
