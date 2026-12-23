using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;

public sealed record RevolturaReportItemWave02Dto(
    int FormulaId,
    string Folio,
    string Code,
    string Name,
    string OutputProductName,
    decimal Quantity,
    string MeasurementUnitCode,
    decimal TotalAmount,
    decimal TotalWeightKg,
    decimal AverageCost,
    string Status,
    string StatusFormula,
    DateTime CreatedAtUtc);

public sealed record RevolturasReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalQuantity,
    decimal TotalWeightKg,
    decimal TotalAmount,
    IReadOnlyList<RevolturaReportItemWave02Dto> Items);

public sealed record StartRevolturaProcessWave02Response(
    int FormulaId,
    string Folio,
    string StatusFormula,
    string Message);
