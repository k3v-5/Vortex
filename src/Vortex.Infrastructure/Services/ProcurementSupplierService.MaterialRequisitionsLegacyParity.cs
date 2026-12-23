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

public partial class ProcurementSupplierService
{
    public async Task<Result<IReadOnlyList<AutomaticReportCatalogItemDto>>> ListOperatingBasesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AutomaticReportCatalogItemDto>>.Failure("Empresa requerida.");

        var bases = await _dbContext.OperatingBases.IgnoreQueryFilters().AsNoTracking()
            .Where(b => !b.IsDeleted && b.CompanyId == companyId)
            .OrderBy(b => b.Order).ThenBy(b => b.Name)
            .Select(b => new AutomaticReportCatalogItemDto(b.Id.ToString(), b.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AutomaticReportCatalogItemDto>>.Success(bases);
    }

    public async Task<Result<IReadOnlyList<MaterialRequisitionWarehouseProductDto>>> SearchMaterialRequisitionProductsLegacyAsync(
        int companyId,
        long? warehouseId,
        string? filter,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<MaterialRequisitionWarehouseProductDto>>.Failure("Empresa requerida.");

        var warehouse = warehouseId.HasValue && warehouseId.Value > 0
            ? await _dbContext.WarehouseMasters.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(w => !w.IsDeleted && w.CompanyId == companyId && w.Id == warehouseId.Value, ct)
            : await _dbContext.WarehouseMasters.IgnoreQueryFilters().AsNoTracking()
                .Where(w => !w.IsDeleted && w.CompanyId == companyId)
                .OrderBy(w => w.Id)
                .FirstOrDefaultAsync(ct);

        var query = _dbContext.OperationalSupplyItems.IgnoreQueryFilters().AsNoTracking()
            .Where(s => !s.IsDeleted && s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(s => s.ItemCode.ToUpper().Contains(term) || s.Name.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(s => s.Name)
            .Take(100)
            .Select(s => new MaterialRequisitionWarehouseProductDto(
                s.Id,
                s.ItemCode,
                s.Name,
                warehouse != null ? warehouse.Id : (warehouseId ?? 0),
                warehouse != null ? warehouse.Name : string.Empty,
                s.UnitOfMeasure,
                s.CurrentStock,
                s.LastPurchasePrice))
            .ToListAsync(ct);

        return Result<IReadOnlyList<MaterialRequisitionWarehouseProductDto>>.Success(items);
    }

    public async Task<Result<SupplyRequisitionLegacyDetailDto>> GetMaterialRequisitionLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplyRequisitionLegacyDetailDto>.Failure("Empresa requerida.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (req is null)
            return Result<SupplyRequisitionLegacyDetailDto>.Failure("Requisición no encontrada.");

        return await BuildMaterialRequisitionDtoAsync(companyId, req, string.Empty, ct);
    }

    public async Task<Result<SupplyRequisitionLegacyDetailDto>> SaveMaterialRequisitionHeaderLegacyAsync(
        int companyId,
        SaveMaterialRequisitionHeaderRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplyRequisitionLegacyDetailDto>.Failure("Empresa requerida.");
        if (request.BaseId <= 0)
            return Result<SupplyRequisitionLegacyDetailDto>.Failure("El campo Base es obligatorio, por favor seleccione una base");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var baseName = await _dbContext.OperatingBases.IgnoreQueryFilters().AsNoTracking()
            .Where(b => !b.IsDeleted && b.CompanyId == companyId && b.Id == request.BaseId)
            .Select(b => b.Name)
            .FirstOrDefaultAsync(ct) ?? $"BASE-{request.BaseId}";

        SupplyRequisition? req;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
                .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == request.Id!.Value, ct);
            if (req is null)
                return Result<SupplyRequisitionLegacyDetailDto>.Failure("Requisición no encontrada.");
        }
        else
        {
            req = new SupplyRequisition
            {
                CompanyId = companyId,
                RequisitionFolio = $"REQ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}",
                RequestDate = DateTime.UtcNow,
                Status = "SOLICITADA",
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.SupplyRequisitions.Add(req);
        }

        req.RequestedByWorkerId = request.RequestedByWorkerId ?? 0;
        req.RequestedByWorkerName = (request.RequestedByWorkerName ?? actor).Trim().ToUpperInvariant();
        req.Department = string.IsNullOrWhiteSpace(request.DestinationType) ? "TALLER_MECANICO" : request.DestinationType.Trim().ToUpperInvariant();
        req.TargetUnitId = request.DestinationType?.Equals("UNIDAD", StringComparison.OrdinalIgnoreCase) == true ? request.DestinationId : null;
        req.TargetUnitEconomicNumber = request.DestinationType?.Equals("UNIDAD", StringComparison.OrdinalIgnoreCase) == true ? request.DestinationName : null;
        req.RequiredDate = request.RequiredDate ?? DateTime.UtcNow.AddDays(1);
        req.Justification = (request.Observations ?? string.Empty).Trim().ToUpperInvariant();
        req.UpdatedBy = actor;
        req.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == req.Id, ct);
        if (ext is null)
        {
            ext = new SupplyRequisitionLegacyExtension
            {
                CompanyId = companyId,
                SupplyRequisitionId = req.Id,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.SupplyRequisitionLegacyExtensions.Add(ext);
        }

        ext.BaseId = request.BaseId;
        ext.BaseName = baseName;
        ext.DestinationType = req.Department;
        ext.DestinationId = request.DestinationId;
        ext.DestinationName = (request.DestinationName ?? string.Empty).Trim().ToUpperInvariant();
        ext.RequesterEmployeeId = request.RequestedByWorkerId;
        ext.WithOperatorCharge = request.WithOperatorCharge;
        ext.OriginWarehouseId = request.OriginWarehouseId;
        ext.Status = req.Status;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return await BuildMaterialRequisitionDtoAsync(companyId, req, $"Requisicion {req.Id} Guardada", ct);
    }

    public async Task<Result<string>> CancelMaterialRequisitionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (req is null)
            return Result<string>.Failure("Requisición no encontrada.");

        var ext = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == id, ct);

        var blocked = req.Status == "AUTORIZADA"
            || ext?.LinkedToQuote == true
            || req.Items.Any(i => !i.IsDeleted && (i.QuantityDispensed > 0 || i.Status == "AUTORIZADO" || i.Status == "SURTIDO"));

        if (blocked)
            return Result<string>.Failure("Imposible eliminar, alguna de las partidas ya se autorizó, se surtió o la requisición se encuentra relacionada a una cotización.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        req.IsDeleted = true;
        req.Status = "CANCELADA";
        req.DeletedAtUtc = DateTime.UtcNow;
        req.DeletedBy = actor;
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.Status = "CANCELADA";
            ext.DeletedAtUtc = DateTime.UtcNow;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("La Requisición ha sido eliminada!.");
    }

    public async Task<Result<string>> FinishMaterialRequisitionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var req = await _dbContext.SupplyRequisitions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(r => !r.IsDeleted && r.CompanyId == companyId && r.Id == id, ct);
        if (req is null)
            return Result<string>.Failure("Requisición no encontrada.");

        req.Status = "ENVIADA";
        req.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        req.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Solicitud Enviada.");
    }

