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

public partial class FleetUnitOperationsLegacyService
{
    public async Task<Result<UnitAccessoryAssignmentHeaderDto>> ProcessUnitAccessoryStageAsync(
        ProcessUnitAccessoryStageRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var header = await _context.UnitAccessoryAssignmentHeaders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(h => h.CompanyId == request.CompanyId && h.Id == request.HeaderId && !h.IsDeleted, ct);
        if (header is null)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("Asignación de accesorios no encontrada.", "NOT_FOUND");

        if (request.Items is null || request.Items.Count == 0
            || request.Items.All(i => i.QtyEco + i.QtyFlatbed1 + i.QtyFlatbed2 + i.QtyExtraEquipment <= 0))
        {
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("No se detecto ninguna cantidad colocada en los productos.", "VALIDATION_ERROR");
        }

        string? expectedStatus = request.ProcessType switch
        {
            "GuardaPrimerAsignacion" => "ACTIVO",
            "GuardaRevision" => "En Revision",
            "DevolucionMercancia" => header.Status is "En Revision" or "Devolucion Prestamo" ? header.Status : "__INVALID__",
            _ => "__INVALID__"
        };
        if (header.Status != expectedStatus)
            return Result<UnitAccessoryAssignmentHeaderDto>.Failure("estatus no valido", "CONFLICT");

        var existingItems = await _context.UnitAccessoryAssignmentItems
            .IgnoreQueryFilters()
            .Where(i => i.CompanyId == request.CompanyId && i.HeaderId == header.Id && !i.IsDeleted)
            .ToListAsync(ct);

        bool validateCaps = request.ProcessType is "GuardaRevision" or "DevolucionMercancia";
        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var token = $"ACC-{header.Id}-{now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        foreach (var line in request.Items)
        {
            var item = existingItems.FirstOrDefault(x =>
                (line.Id > 0 && x.Id == line.Id) || x.ArticleId == line.ArticleId);

            if (item is null && validateCaps)
                return Result<UnitAccessoryAssignmentHeaderDto>.Failure("no se puede colocar mas producto del prestamo de la primera asigancion.", "VALIDATION_ERROR");

            if (validateCaps && item is not null && (
                line.QtyEco > item.OriginalRequestedEco
                || line.QtyFlatbed1 > item.OriginalRequestedFlatbed1
                || line.QtyFlatbed2 > item.OriginalRequestedFlatbed2
                || line.QtyExtraEquipment > item.OriginalRequestedExtra))
            {
                return Result<UnitAccessoryAssignmentHeaderDto>.Failure("no se puede colocar mas producto del prestamo de la primera asigancion.", "VALIDATION_ERROR");
            }

            if (item is null)
            {
                item = new UnitAccessoryAssignmentItem
                {
                    CompanyId = header.CompanyId,
                    HeaderId = header.Id,
                    UnitId = header.UnitId,
                    ArticleId = line.ArticleId,
                    ArticleCode = line.ArticleCode.Trim(),
                    ArticleName = line.ArticleName.Trim(),
                    WarehouseId = line.WarehouseId,
                    CreatedAtUtc = now,
                    CreatedBy = actor
                };
                _context.UnitAccessoryAssignmentItems.Add(item);
                existingItems.Add(item);
            }

            item.QtyEco = line.QtyEco;
            item.QtyFlatbed1 = line.QtyFlatbed1;
            item.QtyFlatbed2 = line.QtyFlatbed2;
            item.QtyExtraEquipment = line.QtyExtraEquipment;
            item.IsEco = line.QtyEco > 0;
            item.IsFlatbed1 = line.QtyFlatbed1 > 0;
            item.IsFlatbed2 = line.QtyFlatbed2 > 0;
            item.IsExtraEquipment = line.QtyExtraEquipment > 0;
            item.TotalProcessQty = line.QtyEco + line.QtyFlatbed1 + line.QtyFlatbed2 + line.QtyExtraEquipment;
            if (request.ProcessType == "GuardaPrimerAsignacion")
            {
                item.OriginalRequestedEco = line.QtyEco;
                item.OriginalRequestedFlatbed1 = line.QtyFlatbed1;
                item.OriginalRequestedFlatbed2 = line.QtyFlatbed2;
                item.OriginalRequestedExtra = line.QtyExtraEquipment;
                item.OriginalRequestedTotal = item.TotalProcessQty;
            }
            item.ProcessStatus = request.ProcessType;
            item.ProcessToken = token;
            item.UpdatedAtUtc = now;
            item.UpdatedBy = actor;
        }

        header.Status = request.ProcessType switch
        {
            "GuardaPrimerAsignacion" => "En Revision",
            "GuardaRevision" => request.AdvanceToReturnStage ? "Devolucion Prestamo" : "En Revision",
            "DevolucionMercancia" => existingItems.Sum(i => i.TotalProcessQty) >= existingItems.Sum(i => i.OriginalRequestedTotal)
                ? "Prestamo Cerrado"
                : "Devolucion Prestamo",
            _ => header.Status
        };
        header.UpdatedAtUtc = now;
        header.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);

        foreach (var item in existingItems)
        {
            _context.UnitAccessoryAssignmentHistoryLogs.Add(new UnitAccessoryAssignmentHistoryLog
            {
                CompanyId = header.CompanyId,
                HeaderId = header.Id,
                ItemId = item.Id,
                ArticleId = item.ArticleId,
                ProcessStage = header.Status,
                ProcessToken = token,
                QtyEco = item.QtyEco,
                QtyFlatbed1 = item.QtyFlatbed1,
                QtyFlatbed2 = item.QtyFlatbed2,
                QtyExtraEquipment = item.QtyExtraEquipment,
                TotalProcessQty = item.TotalProcessQty,
                SnapshotAtUtc = now,
                RecordedBy = actor,
                CreatedBy = actor,
                CreatedAtUtc = now
            });
        }
        await _context.SaveChangesAsync(ct);

        return await GetUnitAccessoryAssignmentByIdAsync(request.CompanyId, header.Id, ct);
    }

    public async Task<Result<IReadOnlyList<UnitAccessoryHistoryLogDto>>> GetUnitAccessoryHistoryAsync(
        int companyId,
        int headerId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitAccessoryHistoryLogDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await _context.UnitAccessoryAssignmentHistoryLogs
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == companyId && h.HeaderId == headerId && !h.IsDeleted)
            .OrderByDescending(h => h.SnapshotAtUtc)
            .Select(h => new UnitAccessoryHistoryLogDto(
                h.Id, h.HeaderId, h.ItemId, h.ArticleId, h.ProcessStage, h.ProcessToken,
                h.QtyEco, h.QtyFlatbed1, h.QtyFlatbed2, h.QtyExtraEquipment, h.TotalProcessQty,
                h.SnapshotAtUtc, h.RecordedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitAccessoryHistoryLogDto>>.Success(rows);
    }

    public async Task<Result<string>> DeleteUnitAccessoryAssignmentAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var header = await _context.UnitAccessoryAssignmentHeaders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(h => h.CompanyId == companyId && h.Id == id && !h.IsDeleted, ct);
        if (header is null)
            return Result<string>.Failure("Asignación de accesorios no encontrada.", "NOT_FOUND");
        if (header.Status != "ACTIVO")
            return Result<string>.Failure("estatus no valido", "CONFLICT");

        var actor = NormalizeActor(user);
        header.Status = "ELIMINADO";
        header.IsDeleted = true;
        header.DeletedAtUtc = DateTime.UtcNow;
        header.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro Eliminado.");
    }
}
