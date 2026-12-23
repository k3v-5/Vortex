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

public partial class OperatorCompensationService
{
    public async Task<Result<IReadOnlyList<OperatorWageScaleLegacyDto>>> ListWageScalesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<OperatorWageScaleLegacyDto>>.Failure("Empresa requerida.");

        var scales = await _dbContext.OperatorWageScales
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

        var scaleIds = scales.Select(s => s.Id).ToList();
        var ruleCounts = await _dbContext.OperatorWageMatrixRules
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && scaleIds.Contains(r.WageScaleId))
            .GroupBy(r => r.WageScaleId)
            .Select(g => new { WageScaleId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.WageScaleId, x => x.Count, cancellationToken);

        var dtos = scales.Select(s =>
        {
            ruleCounts.TryGetValue(s.Id, out var count);
            return MapWageScaleLegacyDto(s, count);
        }).ToList();

        return Result<IReadOnlyList<OperatorWageScaleLegacyDto>>.Success(dtos);
    }

    public async Task<Result<OperatorWageScaleLegacyDto>> GetWageScaleLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<OperatorWageScaleLegacyDto>.Failure("Empresa requerida.");

        var scale = await _dbContext.OperatorWageScales
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, cancellationToken);
        if (scale is null)
            return Result<OperatorWageScaleLegacyDto>.Failure("Tabulador no encontrado.");

        var ruleCount = await _dbContext.OperatorWageMatrixRules
            .AsNoTracking()
            .CountAsync(r => r.CompanyId == companyId && r.WageScaleId == scale.Id && !r.IsDeleted, cancellationToken);

        return Result<OperatorWageScaleLegacyDto>.Success(MapWageScaleLegacyDto(scale, ruleCount));
    }

    public async Task<Result<SaveOperatorWageScaleLegacyResultDto>> SaveWageScaleLegacyAsync(
        int companyId,
        SaveOperatorWageScaleLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SaveOperatorWageScaleLegacyResultDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Description))
            return Result<SaveOperatorWageScaleLegacyResultDto>.Failure("No puede quedar vacío ni contener únicamente espacios.");

        var name = request.Name.Trim();
        var description = request.Description.Trim();
        var currentId = request.Id ?? 0;

        var duplicateExists = await _dbContext.OperatorWageScales
            .AsNoTracking()
            .AnyAsync(s =>
                s.CompanyId == companyId &&
                !s.IsDeleted &&
                s.Id != currentId &&
                s.Name.ToUpper() == name.ToUpperInvariant(), cancellationToken);

        if (duplicateExists)
            return Result<SaveOperatorWageScaleLegacyResultDto>.Failure("Ya existe un tabulador con el mismo nombre.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        OperatorWageScale? entity;
        int actionResult;
        string message;

        if (currentId > 0)
        {
            entity = await _dbContext.OperatorWageScales
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == currentId && !s.IsDeleted, cancellationToken);
            if (entity is null)
                return Result<SaveOperatorWageScaleLegacyResultDto>.Failure("Tabulador no encontrado.");

            entity.Name = name;
            entity.Description = description;
            if (!string.IsNullOrWhiteSpace(request.Code))
                entity.Code = request.Code.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(request.ScaleType))
                entity.ScaleType = request.ScaleType.Trim().ToUpperInvariant();
            if (request.EffectiveDate.HasValue)
                entity.EffectiveDate = request.EffectiveDate.Value;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            actionResult = 0;
            message = "Tabulador actualizado correctamente.";
        }
        else
        {
            var seq = await _dbContext.OperatorWageScales
                .IgnoreQueryFilters()
                .CountAsync(s => s.CompanyId == companyId, cancellationToken) + 1;

            entity = new OperatorWageScale
            {
                CompanyId = companyId,
                Code = string.IsNullOrWhiteSpace(request.Code) ? $"TAB-{seq:D4}" : request.Code.Trim().ToUpperInvariant(),
                Name = name,
                Description = description,
                ScaleType = string.IsNullOrWhiteSpace(request.ScaleType) ? "KILOMETER" : request.ScaleType.Trim().ToUpperInvariant(),
                EffectiveDate = request.EffectiveDate ?? now.Date,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.OperatorWageScales.Add(entity);
            actionResult = 1;
            message = "Tabulador guardado correctamente.";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var ruleCount = await _dbContext.OperatorWageMatrixRules
            .AsNoTracking()
            .CountAsync(r => r.CompanyId == companyId && r.WageScaleId == entity.Id && !r.IsDeleted, cancellationToken);

        return Result<SaveOperatorWageScaleLegacyResultDto>.Success(
            new SaveOperatorWageScaleLegacyResultDto(actionResult, message, MapWageScaleLegacyDto(entity, ruleCount)));
    }

    public async Task<Result<string>> DeleteWageScaleLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatorWageScales
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, cancellationToken);
        if (entity is null)
            return Result<string>.Failure("Tabulador no encontrado.");

        var hasActiveRules = await _dbContext.OperatorWageMatrixRules
            .AnyAsync(r => r.CompanyId == companyId && r.WageScaleId == id && !r.IsDeleted, cancellationToken);
        if (hasActiveRules)
            return Result<string>.Failure("No se puede eliminar el tabulador porque tiene reglas de tarifa asociadas.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Tabulador eliminado correctamente.");
    }

    private static OperatorWageScaleLegacyDto MapWageScaleLegacyDto(OperatorWageScale s, int ruleCount) => new(
        s.Id,
        s.CompanyId,
        s.Code,
        s.Name,
        s.Description ?? string.Empty,
        s.ScaleType,
        s.EffectiveDate,
        s.IsActive,
        ruleCount);
}
