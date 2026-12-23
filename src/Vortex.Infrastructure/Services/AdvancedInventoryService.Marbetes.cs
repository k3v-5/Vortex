using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AdvancedInventoryService
{
    public async Task<Result<InventoryMarbeteLookupDto>> LookupMarbeteByTagAsync(
        int companyId,
        int tagNumber,
        int? auditId = null,
        CancellationToken ct = default)
    {
        if (tagNumber <= 0)
            return Result<InventoryMarbeteLookupDto>.Failure("Favor de colocar número de marbete");


        var query = _dbContext.AdvancedInventoryPhysicalDetails
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.TagNumber == tagNumber);

        if (auditId.HasValue && auditId.Value > 0)
            query = query.Where(d => d.PhysicalInventoryAuditId == auditId.Value);

        var detail = await query.OrderByDescending(d => d.Id).FirstOrDefaultAsync(ct);
        if (detail == null)
            return Result<InventoryMarbeteLookupDto>.Failure("Marbete no encontrado.");

        var audit = await _dbContext.AdvancedInventoryPhysicalAudits
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == detail.PhysicalInventoryAuditId, ct);

        if (audit == null)
            return Result<InventoryMarbeteLookupDto>.Failure("La sesión de inventario físico no existe.");

        return Result<InventoryMarbeteLookupDto>.Success(MapToMarbeteDto(detail, audit));
    }

    public async Task<Result<CaptureInventoryMarbeteResultDto>> CaptureMarbeteCountAsync(
        int companyId,
        CaptureInventoryMarbeteRequest request,
        CancellationToken ct = default)
    {
        if (request.TagNumber <= 0 ||
            string.IsNullOrWhiteSpace(request.LocationAisleShelf) ||
            !request.PhysicalCountQuantity.HasValue ||
            request.PhysicalCountQuantity.Value < 0m)
        {
            return Result<CaptureInventoryMarbeteResultDto>.Failure("Favor de colocar número de marbete, ubicación y cantidad");
        }


        var query = _dbContext.AdvancedInventoryPhysicalDetails
            .Where(d => d.CompanyId == companyId && d.TagNumber == request.TagNumber);

        if (request.AuditId.HasValue && request.AuditId.Value > 0)
            query = query.Where(d => d.PhysicalInventoryAuditId == request.AuditId.Value);

        var detail = await query.OrderByDescending(d => d.Id).FirstOrDefaultAsync(ct);
        if (detail == null)
            return Result<CaptureInventoryMarbeteResultDto>.Failure("Marbete no encontrado.");

        var audit = await _dbContext.AdvancedInventoryPhysicalAudits
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == detail.PhysicalInventoryAuditId, ct);

        if (audit == null)
            return Result<CaptureInventoryMarbeteResultDto>.Failure("La sesión de inventario físico no existe.");

        if (audit.Status != "IN_PROGRESS")
            return Result<CaptureInventoryMarbeteResultDto>.Failure("No se puede capturar el marbete porque el inventario se encuentra cerrado o validado.");

        var performer = string.IsNullOrWhiteSpace(request.UpdatedBy) ? "AUDITOR" : request.UpdatedBy.Trim();
        detail.LocationAisleShelf = request.LocationAisleShelf.Trim();
        detail.PhysicalCountQuantity = request.PhysicalCountQuantity.Value;
        detail.VarianceQuantity = detail.PhysicalCountQuantity - detail.TheoreticalQuantity;
        detail.VarianceAmount = detail.VarianceQuantity * detail.UnitCost;
        detail.ItemStatus = detail.VarianceQuantity == 0m ? "MATCHED" : "DISCREPANCY";
        detail.CountNumber = request.CountNumber.HasValue && request.CountNumber.Value > 0 ? request.CountNumber.Value : detail.CountNumber + 1;

        if (request.AuditorEmployeeId.HasValue)
            detail.AuditorEmployeeId = request.AuditorEmployeeId.Value;

        if (!string.IsNullOrWhiteSpace(request.AuditorEmployeeName))
            detail.AuditorEmployeeName = request.AuditorEmployeeName.Trim();

        if (!string.IsNullOrWhiteSpace(request.DiscrepancyReason))
            detail.DiscrepancyReason = request.DiscrepancyReason.Trim();

        detail.UpdatedAtUtc = DateTime.UtcNow;
        detail.UpdatedBy = performer;

        var auditDetails = await _dbContext.AdvancedInventoryPhysicalDetails
            .Where(d => d.CompanyId == companyId && d.PhysicalInventoryAuditId == audit.Id)
            .ToListAsync(ct);

        audit.TotalItemsCounted = auditDetails.Count;
        audit.TotalTheoreticalCost = auditDetails.Sum(d => d.TheoreticalQuantity * d.UnitCost);
        audit.TotalPhysicalCost = auditDetails.Sum(d => d.PhysicalCountQuantity * d.UnitCost);
        audit.TotalCostVariance = audit.TotalPhysicalCost - audit.TotalTheoreticalCost;
        audit.UpdatedAtUtc = DateTime.UtcNow;
        audit.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(ct);

        return Result<CaptureInventoryMarbeteResultDto>.Success(
            new CaptureInventoryMarbeteResultDto("Información actualizada!", MapToMarbeteDto(detail, audit)));
    }

    private static InventoryMarbeteLookupDto MapToMarbeteDto(AdvancedInventoryPhysicalDetail detail, AdvancedInventoryPhysicalAudit audit)
        => new(
            detail.Id,
            audit.Id,
            audit.AuditFolio,
            audit.Status,
            audit.Status != "IN_PROGRESS",
            detail.TagNumber,
            detail.CountNumber,
            detail.ProductId,
            detail.ProductCode,
            detail.ProductName,
            detail.LocationAisleShelf,
            detail.TheoreticalQuantity,
            detail.PhysicalCountQuantity,
            detail.VarianceQuantity,
            detail.UnitCost,
            detail.VarianceAmount,
            detail.UnitOfMeasure,
            detail.ItemStatus);
}
