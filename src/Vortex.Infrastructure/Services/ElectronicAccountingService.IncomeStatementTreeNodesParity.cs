using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ElectronicAccountingService
{
    public async Task<Result<IncomeStatementSubtitleNodeDto>> SaveIncomeStatementSubtitleLegacyAsync(
        SaveIncomeStatementSubtitleRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.TitleNodeId <= 0)
            return Result<IncomeStatementSubtitleNodeDto>.Failure("Empresa y título requeridos.");

        if (string.IsNullOrWhiteSpace(request.SubtitleName))
            return Result<IncomeStatementSubtitleNodeDto>.Failure("Debe ingresar el nombre del subtítulo.");

        var titleExists = await _context.IncomeStatementTitleNodes
            .AnyAsync(t => t.Id == request.TitleNodeId && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);
        if (!titleExists)
            return Result<IncomeStatementSubtitleNodeDto>.Failure("Título padre no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        IncomeStatementSubtitleNode? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.IncomeStatementSubtitleNodes
                .FirstOrDefaultAsync(s => s.Id == request.Id.Value && s.CompanyId == request.CompanyId && s.TitleNodeId == request.TitleNodeId && !s.IsDeleted, ct);
            if (entity == null)
                return Result<IncomeStatementSubtitleNodeDto>.Failure("Subtítulo no encontrado.");

            entity.SubtitleName = request.SubtitleName.Trim();
            entity.SignMultiplier = request.SignMultiplier == -1 ? -1 : 1;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var maxOrder = await _context.IncomeStatementSubtitleNodes
                .Where(s => s.CompanyId == request.CompanyId && s.TitleNodeId == request.TitleNodeId && !s.IsDeleted)
                .Select(s => (int?)s.SortOrder)
                .MaxAsync(ct) ?? 0;

            entity = new IncomeStatementSubtitleNode
            {
                CompanyId = request.CompanyId,
                TitleNodeId = request.TitleNodeId,
                SubtitleName = request.SubtitleName.Trim(),
                SortOrder = maxOrder + 1,
                SignMultiplier = request.SignMultiplier == -1 ? -1 : 1,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.IncomeStatementSubtitleNodes.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var accounts = await _context.IncomeStatementAccountNodes
            .AsNoTracking()
            .Where(a => a.CompanyId == request.CompanyId && a.SubtitleNodeId == entity.Id && !a.IsDeleted)
            .OrderBy(a => a.SortOrder)
            .Select(a => new IncomeStatementAccountNodeDto(a.Id, a.SubtitleNodeId, a.AccountId, a.AccountNumber, a.AccountName, a.SortOrder, a.SignMultiplier))
            .ToListAsync(ct);

        return Result<IncomeStatementSubtitleNodeDto>.Success(
            new IncomeStatementSubtitleNodeDto(entity.Id, entity.TitleNodeId, entity.SubtitleName, entity.SortOrder, entity.SignMultiplier, accounts));
    }

    public async Task<Result<string>> DeleteIncomeStatementSubtitleLegacyAsync(
        int companyId,
        int subtitleId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || subtitleId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var subtitle = await _context.IncomeStatementSubtitleNodes
            .FirstOrDefaultAsync(s => s.Id == subtitleId && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (subtitle == null)
            return Result<string>.Failure("Subtítulo no encontrado.");

        subtitle.IsDeleted = true;
        subtitle.DeletedAtUtc = DateTime.UtcNow;
        subtitle.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Subtítulo eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<IncomeStatementSubtitleNodeDto>>> MoveIncomeStatementSubtitleLegacyAsync(
        int companyId,
        int subtitleId,
        string direction,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || subtitleId <= 0)
            return Result<IReadOnlyList<IncomeStatementSubtitleNodeDto>>.Failure("Identificadores inválidos.");

        var target = await _context.IncomeStatementSubtitleNodes
            .FirstOrDefaultAsync(s => s.Id == subtitleId && s.CompanyId == companyId && !s.IsDeleted, ct);
        if (target == null)
            return Result<IReadOnlyList<IncomeStatementSubtitleNodeDto>>.Failure("Subtítulo no encontrado.");

        var siblings = await _context.IncomeStatementSubtitleNodes
            .Where(s => s.CompanyId == companyId && s.TitleNodeId == target.TitleNodeId && !s.IsDeleted)
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .ToListAsync(ct);

        SwapOrder(siblings, subtitleId, direction, user, (x, order) => x.SortOrder = order, (x, u, d) => { x.UpdatedBy = u; x.UpdatedAtUtc = d; });
        await _context.SaveChangesAsync(ct);

        var dtos = siblings.OrderBy(s => s.SortOrder)
            .Select(s => new IncomeStatementSubtitleNodeDto(s.Id, s.TitleNodeId, s.SubtitleName, s.SortOrder, s.SignMultiplier, Array.Empty<IncomeStatementAccountNodeDto>()))
            .ToList();
        return Result<IReadOnlyList<IncomeStatementSubtitleNodeDto>>.Success(dtos);
    }

    public async Task<Result<IncomeStatementAccountNodeDto>> AddIncomeStatementAccountLegacyAsync(
        AddIncomeStatementAccountRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.SubtitleNodeId <= 0)
            return Result<IncomeStatementAccountNodeDto>.Failure("Empresa y subtítulo requeridos.");

        if (string.IsNullOrWhiteSpace(request.AccountNumber))
            return Result<IncomeStatementAccountNodeDto>.Failure("Cuenta contable requerida.");

        var subtitleExists = await _context.IncomeStatementSubtitleNodes
            .AnyAsync(s => s.Id == request.SubtitleNodeId && s.CompanyId == request.CompanyId && !s.IsDeleted, ct);
        if (!subtitleExists)
            return Result<IncomeStatementAccountNodeDto>.Failure("Subtítulo no encontrado.");

        var duplicate = await _context.IncomeStatementAccountNodes
            .AnyAsync(a => a.CompanyId == request.CompanyId && a.SubtitleNodeId == request.SubtitleNodeId && a.AccountNumber == request.AccountNumber.Trim() && !a.IsDeleted, ct);
        if (duplicate)
            return Result<IncomeStatementAccountNodeDto>.Failure("La cuenta ya se encuentra asignada a este subtítulo.");

        var maxOrder = await _context.IncomeStatementAccountNodes
            .Where(a => a.CompanyId == request.CompanyId && a.SubtitleNodeId == request.SubtitleNodeId && !a.IsDeleted)
            .Select(a => (int?)a.SortOrder)
            .MaxAsync(ct) ?? 0;

        var entity = new IncomeStatementAccountNode
        {
            CompanyId = request.CompanyId,
            SubtitleNodeId = request.SubtitleNodeId,
            AccountId = request.AccountId,
            AccountNumber = request.AccountNumber.Trim(),
            AccountName = string.IsNullOrWhiteSpace(request.AccountName) ? request.AccountNumber.Trim() : request.AccountName.Trim(),
            SortOrder = maxOrder + 1,
            SignMultiplier = request.SignMultiplier == -1 ? -1 : 1,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.IncomeStatementAccountNodes.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<IncomeStatementAccountNodeDto>.Success(
            new IncomeStatementAccountNodeDto(entity.Id, entity.SubtitleNodeId, entity.AccountId, entity.AccountNumber, entity.AccountName, entity.SortOrder, entity.SignMultiplier));
    }

    public async Task<Result<string>> DeleteIncomeStatementAccountLegacyAsync(
        int companyId,
        int accountNodeId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || accountNodeId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var node = await _context.IncomeStatementAccountNodes
            .FirstOrDefaultAsync(a => a.Id == accountNodeId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (node == null)
            return Result<string>.Failure("Cuenta no encontrada en el subtítulo.");

        node.IsDeleted = true;
        node.DeletedAtUtc = DateTime.UtcNow;
        node.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Cuenta eliminada del subtítulo.");
    }

    public async Task<Result<IReadOnlyList<IncomeStatementAccountNodeDto>>> MoveIncomeStatementAccountLegacyAsync(
        int companyId,
        int accountNodeId,
        string direction,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || accountNodeId <= 0)
            return Result<IReadOnlyList<IncomeStatementAccountNodeDto>>.Failure("Identificadores inválidos.");

        var target = await _context.IncomeStatementAccountNodes
            .FirstOrDefaultAsync(a => a.Id == accountNodeId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (target == null)
            return Result<IReadOnlyList<IncomeStatementAccountNodeDto>>.Failure("Cuenta no encontrada.");

        var siblings = await _context.IncomeStatementAccountNodes
            .Where(a => a.CompanyId == companyId && a.SubtitleNodeId == target.SubtitleNodeId && !a.IsDeleted)
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Id)
            .ToListAsync(ct);

        SwapOrder(siblings, accountNodeId, direction, user, (x, order) => x.SortOrder = order, (x, u, d) => { x.UpdatedBy = u; x.UpdatedAtUtc = d; });
        await _context.SaveChangesAsync(ct);

        var dtos = siblings.OrderBy(a => a.SortOrder)
            .Select(a => new IncomeStatementAccountNodeDto(a.Id, a.SubtitleNodeId, a.AccountId, a.AccountNumber, a.AccountName, a.SortOrder, a.SignMultiplier))
            .ToList();
        return Result<IReadOnlyList<IncomeStatementAccountNodeDto>>.Success(dtos);
    }

    public async Task<Result<IncomeStatementRelatedTitleDto>> AddIncomeStatementRelatedTitleLegacyAsync(
        AddIncomeStatementRelatedTitleRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.TitleNodeId <= 0 || request.RelatedTitleNodeId <= 0)
            return Result<IncomeStatementRelatedTitleDto>.Failure("Títulos requeridos.");

        if (request.TitleNodeId == request.RelatedTitleNodeId)
            return Result<IncomeStatementRelatedTitleDto>.Failure("Un título no puede relacionarse consigo mismo.");

        var parentTitle = await _context.IncomeStatementTitleNodes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TitleNodeId && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);
        var relatedTitle = await _context.IncomeStatementTitleNodes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.RelatedTitleNodeId && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);

        if (parentTitle == null || relatedTitle == null)
            return Result<IncomeStatementRelatedTitleDto>.Failure("Uno o ambos títulos no pertenecen a la empresa.");

        var entity = new IncomeStatementRelatedTitleLink
        {
            CompanyId = request.CompanyId,
            TitleNodeId = request.TitleNodeId,
            RelatedTitleNodeId = request.RelatedTitleNodeId,
            OperatorSymbol = request.OperatorSymbol == "-" ? "-" : "+",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _context.IncomeStatementRelatedTitleLinks.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<IncomeStatementRelatedTitleDto>.Success(
            new IncomeStatementRelatedTitleDto(entity.Id, entity.TitleNodeId, entity.RelatedTitleNodeId, relatedTitle.TitleName, entity.OperatorSymbol));
    }

    public async Task<Result<string>> DeleteIncomeStatementRelatedTitleLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || linkId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var link = await _context.IncomeStatementRelatedTitleLinks
            .FirstOrDefaultAsync(l => l.Id == linkId && l.CompanyId == companyId && !l.IsDeleted, ct);
        if (link == null)
            return Result<string>.Failure("Relación de título no encontrada.");

        link.IsDeleted = true;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Relación de título eliminada.");
    }

    private static void SwapOrder<T>(
        List<T> ordered,
        int targetId,
        string direction,
        string user,
        Action<T, int> setOrder,
        Action<T, string, DateTime> touch) where T : Entity<int>
    {
        for (var i = 0; i < ordered.Count; i++)
            setOrder(ordered[i], i + 1);

        var idx = ordered.FindIndex(x => x.Id == targetId);
        if (idx < 0)
            return;

        var isUp = string.Equals(direction, "UP", StringComparison.OrdinalIgnoreCase);
        var swapIdx = isUp ? idx - 1 : idx + 1;
        if (swapIdx < 0 || swapIdx >= ordered.Count)
            return;

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        setOrder(ordered[idx], swapIdx + 1);
        setOrder(ordered[swapIdx], idx + 1);
        touch(ordered[idx], actor, now);
        touch(ordered[swapIdx], actor, now);
    }
}
