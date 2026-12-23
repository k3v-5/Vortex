using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1058: brwReporteComprasMaster.aspx
// L1059: brwReporteComprasProveedor.aspx
// ============================================================================

public record PurchaseMasterReportRowLegacyDto(
    string GroupKey,
    string TimeBucket,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    int OrderCount,
    int LineItemsCount);

public record PurchaseMasterReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string TimeInterval,
    string GroupBy,
    int TotalGroups,
    decimal GrandSubtotal,
    decimal GrandTax,
    decimal GrandTotal,
    IReadOnlyList<PurchaseMasterReportRowLegacyDto> Rows);

public record SupplierPurchaseReportItemLegacyDto(
    int Id,
    string Folio,
    DateTime OrderDateUtc,
    int SupplierId,
    string SupplierName,
    string RequesterName,
    string WarehouseName,
    string Currency,
    decimal Subtotal,
    decimal Tax,
    decimal Total,
    string Status,
    int ItemsCount);

public record SupplierPurchaseReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int? SupplierId,
    int OrderCount,
    decimal SumaTotal,
    decimal GrandTotal,
    IReadOnlyList<SupplierPurchaseReportItemLegacyDto> Items);

// ============================================================================
// L1060-L1063: Confronta IMSS / SUA / Infonavit / Empleados / Movimientos
// ============================================================================

public record InfonavitConfrontaGridRowLegacyDto(
    int Id,
    string SourceType,
    int FiscalYear,
    int MonthNumber,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string Nss,
    string InfonavitCreditNumber,
    decimal InternalPayrollAmount,
    decimal InfonavitEbaAmount,
    decimal NetDifferenceAmount,
    string DifferenceType,
    bool IsResolved,
    string Notes);

public record InfonavitConfrontaReportResultLegacyDto(
    int CompanyId,
    int ImssRowsCount,
    int ExcelRowsCount,
    decimal TotalDifferenceAmount,
    IReadOnlyList<InfonavitConfrontaGridRowLegacyDto> ImssGrid,
    IReadOnlyList<InfonavitConfrontaGridRowLegacyDto> ExcelRows);

public record EmployeeConfrontaRowLegacyDto(
    int RecordId,
    string SourceGrid,
    string DiscrepancyFolio,
    string EmployeeNumber,
    string EmployeeFullName,
    string Nss,
    string Curp,
    string DiscrepancyType,
    decimal ErpValue,
    decimal ExternalValue,
    decimal VarianceAmount,
    string Severity,
    string Status);

public record EmployeeConfrontaReportResultLegacyDto(
    int CompanyId,
    int ImssCount,
    int SuaCount,
    int ExcelCount,
    decimal TotalImssVariance,
    decimal TotalSuaVariance,
    IReadOnlyList<EmployeeConfrontaRowLegacyDto> ImssRows,
    IReadOnlyList<EmployeeConfrontaRowLegacyDto> SuaRows,
    IReadOnlyList<EmployeeConfrontaRowLegacyDto> ExcelRows);

public record MovementConfrontaRowLegacyDto(
    int MovementId,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string Nss,
    string MovementType,
    DateTime MovementDateUtc,
    decimal DailyIntegratedSalary,
    string EmployerRegistration,
    string? IdseBatchFolio,
    string MovementStatus,
    string ConfrontaSource,
    decimal VarianceAmount,
    string Notes);

public record MovementConfrontaReportResultLegacyDto(
    int CompanyId,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    int ImssMovementsCount,
    int SuaMovementsCount,
    int ExcelRowsCount,
    IReadOnlyList<MovementConfrontaRowLegacyDto> ImssRows,
    IReadOnlyList<MovementConfrontaRowLegacyDto> SuaRows,
    IReadOnlyList<MovementConfrontaRowLegacyDto> ExcelRows);
