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

public partial class ElectronicAccountingService
{
    public async Task<Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>> SaveIncomeStatementNamedConfigurationLegacyAsync(
        SaveIncomeStatementLayoutConfigurationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0)
            return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.ConfigurationName))
            return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Failure(
                "Debe ingresar un nombre para su configuracion, intentelo nuevamente.");

        var saved = await SaveIncomeStatementLayoutConfigurationLegacyAsync(request, ct);
        if (!saved.IsSuccess)
            return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Failure(saved.Error);

        return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Success(
            ("Se ha guardado la configuracion.", saved.Value!));
    }

    public async Task<Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>> DuplicateIncomeStatementConfigurationLegacyAsync(
        int companyId,
        int configurationId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || configurationId <= 0)
            return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Failure("Empresa y configuración requeridas.");

        var source = await _context.IncomeStatementLayoutConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == configurationId && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (source == null)
            return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Failure("Configuración no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var copyConfig = new IncomeStatementLayoutConfiguration
        {
            CompanyId = companyId,
            ConfigurationName = $"{source.ConfigurationName} (Copia)",
            ReportLegend = source.ReportLegend,
            CompareAgainstBudget = source.CompareAgainstBudget,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.IncomeStatementLayoutConfigurations.Add(copyConfig);
        await _context.SaveChangesAsync(ct);

        var sourceTitles = await _context.IncomeStatementTitleNodes
            .Include(t => t.Subtitles)
                .ThenInclude(s => s.Accounts)
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ConfigurationId == configurationId && !t.IsDeleted)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(ct);

        var titleIdMap = new Dictionary<int, IncomeStatementTitleNode>();
        foreach (var srcTitle in sourceTitles)
        {
            var newTitle = new IncomeStatementTitleNode
            {
                CompanyId = companyId,
                ConfigurationId = copyConfig.Id,
                TitleName = srcTitle.TitleName,
                SortOrder = srcTitle.SortOrder,
                MajorCategoryId = srcTitle.MajorCategoryId,
                IncludeRelatedTitles = srcTitle.IncludeRelatedTitles,
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            foreach (var srcSub in srcTitle.Subtitles.Where(s => !s.IsDeleted).OrderBy(s => s.SortOrder))
            {
                var newSub = new IncomeStatementSubtitleNode
                {
                    CompanyId = companyId,
                    SubtitleName = srcSub.SubtitleName,
                    SortOrder = srcSub.SortOrder,
                    SignMultiplier = srcSub.SignMultiplier,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                foreach (var srcAcc in srcSub.Accounts.Where(a => !a.IsDeleted).OrderBy(a => a.SortOrder))
                {
                    newSub.Accounts.Add(new IncomeStatementAccountNode
                    {
                        CompanyId = companyId,
                        AccountId = srcAcc.AccountId,
                        AccountNumber = srcAcc.AccountNumber,
                        AccountName = srcAcc.AccountName,
                        SortOrder = srcAcc.SortOrder,
                        SignMultiplier = srcAcc.SignMultiplier,
                        CreatedAtUtc = now,
                        CreatedBy = actor
                    });
                }
                newTitle.Subtitles.Add(newSub);
            }

            titleIdMap[srcTitle.Id] = newTitle;
            _context.IncomeStatementTitleNodes.Add(newTitle);
        }

        await _context.SaveChangesAsync(ct);

        var sourceLinks = await _context.IncomeStatementRelatedTitleLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && titleIdMap.Keys.Contains(l.TitleNodeId) && !l.IsDeleted)
            .ToListAsync(ct);

        foreach (var link in sourceLinks)
        {
            if (titleIdMap.TryGetValue(link.TitleNodeId, out var newParent) &&
                titleIdMap.TryGetValue(link.RelatedTitleNodeId, out var newTarget))
            {
                _context.IncomeStatementRelatedTitleLinks.Add(new IncomeStatementRelatedTitleLink
                {
                    CompanyId = companyId,
                    TitleNodeId = newParent.Id,
                    RelatedTitleNodeId = newTarget.Id,
                    OperatorSymbol = link.OperatorSymbol,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                });
            }
        }
        await _context.SaveChangesAsync(ct);

        var dto = new IncomeStatementLayoutConfigurationLegacyDto(
            copyConfig.Id,
            copyConfig.CompanyId,
            copyConfig.ConfigurationName,
            copyConfig.ReportLegend,
            copyConfig.CompareAgainstBudget,
            copyConfig.CreatedAtUtc,
            copyConfig.CreatedBy);

        return Result<(string Message, IncomeStatementLayoutConfigurationLegacyDto Data)>.Success(
            ("Se ha duplicado correctamente la configuracion.", dto));
    }

    public async Task<Result<IncomeStatementTreeConfigurationDto>> GetIncomeStatementTreeLegacyAsync(
        int companyId,
        int configurationId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || configurationId <= 0)
            return Result<IncomeStatementTreeConfigurationDto>.Failure("Empresa y configuración requeridas.");

        var config = await _context.IncomeStatementLayoutConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == configurationId && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (config == null)
            return Result<IncomeStatementTreeConfigurationDto>.Failure("Configuración no encontrada.");

        var titles = await LoadOrderedTitlesAsync(companyId, configurationId, ct);
        return Result<IncomeStatementTreeConfigurationDto>.Success(
            new IncomeStatementTreeConfigurationDto(config.Id, config.CompanyId, config.ConfigurationName, titles));
    }

    public async Task<Result<IncomeStatementTitleNodeDto>> SaveIncomeStatementTitleLegacyAsync(
        SaveIncomeStatementTitleRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.ConfigurationId <= 0)
            return Result<IncomeStatementTitleNodeDto>.Failure("Empresa y configuración requeridas.");

        if (string.IsNullOrWhiteSpace(request.TitleName))
            return Result<IncomeStatementTitleNodeDto>.Failure("Debe ingresar el nombre del título.");

        var configExists = await _context.IncomeStatementLayoutConfigurations
            .AnyAsync(c => c.Id == request.ConfigurationId && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
        if (!configExists)
            return Result<IncomeStatementTitleNodeDto>.Failure("Configuración no encontrada.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        IncomeStatementTitleNode? entity;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.IncomeStatementTitleNodes
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == request.CompanyId && t.ConfigurationId == request.ConfigurationId && !t.IsDeleted, ct);
            if (entity == null)
                return Result<IncomeStatementTitleNodeDto>.Failure("Título no encontrado.");

            entity.TitleName = request.TitleName.Trim();
            entity.MajorCategoryId = request.MajorCategoryId;
            entity.IncludeRelatedTitles = request.IncludeRelatedTitles;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var maxOrder = await _context.IncomeStatementTitleNodes
                .Where(t => t.CompanyId == request.CompanyId && t.ConfigurationId == request.ConfigurationId && !t.IsDeleted)
                .Select(t => (int?)t.SortOrder)
                .MaxAsync(ct) ?? 0;

            entity = new IncomeStatementTitleNode
            {
                CompanyId = request.CompanyId,
                ConfigurationId = request.ConfigurationId,
                TitleName = request.TitleName.Trim(),
                SortOrder = maxOrder + 1,
                MajorCategoryId = request.MajorCategoryId,
                IncludeRelatedTitles = request.IncludeRelatedTitles,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.IncomeStatementTitleNodes.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        var loaded = (await LoadOrderedTitlesAsync(request.CompanyId, request.ConfigurationId, ct))
            .First(t => t.Id == entity.Id);
        return Result<IncomeStatementTitleNodeDto>.Success(loaded);
    }

    public async Task<Result<string>> DeleteIncomeStatementTitleLegacyAsync(
        int companyId,
        int titleId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || titleId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var title = await _context.IncomeStatementTitleNodes
            .FirstOrDefaultAsync(t => t.Id == titleId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (title == null)
            return Result<string>.Failure("Título no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        title.IsDeleted = true;
        title.DeletedAtUtc = now;
        title.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Título eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<IncomeStatementTitleNodeDto>>> MoveIncomeStatementTitleLegacyAsync(
        int companyId,
        int titleId,
        string direction,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || titleId <= 0)
            return Result<IReadOnlyList<IncomeStatementTitleNodeDto>>.Failure("Identificadores inválidos.");

        var target = await _context.IncomeStatementTitleNodes
            .FirstOrDefaultAsync(t => t.Id == titleId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (target == null)
            return Result<IReadOnlyList<IncomeStatementTitleNodeDto>>.Failure("Título no encontrado.");

        var siblings = await _context.IncomeStatementTitleNodes
            .Where(t => t.CompanyId == companyId && t.ConfigurationId == target.ConfigurationId && !t.IsDeleted)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Id)
            .ToListAsync(ct);

        SwapOrder(siblings, titleId, direction, user, (x, order) => x.SortOrder = order, (x, u, d) => { x.UpdatedBy = u; x.UpdatedAtUtc = d; });
        await _context.SaveChangesAsync(ct);

        var loaded = await LoadOrderedTitlesAsync(companyId, target.ConfigurationId, ct);
        return Result<IReadOnlyList<IncomeStatementTitleNodeDto>>.Success(loaded);
    }

    private async Task<IReadOnlyList<IncomeStatementTitleNodeDto>> LoadOrderedTitlesAsync(
        int companyId,
        int configurationId,
        CancellationToken ct)
    {
        var titles = await _context.IncomeStatementTitleNodes
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ConfigurationId == configurationId && !t.IsDeleted)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Id)
            .ToListAsync(ct);

        var titleIds = titles.Select(t => t.Id).ToList();
        var titleNames = titles.ToDictionary(t => t.Id, t => t.TitleName);

        var subtitles = await _context.IncomeStatementSubtitleNodes
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && titleIds.Contains(s.TitleNodeId) && !s.IsDeleted)
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .ToListAsync(ct);

        var subIds = subtitles.Select(s => s.Id).ToList();
        var accounts = await _context.IncomeStatementAccountNodes
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && subIds.Contains(a.SubtitleNodeId) && !a.IsDeleted)
            .OrderBy(a => a.SortOrder)
            .ThenBy(a => a.Id)
            .ToListAsync(ct);

        var relatedLinks = await _context.IncomeStatementRelatedTitleLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && titleIds.Contains(l.TitleNodeId) && !l.IsDeleted)
            .ToListAsync(ct);

        return titles.Select(t => new IncomeStatementTitleNodeDto(
            t.Id,
            t.ConfigurationId,
            t.TitleName,
            t.SortOrder,
            t.MajorCategoryId,
            t.IncludeRelatedTitles,
            subtitles.Where(s => s.TitleNodeId == t.Id).Select(s => new IncomeStatementSubtitleNodeDto(
                s.Id,
                s.TitleNodeId,
                s.SubtitleName,
                s.SortOrder,
                s.SignMultiplier,
                accounts.Where(a => a.SubtitleNodeId == s.Id).Select(a => new IncomeStatementAccountNodeDto(
                    a.Id, a.SubtitleNodeId, a.AccountId, a.AccountNumber, a.AccountName, a.SortOrder, a.SignMultiplier)).ToList()
            )).ToList(),
            relatedLinks.Where(l => l.TitleNodeId == t.Id).Select(l => new IncomeStatementRelatedTitleDto(
                l.Id,
                l.TitleNodeId,
                l.RelatedTitleNodeId,
                titleNames.TryGetValue(l.RelatedTitleNodeId, out var rName) ? rName : string.Empty,
                l.OperatorSymbol)).ToList()
        )).ToList();
    }
}
