using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    public async Task<Result<IReadOnlyList<DailyCurrencyRateLegacyDto>>> ListDailyCurrencyRatesLegacyAsync(
        int companyId,
        DateTime? fromDateUtc = null,
        DateTime? toDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DailyCurrencyRateLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.DailyCurrencyRateLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO");

        if (fromDateUtc.HasValue)
            query = query.Where(x => x.RateDateUtc >= fromDateUtc.Value.Date);
        if (toDateUtc.HasValue)
            query = query.Where(x => x.RateDateUtc <= toDateUtc.Value.Date.AddDays(1).AddTicks(-1));

        IReadOnlyList<DailyCurrencyRateLegacyDto> list = await query
            .OrderByDescending(x => x.RateDateUtc)
            .ThenByDescending(x => x.Id)
            .Select(x => new DailyCurrencyRateLegacyDto(
                x.Id, x.CompanyId, x.RateDateUtc, x.PesosPerDollar, x.SaleRate,
                x.PurchaseRate, x.OperatorPayRate, x.FixRate, x.FlRate, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<DailyCurrencyRateLegacyDto>>.Success(list);
    }

    public async Task<Result<DailyCurrencyRateLegacyDto>> GetDailyCurrencyRateByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DailyCurrencyRateLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.DailyCurrencyRateLegacyRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return entity is null
            ? Result<DailyCurrencyRateLegacyDto>.Failure("Tipo de cambio no encontrado.", "NOT_FOUND")
            : Result<DailyCurrencyRateLegacyDto>.Success(MapDailyCurrencyRateDto(entity));
    }

    public async Task<Result<DailyCurrencyRateLegacyDto>> SaveDailyCurrencyRateLegacyAsync(
        SaveDailyCurrencyRateLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<DailyCurrencyRateLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var rateDate = request.RateDateUtc.Date;
        var editingId = request.Id ?? 0;

        var duplicateDay = await _context.DailyCurrencyRateLegacyRecords
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == request.CompanyId &&
                !x.IsDeleted &&
                x.Status == "ACTIVO" &&
                x.Id != editingId &&
                x.RateDateUtc.Date == rateDate, ct);

        if (duplicateDay)
            return Result<DailyCurrencyRateLegacyDto>.Failure("Ya existe un tipo de cambio activo registrado para esta fecha.", "DUPLICATE_DATE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        DailyCurrencyRateLegacyRecord? entity;

        if (editingId > 0)
        {
            entity = await _context.DailyCurrencyRateLegacyRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == editingId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<DailyCurrencyRateLegacyDto>.Failure("Tipo de cambio no encontrado.", "NOT_FOUND");

            entity.RateDateUtc = rateDate;
            entity.PesosPerDollar = request.PesosPerDollar;
            entity.SaleRate = request.SaleRate;
            entity.PurchaseRate = request.PurchaseRate;
            entity.OperatorPayRate = request.OperatorPayRate;
            entity.FixRate = request.FixRate;
            entity.FlRate = request.FlRate;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new DailyCurrencyRateLegacyRecord
            {
                CompanyId = request.CompanyId,
                RateDateUtc = rateDate,
                PesosPerDollar = request.PesosPerDollar,
                SaleRate = request.SaleRate,
                PurchaseRate = request.PurchaseRate,
                OperatorPayRate = request.OperatorPayRate,
                FixRate = request.FixRate,
                FlRate = request.FlRate,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.DailyCurrencyRateLegacyRecords.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<DailyCurrencyRateLegacyDto>.Success(MapDailyCurrencyRateDto(entity));
    }

    public async Task<Result<string>> DeleteDailyCurrencyRateLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var entity = await _context.DailyCurrencyRateLegacyRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Tipo de cambio no encontrado.", "NOT_FOUND");

        entity.Status = "BAJA";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de cambio eliminado correctamente.");
    }

    private static DailyCurrencyRateLegacyDto MapDailyCurrencyRateDto(DailyCurrencyRateLegacyRecord e) =>
        new(e.Id, e.CompanyId, e.RateDateUtc, e.PesosPerDollar, e.SaleRate, e.PurchaseRate,
            e.OperatorPayRate, e.FixRate, e.FlRate, e.Status);
}
