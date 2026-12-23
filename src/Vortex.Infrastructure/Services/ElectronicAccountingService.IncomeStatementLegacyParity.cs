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

public partial class ElectronicAccountingService
{
    // ==========================================
    // 4. abcEstadoDeResultadosMayor.aspx Parity
    // ==========================================
    public async Task<Result<IncomeStatementMajorCategoryLegacyDto>> SaveIncomeStatementMajorCategoryLegacyAsync(
        SaveIncomeStatementMajorCategoryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<IncomeStatementMajorCategoryLegacyDto>.Failure("La solicitud de categoría mayor no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<IncomeStatementMajorCategoryLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.CategoryName) || string.IsNullOrWhiteSpace(request.CategoryType))
            return Result<IncomeStatementMajorCategoryLegacyDto>.Failure("Es necesario guardar el Tipo y Nombre");

        IncomeStatementMajorCategoryCatalogItem? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.IncomeStatementMajorCategoryCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<IncomeStatementMajorCategoryLegacyDto>.Failure($"No se encontró la categoría con ID {request.Id.Value}.");

            entity.CategoryName = request.CategoryName.Trim();
            entity.CategoryType = request.CategoryType.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new IncomeStatementMajorCategoryCatalogItem
            {
                CompanyId = request.CompanyId,
                CategoryName = request.CategoryName.Trim(),
                CategoryType = request.CategoryType.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _context.IncomeStatementMajorCategoryCatalogItems.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new IncomeStatementMajorCategoryLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.CategoryName,
            entity.CategoryType,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<IncomeStatementMajorCategoryLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteIncomeStatementMajorCategoryLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _context.IncomeStatementMajorCategoryCatalogItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la categoría con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El Registro <b>{id}</b> Fue Eliminado!.");
    }

    public async Task<Result<IReadOnlyList<IncomeStatementMajorCategoryLegacyDto>>> GetIncomeStatementMajorCategoriesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IncomeStatementMajorCategoryLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _context.IncomeStatementMajorCategoryCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.CategoryType)
            .ThenBy(x => x.CategoryName)
            .Select(x => new IncomeStatementMajorCategoryLegacyDto(
                x.Id,
                x.CompanyId,
                x.CategoryName,
                x.CategoryType,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IncomeStatementMajorCategoryLegacyDto>>.Success(list);
    }

    // ==========================================
    // 5. abcEstadoResultados.aspx Parity
    // ==========================================
    public async Task<Result<IncomeStatementLayoutConfigurationLegacyDto>> SaveIncomeStatementLayoutConfigurationLegacyAsync(
        SaveIncomeStatementLayoutConfigurationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<IncomeStatementLayoutConfigurationLegacyDto>.Failure("La solicitud de configuración de estado de resultados no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<IncomeStatementLayoutConfigurationLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (string.IsNullOrWhiteSpace(request.ConfigurationName))
            return Result<IncomeStatementLayoutConfigurationLegacyDto>.Failure("El nombre de la configuración es obligatorio.");

        IncomeStatementLayoutConfiguration? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.IncomeStatementLayoutConfigurations
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<IncomeStatementLayoutConfigurationLegacyDto>.Failure($"No se encontró la configuración con ID {request.Id.Value}.");

            entity.ConfigurationName = request.ConfigurationName.Trim();
            entity.ReportLegend = request.ReportLegend?.Trim();
            entity.CompareAgainstBudget = request.CompareAgainstBudget;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new IncomeStatementLayoutConfiguration
            {
                CompanyId = request.CompanyId,
                ConfigurationName = request.ConfigurationName.Trim(),
                ReportLegend = request.ReportLegend?.Trim(),
                CompareAgainstBudget = request.CompareAgainstBudget,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _context.IncomeStatementLayoutConfigurations.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new IncomeStatementLayoutConfigurationLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ConfigurationName,
            entity.ReportLegend,
            entity.CompareAgainstBudget,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<IncomeStatementLayoutConfigurationLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteIncomeStatementLayoutConfigurationLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _context.IncomeStatementLayoutConfigurations
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró la configuración con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se elimino la configuracion.");
    }

    public async Task<Result<IReadOnlyList<IncomeStatementLayoutConfigurationLegacyDto>>> GetIncomeStatementLayoutConfigurationsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IncomeStatementLayoutConfigurationLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _context.IncomeStatementLayoutConfigurations
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.ConfigurationName)
            .Select(x => new IncomeStatementLayoutConfigurationLegacyDto(
                x.Id,
                x.CompanyId,
                x.ConfigurationName,
                x.ReportLegend,
                x.CompareAgainstBudget,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IncomeStatementLayoutConfigurationLegacyDto>>.Success(list);
    }
}
