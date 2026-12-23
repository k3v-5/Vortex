using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    public async Task<Result<RevolturasReportWave02Dto>> QueryRevolturasReportWave02Async(
        int companyId,
        string? revolturaSearch = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<RevolturasReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.IndustrialFormulas
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(f => !f.IsDeleted && f.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(revolturaSearch))
        {
            var term = revolturaSearch.Trim();
            query = query.Where(f => f.Folio.Contains(term) || f.Code.Contains(term) || f.Name.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(f => f.StatusFormula.ToUpper() == st || f.Status.ToUpper() == st);
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(f => f.CreatedAtUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(f => f.CreatedAtUtc <= e);
        }

        var items = await query
            .OrderByDescending(f => f.CreatedAtUtc)
            .ThenByDescending(f => f.Id)
            .Select(f => new RevolturaReportItemWave02Dto(
                f.Id,
                f.Folio,
                f.Code,
                f.Name,
                f.OutputProductName,
                f.Quantity,
                f.MeasurementUnitCode,
                f.TotalAmount,
                f.TotalWeightKg,
                f.AverageCost,
                f.Status,
                f.StatusFormula,
                f.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<RevolturasReportWave02Dto>.Success(
            new RevolturasReportWave02Dto(
                companyId,
                items.Count,
                items.Sum(i => i.Quantity),
                items.Sum(i => i.TotalWeightKg),
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<StartRevolturaProcessWave02Response>> StartRevolturaProcessWave02Async(
        int companyId,
        int formulaId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || formulaId <= 0)
            return Result<StartRevolturaProcessWave02Response>.Failure("Identificador de revoltura inválido.", "VALIDATION_ERROR");

        var formula = await _dbContext.IndustrialFormulas
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(f => !f.IsDeleted && f.CompanyId == companyId && f.Id == formulaId, ct);

        if (formula is null)
            return Result<StartRevolturaProcessWave02Response>.Failure("No se encontró la revoltura especificada.", "NOT_FOUND");

        if (string.Equals(formula.StatusFormula, "EN_PROCESO", StringComparison.OrdinalIgnoreCase)
            || string.Equals(formula.StatusFormula, "TERMINADA", StringComparison.OrdinalIgnoreCase))
        {
            return Result<StartRevolturaProcessWave02Response>.Failure(
                $"La revoltura {formula.Folio} ya se encuentra en estado {formula.StatusFormula}.",
                "CONFLICT");
        }

        formula.StatusFormula = "EN_PROCESO";
        formula.Status = "EN_PROCESO";
        formula.UpdatedBy = string.IsNullOrWhiteSpace(performedBy) ? "system" : performedBy.Trim();
        formula.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<StartRevolturaProcessWave02Response>.Success(
            new StartRevolturaProcessWave02Response(formula.Id, formula.Folio, formula.StatusFormula, "Proceso de revoltura iniciado correctamente."));
    }
}
