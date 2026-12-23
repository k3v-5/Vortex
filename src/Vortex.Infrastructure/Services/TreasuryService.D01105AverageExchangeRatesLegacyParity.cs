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
    public async Task<Result<IReadOnlyList<AverageExchangeRateHeaderDto>>> ListAverageExchangeRateHeadersLegacyAsync(
        int companyId,
        DateTime? fromDateUtc = null,
        DateTime? toDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AverageExchangeRateHeaderDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var query = _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(h => h.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO"))
            .Where(h => h.CompanyId == companyId && !h.IsDeleted && h.Status == "ACTIVO");

        if (fromDateUtc.HasValue)
            query = query.Where(h => h.RateDateUtc >= fromDateUtc.Value.Date);
        if (toDateUtc.HasValue)
            query = query.Where(h => h.RateDateUtc <= toDateUtc.Value.Date.AddDays(1).AddTicks(-1));

        var headers = await query.OrderByDescending(h => h.RateDateUtc).ThenByDescending(h => h.Id).ToListAsync(ct);
        IReadOnlyList<AverageExchangeRateHeaderDto> dtos = headers.Select(MapAverageHeaderDto).ToList();
        return Result<IReadOnlyList<AverageExchangeRateHeaderDto>>.Success(dtos);
    }

    public async Task<Result<AverageExchangeRateHeaderDto>> GetAverageExchangeRateHeaderByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AverageExchangeRateHeaderDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(h => h.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO"))
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == companyId && !h.IsDeleted, ct);

        return header is null
            ? Result<AverageExchangeRateHeaderDto>.Failure("Promedio de tipo de cambio no encontrado.", "NOT_FOUND")
            : Result<AverageExchangeRateHeaderDto>.Success(MapAverageHeaderDto(header));
    }

    public async Task<Result<AverageExchangeRateHeaderDto>> SaveAverageExchangeRateHeaderLegacyAsync(
        SaveAverageExchangeRateHeaderRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AverageExchangeRateHeaderDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var cleanCode = request.Code.Trim().ToUpperInvariant();
        var rateDate = request.RateDateUtc.Date;
        var editingId = request.Id ?? 0;

        var duplicateExists = await _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .AnyAsync(h =>
                h.CompanyId == request.CompanyId &&
                !h.IsDeleted &&
                h.Status == "ACTIVO" &&
                h.Id != editingId &&
                h.RateDateUtc.Date == rateDate &&
                h.Code == cleanCode, ct);

        if (duplicateExists)
            return Result<AverageExchangeRateHeaderDto>.Failure($"Ya existe un promedio activo para la fecha y código {cleanCode}.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        AverageExchangeRateHeaderRecord? header;

        if (editingId > 0)
        {
            header = await _context.AverageExchangeRateHeaderRecords
                .IgnoreQueryFilters()
                .Include(h => h.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO"))
                .FirstOrDefaultAsync(h => h.Id == editingId && h.CompanyId == request.CompanyId && !h.IsDeleted, ct);
            if (header is null)
                return Result<AverageExchangeRateHeaderDto>.Failure("Promedio de tipo de cambio no encontrado.", "NOT_FOUND");

            header.RateDateUtc = rateDate;
            header.Code = cleanCode;
            if (header.HouseRates.Count == 0 && request.InitialAverageRate.HasValue)
                header.AverageExchangeRate = request.InitialAverageRate.Value;
            header.UpdatedAtUtc = now;
            header.UpdatedBy = actor;
        }
        else
        {
            header = new AverageExchangeRateHeaderRecord
            {
                CompanyId = request.CompanyId,
                RateDateUtc = rateDate,
                Code = cleanCode,
                AverageExchangeRate = request.InitialAverageRate ?? 0m,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.AverageExchangeRateHeaderRecords.Add(header);
        }

        await _context.SaveChangesAsync(ct);
        return Result<AverageExchangeRateHeaderDto>.Success(MapAverageHeaderDto(header));
    }

    public async Task<Result<string>> DeleteAverageExchangeRateHeaderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .Include(h => h.HouseRates.Where(i => !i.IsDeleted))
            .FirstOrDefaultAsync(h => h.Id == id && h.CompanyId == companyId && !h.IsDeleted, ct);
        if (header is null)
            return Result<string>.Failure("Promedio de tipo de cambio no encontrado.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        header.Status = "BAJA";
        header.IsDeleted = true;
        header.DeletedAtUtc = now;
        header.DeletedBy = actor;

        foreach (var child in header.HouseRates)
        {
            child.Status = "BAJA";
            child.IsDeleted = true;
            child.DeletedAtUtc = now;
            child.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Promedio de tipo de cambio eliminado correctamente.");
    }

    public async Task<Result<AverageExchangeRateHeaderDto>> SaveExchangeHouseRateItemLegacyAsync(
        SaveExchangeHouseRateItemRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<AverageExchangeRateHeaderDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .Include(h => h.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO"))
            .FirstOrDefaultAsync(h => h.Id == request.AverageExchangeRateHeaderId && h.CompanyId == request.CompanyId && !h.IsDeleted, ct);

        if (header is null)
            return Result<AverageExchangeRateHeaderDto>.Failure("Encabezado de promedio no encontrado.", "NOT_FOUND");

        var cleanHouse = request.ExchangeHouseName.Trim().ToUpperInvariant();
        var editingId = request.Id ?? 0;

        if (header.HouseRates.Any(i => i.Id != editingId && string.Equals(i.ExchangeHouseName, cleanHouse, StringComparison.OrdinalIgnoreCase)))
            return Result<AverageExchangeRateHeaderDto>.Failure($"La casa de cambio {cleanHouse} ya fue registrada en este promedio.", "DUPLICATE_HOUSE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        if (editingId > 0)
        {
            var existing = header.HouseRates.FirstOrDefault(i => i.Id == editingId);
            if (existing is null)
                return Result<AverageExchangeRateHeaderDto>.Failure("Detalle de casa de cambio no encontrado.", "NOT_FOUND");

            existing.RateDateUtc = request.RateDateUtc.Date;
            existing.ExchangeHouseName = cleanHouse;
            existing.ExchangeRate = request.ExchangeRate;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
        }
        else
        {
            header.HouseRates.Add(new ExchangeHouseAverageRateItem
            {
                CompanyId = request.CompanyId,
                AverageExchangeRateHeaderId = header.Id,
                RateDateUtc = request.RateDateUtc.Date,
                ExchangeHouseName = cleanHouse,
                ExchangeRate = request.ExchangeRate,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }

        RecalculateHeaderAverageRate(header, actor, now);
        await _context.SaveChangesAsync(ct);
        return Result<AverageExchangeRateHeaderDto>.Success(MapAverageHeaderDto(header));
    }

    public async Task<Result<AverageExchangeRateHeaderDto>> DeleteExchangeHouseRateItemLegacyAsync(
        int companyId,
        int headerId,
        int itemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AverageExchangeRateHeaderDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var header = await _context.AverageExchangeRateHeaderRecords
            .IgnoreQueryFilters()
            .Include(h => h.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO"))
            .FirstOrDefaultAsync(h => h.Id == headerId && h.CompanyId == companyId && !h.IsDeleted, ct);

        if (header is null)
            return Result<AverageExchangeRateHeaderDto>.Failure("Encabezado de promedio no encontrado.", "NOT_FOUND");

        var item = header.HouseRates.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            return Result<AverageExchangeRateHeaderDto>.Failure("Casa de cambio no encontrada.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        item.Status = "BAJA";
        item.IsDeleted = true;
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;

        RecalculateHeaderAverageRate(header, actor, now);
        await _context.SaveChangesAsync(ct);
        return Result<AverageExchangeRateHeaderDto>.Success(MapAverageHeaderDto(header));
    }

    private static void RecalculateHeaderAverageRate(AverageExchangeRateHeaderRecord header, string actor, DateTime now)
    {
        var activeRates = header.HouseRates.Where(i => !i.IsDeleted && i.Status == "ACTIVO").ToList();
        header.AverageExchangeRate = activeRates.Count == 0
            ? 0m
            : Math.Round(activeRates.Average(i => i.ExchangeRate), 4, MidpointRounding.AwayFromZero);
        header.UpdatedAtUtc = now;
        header.UpdatedBy = actor;
    }

    private static AverageExchangeRateHeaderDto MapAverageHeaderDto(AverageExchangeRateHeaderRecord h) =>
        new(
            h.Id, h.CompanyId, h.RateDateUtc, h.Code, h.AverageExchangeRate, h.Status,
            h.HouseRates
                .Where(i => !i.IsDeleted && i.Status == "ACTIVO")
                .OrderBy(i => i.ExchangeHouseName)
                .Select(i => new ExchangeHouseAverageRateDto(i.Id, i.AverageExchangeRateHeaderId, i.RateDateUtc, i.ExchangeHouseName, i.ExchangeRate, i.Status))
                .ToList());
}
