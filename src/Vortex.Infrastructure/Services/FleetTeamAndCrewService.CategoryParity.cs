using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService
{
    public async Task<Result<(FleetUnitCategoryDto Category, string Message)>> SaveLegacyUnitCategoryAsync(
        string? categoryCode,
        string description,
        bool appliesToFleet,
        int? existingId = null,
        int? companyId = null,
        string? user = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(description))
            return Result<(FleetUnitCategoryDto Category, string Message)>.Failure("El campo Descripcion es requerido.");

        var cid = ResolveCompanyId(companyId);
        var normalizedDesc = description.Trim();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        FleetUnitCategory? entity = null;
        if (existingId.HasValue && existingId.Value > 0)
        {
            entity = await _dbContext.FleetUnitCategories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == existingId.Value && c.CompanyId == cid, ct);
        }

        entity ??= await _dbContext.FleetUnitCategories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CompanyId == cid && c.Name.ToLower() == normalizedDesc.ToLower(), ct);

        if (entity != null)
        {
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedBy = null;
            entity.IsActive = true;
            entity.Name = normalizedDesc;
            entity.Description = normalizedDesc;
            entity.AppliesToFleet = appliesToFleet;
            if (!string.IsNullOrWhiteSpace(categoryCode))
                entity.CategoryCode = categoryCode.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = performer;
        }
        else
        {
            var code = !string.IsNullOrWhiteSpace(categoryCode)
                ? categoryCode.Trim().ToUpperInvariant()
                : $"CAT-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            entity = new FleetUnitCategory
            {
                CompanyId = cid,
                CategoryCode = code,
                Name = normalizedDesc,
                Description = normalizedDesc,
                AxleConfiguration = "6x4",
                AppliesToFleet = appliesToFleet,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.FleetUnitCategories.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new FleetUnitCategoryDto(
            entity.Id,
            entity.CompanyId,
            entity.CategoryCode,
            entity.Name,
            entity.Description,
            entity.AxleConfiguration,
            entity.MaxGrossWeightTon,
            entity.AppliesToFleet,
            entity.IsActive);

        return Result<(FleetUnitCategoryDto Category, string Message)>.Success((dto, "Guardado correctamente"));
    }

    public async Task<Result<string>> DeleteLegacyUnitCategoryAsync(
        int categoryId,
        int? companyId = null,
        string? user = null,
        CancellationToken ct = default)
    {
        var cid = ResolveCompanyId(companyId);
        var entity = await _dbContext.FleetUnitCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.CompanyId == cid && !c.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se pudo eliminar la categoría, por favor, vuelva a intentar mas tarde o contacte a soporte.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = performer;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado correctamente");
    }
}
