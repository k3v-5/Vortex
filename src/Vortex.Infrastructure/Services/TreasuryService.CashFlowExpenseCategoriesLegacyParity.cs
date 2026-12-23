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

public partial class TreasuryService
{
    // =========================================================================
    // abcEgresosFlujoEfectivo.aspx
    // =========================================================================
    public async Task<Result<CashFlowExpenseCategoryLegacyDto>> SaveCashFlowExpenseCategoryLegacyAsync(SaveCashFlowExpenseCategoryLegacyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<CashFlowExpenseCategoryLegacyDto>.Failure("El nombre del egreso es requerido.");
        }

        CashFlowDisbursementCategoryRecord? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _context.CashFlowDisbursementCategoryRecords
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value && c.CompanyId == request.CompanyId, ct);

            if (item == null)
            {
                return Result<CashFlowExpenseCategoryLegacyDto>.Failure($"Categoría de egreso con ID {request.Id.Value} no encontrada.");
            }

            item.Nombre = request.Nombre.Trim().ToUpperInvariant();
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            item = new CashFlowDisbursementCategoryRecord
            {
                CompanyId = request.CompanyId,
                Nombre = request.Nombre.Trim().ToUpperInvariant(),
                Estatus = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _context.CashFlowDisbursementCategoryRecords.Add(item);
        }

        await _context.SaveChangesAsync(ct);

        var dto = new CashFlowExpenseCategoryLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Estatus,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<CashFlowExpenseCategoryLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteCashFlowExpenseCategoryLegacyAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        var item = await _context.CashFlowDisbursementCategoryRecords
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<string>.Failure($"Categoría de egreso {id} no encontrada.");
        }

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = user;
        item.Estatus = "INACTIVO";

        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Egreso eliminado correctamente.");
    }

    public async Task<Result<CashFlowExpenseCategoryLegacyDto>> GetCashFlowExpenseCategoryByIdLegacyAsync(int companyId, int id, CancellationToken ct = default)
    {
        var item = await _context.CashFlowDisbursementCategoryRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, ct);

        if (item == null)
        {
            return Result<CashFlowExpenseCategoryLegacyDto>.Failure($"Categoría de egreso {id} no encontrada.");
        }

        var dto = new CashFlowExpenseCategoryLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Estatus,
            item.CreatedAtUtc,
            item.CreatedBy
        );

        return Result<CashFlowExpenseCategoryLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<CashFlowExpenseCategoryLegacyDto>>> GetCashFlowExpenseCategoriesLegacyAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.CashFlowDisbursementCategoryRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Nombre)
            .Select(item => new CashFlowExpenseCategoryLegacyDto(
                item.Id,
                item.CompanyId,
                item.Nombre,
                item.Estatus,
                item.CreatedAtUtc,
                item.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CashFlowExpenseCategoryLegacyDto>>.Success(list);
    }
}
