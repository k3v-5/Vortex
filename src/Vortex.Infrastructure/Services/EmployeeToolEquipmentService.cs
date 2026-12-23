using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeToolEquipmentService : IEmployeeToolEquipmentService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<EmployeeToolEquipmentService> _logger;

    public EmployeeToolEquipmentService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<EmployeeToolEquipmentService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    #region Categorías y Clasificación

    public async Task<Result<IReadOnlyList<ToolEquipmentCategoryDto>>> GetCategoriesAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var categories = await _dbContext.ToolEquipmentCategories
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .OrderBy(c => c.Name)
                .Select(c => new ToolEquipmentCategoryDto(
                    c.Id,
                    c.CompanyId,
                    c.Code,
                    c.Name,
                    c.Description,
                    c.CategoryType,
                    c.CategoryType.ToString(),
                    c.RequiresSerialNumber,
                    c.RequiresNom068Inspection,
                    c.InspectionFrequencyDays,
                    c.IsActive
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<ToolEquipmentCategoryDto>>.Success(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categorías de herramientas para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<ToolEquipmentCategoryDto>>.Failure($"Error al obtener categorías: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentCategoryDto>> GetCategoryByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var c = await _dbContext.ToolEquipmentCategories
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (c == null)
            {
                return Result<ToolEquipmentCategoryDto>.Failure("Categoría no encontrada.");
            }

            var dto = new ToolEquipmentCategoryDto(
                c.Id,
                c.CompanyId,
                c.Code,
                c.Name,
                c.Description,
                c.CategoryType,
                c.CategoryType.ToString(),
                c.RequiresSerialNumber,
                c.RequiresNom068Inspection,
                c.InspectionFrequencyDays,
                c.IsActive
            );

            return Result<ToolEquipmentCategoryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar categoría {CategoryId}", id);
            return Result<ToolEquipmentCategoryDto>.Failure($"Error al consultar categoría: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentCategoryDto>> CreateCategoryAsync(CreateToolEquipmentCategoryRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.ToolEquipmentCategories
                .AnyAsync(c => c.CompanyId == request.CompanyId && c.Code == request.Code && !c.IsDeleted, ct);

            if (exists)
            {
                return Result<ToolEquipmentCategoryDto>.Failure($"Ya existe una categoría con el código '{request.Code}'.");
            }

            var category = new ToolEquipmentCategory
            {
                CompanyId = request.CompanyId,
                Code = request.Code.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                CategoryType = request.CategoryType,
                RequiresSerialNumber = request.RequiresSerialNumber,
                RequiresNom068Inspection = request.RequiresNom068Inspection,
                InspectionFrequencyDays = request.InspectionFrequencyDays,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser ?? "SYSTEM"
            };

            _dbContext.ToolEquipmentCategories.Add(category);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new ToolEquipmentCategoryDto(
                category.Id,
                category.CompanyId,
                category.Code,
                category.Name,
                category.Description,
                category.CategoryType,
                category.CategoryType.ToString(),
                category.RequiresSerialNumber,
                category.RequiresNom068Inspection,
                category.InspectionFrequencyDays,
                category.IsActive
            );

            return Result<ToolEquipmentCategoryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear categoría de herramientas");
            return Result<ToolEquipmentCategoryDto>.Failure($"Error al crear categoría: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentCategoryDto>> UpdateCategoryAsync(UpdateToolEquipmentCategoryRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var category = await _dbContext.ToolEquipmentCategories
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

            if (category == null)
            {
                return Result<ToolEquipmentCategoryDto>.Failure("Categoría no encontrada.");
            }

            category.Name = request.Name.Trim();
            category.Description = request.Description?.Trim();
            category.CategoryType = request.CategoryType;
            category.RequiresSerialNumber = request.RequiresSerialNumber;
            category.RequiresNom068Inspection = request.RequiresNom068Inspection;
            category.InspectionFrequencyDays = request.InspectionFrequencyDays;
            category.IsActive = request.IsActive;
            category.UpdatedAtUtc = DateTime.UtcNow;
            category.UpdatedBy = currentUser ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);

            var dto = new ToolEquipmentCategoryDto(
                category.Id,
                category.CompanyId,
                category.Code,
                category.Name,
                category.Description,
                category.CategoryType,
                category.CategoryType.ToString(),
                category.RequiresSerialNumber,
                category.RequiresNom068Inspection,
                category.InspectionFrequencyDays,
                category.IsActive
            );

            return Result<ToolEquipmentCategoryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar categoría {CategoryId}", request.Id);
            return Result<ToolEquipmentCategoryDto>.Failure($"Error al actualizar categoría: {ex.Message}");
        }
    }

    #endregion
}
