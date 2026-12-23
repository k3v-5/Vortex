using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// 1. abcFiniquito2.aspx — Finiquito No Fiscal (@EsFiscal = false)
// =========================================================================
public sealed record FiniquitoNoFiscalReceiptLegacyDto(
    int ReceiptId,
    int CompanyId,
    int EmployeeId,
    string EmployeeFullName,
    string SubStatus,
    bool IsFiscal,
    DateTime HireDateUtc,
    DateTime TerminationDateUtc,
    decimal DailyBaseSalary,
    decimal PendingPaymentDays,
    bool IsLiquidacion,
    string IsrCalculationType,
    decimal GrossAmount,
    decimal IsrAmount,
    decimal TotalDeductionsAmount,
    decimal NetPayAmount,
    string? AuthorizationPolicyFolio,
    IReadOnlyList<FiniquitoConceptLineDto> Perceptions,
    IReadOnlyList<FiniquitoConceptLineDto> Deductions,
    string Message);

// =========================================================================
// 2. abcFormaPago.aspx — Catálogo Formas de Pago con Vigencias
// =========================================================================
public sealed record SavePaymentMethodLegacyRequest(
    int Id,
    int CompanyId,
    string Description,
    string Code,
    DateTime? EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    string? User);

public sealed record PaymentMethodLegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Description,
    DateTime? EffectiveStartDateUtc,
    DateTime? EffectiveEndDateUtc,
    bool IsActive,
    string Message);

// =========================================================================
// 3. abcFormatoEtiqueta.aspx — Formatos de Impresión y Campos de Etiqueta
// =========================================================================
public sealed record SaveLabelTemplateLegacyRequest(
    int Id,
    int CompanyId,
    string PrinterName,
    string Status,
    bool IsDefault,
    string? User);

public sealed record SaveLabelTemplateFieldItemRequest(
    int Id,
    string Name,
    decimal Left,
    decimal Top,
    string Unit,
    decimal Width,
    decimal Height,
    string Align,
    bool Show,
    decimal Indentation,
    decimal LineSpacing,
    decimal FontSize);

public sealed record SaveLabelTemplateFieldsBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<SaveLabelTemplateFieldItemRequest> Fields,
    string? User);

public sealed record LabelTemplateFieldLegacyDto(
    int Id,
    string Name,
    decimal Left,
    decimal Top,
    string Unit,
    decimal Width,
    decimal Height,
    string Align,
    bool Show,
    decimal Indentation,
    decimal LineSpacing,
    decimal FontSize);

public sealed record LabelTemplateLegacyDto(
    int Id,
    int CompanyId,
    string PrinterName,
    string Status,
    bool IsDefault,
    IReadOnlyList<LabelTemplateFieldLegacyDto> Fields,
    string Message);

// =========================================================================
// 4. abcFormulas.aspx — Fórmulas Industriales, Detalles y Conversiones UM
// =========================================================================
public sealed record SaveFormulaHeaderLegacyRequest(
    int Id,
    int CompanyId,
    int OutputProductId,
    string? OutputProductName,
    string Code,
    string? Name,
    decimal BatchQuantity,
    int MeasurementUnitId,
    string? MeasurementUnitCode,
    DateTime CreatedDateUtc,
    string StatusFormula,
    decimal TotalWeightKg,
    string? User);

public sealed record SaveFormulaDetailLegacyRequest(
    int CompanyId,
    int FormulaId,
    int IngredientProductId,
    string? IngredientCode,
    string? IngredientName,
    decimal Quantity,
    decimal UnitPrice,
    int MeasurementUnitId,
    string? MeasurementUnitCode,
    string? User,
    int DetailId = 0);

public sealed record SaveUnitConversionLegacyRequest(
    int Id,
    int CompanyId,
    int PurchaseUnitId,
    string PurchaseUnitCode,
    string PurchaseUnitName,
    int OutputUnitId,
    string OutputUnitCode,
    string OutputUnitName,
    decimal ConversionFactor,
    string? User);

public sealed record UnitConversionLegacyDto(
    int Id,
    int CompanyId,
    int PurchaseUnitId,
    string PurchaseUnitCode,
    string PurchaseUnitName,
    int OutputUnitId,
    string OutputUnitCode,
    string OutputUnitName,
    decimal ConversionFactor,
    string Status);

public sealed record FormulaDetailLegacyDto(
    int Id,
    int FormulaId,
    int IngredientProductId,
    string IngredientCode,
    string IngredientName,
    decimal Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal ConversionFactor,
    string Status);

public sealed record FormulaHeaderLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string Code,
    string Name,
    int OutputProductId,
    string OutputProductName,
    decimal Quantity,
    int MeasurementUnitId,
    string MeasurementUnitCode,
    decimal TotalAmount,
    decimal AverageCost,
    string Status,
    string StatusFormula,
    DateTime CreatedAtUtc,
    IReadOnlyList<FormulaDetailLegacyDto> Details,
    string Message);
