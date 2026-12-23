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

public partial class PettyCashService
{
    public async Task<Result<IReadOnlyList<LegacyPettyCashCategoryDto>>> GetLegacyExpenseCategoriesAsync(
        int companyId,
        bool includeInactive = true,
        CancellationToken ct = default)
    {
        var query = _context.PettyCashExpenseCategories
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        var categories = await query.OrderBy(c => c.Id).ToListAsync(ct);
        var extensions = await _context.PettyCashExpenseCategoryLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted)
            .ToDictionaryAsync(e => e.PettyCashExpenseCategoryId, e => e.AccountingConceptName ?? string.Empty, ct);

        var list = categories.Select(c => new LegacyPettyCashCategoryDto(
            c.Id,
            c.CompanyId,
            c.CategoryCode,
            c.CategoryName,
            c.GeneralLedgerAccount,
            extensions.GetValueOrDefault(c.Id, string.Empty),
            c.IsActive)).ToList();

        return Result<IReadOnlyList<LegacyPettyCashCategoryDto>>.Success(list);
    }

    public async Task<Result<(string Message, LegacyPettyCashCategoryDto Data)>> SaveLegacyExpenseCategoryAsync(
        SaveLegacyPettyCashCategoryRequest dto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Concept))
            return Result<(string, LegacyPettyCashCategoryDto)>.Failure("El concepto es requerido.");

        var normalizedConcept = TruncateUpper(dto.Concept, 30);
        var normalizedAccount = string.IsNullOrWhiteSpace(dto.AccountingAccount)
            ? "6100-001-001"
            : TruncateUpper(dto.AccountingAccount, 20);
        var normalizedAccConcept = TruncateUpper(dto.AccountingConcept, 50);
        var performer = string.IsNullOrWhiteSpace(dto.User) ? "SYSTEM" : dto.User.Trim();

        PettyCashExpenseCategory entity;
        bool isUpdate = dto.Id > 0;

        if (isUpdate)
        {
            var existing = await _context.PettyCashExpenseCategories
                .FirstOrDefaultAsync(c => c.Id == dto.Id && c.CompanyId == dto.CompanyId && !c.IsDeleted, ct);

            if (existing == null)
                return Result<(string, LegacyPettyCashCategoryDto)>.Failure($"No se encontró la categoría {dto.Id}.");

            var code = string.IsNullOrWhiteSpace(dto.Code) ? existing.CategoryCode : TruncateUpper(dto.Code, 10);
            bool duplicateCode = await _context.PettyCashExpenseCategories
                .AnyAsync(c => c.CompanyId == dto.CompanyId && c.Id != dto.Id && c.CategoryCode == code && !c.IsDeleted, ct);
            if (duplicateCode)
                return Result<(string, LegacyPettyCashCategoryDto)>.Failure($"Ya existe la categoría con código '{code}'.");

            entity = existing;
            entity.CategoryCode = code;
            entity.UpdatedBy = performer;
        }
        else
        {
            var code = string.IsNullOrWhiteSpace(dto.Code)
                ? $"CC{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
                : TruncateUpper(dto.Code, 10);

            bool duplicateCode = await _context.PettyCashExpenseCategories
                .AnyAsync(c => c.CompanyId == dto.CompanyId && c.CategoryCode == code && !c.IsDeleted, ct);
            if (duplicateCode)
                return Result<(string, LegacyPettyCashCategoryDto)>.Failure($"Ya existe la categoría con código '{code}'.");

            entity = new PettyCashExpenseCategory
            {
                CompanyId = dto.CompanyId,
                CategoryCode = code,
                RequiresCfdiProof = true,
                CreatedBy = performer
            };
            _context.PettyCashExpenseCategories.Add(entity);
        }

        entity.CategoryName = normalizedConcept;
        entity.GeneralLedgerAccount = normalizedAccount;
        entity.IsActive = dto.IsActive;

        await _context.SaveChangesAsync(ct);

        var ext = await _context.PettyCashExpenseCategoryLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == dto.CompanyId && e.PettyCashExpenseCategoryId == entity.Id && !e.IsDeleted, ct);

        if (ext == null)
        {
            ext = new PettyCashExpenseCategoryLegacyExtension
            {
                CompanyId = dto.CompanyId,
                PettyCashExpenseCategoryId = entity.Id,
                AccountingConceptName = normalizedAccConcept,
                CreatedBy = performer
            };
            _context.PettyCashExpenseCategoryLegacyExtensions.Add(ext);
        }
        else
        {
            ext.AccountingConceptName = normalizedAccConcept;
            ext.UpdatedBy = performer;
        }

        await _context.SaveChangesAsync(ct);

        var response = new LegacyPettyCashCategoryDto(
            entity.Id,
            entity.CompanyId,
            entity.CategoryCode,
            entity.CategoryName,
            entity.GeneralLedgerAccount,
            ext.AccountingConceptName ?? string.Empty,
            entity.IsActive);

        var msg = isUpdate
            ? $"El registro <b>{entity.Id}</b> fue actualizado!."
            : $"El registro <b>{entity.Id}</b> fue Agregado!.";

        return Result<(string, LegacyPettyCashCategoryDto)>.Success((msg, response));
    }

    public async Task<Result<string>> DeleteLegacyExpenseCategoryAsync(
        int id,
        int companyId,
        string user = "SYSTEM",
        CancellationToken ct = default)
    {
        var existing = await _context.PettyCashExpenseCategories
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure($"No se encontró la categoría {id}.");

        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        existing.IsActive = false;
        existing.DeletedBy = performer;
        _context.PettyCashExpenseCategories.Remove(existing);

        var ext = await _context.PettyCashExpenseCategoryLegacyExtensions
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.PettyCashExpenseCategoryId == id && !e.IsDeleted, ct);
        if (ext != null)
        {
            ext.DeletedBy = performer;
            _context.PettyCashExpenseCategoryLegacyExtensions.Remove(ext);
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{id}</b> fue eliminado!.");
    }

    private static string TruncateUpper(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var clean = value.Trim().ToUpperInvariant();
        return clean.Length > maxLength ? clean[..maxLength] : clean;
    }
}
