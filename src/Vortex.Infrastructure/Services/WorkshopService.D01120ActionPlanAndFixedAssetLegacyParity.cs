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

public partial class WorkshopService
{
    private const string StatusToDevelop = "Por Desarrollar";
    private const string StatusDeveloping = "Desarrollando";
    private const string StatusFinished = "Finalizado";

    public async Task<Result<ActionPlanKanbanBoardDto>> GetActionPlanKanbanBoardLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ActionPlanKanbanBoardDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var cards = await _dbContext.WorkshopActionPlanKanbanRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.StatusReg)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var mapped = cards.Select(MapActionPlanCardDto).ToList();
        return Result<ActionPlanKanbanBoardDto>.Success(new ActionPlanKanbanBoardDto(
            ToDevelop: mapped.Where(c => string.Equals(c.Status, StatusToDevelop, StringComparison.OrdinalIgnoreCase)).ToList(),
            Developing: mapped.Where(c => string.Equals(c.Status, StatusDeveloping, StringComparison.OrdinalIgnoreCase)).ToList(),
            Finished: mapped.Where(c => string.Equals(c.Status, StatusFinished, StringComparison.OrdinalIgnoreCase)).ToList()));
    }

    public async Task<Result<ActionPlanKanbanCardDto>> CreateActionPlanKanbanCardLegacyAsync(
        int companyId,
        CreateActionPlanKanbanCardRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ActionPlanKanbanCardDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ActionPlanKanbanCardDto>.Failure("Nombre requerido.", "VALIDATION_ERROR");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        string normalizedStatus = request.Status is StatusToDevelop or StatusDeveloping or StatusFinished
            ? request.Status
            : StatusToDevelop;

        var entity = new WorkshopActionPlanKanbanRecord
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Status = normalizedStatus,
            SubStatus = request.SubStatus?.Trim() ?? string.Empty,
            StatusReg = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = actor
        };

        _dbContext.WorkshopActionPlanKanbanRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ActionPlanKanbanCardDto>.Success(MapActionPlanCardDto(entity));
    }

    public async Task<Result<ActionPlanKanbanCardDto>> TransitionActionPlanKanbanCardLegacyAsync(
        int companyId,
        TransitionActionPlanKanbanCardRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.Id <= 0)
            return Result<ActionPlanKanbanCardDto>.Failure("Identificador o empresa inválidos.", "VALIDATION_ERROR");

        var entity = await _dbContext.WorkshopActionPlanKanbanRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<ActionPlanKanbanCardDto>.Failure("Plan de acción no encontrado.", "NOT_FOUND");

        string dir = request.Direction.Trim().ToUpperInvariant();
        string? nextStatus = (entity.Status, dir) switch
        {
            (StatusToDevelop, ">>" or "NEXT" or "FORWARD") => StatusDeveloping,
            (StatusDeveloping, "<<" or "PREV" or "BACK") => StatusToDevelop,
            (StatusDeveloping, ">>" or "NEXT" or "FORWARD") => StatusFinished,
            (StatusFinished, "<<" or "PREV" or "BACK") => StatusDeveloping,
            _ => null
        };

        if (nextStatus == null)
            return Result<ActionPlanKanbanCardDto>.Failure(
                $"Transición Kanban no permitida desde '{entity.Status}' con dirección '{request.Direction}'.",
                "INVALID_TRANSITION");

        entity.Status = nextStatus;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<ActionPlanKanbanCardDto>.Success(MapActionPlanCardDto(entity));
    }

    public async Task<Result<IReadOnlyList<FixedAssetTemplateBrowserRowDto>>> ListFixedAssetTemplatesBrowserLegacyAsync(
        int companyId,
        string? filtro = null,
        string? assetType = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FixedAssetTemplateBrowserRowDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.AccountingFixedAssetTemplateRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            string f = filtro.Trim();
            query = query.Where(x => x.Code.Contains(f) || x.Description.Contains(f) || x.AccountingTemplate.Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(assetType) && !string.Equals(assetType, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string at = assetType.Trim();
            query = query.Where(x => x.AssetType == at);
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            bool activeFilter = string.Equals(status, "ACTIVO", StringComparison.OrdinalIgnoreCase) || status == "1";
            query = query.Where(x => x.StatusReg == activeFilter);
        }

        var list = await query
            .OrderBy(x => x.Code)
            .ThenByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<FixedAssetTemplateBrowserRowDto>>.Success(list.Select(MapFixedAssetTemplateDto).ToList());
    }

    public async Task<Result<FixedAssetTemplateBrowserRowDto>> SaveFixedAssetTemplateLegacyAsync(
        int companyId,
        SaveFixedAssetTemplateRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FixedAssetTemplateBrowserRowDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Description))
            return Result<FixedAssetTemplateBrowserRowDto>.Failure("Código y descripción son requeridos.", "VALIDATION_ERROR");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        decimal bookValue = Math.Max(request.ResidualValue, request.OriginalAcquisitionCost - request.AccumulatedDepreciation);

        AccountingFixedAssetTemplateRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.AccountingFixedAssetTemplateRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<FixedAssetTemplateBrowserRowDto>.Failure("Activo fijo no encontrado.", "NOT_FOUND");
            entity = existing;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new AccountingFixedAssetTemplateRecord
            {
                CompanyId = companyId,
                StatusReg = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.AccountingFixedAssetTemplateRecords.Add(entity);
        }

        entity.Code = request.Code.Trim();
        entity.Description = request.Description.Trim();
        entity.AssetType = string.IsNullOrWhiteSpace(request.AssetType) ? "MAQUINARIA" : request.AssetType.Trim();
        entity.AnnualDepreciationRate = request.AnnualDepreciationRate;
        entity.AccountingTemplate = request.AccountingTemplate?.Trim() ?? string.Empty;
        entity.OriginalAcquisitionCost = request.OriginalAcquisitionCost;
        entity.ResidualValue = request.ResidualValue;
        entity.AccumulatedDepreciation = request.AccumulatedDepreciation;
        entity.CurrentBookValue = bookValue;

        await _dbContext.SaveChangesAsync(ct);
        return Result<FixedAssetTemplateBrowserRowDto>.Success(MapFixedAssetTemplateDto(entity));
    }

    private static ActionPlanKanbanCardDto MapActionPlanCardDto(WorkshopActionPlanKanbanRecord x) => new(
        x.Id, x.CompanyId, x.Name, x.Description, x.Status, x.SubStatus, x.StatusReg, x.CreatedAtUtc);

    private static FixedAssetTemplateBrowserRowDto MapFixedAssetTemplateDto(AccountingFixedAssetTemplateRecord x) => new(
        x.Id, x.CompanyId, x.Code, x.Description, x.AssetType, x.AnnualDepreciationRate,
        x.AccountingTemplate, x.OriginalAcquisitionCost, x.ResidualValue,
        x.AccumulatedDepreciation, x.CurrentBookValue, x.StatusReg);
}
