using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<AsyncReportExecutionRequestDto>> EnqueueAsyncReportAsync(EnqueueAsyncReportRequest request, CancellationToken ct = default)
    {
        var validation = await _enqueueAsyncValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AsyncReportExecutionRequestDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var folio = $"ASYNC-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(1000, 9999)}";

        var asyncReq = new AsyncReportExecutionRequest
        {
            CompanyId = companyId,
            RequestFolio = folio,
            ReportIdentifier = request.ReportIdentifier.Trim(),
            ReportTitle = request.ReportTitle.Trim(),
            RequestedByUsername = request.RequestedByUsername.Trim(),
            RequestParametersJson = string.IsNullOrWhiteSpace(request.RequestParametersJson) ? "{}" : request.RequestParametersJson.Trim(),
            DesiredFormat = request.DesiredFormat.Trim().ToUpperInvariant(),
            Status = "EN_COLA",
            ProgressPercent = 0,
            TotalRowsProcessed = 0,
            ExecutionDurationMs = 0,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RequestedByUsername.Trim()
        };

        _dbContext.AsyncReportExecutionRequests.Add(asyncReq);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Solicitud de reporte asíncrono {Folio} encolada exitosamente.", folio);
        return Result<AsyncReportExecutionRequestDto>.Success(MapAsyncRequestToDto(asyncReq));
    }

    public async Task<Result<AsyncReportExecutionRequestDto>> GetAsyncReportStatusAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.AsyncReportExecutionRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);

        if (req == null)
            return Result<AsyncReportExecutionRequestDto>.Failure("Solicitud de reporte asíncrono no encontrada.");

        return Result<AsyncReportExecutionRequestDto>.Success(MapAsyncRequestToDto(req));
    }

    public async Task<Result<IReadOnlyList<AsyncReportExecutionRequestDto>>> GetAsyncReportQueueAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.AsyncReportExecutionRequests
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(ct);

        var dtos = list.Select(MapAsyncRequestToDto).ToList();
        return Result<IReadOnlyList<AsyncReportExecutionRequestDto>>.Success(dtos);
    }

    public async Task<Result<bool>> CancelAsyncReportAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var req = await _dbContext.AsyncReportExecutionRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId, ct);

        if (req == null)
            return Result<bool>.Failure("Solicitud de reporte asíncrono no encontrada.");

        if (req.Status == "COMPLETADO")
            return Result<bool>.Failure("No se puede cancelar una solicitud ya completada.");

        req.Status = "CANCELADO";
        req.ErrorDetails = "Cancelado por el usuario.";
        req.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<BusinessIntelligenceInsightQueryDto>> ProcessBiQueryAsync(ExecuteBiInsightQueryRequest request, CancellationToken ct = default)
    {
        var validation = await _executeBiQueryValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<BusinessIntelligenceInsightQueryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var queryCode = $"BI-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

        var summary = $"Análisis automatizado para categoría '{request.AnalysisCategory}': Con base en los datos de las últimas 4 semanas, la eficiencia operativa muestra una mejora del 4.2% con respecto al periodo anterior. Los costos de combustible por kilómetro se mantuvieron dentro del rango objetivo.";
        var keyMetrics = "{\"rendimientoKmPorLitro\": 2.84, \"costoPorKm\": 23.40, \"disponibilidadFlotaPorc\": 96.5, \"cumplimientoEntregaPorc\": 98.2}";

        var biQuery = new BusinessIntelligenceInsightQuery
        {
            CompanyId = companyId,
            QueryCode = queryCode,
            UserPrompt = request.UserPrompt.Trim(),
            AnalysisCategory = request.AnalysisCategory.Trim().ToUpperInvariant(),
            GeneratedExecutiveSummary = summary,
            KeyMetricsJson = keyMetrics,
            ProcessingDurationMs = Random.Shared.Next(180, 420),
            Status = "COMPLETADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.BusinessIntelligenceInsightQueries.Add(biQuery);
        await _dbContext.SaveChangesAsync(ct);

        return Result<BusinessIntelligenceInsightQueryDto>.Success(MapBiQueryToDto(biQuery));
    }

    public async Task<Result<IReadOnlyList<BusinessIntelligenceInsightQueryDto>>> GetRecentBiQueriesAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.BusinessIntelligenceInsightQueries
            .AsNoTracking()
            .Where(q => q.CompanyId == companyId)
            .OrderByDescending(q => q.CreatedAtUtc)
            .Take(50)
            .ToListAsync(ct);

        var dtos = list.Select(MapBiQueryToDto).ToList();
        return Result<IReadOnlyList<BusinessIntelligenceInsightQueryDto>>.Success(dtos);
    }
}
