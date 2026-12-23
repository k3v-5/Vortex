using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<SystemModuleCatalogSummaryLegacyDto>> QuerySystemModulesCatalogLegacyAsync(
        int companyId,
        string? mainModule = null,
        string? subModule = null,
        string? optionName = null,
        string? componentName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SystemModuleCatalogSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SystemModuleCatalogLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(mainModule))
        {
            var term = mainModule.Trim();
            query = query.Where(x => x.MainModule.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(subModule))
        {
            var term = subModule.Trim();
            query = query.Where(x => x.SubModule.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(optionName))
        {
            var term = optionName.Trim();
            query = query.Where(x => x.OptionName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(componentName))
        {
            var term = componentName.Trim();
            query = query.Where(x => x.ComponentName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var rows = await query.OrderBy(x => x.MainModule).ThenBy(x => x.SubModule).ThenBy(x => x.OptionName).ToListAsync(ct);
        var items = rows.Select(MapModuleDto).ToList();
        var activeCount = items.Count(x => x.IsActive);
        var avgWeight = items.Count > 0 ? Math.Round(items.Average(x => x.WeightScore), 4) : 0m;

        return Result<SystemModuleCatalogSummaryLegacyDto>.Success(new SystemModuleCatalogSummaryLegacyDto(
            items.Count, activeCount, avgWeight, items));
    }

    public async Task<Result<SystemModuleCatalogLegacyDto>> UpsertSystemModuleCatalogLegacyAsync(
        UpsertSystemModuleCatalogLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSystemModuleCatalogLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SystemModuleCatalogLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = new SystemModuleCatalogLegacyRecord
        {
            CompanyId = request.CompanyId,
            MenuId = request.MenuId,
            MainModule = request.MainModule.Trim(),
            SubModule = request.SubModule.Trim(),
            OptionName = request.OptionName.Trim(),
            ComponentName = request.ComponentName.Trim(),
            AspxPath = request.AspxPath.Trim(),
            WeightScore = request.WeightScore,
            AssignedRolesSummary = request.AssignedRolesSummary.Trim(),
            IsActive = request.IsActive,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _dbContext.SystemModuleCatalogLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<SystemModuleCatalogLegacyDto>.Success(MapModuleDto(entity));
    }

    public async Task<Result<List<SystemPageAccessAuditLegacyDto>>> QuerySystemPageAccessAuditsLegacyAsync(
        int companyId,
        int? accessReportType = null,
        string? filter = null,
        string? username = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SystemPageAccessAuditLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (startDateUtc.HasValue && endDateUtc.HasValue && startDateUtc.Value > endDateUtc.Value)
            return Result<List<SystemPageAccessAuditLegacyDto>>.Failure("La fecha inicial no puede superar a la fecha final.", "INVALID_DATE_RANGE");

        var query = _dbContext.SystemPageAccessAuditLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (accessReportType.HasValue)
            query = query.Where(x => x.AccessReportType == accessReportType.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            query = query.Where(x =>
                x.ScreenAspxName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.MenuOptionName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.UserIpAddress.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(username))
        {
            var term = username.Trim();
            query = query.Where(x => x.Username.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (startDateUtc.HasValue)
            query = query.Where(x => x.AccessTimestampUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.AccessTimestampUtc <= endDateUtc.Value);

        var rows = await query.OrderByDescending(x => x.AccessTimestampUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SystemPageAccessAuditLegacyDto>>.Success(rows.Select(MapPageAuditDto).ToList());
    }

    public async Task<Result<SystemPageAccessAuditLegacyDto>> RecordSystemPageAccessAuditLegacyAsync(
        RecordSystemPageAccessAuditLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordSystemPageAccessAuditLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SystemPageAccessAuditLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = request.Username.Trim();
        var entity = new SystemPageAccessAuditLegacyRecord
        {
            CompanyId = request.CompanyId,
            AccessReportType = request.AccessReportType,
            ScreenAspxName = request.ScreenAspxName.Trim(),
            MenuOptionName = request.MenuOptionName.Trim(),
            Username = actor,
            UserIpAddress = request.UserIpAddress.Trim(),
            TicketId = request.TicketId,
            TicketClientId = request.TicketClientId,
            AccessTimestampUtc = request.AccessTimestampUtc == default ? DateTime.UtcNow : request.AccessTimestampUtc,
            DurationMs = request.DurationMs,
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _dbContext.SystemPageAccessAuditLegacyRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<SystemPageAccessAuditLegacyDto>.Success(MapPageAuditDto(entity));
    }

    private static SystemModuleCatalogLegacyDto MapModuleDto(SystemModuleCatalogLegacyRecord x) => new(
        x.Id, x.CompanyId, x.MenuId, x.MainModule, x.SubModule, x.OptionName, x.ComponentName,
        x.AspxPath, x.WeightScore, x.AssignedRolesSummary, x.IsActive,
        $"abcMenu.aspx?Id={x.MenuId}", $"pickMenuQuien.aspx?idMenu={x.MenuId}");

    private static SystemPageAccessAuditLegacyDto MapPageAuditDto(SystemPageAccessAuditLegacyRecord x)
    {
        var category = x.AccessReportType switch
        {
            1 => "Paginas Visitadas",
            2 => "Intentos Fallidos",
            _ => "Entradas al sistema"
        };
        var ticketRoute = x.TicketId > 0 ? $"pickTicket.aspx?id={x.TicketId}&pcli={x.TicketClientId}" : string.Empty;
        return new SystemPageAccessAuditLegacyDto(
            x.Id, x.CompanyId, x.AccessReportType, category, x.ScreenAspxName, x.MenuOptionName,
            x.Username, x.UserIpAddress, x.TicketId, x.TicketClientId, ticketRoute, x.AccessTimestampUtc, x.DurationMs);
    }
}
