using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<long>> UpsertPhysicalOrCyclicAuditWave17Async(
        int companyId, PhysicalCyclicAuditWave17Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.CountedPhysicalStock < 0m)
            return Result<long>.Failure("Ingrese una cantidad Correcta!", "INVALID_PHYSICAL_COUNT");

        if (request.AuditLineId.HasValue && request.AuditLineId.Value > 0)
        {
            var line = await _dbContext.WarehouseCyclicAuditLines
                .FirstOrDefaultAsync(x => x.Id == request.AuditLineId.Value && x.CompanyId == companyId, ct);
            if (line == null)
                return Result<long>.Failure("Detalle de inventario fisico no encontrado.", "AUDIT_LINE_NOT_FOUND");

            line.CountedPhysicalStock = request.CountedPhysicalStock;
            line.DiscrepancyQuantity = line.CountedPhysicalStock - line.TheoreticalStock;
            line.DiscrepancyAmountMxn = decimal.Round(line.DiscrepancyQuantity * line.UnitCostMxn, 2);
            line.DiscrepancyReason = request.DiscrepancyReason?.Trim() ?? string.Empty;
            await _dbContext.SaveChangesAsync(ct);
            return Result<long>.Success(line.Id);
        }

        var audit = new WarehouseCyclicAudit
        {
            CompanyId = companyId,
            AuditFolio = string.IsNullOrWhiteSpace(request.AuditFolio) ? $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}" : request.AuditFolio.Trim(),
            WarehouseId = request.WarehouseId,
            WarehouseCode = request.WarehouseCode.Trim(),
            ScheduledDateUtc = DateTime.UtcNow,
            AuditorEmployeeName = user,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _dbContext.WarehouseCyclicAudits.Add(audit);
        await _dbContext.SaveChangesAsync(ct);
        return Result<long>.Success(audit.Id);
    }
}
