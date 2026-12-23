using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. brwalertas (Bitácora de Alertas de Seguridad y Geocercas)
// =========================================================================

public record GeofenceAlertRowDto(
    int Id,
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    string AlertType,
    string Severity,
    string? GeofenceName,
    DateTime TimestampUtc,
    decimal SpeedKmH,
    string Message,
    bool IsAcknowledged,
    string? AcknowledgedBy,
    DateTime? AcknowledgedAtUtc);

public record AcknowledgeGeofenceAlertRequest(
    int CompanyId,
    string? User);

// =========================================================================
// 2. brwalertasmantenimientodollys (Monitor Preventivo Dollys)
// =========================================================================

public record DollyMaintenanceAlertRowDto(
    int Id,
    int CompanyId,
    int DollyId,
    string DollyNumber,
    string DollyType,
    decimal FifthWheelSlackMm,
    string DrawbarEyeCondition,
    string SafetyChainsStatus,
    decimal AirBrakeResponseMs,
    string OperationalStatus,
    bool IsResolved,
    string? ResolvedBy,
    DateTime? ResolvedAtUtc);

public record ResolveDollyMaintenanceAlertRequest(
    int CompanyId,
    string? Notes,
    string? User);

// =========================================================================
// 3. brwAlmacenLlantas (Almacén de Llantas con 11 Filtros)
// =========================================================================

public record TireWarehouseOptionDto(
    int Id,
    string Name);

public record TireWarehouseStockFilterRequest(
    int CompanyId,
    int? WarehouseId,
    string? SubWarehouse,
    int? TireRecordId,
    string? Code,
    string? Dot,
    string? Name,
    string? Brand,
    string? Supplier,
    string? UnitEconomicNumber,
    DateTime? StartDate,
    DateTime? EndDate);

public record TireWarehouseStockRowDto(
    int Id,
    int CompanyId,
    int WarehouseId,
    string WarehouseName,
    string SubWarehouseName,
    string TireCode,
    string DotSerialNumber,
    string TireName,
    string Brand,
    string SupplierName,
    string? UnitEconomicNumber,
    DateTime EntryDateUtc,
    decimal TreadDepthMm,
    decimal UnitCost,
    string Status);

// =========================================================================
// 4. brwAltaTarjetas (Alta/Relación Tarjetas por Trabajador)
// =========================================================================

public record WorkerCardAssignmentRowDto(
    int Id,
    int CompanyId,
    int CardId,
    string CardNumberMasked,
    string CardLabel,
    int WorkerId,
    string WorkerName,
    string AssignedBy,
    DateTime AssignedAtUtc);

public record AssignWorkerCardRequest(
    int CompanyId,
    int CardId,
    string? CardNumberMasked,
    string? CardLabel,
    int WorkerId,
    string? WorkerName,
    string? User);

public record RemoveWorkerCardRequest(
    int CompanyId,
    int CardId,
    int WorkerId,
    string? User);

// =========================================================================
// 5. brwAnadirQuitarPedidoToFactura (Relación Facturas y Pedidos)
// =========================================================================

public record AvailableOrderForInvoiceFilterRequest(
    int CompanyId,
    int InvoiceId,
    int? OrderId,
    DateTime? StartDate,
    DateTime? EndDate,
    string? CustomerName,
    string? BookingReference,
    string? AgreementName,
    bool? IsFullTrip,
    string? OperatorName,
    string? PurchaseOrder,
    string? Status);

public record InvoiceAvailableOrderRowDto(
    int OrderId,
    string Folio,
    string BookingReference,
    string CustomerName,
    string CommercialAgreementName,
    string CustomerPurchaseOrder,
    bool IsFullTrip,
    string AssignedTractorCode,
    string AssignedDriverFullName,
    decimal FreightRateAmount,
    decimal TotalAmount,
    string Status,
    DateTime OrderDateUtc);

public record AttachedInvoiceOrderRowDto(
    int LinkId,
    int InvoiceId,
    int OrderId,
    string OrderFolio,
    string CustomerName,
    string RelationType,
    decimal TotalAmount,
    string SourceComponent,
    DateTime AttachedAtUtc);

public record AttachOrderToInvoiceRequest(
    int CompanyId,
    int InvoiceId,
    int OrderId,
    string? SourceComponent,
    bool IsReshipment,
    string? Notes,
    string? User);

public record DetachOrderFromInvoiceRequest(
    int CompanyId,
    int InvoiceId,
    int OrderId,
    string? SourceComponent,
    string? User);

// =========================================================================
// 6. brwantiguedadsaldos (Antigüedad de Saldos y Análisis de Mora CxC)
// =========================================================================

public record ReceivableAgingCustomerRowDto(
    int ClientId,
    string ClientCode,
    string ClientName,
    string ClientRfc,
    decimal TotalBalance,
    decimal CurrentAmount,
    decimal Amount1To30,
    decimal Amount31To60,
    decimal Amount61To90,
    decimal AmountOver90,
    string RiskLevel,
    int OverdueInvoicesCount);

public record ReceivableAgingSummaryResponseDto(
    DateTime AsOfDateUtc,
    int TotalCustomers,
    decimal GrandTotalBalance,
    decimal TotalCurrent,
    decimal Total1To30,
    decimal Total31To60,
    decimal Total61To90,
    decimal TotalOver90,
    IReadOnlyList<ReceivableAgingCustomerRowDto> Rows);

public record ReceivableAgingExportDto(
    string FileName,
    DateTime AsOfDateUtc,
    int TotalCustomers,
    decimal GrandTotalBalance,
    IReadOnlyList<ReceivableAgingCustomerRowDto> Rows);
