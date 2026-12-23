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

public partial class DealerNetworkAndPricingService
{
    public async Task<Result<IReadOnlyList<LogisticsProjectLegacyDto>>> ListLogisticsProjectsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<LogisticsProjectLegacyDto>>.Failure("Empresa requerida.");

        var list = await _dbContext.LogisticsProjects
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .Select(p => new LogisticsProjectLegacyDto(
                p.Id,
                p.CompanyId,
                p.ClientBeneficiaryId,
                p.ClientName,
                p.Name,
                p.ProjectCode,
                p.ProjectStatus))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LogisticsProjectLegacyDto>>.Success(list);
    }

    public async Task<Result<LogisticsProjectLegacyDto>> GetLogisticsProjectLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<LogisticsProjectLegacyDto>.Failure("Empresa requerida.");
        var project = await _dbContext.LogisticsProjects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (project is null)
            return Result<LogisticsProjectLegacyDto>.Failure("Proyecto no encontrado.");

        return Result<LogisticsProjectLegacyDto>.Success(new LogisticsProjectLegacyDto(
            project.Id,
            project.CompanyId,
            project.ClientBeneficiaryId,
            project.ClientName,
            project.Name,
            project.ProjectCode,
            project.ProjectStatus));
    }

    public async Task<Result<LogisticsProjectLegacyDto>> SaveLogisticsProjectLegacyAsync(
        SaveLogisticsProjectLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<LogisticsProjectLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ProjectName))
            return Result<LogisticsProjectLegacyDto>.Failure("El nombre del proyecto es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        LogisticsProject? project = request.Id > 0
            ? await _dbContext.LogisticsProjects.FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.Id && !p.IsDeleted, ct)
            : null;

        if (request.Id > 0 && project is null)
            return Result<LogisticsProjectLegacyDto>.Failure("Proyecto no encontrado para la empresa.");

        if (project is null)
        {
            project = new LogisticsProject
            {
                CompanyId = request.CompanyId,
                ProjectCode = $"PRJ-{DateTime.UtcNow:yyyyMMddHHmmss}",
                ProjectStatus = "ACTIVO",
                StartDateUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.LogisticsProjects.Add(project);
        }

        project.ClientBeneficiaryId = request.ClientBeneficiaryId;
        project.ClientName = request.ClientName?.Trim() ?? string.Empty;
        project.Name = request.ProjectName.Trim();
        project.UpdatedAtUtc = DateTime.UtcNow;
        project.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LogisticsProjectLegacyDto>.Success(new LogisticsProjectLegacyDto(
            project.Id,
            project.CompanyId,
            project.ClientBeneficiaryId,
            project.ClientName,
            project.Name,
            project.ProjectCode,
            project.ProjectStatus));
    }

    public async Task<Result<string>> DeleteLogisticsProjectLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var project = await _dbContext.LogisticsProjects
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (project is null)
            return Result<string>.Failure("Proyecto no encontrado.");

        project.IsDeleted = true;
        project.DeletedAtUtc = DateTime.UtcNow;
        project.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        project.ProjectStatus = "INACTIVO";

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado.");
    }
}
