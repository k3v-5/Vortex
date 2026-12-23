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
    public async Task<Result<List<DeletedUnitVinLegacyDto>>> SearchDeletedUnitVinsLegacyAsync(
        int companyId,
        string? vin = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<DeletedUnitVinLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.DeletedUnitVinLegacyRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(vin))
        {
            var term = vin.Trim().ToUpperInvariant();
            query = query.Where(x => x.Vin.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.DeletedOnLegacyUtc)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<DeletedUnitVinLegacyDto>>.Success(rows.Select(MapDeletedVinDto).ToList());
    }

    public async Task<Result<DeletedUnitVinLegacyDto>> SaveDeletedUnitVinLegacyAsync(
        SaveDeletedUnitVinLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveDeletedUnitVinLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<DeletedUnitVinLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        DeletedUnitVinLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.DeletedUnitVinLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        if (entity is null)
        {
            entity = new DeletedUnitVinLegacyRecord
            {
                CompanyId = request.CompanyId,
                DeletedOnLegacyUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _context.DeletedUnitVinLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        entity.LegacyUnitId = request.LegacyUnitId;
        entity.Vin = request.Vin.Trim().ToUpperInvariant();
        entity.EconomicNumber = request.EconomicNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.ModelYear = request.ModelYear;
        entity.ModelName = request.ModelName.Trim().ToUpperInvariant();
        entity.BrandName = request.BrandName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.DeletionReason = request.DeletionReason?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);
        return Result<DeletedUnitVinLegacyDto>.Success(MapDeletedVinDto(entity));
    }

    private static DeletedUnitVinLegacyDto MapDeletedVinDto(DeletedUnitVinLegacyRecord x) => new(
        x.Id, x.CompanyId, x.LegacyUnitId, x.Vin, x.EconomicNumber,
        x.ModelYear, x.ModelName, x.BrandName, x.DeletedOnLegacyUtc, x.DeletionReason);
}
