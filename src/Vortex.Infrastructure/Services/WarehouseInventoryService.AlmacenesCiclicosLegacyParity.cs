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
    public async Task<Result<IReadOnlyList<CyclicAuditSessionLegacyRowDto>>> GetCyclicAuditSessionsLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CyclicAuditSessionLegacyRowDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var audits = await _dbContext.WarehouseCyclicAudits
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .OrderByDescending(a => a.Id)
            .ToListAsync(ct);

        var rows = audits.Select(a => new CyclicAuditSessionLegacyRowDto(
            a.Id,
            a.CompanyId,
            a.AuditFolio,
            a.WarehouseId,
            a.WarehouseCode,
            a.ScheduledDateUtc,
            a.ExecutionDateUtc,
            a.AuditorEmployeeName,
            MapCyclicAuditStatusText(a.Status),
            a.Status == WarehouseCyclicAuditStatus.DraftScheduled)).ToList();

        return Result<IReadOnlyList<CyclicAuditSessionLegacyRowDto>>.Success(rows);
    }

    public async Task<Result<string>> StartCyclicAuditCountLegacyAsync(
        StartCyclicAuditCountLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new StartCyclicAuditCountLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<string>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var audit = await _dbContext.WarehouseCyclicAudits
            .Include(a => a.Lines)
            .FirstOrDefaultAsync(a => a.Id == request.AuditId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

        if (audit == null)
            return Result<string>.Failure($"Auditoría cíclica ID {request.AuditId} no encontrada.", "NOT_FOUND");

        if (audit.Status == WarehouseCyclicAuditStatus.ReconciledClosed || audit.Status == WarehouseCyclicAuditStatus.Cancelled)
            return Result<string>.Failure("¡No fue posible actualizar el registro!", "CONFLICT");

        audit.Status = WarehouseCyclicAuditStatus.CountingInProgress;
        audit.ExecutionDateUtc ??= DateTime.UtcNow;
        audit.UpdatedAtUtc = DateTime.UtcNow;
        audit.UpdatedBy = request.User.Trim();

        if (audit.Lines.Count == 0)
        {
            var stockItems = await _dbContext.WarehouseStockItems
                .AsNoTracking()
                .Where(s => s.CompanyId == audit.CompanyId && s.WarehouseStoreId == audit.WarehouseId && !s.IsDeleted && s.IsActive)
                .OrderBy(s => s.ProductCode)
                .ToListAsync(ct);

            foreach (var stock in stockItems)
            {
                audit.Lines.Add(new WarehouseCyclicAuditLine
                {
                    CompanyId = audit.CompanyId,
                    CyclicAuditId = audit.Id,
                    AuditFolio = audit.AuditFolio,
                    ProductId = stock.ProductId > 0 ? stock.ProductId : stock.Id,
                    ProductCode = stock.ProductCode,
                    ProductName = stock.Description,
                    TheoreticalStock = stock.CurrentPhysicalStock,
                    CountedPhysicalStock = 0m,
                    DiscrepancyQuantity = -stock.CurrentPhysicalStock,
                    UnitCostMxn = stock.AverageUnitCost,
                    DiscrepancyAmountMxn = -stock.CurrentPhysicalStock * stock.AverageUnitCost,
                    StorageBinLocation = stock.BinLocation,
                    IsResolved = false,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = request.User.Trim()
                });
            }

            audit.TotalItemsAudited = audit.Lines.Count;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("¡Conteo Iniciado!");
    }

    private static string MapCyclicAuditStatusText(WarehouseCyclicAuditStatus status) => status switch
    {
        WarehouseCyclicAuditStatus.DraftScheduled => "GENERADO",
        WarehouseCyclicAuditStatus.CountingInProgress => "EN CONTEO",
        WarehouseCyclicAuditStatus.UnderSupervisionReview => "EN CONTEO",
        WarehouseCyclicAuditStatus.ReconciledClosed => "CERRADO",
        WarehouseCyclicAuditStatus.Cancelled => "CANCELADO",
        _ => "GENERADO"
    };
}