    private async Task<Result<SupplyRequisitionLegacyDetailDto>> BuildMaterialRequisitionDtoAsync(
        int companyId,
        SupplyRequisition req,
        string message,
        CancellationToken ct)
    {
        var ext = await _dbContext.SupplyRequisitionLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionId == req.Id, ct);
        var items = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters().AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.RequisitionId == req.Id)
            .OrderBy(i => i.Id)
            .ToListAsync(ct);
        var itemIds = items.Select(i => i.Id).ToList();
        var itemExts = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId && itemIds.Contains(e.SupplyRequisitionItemId))
            .ToDictionaryAsync(e => e.SupplyRequisitionItemId, ct);
        var attachments = await _dbContext.SupplyRequisitionAttachments.IgnoreQueryFilters().AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.SupplyRequisitionId == req.Id)
            .OrderBy(a => a.Id)
            .Select(a => new SupplyRequisitionAttachmentLegacyDto(
                a.Id, a.FileName, a.FileExtension, a.ContentType, a.FileSizeBytes, a.ContentSha256))
            .ToListAsync(ct);

        var itemDtos = items.Select(i =>
        {
            itemExts.TryGetValue(i.Id, out var ie);
            return new SupplyRequisitionItemLegacyDto(
                i.Id, i.SupplyItemId, i.SupplyItemCode, i.SupplyItemName, i.QuantityRequested,
                i.QuantityDispensed, i.EstimatedUnitPrice, ie?.WarehouseId ?? 0, ie?.WarehouseName ?? string.Empty,
                ie?.UnitOfMeasureName ?? "PZA", ie?.RequiresSupplierQuote ?? false, ie?.Observations ?? i.Notes ?? string.Empty, i.Status);
        }).ToList();

        return Result<SupplyRequisitionLegacyDetailDto>.Success(new SupplyRequisitionLegacyDetailDto(
            req.Id, req.CompanyId, req.RequisitionFolio, ext?.BaseId ?? 0, ext?.BaseName ?? string.Empty,
            ext?.DestinationType ?? req.Department, ext?.DestinationId, ext?.DestinationName ?? req.TargetUnitEconomicNumber ?? string.Empty,
            req.RequestedByWorkerId, req.RequestedByWorkerName, ext?.WithOperatorCharge ?? false, ext?.OriginWarehouseId,
            ext?.LinkedToQuote ?? false, req.RequestDate, req.RequiredDate, req.Justification ?? string.Empty, req.Status,
            message, itemDtos, attachments));
    }
}
