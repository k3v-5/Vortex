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

public partial class WarehouseInventoryService
{
    public async Task<Result<CyclicAuditDetailHeaderLegacyDto>> GetCyclicAuditDetailLegacyAsync(
        int companyId, long auditId, bool onlyPending = false, bool onlyDifferences = false, CancellationToken ct = default)
    {
        if (companyId <= 0 || auditId <= 0)
            return Result<CyclicAuditDetailHeaderLegacyDto>.Failure("Empresa y auditoría requeridas.", "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .AsNoTracking()
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == auditId && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<CyclicAuditDetailHeaderLegacyDto>.Failure($"Auditoría cíclica ID {auditId} no encontrada.", "NOT_FOUND");

        var lines = await BuildDetailLinesAsync(audit, onlyPending, onlyDifferences, ct);
        bool isClosed = audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed;
        bool isCancelled = audit.Status == WarehouseCyclicAuditStatus.Cancelled;

        return Result<CyclicAuditDetailHeaderLegacyDto>.Success(new CyclicAuditDetailHeaderLegacyDto(
            Id: audit.Id,
            CompanyId: audit.CompanyId,
            AuditFolio: audit.AuditFolio,
            WarehouseId: audit.WarehouseId,
            WarehouseDescription: audit.WarehouseCode,
            GeneratedDateUtc: audit.ScheduledDateUtc,
            StatusText: MapCyclicAuditStatusText(audit.Status),
            ResponsibleFullName: audit.AuditorEmployeeName,
            ClosedDateUtc: isClosed ? audit.ExecutionDateUtc ?? audit.UpdatedAtUtc : null,
            Comments: audit.SupervisorNotes,
            EnableInventoryCountCardsPdf: !isCancelled && lines.Count > 0,
            CanEditCounts: !isClosed && !isCancelled,
            CanCloseAudit: !isClosed && !isCancelled,
            CanExportClosingExcel: isClosed,
            Lines: lines));
    }

    public async Task<Result<CyclicAuditDetailLineLegacyDto>> UpdateCyclicAuditSingleLineLegacyAsync(
        UpdateCyclicAuditSingleLineLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new UpdateCyclicAuditSingleLineLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CyclicAuditDetailLineLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == request.AuditId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<CyclicAuditDetailLineLegacyDto>.Failure($"Auditoría cíclica ID {request.AuditId} no encontrada.", "NOT_FOUND");

        if (audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed || audit.Status == WarehouseCyclicAuditStatus.Cancelled)
            return Result<CyclicAuditDetailLineLegacyDto>.Failure("La auditoría ya se encuentra cerrada y no permite editar conteos.", "CONFLICT");

        var line = audit.Lines.FirstOrDefault(l => l.Id == request.LineId);
        if (line == null)
            return Result<CyclicAuditDetailLineLegacyDto>.Failure($"Partida ID {request.LineId} no encontrada en auditoría.", "NOT_FOUND");

        ApplyCountToLine(line, request.CountedQuantity);
        _dbContext.WarehouseCyclicAuditLineCountHistories.Add(new WarehouseCyclicAuditLineCountHistory
        {
            CompanyId = audit.CompanyId,
            CyclicAuditId = audit.Id,
            CyclicAuditLineId = line.Id,
            ProductId = line.ProductId,
            Count1 = request.CountedQuantity,
            Count2 = 0m,
            CountedQuantity = request.CountedQuantity,
            CountedBy = request.User.Trim(),
            CountedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        });

        RecalculateCyclicAuditHeader(audit, request.User);
        await _dbContext.SaveChangesAsync(ct);

        var built = await BuildDetailLinesAsync(audit, false, false, ct);
        var dto = built.First(b => b.Id == line.Id);
        return Result<CyclicAuditDetailLineLegacyDto>.Success(dto);
    }

    public async Task<Result<CyclicAuditDetailHeaderLegacyDto>> BulkImportCyclicAuditCountsLegacyAsync(
        BulkImportCyclicAuditCountsLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new BulkImportCyclicAuditCountsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CyclicAuditDetailHeaderLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == request.AuditId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<CyclicAuditDetailHeaderLegacyDto>.Failure($"Auditoría cíclica ID {request.AuditId} no encontrada.", "NOT_FOUND");

        if (audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed || audit.Status == WarehouseCyclicAuditStatus.Cancelled)
            return Result<CyclicAuditDetailHeaderLegacyDto>.Failure("La auditoría ya se encuentra cerrada y no permite importación.", "CONFLICT");

        var actor = request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var item in request.Items)
        {
            var line = item.LineId > 0
                ? audit.Lines.FirstOrDefault(l => l.Id == item.LineId)
                : audit.Lines.FirstOrDefault(l => l.ProductId == item.ProductId);

            if (line == null)
                continue;

            decimal effectiveQty = item.CountedQuantity > 0m
                ? item.CountedQuantity
                : (item.Count2 > 0m ? item.Count2 : item.Count1);

            ApplyCountToLine(line, effectiveQty);

            _dbContext.WarehouseCyclicAuditLineCountHistories.Add(new WarehouseCyclicAuditLineCountHistory
            {
                CompanyId = audit.CompanyId,
                CyclicAuditId = audit.Id,
                CyclicAuditLineId = line.Id,
                ProductId = line.ProductId,
                Count1 = item.Count1,
                Count2 = item.Count2,
                CountedQuantity = effectiveQty,
                CountedBy = actor,
                CountedAtUtc = now,
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }

        RecalculateCyclicAuditHeader(audit, actor);
        await _dbContext.SaveChangesAsync(ct);

        return await GetCyclicAuditDetailLegacyAsync(request.CompanyId, request.AuditId, false, false, ct);
    }

    public async Task<Result<string>> CloseCyclicAuditLegacyAsync(
        CloseCyclicAuditLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new CloseCyclicAuditLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<string>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == request.AuditId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<string>.Failure($"Auditoría cíclica ID {request.AuditId} no encontrada.", "NOT_FOUND");

        if (audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed)
            return Result<string>.Failure("La auditoría ya se encuentra cerrada.", "CONFLICT");

        var actor = request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var line in audit.Lines)
        {
            line.IsResolved = true;
            var stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync(
                s => s.CompanyId == audit.CompanyId
                    && s.WarehouseStoreId == audit.WarehouseId
                    && (s.ProductId == line.ProductId || s.ProductCode == line.ProductCode)
                    && !s.IsDeleted,
                ct);

            if (stockItem != null)
            {
                stockItem.CurrentPhysicalStock = line.CountedPhysicalStock;
                stockItem.AvailableStock = Math.Max(0m, line.CountedPhysicalStock - stockItem.ReservedStock);
                stockItem.TotalInventoryValue = stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost;
                stockItem.UpdatedAtUtc = now;
                stockItem.UpdatedBy = actor;
            }
        }

        audit.SupervisorEmployeeName = actor;
        audit.SupervisorNotes = request.Comments?.Trim() ?? string.Empty;
        audit.ExecutionDateUtc = now;
        audit.Status = WarehouseCyclicAuditStatus.ReconciledClosed;
        audit.UpdatedAtUtc = now;
        audit.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Inventario Generado!");
    }

    public async Task<Result<IReadOnlyList<CyclicAuditDetailLineLegacyDto>>> ExportCyclicAuditLinesLegacyAsync(
        int companyId, long auditId, bool onlyPending = false, bool isClosingReport = false, CancellationToken ct = default)
    {
        var detail = await GetCyclicAuditDetailLegacyAsync(companyId, auditId, onlyPending, false, ct);
        if (!detail.IsSuccess)
            return Result<IReadOnlyList<CyclicAuditDetailLineLegacyDto>>.Failure(detail.Error ?? "Error", detail.ErrorCode ?? "ERROR");

        if (isClosingReport && !detail.Value.CanExportClosingExcel)
            return Result<IReadOnlyList<CyclicAuditDetailLineLegacyDto>>.Failure("El reporte de cierre solo está disponible para inventarios cerrados.", "CONFLICT");

        return Result<IReadOnlyList<CyclicAuditDetailLineLegacyDto>>.Success(detail.Value.Lines);
    }

    public async Task<Result<IReadOnlyList<CyclicAuditProductCardPdfItemDto>>> GenerateCyclicAuditProductCardsPdfLegacyAsync(
        int companyId, long auditId, IReadOnlyList<long>? lineIds = null, CancellationToken ct = default)
    {
        if (companyId <= 0 || auditId <= 0)
            return Result<IReadOnlyList<CyclicAuditProductCardPdfItemDto>>.Failure("Empresa y auditoría requeridas.", "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .AsNoTracking()
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == auditId && a.CompanyId == companyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<IReadOnlyList<CyclicAuditProductCardPdfItemDto>>.Failure($"Auditoría cíclica ID {auditId} no encontrada.", "NOT_FOUND");

        var filterIds = lineIds?.Where(id => id > 0).ToHashSet();
        var selected = audit.Lines
            .Where(l => filterIds == null || filterIds.Count == 0 || filterIds.Contains(l.Id))
            .OrderBy(l => l.ProductCode)
            .Select(l => new CyclicAuditProductCardPdfItemDto(
                l.Id,
                l.ProductId,
                l.ProductCode,
                l.ProductName,
                l.StorageBinLocation,
                l.TheoreticalStock,
                audit.AuditFolio))
            .ToList();

        return Result<IReadOnlyList<CyclicAuditProductCardPdfItemDto>>.Success(selected);
    }

    private async Task<List<CyclicAuditDetailLineLegacyDto>> BuildDetailLinesAsync(
        WarehouseCyclicAudit audit, bool onlyPending, bool onlyDifferences, CancellationToken ct)
    {
        var stockLookup = await _dbContext.WarehouseStockItems
            .AsNoTracking()
            .Where(s => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseId && !s.IsDeleted)
            .ToDictionaryAsync(s => s.ProductCode, s => s, StringComparer.OrdinalIgnoreCase, ct);

        var histories = await _dbContext.WarehouseCyclicAuditLineCountHistories
            .AsNoTracking()
            .Where(h => h.CompanyId == audit.CompanyId && h.CyclicAuditId == audit.Id && !h.IsDeleted)
            .OrderByDescending(h => h.Id)
            .ToListAsync(ct);

        var latestHistoryByLine = histories
            .GroupBy(h => h.CyclicAuditLineId)
            .ToDictionary(g => g.Key, g => g.First());

        var list = new List<CyclicAuditDetailLineLegacyDto>();
        foreach (var l in audit.Lines.OrderBy(x => x.ProductCode))
        {
            stockLookup.TryGetValue(l.ProductCode, out var stock);
            latestHistoryByLine.TryGetValue(l.Id, out var hist);

            decimal diff = l.CountedPhysicalStock - l.TheoreticalStock;
            if (onlyPending && (hist != null || l.CountedPhysicalStock > 0m || l.IsResolved))
                continue;
            if (onlyDifferences && diff == 0m)
                continue;

            string color = diff < 0m ? "TOMATO" : (diff > 0m ? "GREEN" : "NONE");
            list.Add(new CyclicAuditDetailLineLegacyDto(
                l.Id,
                l.CyclicAuditId,
                l.ProductId,
                l.ProductCode,
                l.ProductName,
                stock?.ProductCategory ?? string.Empty,
                stock?.UnitOfMeasure ?? "PZA",
                string.IsNullOrWhiteSpace(l.StorageBinLocation) ? (stock?.BinLocation ?? string.Empty) : l.StorageBinLocation,
                l.TheoreticalStock,
                hist?.Count1 ?? 0m,
                hist?.Count2 ?? 0m,
                l.CountedPhysicalStock,
                diff,
                color,
                l.UnitCostMxn));
        }

        return list;
    }

    private static void ApplyCountToLine(WarehouseCyclicAuditLine line, decimal countedQty)
    {
        line.CountedPhysicalStock = countedQty;
        line.DiscrepancyQuantity = countedQty - line.TheoreticalStock;
        line.DiscrepancyAmountMxn = line.DiscrepancyQuantity * line.UnitCostMxn;
    }

    private static void RecalculateCyclicAuditHeader(WarehouseCyclicAudit audit, string actor)
    {
        audit.TotalItemsAudited = audit.Lines.Count;
        audit.ItemsWithDiscrepancyCount = audit.Lines.Count(l => l.DiscrepancyQuantity != 0m);
        audit.NetDiscrepancyAmountMxn = audit.Lines.Sum(l => l.DiscrepancyAmountMxn);
        if (audit.Status == WarehouseCyclicAuditStatus.DraftScheduled)
            audit.Status = WarehouseCyclicAuditStatus.CountingInProgress;
        audit.UpdatedAtUtc = DateTime.UtcNow;
        audit.UpdatedBy = actor.Trim();
    }
}
