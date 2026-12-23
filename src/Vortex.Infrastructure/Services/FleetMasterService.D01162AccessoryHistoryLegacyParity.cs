using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<UnitAccessoryHistoryLegacyDto>>> QueryUnitAccessoryHistoryLegacyAsync(
        int companyId,
        string? unitNumber = null,
        string? operatorName = null,
        string? accessory = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<UnitAccessoryHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.UnitAccessoryHistoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(operatorName))
            query = query.Where(x => x.OperatorName.Contains(operatorName.Trim()));

        if (!string.IsNullOrWhiteSpace(accessory))
            query = query.Where(x => x.AccessoriesSummary.Contains(accessory.Trim()));

        if (startDateUtc.HasValue)
            query = query.Where(x => x.AssignedDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.AssignedDateUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.AssignedDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<UnitAccessoryHistoryLegacyDto>>.Success(rows.Select(MapAccessoryHistoryDto).ToList());
    }

    public async Task<Result<UnitAccessoryHistoryLegacyDto>> UpsertUnitAccessoryHistoryLegacyAsync(
        UpsertUnitAccessoryHistoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertUnitAccessoryHistoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<UnitAccessoryHistoryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        UnitAccessoryHistoryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.UnitAccessoryHistoryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<UnitAccessoryHistoryLegacyDto>.Failure($"Historial de accesorios #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new UnitAccessoryHistoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.UnitAccessoryHistoryRecords.Add(entity);
        }

        entity.TransactionFolio = request.TransactionFolio.Trim();
        entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.AccessoriesSummary = request.AccessoriesSummary.Trim();
        entity.AssignedDateUtc = request.AssignedDateUtc;
        entity.CreatedByUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = entity.CreatedByUser;

        await _context.SaveChangesAsync(ct);
        return Result<UnitAccessoryHistoryLegacyDto>.Success(MapAccessoryHistoryDto(entity));
    }

    private static UnitAccessoryHistoryLegacyDto MapAccessoryHistoryDto(UnitAccessoryHistoryRecord x) => new(
        x.Id,
        x.CompanyId,
        x.TransactionFolio,
        x.UnitNumber,
        x.OperatorName,
        x.AccessoriesSummary,
        x.AssignedDateUtc,
        x.CreatedByUser,
        $"{x.TransactionFolio}|{x.CompanyId}|{x.CompanyId}");
}
