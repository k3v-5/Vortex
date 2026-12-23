using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<PagedResult<LegacyDeductionDto>> GetLegacyDeductionsPagedAsync(
        int companyId,
        int page,
        int pageSize,
        string? filter,
        CancellationToken ct = default)
    {
        var query = _context.PayrollLegacyDeductionCatalogItems
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(d => d.Code.Contains(term) || d.Concept.Contains(term));
        }

        int total = await query.CountAsync(ct);
        var p = page > 0 ? page : 1;
        var ps = pageSize > 0 ? pageSize : 20;

        var items = await query
            .OrderBy(d => d.Code)
            .Skip((p - 1) * ps)
            .Take(ps)
            .Select(d => MapLegacyDeductionToDto(d))
            .ToListAsync(ct);

        return new PagedResult<LegacyDeductionDto>(items, total, p, ps);
    }

    public async Task<Result<LegacyDeductionDto>> GetLegacyDeductionByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var item = await _context.PayrollLegacyDeductionCatalogItems
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (item == null)
        {
            return Result<LegacyDeductionDto>.Failure("No se encontró el concepto de deducción solicitado.");
        }

        return Result<LegacyDeductionDto>.Success(MapLegacyDeductionToDto(item));
    }

    public async Task<Result<LegacyDeductionDto>> SaveLegacyDeductionAsync(
        SaveLegacyDeductionRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyDeductionDto>.Failure("La empresa es requerida.");
        }

        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result<LegacyDeductionDto>.Failure("El código es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Concept))
        {
            return Result<LegacyDeductionDto>.Failure("El concepto es requerido.");
        }

        if (request.IsGlobal && request.AmountOrRate <= 0)
        {
            return Result<LegacyDeductionDto>.Failure("Falta Monto / Porcentaje");
        }

        if (request.IsPercentage && (request.AmountOrRate < 0.00m || request.AmountOrRate > 100.00m))
        {
            return Result<LegacyDeductionDto>.Failure("Porcentaje no valido.");
        }

        string currentUser = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        PayrollLegacyDeductionCatalogItem entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _context.PayrollLegacyDeductionCatalogItems
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (existing == null)
            {
                return Result<LegacyDeductionDto>.Failure("No se pudo guardar, por favor contacte a soporte");
            }

            existing.Code = request.Code.Trim();
            existing.Concept = request.Concept.Trim();
            existing.IsFixed = request.IsFixed;
            existing.IsGlobal = request.IsGlobal;
            existing.IsPercentage = request.IsPercentage;
            existing.AmountOrRate = request.AmountOrRate;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = currentUser;
            entity = existing;
        }
        else
        {
            entity = new PayrollLegacyDeductionCatalogItem
            {
                CompanyId = request.CompanyId,
                Code = request.Code.Trim(),
                Concept = request.Concept.Trim(),
                IsFixed = request.IsFixed,
                IsGlobal = request.IsGlobal,
                IsPercentage = request.IsPercentage,
                AmountOrRate = request.AmountOrRate,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser
            };
            _context.PayrollLegacyDeductionCatalogItems.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<LegacyDeductionDto>.Success(MapLegacyDeductionToDto(entity));
    }

    public async Task<Result<string>> DeleteLegacyDeductionAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _context.PayrollLegacyDeductionCatalogItems
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("No se pudo eliminar, por favor contacte a soporte");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "ELIMINADO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado Correctamente");
    }

    public async Task<PagedResult<LegacyDeductionDto>> PickLegacyDeductionsAsync(
        string? filter,
        int companyId,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        return await GetLegacyDeductionsPagedAsync(companyId, page, pageSize, filter, ct);
    }

    private static LegacyDeductionDto MapLegacyDeductionToDto(PayrollLegacyDeductionCatalogItem d)
    {
        return new LegacyDeductionDto(
            d.Id,
            d.CompanyId,
            d.Code,
            d.Concept,
            d.IsFixed,
            d.IsGlobal,
            d.IsPercentage,
            d.AmountOrRate,
            d.Status,
            d.CreatedAtUtc,
            d.CreatedBy
        );
    }
}
