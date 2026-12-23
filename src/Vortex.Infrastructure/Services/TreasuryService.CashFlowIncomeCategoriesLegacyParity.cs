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
    // abcIngresosFlujoEfectivo.aspx
    // =========================================================================
    public async Task<Result<CashFlowIncomeCategoryLegacyDto>> SaveCashFlowIncomeCategoryLegacyAsync(
        SaveCashFlowIncomeCategoryLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CashFlowIncomeCategoryLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<CashFlowIncomeCategoryLegacyDto>.Failure("El nombre del ingreso es requerido.");

        var normalized = request.Nombre.Trim().ToUpperInvariant();
        if (normalized.Length > 150)
            return Result<CashFlowIncomeCategoryLegacyDto>.Failure("El nombre del ingreso excede 150 caracteres.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        CashFlowIncomeCategoryRecord? item;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _context.CashFlowIncomeCategories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

            if (item == null)
                return Result<CashFlowIncomeCategoryLegacyDto>.Failure($"Categoría de ingreso con ID {request.Id.Value} no encontrada.");

            item.Nombre = normalized;
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }
        else
        {
            var duplicate = await _context.CashFlowIncomeCategories
                .IgnoreQueryFilters()
                .AsNoTracking()
                .AnyAsync(c => c.CompanyId == request.CompanyId && !c.IsDeleted && c.Nombre == normalized, ct);

            if (duplicate)
                return Result<CashFlowIncomeCategoryLegacyDto>.Failure($"Ya existe una categoría de ingreso activa con el nombre '{normalized}'.");

            item = new CashFlowIncomeCategoryRecord
            {
                CompanyId = request.CompanyId,
                Nombre = normalized,
                Estatus = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.CashFlowIncomeCategories.Add(item);
        }

        await _context.SaveChangesAsync(ct);

        return Result<CashFlowIncomeCategoryLegacyDto>.Success(new CashFlowIncomeCategoryLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Estatus,
            item.CreatedAtUtc,
            item.CreatedBy,
            "Ingreso registrado correctamente."));
    }

    public async Task<Result<string>> DeleteCashFlowIncomeCategoryLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador inválido.");

        var item = await _context.CashFlowIncomeCategories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (item == null)
            return Result<string>.Failure($"Categoría de ingreso {id} no encontrada.");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        item.Estatus = "INACTIVO";

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Ingreso eliminado correctamente.");
    }

    public async Task<Result<CashFlowIncomeCategoryLegacyDto>> GetCashFlowIncomeCategoryByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var item = await _context.CashFlowIncomeCategories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (item == null)
            return Result<CashFlowIncomeCategoryLegacyDto>.Failure($"Categoría de ingreso {id} no encontrada.");

        return Result<CashFlowIncomeCategoryLegacyDto>.Success(new CashFlowIncomeCategoryLegacyDto(
            item.Id,
            item.CompanyId,
            item.Nombre,
            item.Estatus,
            item.CreatedAtUtc,
            item.CreatedBy,
            string.Empty));
    }

    public async Task<Result<IReadOnlyList<CashFlowIncomeCategoryLegacyDto>>> GetCashFlowIncomeCategoriesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        var query = _context.CashFlowIncomeCategories
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(c => c.Nombre.Contains(term));
        }

        var items = await query
            .OrderBy(c => c.Nombre)
            .Select(c => new CashFlowIncomeCategoryLegacyDto(
                c.Id,
                c.CompanyId,
                c.Nombre,
                c.Estatus,
                c.CreatedAtUtc,
                c.CreatedBy,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CashFlowIncomeCategoryLegacyDto>>.Success(items);
    }
}
