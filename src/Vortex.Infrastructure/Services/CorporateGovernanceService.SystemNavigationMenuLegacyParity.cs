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

public partial class CorporateGovernanceService
{
    public async Task<Result<SystemNavigationMenuDto>> GetSystemNavigationMenuLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.SystemNavigationMenuRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<SystemNavigationMenuDto>.Failure("Módulo de menú no encontrado.");
        }

        return Result<SystemNavigationMenuDto>.Success(MapToNavigationMenuDto(record));
    }

    public async Task<Result<IReadOnlyList<SystemNavigationMenuDto>>> ListSystemNavigationMenusLegacyAsync(
        int companyId,
        int? parentModuleId = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.SystemNavigationMenuRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId);

        if (parentModuleId.HasValue)
        {
            query = query.Where(m => m.ParentModuleId == parentModuleId.Value);
        }

        var list = await query
            .OrderBy(m => m.Order)
            .ThenBy(m => m.Title)
            .Select(m => MapToNavigationMenuDto(m))
            .ToListAsync(ct);

        return Result<IReadOnlyList<SystemNavigationMenuDto>>.Success(list);
    }

    public async Task<Result<SystemNavigationMenuDto>> SaveSystemNavigationMenuLegacyAsync(
        int companyId,
        SaveSystemNavigationMenuRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<SystemNavigationMenuDto>.Failure("El título del módulo es requerido.");
        }

        if (request.IsGenericReport && (request.GenericReportId is null or <= 0 || string.IsNullOrWhiteSpace(request.GenericReport)))
        {
            return Result<SystemNavigationMenuDto>.Failure("Cuando  Es Reporte Genérico debes seleccionar el Reporte");
        }

        if (request.Id is null or 0)
        {
            var newRecord = new SystemNavigationMenuRecord
            {
                CompanyId = companyId,
                ParentModuleId = request.ParentModuleId,
                Title = request.Title.Trim(),
                Display = request.Display,
                Code = request.Code?.Trim(),
                Reference = request.Reference?.Trim(),
                Description = request.Description?.Trim(),
                StatusId = request.StatusId,
                Order = request.Order,
                Target = request.Target?.Trim(),
                ManualDescription = request.ManualDescription?.Trim(),
                ManualFile = request.ManualFile?.Trim(),
                DiagramFile = request.DiagramFile?.Trim(),
                DiagramDescription = request.DiagramDescription?.Trim(),
                IsGenericReport = request.IsGenericReport,
                GenericReportId = request.GenericReportId,
                GenericReport = request.GenericReport?.Trim(),
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.SystemNavigationMenuRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            return Result<SystemNavigationMenuDto>.Success(MapToNavigationMenuDto(newRecord));
        }
        else
        {
            var existing = await _dbContext.SystemNavigationMenuRecords
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.Id.Value, ct);

            if (existing == null)
            {
                return Result<SystemNavigationMenuDto>.Failure("Módulo no encontrado para actualizar.");
            }

            existing.ParentModuleId = request.ParentModuleId;
            existing.Title = request.Title.Trim();
            existing.Display = request.Display;
            existing.Code = request.Code?.Trim();
            existing.Reference = request.Reference?.Trim();
            existing.Description = request.Description?.Trim();
            existing.StatusId = request.StatusId;
            existing.Order = request.Order;
            existing.Target = request.Target?.Trim();
            existing.ManualDescription = request.ManualDescription?.Trim();
            existing.ManualFile = request.ManualFile?.Trim();
            existing.DiagramFile = request.DiagramFile?.Trim();
            existing.DiagramDescription = request.DiagramDescription?.Trim();
            existing.IsGenericReport = request.IsGenericReport;
            existing.GenericReportId = request.GenericReportId;
            existing.GenericReport = request.GenericReport?.Trim();
            existing.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            return Result<SystemNavigationMenuDto>.Success(MapToNavigationMenuDto(existing));
        }
    }

    public async Task<Result<string>> DeleteSystemNavigationMenuLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.SystemNavigationMenuRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Módulo no encontrado.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro {id} fue Eliminado!.");
    }

    private static SystemNavigationMenuDto MapToNavigationMenuDto(SystemNavigationMenuRecord record)
    {
        return new SystemNavigationMenuDto(
            record.Id,
            record.CompanyId,
            record.ParentModuleId,
            record.Title,
            record.Display,
            record.Code,
            record.Reference,
            record.Description,
            record.StatusId,
            record.Order,
            record.Target,
            record.ManualDescription,
            record.ManualFile,
            record.DiagramFile,
            record.DiagramDescription,
            record.IsGenericReport,
            record.GenericReportId,
            record.GenericReport);
    }
}
