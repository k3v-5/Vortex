using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FinancialStatementService
{
    public async Task<Result<List<GeneralBalanceAccountItemDto>>> GetGeneralBalanceItemsAsync(
        int companyId,
        string? group1 = null,
        CancellationToken ct = default)
    {

        var query = _dbContext.GeneralBalanceAccountItems
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(group1))
        {
            var g = group1.Trim().ToUpperInvariant();
            query = query.Where(x => x.Group1.ToUpper() == g);
        }

        var items = await query
            .OrderBy(x => x.Group1)
            .ThenBy(x => x.Order)
            .ThenBy(x => x.Name)
            .Select(x => new GeneralBalanceAccountItemDto(
                x.Id,
                x.CompanyId,
                x.Name,
                x.Group1,
                x.Group2,
                x.Group3,
                x.SumaResta,
                x.Order,
                x.Status,
                x.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<List<GeneralBalanceAccountItemDto>>.Success(items);
    }

    public async Task<Result<GeneralBalanceAccountItemDto>> GetGeneralBalanceItemByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var item = await _dbContext.GeneralBalanceAccountItems
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        if (item == null)
            return Result<GeneralBalanceAccountItemDto>.Failure("El registro no fue encontrado.", "FIN_BALANCE_NOT_FOUND");

        var dto = new GeneralBalanceAccountItemDto(
            item.Id,
            item.CompanyId,
            item.Name,
            item.Group1,
            item.Group2,
            item.Group3,
            item.SumaResta,
            item.Order,
            item.Status,
            item.CreatedAtUtc);

        return Result<GeneralBalanceAccountItemDto>.Success(dto);
    }

    public async Task<Result<GeneralBalanceAccountItemDto>> SaveGeneralBalanceItemAsync(
        int companyId,
        SaveGeneralBalanceItemCommand cmd,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(cmd.Group1) || string.IsNullOrWhiteSpace(cmd.Name))
        {
            return Result<GeneralBalanceAccountItemDto>.Failure("Es necesario guardar el Tipo y Nombre", "FIN_BALANCE_REQUIRED");
        }

        GeneralBalanceAccountItem entity;
        if (cmd.Id.HasValue && cmd.Id.Value > 0)
        {
            var existing = await _dbContext.GeneralBalanceAccountItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == cmd.Id.Value && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<GeneralBalanceAccountItemDto>.Failure("El registro no fue encontrado para actualizar.", "FIN_BALANCE_NOT_FOUND");

            entity = existing;
            entity.Name = cmd.Name.Trim();
            entity.Group1 = cmd.Group1.Trim();
            entity.Group2 = cmd.Group2.Trim();
            entity.Group3 = cmd.Group3?.Trim() ?? string.Empty;
            entity.SumaResta = cmd.SumaResta >= 0 ? 1 : -1;
            entity.Order = cmd.Order;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
        }
        else
        {
            entity = new GeneralBalanceAccountItem
            {
                CompanyId = companyId,
                Name = cmd.Name.Trim(),
                Group1 = cmd.Group1.Trim(),
                Group2 = cmd.Group2.Trim(),
                Group3 = cmd.Group3?.Trim() ?? string.Empty,
                SumaResta = cmd.SumaResta >= 0 ? 1 : -1,
                Order = cmd.Order,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user
            };
            _dbContext.GeneralBalanceAccountItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new GeneralBalanceAccountItemDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            entity.Group1,
            entity.Group2,
            entity.Group3,
            entity.SumaResta,
            entity.Order,
            entity.Status,
            entity.CreatedAtUtc);

        return Result<GeneralBalanceAccountItemDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteGeneralBalanceItemAsync(
        int id,
        string user,
        CancellationToken ct = default)
    {
        var item = await _dbContext.GeneralBalanceAccountItems
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        if (item == null)
            return Result<bool>.Failure("El registro no fue encontrado para eliminar.", "FIN_BALANCE_NOT_FOUND");

        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
