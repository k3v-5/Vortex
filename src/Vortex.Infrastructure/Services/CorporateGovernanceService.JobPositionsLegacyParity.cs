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
    public async Task<Result<IReadOnlyList<JobPositionLegacyDto>>> ListJobPositionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<IReadOnlyList<JobPositionLegacyDto>>.Failure("Empresa requerida.");

        var positions = await _dbContext.CorporateJobPositions
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderBy(p => p.Id)
            .ToListAsync(ct);

        var extensions = await _dbContext.CorporateJobPositionLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId)
            .ToDictionaryAsync(e => e.CorporateJobPositionId, ct);

        var result = positions
            .Select(p =>
            {
                extensions.TryGetValue(p.Id, out var ext);
                return new JobPositionLegacyDto(
                    p.Id,
                    p.CompanyId,
                    p.DepartmentId,
                    p.Title,
                    ext?.MinimumRequiredCount ?? 0,
                    ext?.DisplayOrder ?? 0,
                    ext?.LegacyRiskLevelCode is { Length: > 0 } rc ? rc : p.RiskLevel,
                    p.Description,
                    p.Responsibilities,
                    p.RequiredSkills,
                    p.Status);
            })
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .ToList();

        return Result<IReadOnlyList<JobPositionLegacyDto>>.Success(result);
    }

    public async Task<Result<JobPositionLegacyDto>> GetJobPositionLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<JobPositionLegacyDto>.Failure("Empresa requerida.");
        var pos = await _dbContext.CorporateJobPositions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (pos is null)
            return Result<JobPositionLegacyDto>.Failure("Puesto no encontrado.");

        var ext = await _dbContext.CorporateJobPositionLegacyExtensions
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.CorporateJobPositionId == id, ct);

        return Result<JobPositionLegacyDto>.Success(new JobPositionLegacyDto(
            pos.Id,
            pos.CompanyId,
            pos.DepartmentId,
            pos.Title,
            ext?.MinimumRequiredCount ?? 0,
            ext?.DisplayOrder ?? 0,
            ext?.LegacyRiskLevelCode is { Length: > 0 } rc ? rc : pos.RiskLevel,
            pos.Description,
            pos.Responsibilities,
            pos.RequiredSkills,
            pos.Status));
    }

    public async Task<Result<JobPositionLegacyDto>> SaveJobPositionLegacyAsync(
        SaveJobPositionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0) return Result<JobPositionLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Title))
            return Result<JobPositionLegacyDto>.Failure("El nombre del puesto es obligatorio.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        CorporateJobPosition? pos = request.Id > 0
            ? await _dbContext.CorporateJobPositions.FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.Id && !p.IsDeleted, ct)
            : null;

        if (request.Id > 0 && pos is null)
            return Result<JobPositionLegacyDto>.Failure("Puesto no encontrado para la empresa.");

        int departmentId = request.DepartmentId;
        if (departmentId <= 0 && pos is null)
        {
            departmentId = await _dbContext.CorporateDepartments
                .Where(d => d.CompanyId == request.CompanyId && !d.IsDeleted)
                .Select(d => d.Id)
                .FirstOrDefaultAsync(ct);
        }

        if (pos is null)
        {
            pos = new CorporateJobPosition
            {
                CompanyId = request.CompanyId,
                DepartmentId = departmentId,
                Code = $"PST-{DateTime.UtcNow:yyyyMMddHHmmss}",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.CorporateJobPositions.Add(pos);
        }
        else if (departmentId > 0)
        {
            pos.DepartmentId = departmentId;
        }

        pos.Title = request.Title.Trim();
        pos.Description = request.Description?.Trim() ?? string.Empty;
        pos.Responsibilities = request.Responsibilities?.Trim() ?? string.Empty;
        pos.RequiredSkills = request.RequiredSkills?.Trim() ?? string.Empty;
        pos.RiskLevel = string.IsNullOrWhiteSpace(request.RiskLevel) ? "CLASE_I" : request.RiskLevel.Trim().ToUpperInvariant();
        pos.UpdatedAtUtc = DateTime.UtcNow;
        pos.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.CorporateJobPositionLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == request.CompanyId && e.CorporateJobPositionId == pos.Id, ct);

        if (ext is null)
        {
            ext = new CorporateJobPositionLegacyExtension
            {
                CompanyId = request.CompanyId,
                CorporateJobPositionId = pos.Id,
                CreatedBy = actor
            };
            _dbContext.CorporateJobPositionLegacyExtensions.Add(ext);
        }

        ext.MinimumRequiredCount = request.MinimumRequiredCount;
        ext.DisplayOrder = request.DisplayOrder;
        ext.LegacyRiskLevelCode = request.RiskLevel?.Trim() ?? pos.RiskLevel;
        ext.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<JobPositionLegacyDto>.Success(new JobPositionLegacyDto(
            pos.Id,
            pos.CompanyId,
            pos.DepartmentId,
            pos.Title,
            ext.MinimumRequiredCount,
            ext.DisplayOrder,
            ext.LegacyRiskLevelCode,
            pos.Description,
            pos.Responsibilities,
            pos.RequiredSkills,
            pos.Status));
    }

    public async Task<Result<string>> DeleteJobPositionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0) return Result<string>.Failure("Empresa requerida.");
        var pos = await _dbContext.CorporateJobPositions
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (pos is null)
            return Result<string>.Failure("Puesto no encontrado.");

        bool usedInMasters = await _dbContext.EmployeeMasters
            .AnyAsync(e => e.CompanyId == companyId && e.PositionId == id && !e.IsDeleted, ct);
        bool usedInEmployees = await _dbContext.Employees
            .AnyAsync(e => e.CompanyId == companyId && !e.IsDeleted && e.JobTitle.ToUpper() == pos.Title.ToUpper(), ct);

        if (usedInMasters || usedInEmployees)
        {
            return Result<string>.Failure(
                "No se puede Eliminar el Registro. Puesto Utilizado en Trabajadores.",
                "POSITION_IN_USE");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        pos.IsDeleted = true;
        pos.DeletedAtUtc = DateTime.UtcNow;
        pos.DeletedBy = actor;
        pos.Status = "BAJA";

        var ext = await _dbContext.CorporateJobPositionLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.CorporateJobPositionId == id, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado");
    }
}
