using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    private static readonly Regex ValidProcNameRegex = new(
        @"^[A-Za-z_][A-Za-z0-9_]{0,149}$",
        RegexOptions.Compiled);

    public async Task<Result<IReadOnlyList<GenericReportDefinitionDto>>> ListGenericReportsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<GenericReportDefinitionDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters().AsNoTracking()
            .Where(r => !r.IsDeleted && r.CompanyId == companyId)
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<GenericReportDefinitionDto>>.Success(
            items.Select(x => MapGenericReportDto(x)).ToList());
    }

    public async Task<Result<GenericReportDefinitionDto>> GetGenericReportByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GenericReportDefinitionDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (entity is null)
            return Result<GenericReportDefinitionDto>.Failure("Definición de reporte no encontrada.");

        return Result<GenericReportDefinitionDto>.Success(MapGenericReportDto(entity));
    }

    public async Task<Result<ProcedureMetadataPreviewDto>> InspectProcedureSignatureSafeAsync(
        int companyId,
        string procedureName,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ProcedureMetadataPreviewDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(procedureName) || !ValidProcNameRegex.IsMatch(procedureName.Trim()))
            return Result<ProcedureMetadataPreviewDto>.Failure("Nombre de procedimiento inválido.");

        var cleanProc = procedureName.Trim();
        var matchingDef = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.ProcedureName == cleanProc, ct);

        var detectedParams = string.IsNullOrWhiteSpace(matchingDef?.ParametersList)
            ? Array.Empty<string>()
            : NormalizeTokenList(matchingDef.ParametersList);

        var exists = matchingDef != null;
        var summary = exists
            ? $"Procedimiento catalogado: {cleanProc} | Parámetros configurados: {(detectedParams.Length > 0 ? string.Join(", ", detectedParams) : "Sin filtros")}"
            : $"Vista previa de metadatos para {cleanProc} (sin ejecución SQL directa).";

        return Result<ProcedureMetadataPreviewDto>.Success(
            new ProcedureMetadataPreviewDto(cleanProc, exists, detectedParams, summary));
    }

    public async Task<Result<GenericReportDefinitionDto>> SaveGenericReportLegacyAsync(
        int companyId,
        SaveGenericReportLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GenericReportDefinitionDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<GenericReportDefinitionDto>.Failure("El nombre del reporte es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.ProcedureName) || !ValidProcNameRegex.IsMatch(request.ProcedureName.Trim()))
            return Result<GenericReportDefinitionDto>.Failure("El nombre del procedimiento almacenado es inválido.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        GenericReportDefinition entity;
        string msg;
        if (request.Id > 0)
        {
            var found = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id, ct);
            if (found is null)
                return Result<GenericReportDefinitionDto>.Failure("Definición de reporte no encontrada.");

            entity = found;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Reporte actualizado correctamente.";
        }
        else
        {
            entity = new GenericReportDefinition
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.GenericReportDefinitions.AddAsync(entity, ct);
            msg = "Reporte generado correctamente.";
        }

        entity.Name = request.Name.Trim();
        entity.ReportTitle = string.IsNullOrWhiteSpace(request.ReportTitle) ? request.Name.Trim() : request.ReportTitle.Trim();
        entity.ProcedureName = request.ProcedureName.Trim();
        entity.ChartProcedureName = request.ChartProcedureName?.Trim() ?? string.Empty;
        entity.ClientReleased = request.ClientReleased;
        entity.IsAsync = request.IsAsync;

        await _dbContext.SaveChangesAsync(ct);

        return Result<GenericReportDefinitionDto>.Success(MapGenericReportDto(entity, msg));
    }

    public async Task<Result<GenericReportDefinitionDto>> UpdateGenericReportParamsLegacyAsync(
        int companyId,
        int id,
        UpdateGenericReportParamsRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GenericReportDefinitionDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (entity is null)
            return Result<GenericReportDefinitionDto>.Failure("Definición de reporte no encontrada.");

        entity.ParametersList = string.Join(",", NormalizeTokenList(request.ParametersList));
        entity.SumEndFields = string.Join(",", NormalizeTokenList(request.SumEndFields));
        entity.SumStartFields = string.Join(",", NormalizeTokenList(request.SumStartFields));
        entity.CountEndFields = string.Join(",", NormalizeTokenList(request.CountEndFields));
        entity.HideColumns = string.Join(",", NormalizeTokenList(request.HideColumns));
        entity.SumRows = request.SumRows;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);

        return Result<GenericReportDefinitionDto>.Success(
            MapGenericReportDto(entity, "Parámetros y totales del reporte actualizados correctamente."));
    }

    public async Task<Result<string>> DeleteGenericReportLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.GenericReportDefinitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Definición de reporte no encontrada.");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Reporte eliminado correctamente.");
    }

    private static string[] NormalizeTokenList(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return Array.Empty<string>();

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (var part in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (seen.Add(part))
                result.Add(part);
        }
        return result.ToArray();
    }

    private static GenericReportDefinitionDto MapGenericReportDto(
        GenericReportDefinition e,
        string? message = null) =>
        new(
            e.Id,
            e.CompanyId,
            e.Name,
            e.ReportTitle,
            e.ProcedureName,
            e.ParametersList,
            e.SumEndFields,
            e.SumStartFields,
            e.CountEndFields,
            e.SumRows,
            e.ChartProcedureName,
            e.ClientReleased,
            e.IsAsync,
            e.HideColumns,
            e.Status,
            message);
}
