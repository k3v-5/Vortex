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

public partial class YardManagementService
{
    public async Task<Result<IReadOnlyList<InspectionDamageRowWave07Dto>>> GetInspectionDamagesAndEvidencesWave07Async(
        int companyId, int? inspectionRecordId = null, CancellationToken ct = default)
    {
        var query = from item in _context.PhysicalInspectionItems.AsNoTracking()
                    join rec in _context.PhysicalInspectionRecords.AsNoTracking() on item.PhysicalInspectionRecordId equals rec.Id
                    where !item.IsDeleted && !rec.IsDeleted && item.CompanyId == companyId
                    select new { Item = item, Rec = rec };

        if (inspectionRecordId.HasValue)
            query = query.Where(x => x.Rec.Id == inspectionRecordId.Value);

        var rows = await query.OrderByDescending(x => x.Item.Id).Take(300)
            .Select(x => new InspectionDamageRowWave07Dto(
                x.Item.Id, x.Rec.Id, x.Rec.Folio, x.Item.Category,
                x.Item.PointDescription, x.Item.DefectSeverity, x.Item.CorrectiveAction))
            .ToListAsync(ct);
        return Result<IReadOnlyList<InspectionDamageRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> SaveOrDeleteInspectionDamageWave07Async(
        int companyId, SaveOrDeleteInspectionDamageWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;

        if (request.Delete && request.ItemId.HasValue)
        {
            var existing = await _context.PhysicalInspectionItems
                .FirstOrDefaultAsync(i => i.Id == request.ItemId.Value && i.CompanyId == companyId && !i.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Daño o evidencia de inspección no encontrada.");
            existing.IsDeleted = true;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Daño eliminado de inspección."));
        }

        var item = new PhysicalInspectionItem
        {
            CompanyId = companyId,
            PhysicalInspectionRecordId = request.InspectionRecordId,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "DAÑO" : request.Category.Trim(),
            PointDescription = request.PointDescription.Trim(),
            IsCritical = true,
            Passed = false,
            DefectSeverity = string.IsNullOrWhiteSpace(request.DefectSeverity) ? "MAYOR" : request.DefectSeverity.Trim(),
            CorrectiveAction = request.CorrectiveAction,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.PhysicalInspectionItems.Add(item);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, item.Id, "Evidencia/daño guardado correctamente."));
    }
}
