using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeUniformService
{
    private static readonly string[] AllowedUniformSizeCategories =
        ["CAMISA", "PANTALON", "CALZADO", "CHALECO", "CHAMARRA"];

    public async Task<Result<UniformSizePolicySummaryDto>> GetUniformSizeConfigCatalogLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UniformSizePolicySummaryDto>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");

        var policy = _tenantPolicyProvider.GetPolicy<IUniformPolicy>(companyId);
        var items = await _context.UniformSizeConfigurations
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.GarmentCategory)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.SizeCode)
            .Select(x => MapUniformSizeItemDto(x))
            .ToListAsync(ct);

        return Result<UniformSizePolicySummaryDto>.Success(new UniformSizePolicySummaryDto(
            companyId,
            policy.PolicyName,
            policy.DefaultIssuanceCycleMonths,
            policy.AnnualShoeQuota,
            policy.MinimumReflectiveVestClass,
            policy.IncludesReeferColdJacketByDefault,
            items));
    }

    public async Task<Result<UniformSizeConfigurationItemDto>> SaveUniformSizeConfigCatalogLegacyAsync(
        SaveUniformSizeConfigurationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UniformSizeConfigurationItemDto>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");

        var category = request.GarmentCategory?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!Array.Exists(AllowedUniformSizeCategories, c => c == category))
        {
            return Result<UniformSizeConfigurationItemDto>.Failure(
                "La categoría de prenda debe ser CAMISA, PANTALON, CALZADO, CHALECO o CHAMARRA.",
                "VALIDATION_ERROR");
        }

        if (string.IsNullOrWhiteSpace(request.SizeCode) || request.SizeCode.Trim().Length > 20)
            return Result<UniformSizeConfigurationItemDto>.Failure("La clave de talla es requerida (máx. 20 caracteres).", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.SizeLabel) || request.SizeLabel.Trim().Length > 60)
            return Result<UniformSizeConfigurationItemDto>.Failure("La descripción de talla es requerida (máx. 60 caracteres).", "VALIDATION_ERROR");

        if (request.SortOrder < 0)
            return Result<UniformSizeConfigurationItemDto>.Failure("El orden de visualización no puede ser negativo.", "VALIDATION_ERROR");

        var code = request.SizeCode.Trim().ToUpperInvariant();
        var duplicate = await _context.UniformSizeConfigurations
            .AsNoTracking()
            .AnyAsync(x =>
                x.CompanyId == request.CompanyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                x.GarmentCategory == category &&
                x.SizeCode == code,
                ct);

        if (duplicate)
        {
            return Result<UniformSizeConfigurationItemDto>.Failure(
                $"La talla '{code}' ya está configurada para '{category}' en esta empresa.",
                "CONFLICT");
        }

        var actor = ResolveUniformActor(request.User, user);
        var now = DateTime.UtcNow;

        UniformSizeConfigurationCatalog entity;
        if (request.Id > 0)
        {
            var existing = await _context.UniformSizeConfigurations
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing is null)
                return Result<UniformSizeConfigurationItemDto>.Failure($"Configuración de talla {request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new UniformSizeConfigurationCatalog
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UniformSizeConfigurations.Add(entity);
        }

        entity.GarmentCategory = category;
        entity.SizeCode = code;
        entity.SizeLabel = request.SizeLabel.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        entity.Remarks = request.Remarks?.Trim();
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<UniformSizeConfigurationItemDto>.Success(MapUniformSizeItemDto(entity));
    }

    public async Task<Result<string>> DeleteUniformSizeConfigCatalogLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa e identificador válidos son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.UniformSizeConfigurations
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Configuración de talla {id} no encontrada.", "NOT_FOUND");

        var actor = ResolveUniformActor(user, "SYSTEM");
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Talla '{entity.SizeCode}' ({entity.GarmentCategory}) eliminada correctamente.");
    }

    public async Task<Result<EmployeeUniformProfileDto>> SaveUniformProfileConfigLegacyAsync(
        SaveEmployeeUniformProfileRequest request,
        string user,
        CancellationToken ct = default)
    {
        var validation = await _saveProfileValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<EmployeeUniformProfileDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var configuredSizes = await _context.UniformSizeConfigurations
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.IsActive)
            .Select(x => new { x.GarmentCategory, x.SizeCode })
            .ToListAsync(ct);

        var requestedMatrix = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["CAMISA"] = request.ShirtSize.Trim(),
            ["PANTALON"] = request.PantsSize.Trim(),
            ["CALZADO"] = request.ShoeSize.Trim(),
            ["CHALECO"] = request.ReflectiveVestSize.Trim(),
            ["CHAMARRA"] = request.JacketSize.Trim()
        };

        foreach (var pair in requestedMatrix)
        {
            var allowedForCategory = configuredSizes
                .Where(s => s.GarmentCategory == pair.Key)
                .Select(s => s.SizeCode)
                .ToList();

            if (allowedForCategory.Count > 0 &&
                !allowedForCategory.Any(c => string.Equals(c, pair.Value, StringComparison.OrdinalIgnoreCase)))
            {
                return Result<EmployeeUniformProfileDto>.Failure(
                    $"La talla '{pair.Value}' para {pair.Key} no está habilitada en la configuración de tallas de la empresa.",
                    "VALIDATION_ERROR");
            }
        }

        var policy = _tenantPolicyProvider.GetPolicy<IUniformPolicy>(request.CompanyId);
        var actor = ResolveUniformActor(user, "SYSTEM");
        var now = DateTime.UtcNow;

        var entity = await _context.EmployeeUniformProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId && x.CompanyId == request.CompanyId, ct);

        if (entity is null)
        {
            entity = new EmployeeUniformProfile
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                NextScheduledIssuanceDate = now.AddMonths(policy.DefaultIssuanceCycleMonths),
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.EmployeeUniformProfiles.Add(entity);
        }
        else if (entity.IsDeleted)
        {
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedBy = null;
            entity.NextScheduledIssuanceDate ??= now.AddMonths(policy.DefaultIssuanceCycleMonths);
        }

        entity.EmployeeNumber = request.EmployeeNumber.Trim();
        entity.EmployeeName = request.EmployeeName.Trim();
        entity.Department = request.Department.Trim();
        entity.ShirtSize = request.ShirtSize.Trim();
        entity.PantsSize = request.PantsSize.Trim();
        entity.ShoeSize = request.ShoeSize.Trim();
        entity.ReflectiveVestSize = request.ReflectiveVestSize.Trim();
        entity.JacketSize = request.JacketSize.Trim();
        entity.Remarks = request.Remarks?.Trim();
        entity.IsActive = true;
        entity.NextScheduledIssuanceDate ??= now.AddMonths(policy.DefaultIssuanceCycleMonths);
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<EmployeeUniformProfileDto>.Success(MapToProfileDto(entity));
    }

    public async Task<Result<string>> DeleteUniformProfileConfigLegacyAsync(
        int companyId,
        int employeeId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || employeeId <= 0)
            return Result<string>.Failure("Empresa y trabajador válidos son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.EmployeeUniformProfiles
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.EmployeeId == employeeId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Perfil de tallas para el empleado {employeeId} no encontrado.", "NOT_FOUND");

        var actor = ResolveUniformActor(user, "SYSTEM");
        var now = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"Configuración de tallas del trabajador {employeeId} eliminada correctamente.");
    }

    private static string ResolveUniformActor(string? primary, string? fallback) =>
        !string.IsNullOrWhiteSpace(primary)
            ? primary.Trim()
            : (!string.IsNullOrWhiteSpace(fallback) ? fallback.Trim() : "SYSTEM");

    private static UniformSizeConfigurationItemDto MapUniformSizeItemDto(UniformSizeConfigurationCatalog x) =>
        new(x.Id, x.CompanyId, x.GarmentCategory, x.SizeCode, x.SizeLabel, x.SortOrder, x.IsActive, x.Remarks);
}
