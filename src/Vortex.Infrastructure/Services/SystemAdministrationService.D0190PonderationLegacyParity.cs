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

public partial class SystemAdministrationService
{
    private const int PonderationBatchSize = 300;
    private const string PonderationRequiredCompanyError = "Empresa requerida.";
    private const string InvalidPointsError = "Los puntos deben ser un número entre 1 y 10.";
    private const string EmptyClassificationError = "Las clasificaciones no pueden estar vacías.";

    public async Task<Result<IReadOnlyList<ScreenPonderationClassificationDto>>> GetPonderationClassificationsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ScreenPonderationClassificationDto>>.Failure(PonderationRequiredCompanyError);

        var items = await _dbContext.ScreenPonderationClassificationCatalogs
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.IsActive)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Code)
            .Select(c => new ScreenPonderationClassificationDto(c.Id, c.CompanyId, c.Code, c.Name, c.Description, c.SortOrder, c.IsActive))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ScreenPonderationClassificationDto>>.Success(items);
    }

    public async Task<Result<ScreenPonderationClassificationDto>> SavePonderationClassificationLegacyAsync(
        SaveScreenPonderationClassificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<ScreenPonderationClassificationDto>.Failure(PonderationRequiredCompanyError);

        var code = (request.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(code))
            return Result<ScreenPonderationClassificationDto>.Failure("La clave de clasificación es requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ScreenPonderationClassificationDto>.Failure("El nombre de clasificación es requerido.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var existing = await _dbContext.ScreenPonderationClassificationCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Code == code, cancellationToken);

        if (existing != null)
        {
            existing.Name = request.Name.Trim();
            existing.Description = request.Description?.Trim();
            existing.SortOrder = request.SortOrder > 0 ? request.SortOrder : existing.SortOrder;
            existing.IsActive = true;
            existing.IsDeleted = false;
            existing.DeletedAtUtc = null;
            existing.DeletedBy = null;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
        }
        else
        {
            existing = new ScreenPonderationClassificationCatalog
            {
                CompanyId = request.CompanyId,
                Code = code,
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                SortOrder = request.SortOrder > 0 ? request.SortOrder : 1,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.ScreenPonderationClassificationCatalogs.Add(existing);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ScreenPonderationClassificationDto>.Success(new ScreenPonderationClassificationDto(
            existing.Id, existing.CompanyId, existing.Code, existing.Name, existing.Description, existing.SortOrder, existing.IsActive));
    }

    public async Task<Result<PagedResult<ScreenPonderationLegacyRowDto>>> SearchScreenPonderationsLegacyAsync(
        SearchScreenPonderationsLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<PagedResult<ScreenPonderationLegacyRowDto>>.Failure(PonderationRequiredCompanyError);

        int pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
        int pageSize = request.PageSize <= 0 ? 100 : Math.Min(request.PageSize, 500);

        var query = _dbContext.ScreenPonderationWeights
            .AsNoTracking()
            .Where(w => w.CompanyId == request.CompanyId);

        if (!string.IsNullOrWhiteSpace(request.GrandparentFilter))
        {
            var f = request.GrandparentFilter.Trim().ToLower();
            query = query.Where(w => w.MenuGrandparentName.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(request.ParentFilter))
        {
            var f = request.ParentFilter.Trim().ToLower();
            query = query.Where(w => w.MenuParentName.ToLower().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(request.OptionFilter))
        {
            var f = request.OptionFilter.Trim().ToLower();
            query = query.Where(w => w.MenuOptionName.ToLower().Contains(f) || w.ScreenReference.ToLower().Contains(f));
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(w => w.MenuGrandparentName)
            .ThenBy(w => w.MenuParentName)
            .ThenBy(w => w.MenuOptionName)
            .ThenBy(w => w.SystemModuleId)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(w => MapToLegacyRowDto(w))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<ScreenPonderationLegacyRowDto>>.Success(
            PagedResult<ScreenPonderationLegacyRowDto>.Create(items, totalCount, pageIndex, pageSize));
    }

    public async Task<Result<ScreenPonderationLegacyRowDto>> SaveScreenPonderationRowLegacyAsync(
        SaveScreenPonderationRowLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<ScreenPonderationLegacyRowDto>.Failure(PonderationRequiredCompanyError);
        if (request.SystemModuleId <= 0)
            return Result<ScreenPonderationLegacyRowDto>.Failure("El identificador de módulo es requerido.");
        if (request.PonderationPoints < 1 || request.PonderationPoints > 10)
            return Result<ScreenPonderationLegacyRowDto>.Failure(InvalidPointsError);

        var validCodes = await LoadValidClassificationCodesAsync(request.CompanyId, cancellationToken);
        var formattedResult = ValidateAndFormatClassifications(request.ClassificationCsv, validCodes);
        if (!formattedResult.IsSuccess)
            return Result<ScreenPonderationLegacyRowDto>.Failure(formattedResult.Error);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await UpsertPonderationWeightAsync(
            request.CompanyId,
            request.SystemModuleId,
            request.PonderationPoints,
            formattedResult.Value,
            request.ScreenReference,
            request.MenuGrandparentName,
            request.MenuParentName,
            request.MenuOptionName,
            request.FunctionalArea,
            request.ResponsiblePerson,
            actor,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ScreenPonderationLegacyRowDto>.Success(MapToLegacyRowDto(entity));
    }

    public async Task<Result<SaveScreenPonderationsBatchResultDto>> SaveScreenPonderationsBatchLegacyAsync(
        SaveScreenPonderationsBatchLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure(PonderationRequiredCompanyError);
        if (request.Items == null || request.Items.Count == 0)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure("Por favor seleccione al menos un registro.");

        var validCodes = await LoadValidClassificationCodesAsync(request.CompanyId, cancellationToken);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        int processed = 0;
        int skipped = 0;

        foreach (var item in request.Items)
        {
            if (item.SystemModuleId <= 0 || item.PonderationPoints < 1 || item.PonderationPoints > 10)
            {
                skipped++;
                continue;
            }

            var formatted = ValidateAndFormatClassifications(item.ClassificationCsv, validCodes);
            if (!formatted.IsSuccess)
            {
                skipped++;
                continue;
            }

            await UpsertPonderationWeightAsync(
                request.CompanyId,
                item.SystemModuleId,
                item.PonderationPoints,
                formatted.Value,
                null,
                null,
                null,
                null,
                "TRAFICO",
                "",
                actor,
                cancellationToken);
            processed++;
        }

        if (processed == 0)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure("No fue posible guardar ningun registro.");

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<SaveScreenPonderationsBatchResultDto>.Success(
            new SaveScreenPonderationsBatchResultDto(processed, skipped, $"se guardaron {processed} registros."));
    }

    public async Task<Result<SaveScreenPonderationsBatchResultDto>> SaveScreenPonderationsMassiveLegacyAsync(
        SaveScreenPonderationsMassiveLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure(PonderationRequiredCompanyError);

        var distinctIds = request.ModuleIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (distinctIds.Count == 0)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure("Por favor seleccione al menos un registro.");
        if (request.PonderationPoints < 1 || request.PonderationPoints > 10)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure(InvalidPointsError);

        var validCodes = await LoadValidClassificationCodesAsync(request.CompanyId, cancellationToken);
        var formatted = ValidateAndFormatClassifications(request.ClassificationCsv, validCodes);
        if (!formatted.IsSuccess)
            return Result<SaveScreenPonderationsBatchResultDto>.Failure(formatted.Error);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        int totalProcessed = 0;

        foreach (var batch in distinctIds.Chunk(PonderationBatchSize))
        {
            foreach (int moduleId in batch)
            {
                await UpsertPonderationWeightAsync(
                    request.CompanyId,
                    moduleId,
                    request.PonderationPoints,
                    formatted.Value,
                    null,
                    null,
                    null,
                    null,
                    "TRAFICO",
                    "",
                    actor,
                    cancellationToken);
                totalProcessed++;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Result<SaveScreenPonderationsBatchResultDto>.Success(
            new SaveScreenPonderationsBatchResultDto(totalProcessed, 0, $"Guardados {totalProcessed} registros"));
    }

    private async Task<HashSet<string>> LoadValidClassificationCodesAsync(int companyId, CancellationToken ct)
    {
        var codes = await _dbContext.ScreenPonderationClassificationCatalogs
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.IsActive)
            .Select(c => c.Code.ToUpper())
            .ToListAsync(ct);

        return new HashSet<string>(codes, StringComparer.OrdinalIgnoreCase);
    }

    private static Result<string> ValidateAndFormatClassifications(string? rawCsv, HashSet<string> validCodes)
    {
        if (string.IsNullOrWhiteSpace(rawCsv))
            return Result<string>.Failure(EmptyClassificationError);

        var tokens = rawCsv
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim().ToUpperInvariant())
            .Where(t => !string.IsNullOrEmpty(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (tokens.Count == 0)
            return Result<string>.Failure(EmptyClassificationError);

        var invalid = tokens.Where(t => !validCodes.Contains(t)).ToList();
        if (invalid.Count > 0)
            return Result<string>.Failure($"Las siguientes clasificaciones no son válidas: {string.Join(", ", invalid)}");

        return Result<string>.Success(string.Join(",", tokens));
    }

    private async Task<ScreenPonderationWeight> UpsertPonderationWeightAsync(
        int companyId,
        int systemModuleId,
        int ponderationPoints,
        string formattedClassificationCsv,
        string? screenReference,
        string? grandparentName,
        string? parentName,
        string? optionName,
        string functionalArea,
        string responsiblePerson,
        string actor,
        CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var existing = await _dbContext.ScreenPonderationWeights
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(w => w.CompanyId == companyId && w.SystemModuleId == systemModuleId, ct);

        if (existing != null)
        {
            existing.PonderationPoints = ponderationPoints;
            existing.OperationalRiskLevel = formattedClassificationCsv;
            if (!string.IsNullOrWhiteSpace(screenReference))
                existing.ScreenReference = screenReference.Trim();
            if (!string.IsNullOrWhiteSpace(grandparentName))
                existing.MenuGrandparentName = grandparentName.Trim();
            if (!string.IsNullOrWhiteSpace(parentName))
                existing.MenuParentName = parentName.Trim();
            if (!string.IsNullOrWhiteSpace(optionName))
                existing.MenuOptionName = optionName.Trim();
            existing.LastRevisionDateUtc = now;
            existing.IsDeleted = false;
            existing.DeletedAtUtc = null;
            existing.DeletedBy = null;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
            return existing;
        }

        var moduleMeta = await _dbContext.SystemModuleHierarchyItems
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == systemModuleId, ct);

        var created = new ScreenPonderationWeight
        {
            CompanyId = companyId,
            SystemModuleId = systemModuleId,
            ScreenReference = screenReference?.Trim() ?? moduleMeta?.NavigationPath ?? $"MOD-{systemModuleId}",
            MenuGrandparentName = grandparentName?.Trim() ?? string.Empty,
            MenuParentName = parentName?.Trim() ?? string.Empty,
            MenuOptionName = optionName?.Trim() ?? moduleMeta?.DisplayName ?? $"Opción {systemModuleId}",
            PonderationPoints = ponderationPoints,
            OperationalRiskLevel = formattedClassificationCsv,
            FunctionalArea = string.IsNullOrWhiteSpace(functionalArea) ? "TRAFICO" : functionalArea.Trim(),
            ResponsiblePerson = responsiblePerson?.Trim() ?? actor,
            LastRevisionDateUtc = now,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.ScreenPonderationWeights.Add(created);
        return created;
    }

    private static ScreenPonderationLegacyRowDto MapToLegacyRowDto(ScreenPonderationWeight w) => new(
        w.Id,
        w.CompanyId,
        w.SystemModuleId,
        w.ScreenReference,
        w.MenuGrandparentName,
        w.MenuParentName,
        w.MenuOptionName,
        w.PonderationPoints,
        w.OperationalRiskLevel,
        w.FunctionalArea,
        w.ResponsiblePerson,
        w.LastRevisionDateUtc);
}
