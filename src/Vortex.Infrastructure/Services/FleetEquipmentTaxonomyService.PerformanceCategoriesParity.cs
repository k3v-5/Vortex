using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService
{
    public async Task<IReadOnlyList<FuelPerformanceCategoryDto>> GetFuelPerformanceCategoriesAsync(
        int companyId,
        CancellationToken ct = default)
    {
        return await _dbContext.FuelPerformanceCategories
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new FuelPerformanceCategoryDto(c.Id, c.CompanyId, c.Name, c.Description, c.IsActive, string.Empty))
            .ToListAsync(ct);
    }

    public async Task<FuelPerformanceCategoryDto?> GetFuelPerformanceCategoryByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var item = await _dbContext.FuelPerformanceCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        return item == null
            ? null
            : new FuelPerformanceCategoryDto(item.Id, item.CompanyId, item.Name, item.Description, item.IsActive, string.Empty);
    }

    public async Task<Result<FuelPerformanceCategoryDto>> SaveFuelPerformanceCategoryAsync(
        SaveFuelPerformanceCategoryRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<FuelPerformanceCategoryDto>.Failure("Favor de capturar el nombre de la categoría.");

        var normalizedName = request.Name.Trim();
        var description = request.Description?.Trim() ?? string.Empty;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        FuelPerformanceCategory entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.FuelPerformanceCategories
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

            if (existing == null)
                return Result<FuelPerformanceCategoryDto>.Failure("Ocurrio el error al guardar el Registro. Favor de contactar a soporte");

            existing.Name = normalizedName;
            existing.Description = description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new FuelPerformanceCategory
            {
                CompanyId = request.CompanyId,
                Name = normalizedName,
                Description = description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.FuelPerformanceCategories.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelPerformanceCategoryDto>.Success(
            new FuelPerformanceCategoryDto(
                entity.Id,
                entity.CompanyId,
                entity.Name,
                entity.Description,
                entity.IsActive,
                "Registro guardado."));
    }

    public async Task<Result<string>> DeleteFuelPerformanceCategoryAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var existing = await _dbContext.FuelPerformanceCategories
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("Ocurrio el error al eliminar el Registro. Favor de contactar a soporte");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado.");
    }
}
