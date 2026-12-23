using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<CorporateDepartmentLegacyDto>> GetDepartmentLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var dept = await _dbContext.CorporateDepartments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (dept == null)
        {
            return Result<CorporateDepartmentLegacyDto>.Failure($"Error al cargar datos :  {id} intente mas tarde o llame a soporte por favor.! ");
        }

        return Result<CorporateDepartmentLegacyDto>.Success(new CorporateDepartmentLegacyDto(
            dept.Id,
            dept.CompanyId,
            dept.Name,
            dept.Description,
            dept.Order,
            dept.Status,
            dept.CreatedAtUtc,
            dept.CreatedBy));
    }

    public async Task<Result<CorporateDepartmentLegacyDto>> SaveDepartmentLegacyAsync(
        SaveCorporateDepartmentLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<CorporateDepartmentLegacyDto>.Failure("La empresa es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<CorporateDepartmentLegacyDto>.Failure("Nombre es requerido.");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        string cleanName = request.Name.Trim();
        string cleanDesc = request.Description?.Trim() ?? string.Empty;
        string cleanStatus = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim();

        CorporateDepartment entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.CorporateDepartments
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<CorporateDepartmentLegacyDto>.Failure("No se pudo Guardar el Departamento, por favor contacte a soporte");
            }

            existing.Name = cleanName;
            existing.Description = cleanDesc;
            existing.Order = request.Order;
            existing.Status = cleanStatus;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new CorporateDepartment
            {
                CompanyId = request.CompanyId,
                Code = cleanName.Length > 10 ? cleanName[..10].ToUpperInvariant() : cleanName.ToUpperInvariant(),
                Name = cleanName,
                Description = cleanDesc,
                Order = request.Order,
                Status = cleanStatus,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _dbContext.CorporateDepartments.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CorporateDepartmentLegacyDto>.Success(new CorporateDepartmentLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Description,
            entity.Order,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy));
    }

    public async Task<Result<string>> DeleteDepartmentLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.CorporateDepartments
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se pudo Eliminar el Departamento, por favor contacte a soporte.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Inventario Eliminado.");
    }

    public async Task<PagedResult<CorporateDepartmentLegacyDto>> PickDepartmentsLegacyAsync(
        string? filter,
        int companyId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.CorporateDepartments
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(d => d.Name.Contains(term) || d.Description.Contains(term));
        }

        int total = await query.CountAsync(ct);
        var p = page > 0 ? page : 1;
        var ps = pageSize > 0 ? pageSize : 20;

        var items = await query
            .OrderBy(d => d.Order)
            .ThenBy(d => d.Name)
            .Skip((p - 1) * ps)
            .Take(ps)
            .Select(d => new CorporateDepartmentLegacyDto(
                d.Id,
                d.CompanyId,
                d.Name,
                d.Description,
                d.Order,
                d.Status,
                d.CreatedAtUtc,
                d.CreatedBy))
            .ToListAsync(ct);

        return new PagedResult<CorporateDepartmentLegacyDto>(items, total, p, ps);
    }
}
