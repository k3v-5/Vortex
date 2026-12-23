using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<GoalConceptLegacyDto>> GetGoalConceptByIdLegacyAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.ExecutiveKpiTargets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (item == null)
            return Result<GoalConceptLegacyDto>.Failure("Ocurrio un error. Favor de contactar a Soporte.");

        return Result<GoalConceptLegacyDto>.Success(new GoalConceptLegacyDto(
            item.Id,
            item.CompanyId,
            item.KpiName,
            string.Empty));
    }

    public async Task<Result<GoalConceptLegacyDto>> SaveGoalConceptLegacyAsync(
        int companyId,
        SaveGoalConceptLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<GoalConceptLegacyDto>.Failure("Favor de captura el nombre del concepto.");

        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        ExecutiveKpiTarget entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.ExecutiveKpiTargets
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<GoalConceptLegacyDto>.Failure("Ocurrio un error. Favor de contactar a Soporte.");

            existing.KpiName = request.Nombre.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.ExecutiveKpiTargets.CountAsync(x => x.CompanyId == companyId, cancellationToken) + 1;
            entity = new ExecutiveKpiTarget
            {
                CompanyId = companyId,
                KpiCode = $"META-{count:D4}",
                KpiName = request.Nombre.Trim(),
                Category = "CONCEPTO_META",
                FiscalYear = DateTime.UtcNow.Year,
                FiscalMonth = DateTime.UtcNow.Month,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.ExecutiveKpiTargets.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<GoalConceptLegacyDto>.Success(new GoalConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.KpiName,
            "Concepto Guardado."));
    }

    public async Task<Result<string>> DeleteGoalConceptLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return Result<string>.Failure("Ocurrio un error. Favor de contactar a Soporte.");

        var existing = await _dbContext.ExecutiveKpiTargets
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("Ocurrio un error. Favor de contactar a Soporte.");

        existing.IsDeleted = true;
        existing.Status = "BAJA";
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Concepto Eliminado.");
    }
}
