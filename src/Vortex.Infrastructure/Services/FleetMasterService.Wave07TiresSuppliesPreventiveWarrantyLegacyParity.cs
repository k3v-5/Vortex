using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<IReadOnlyList<TirePositionAssignment>>> GetUnitTireAssignmentsWave07HelperAsync(int companyId, int unitId, CancellationToken ct) =>
        Result<IReadOnlyList<TirePositionAssignment>>.Success(
            await _context.TirePositionAssignments.AsNoTracking().Where(t => t.CompanyId == companyId && t.UnitId == unitId && !t.IsDeleted).ToListAsync(ct));

    public async Task<Result<LegacyPickActionResultWave07Dto>> AssignOrDismountUnitTireWave07Async(
        int companyId, AssignOrDismountTireWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var unit = await _context.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Unidad no encontrada.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        if (request.Dismount)
        {
            var mounted = await _context.TirePositionAssignments
                .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unit.Id && p.TireAssetId == request.TireAssetId && !p.IsDeleted && p.DismountDateUtc == null, ct);
            if (mounted is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Llanta montada no encontrada.");
            mounted.DismountDateUtc = now;
            mounted.UpdatedAtUtc = now;
            mounted.UpdatedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, mounted.Id, "Llanta desmontada correctamente."));
        }

        var assignment = new TirePositionAssignment
        {
            CompanyId = companyId,
            TireAssetId = request.TireAssetId,
            TireCode = request.TireCode.Trim(),
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            AxleNumber = 1,
            PositionCode = request.PositionCode.Trim(),
            AxleType = "TRACCION",
            MountDateUtc = now,
            MountTreadDepthMm = request.MountTreadDepthMm,
            MountedByTechnician = actor,
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _context.TirePositionAssignments.Add(assignment);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, assignment.Id, "Llanta asignada correctamente."));
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ToggleUnitMaintenanceRelationWave07Async(
        int companyId, ToggleUnitMaintenanceRelationWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var unit = await _context.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Unidad no encontrada.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var kind = (request.RelationKind ?? "INSUMO").Trim().ToUpperInvariant();

        if (kind == "GARANTIA")
        {
            if (request.Unlink)
            {
                var rel = await _context.UnitAdditionalInsurances
                    .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.UnitId == unit.Id && i.Id == request.ReferenceId && !i.IsDeleted, ct);
                if (rel is null) return Result<LegacyPickActionResultWave07Dto>.Failure("Relación de garantía no encontrada.");
                rel.IsDeleted = true;
                rel.DeletedAtUtc = now;
                rel.DeletedBy = actor;
                await _context.SaveChangesAsync(ct);
                return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, rel.Id, "Unidad desvinculada de garantía."));
            }

            var rec = new UnitAdditionalInsuranceRecord
            {
                CompanyId = companyId,
                UnitId = unit.Id,
                InsuranceCompanyId = request.ReferenceId,
                InsuranceCompanyName = string.IsNullOrWhiteSpace(request.Description) ? "GARANTIA OEM" : request.Description.Trim(),
                PolicyNumber = $"GAR-{unit.EconomicNumber}-{now:HHmmss}",
                CoverageType = "GARANTIA",
                Status = "VIGENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.UnitAdditionalInsurances.Add(rec);
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, rec.Id, "Unidad relacionada a garantía."));
        }

        if (request.Unlink)
        {
            var wo = await _context.WorkOrders
                .FirstOrDefaultAsync(w => w.CompanyId == companyId && w.UnitId == unit.Id && w.Id == request.ReferenceId && !w.IsDeleted, ct);
            if (wo is null) return Result<LegacyPickActionResultWave07Dto>.Failure("Relación unidad-mantenimiento no encontrada.");
            wo.IsDeleted = true;
            wo.DeletedAtUtc = now;
            wo.DeletedBy = actor;
            await _context.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, wo.Id, "Relación eliminada de la unidad."));
        }

        var order = new WorkOrder(
            companyId, $"{kind[..3]}-{now:yyyyMMddHHmmssfff}",
            kind == "PREVENTIVO" ? "PREVENTIVO" : "CORRECTIVO",
            unit.Id, unit.EconomicNumber, Math.Max(1, request.ReferenceId), kind, 0,
            request.Description ?? $"Relación {kind}", kind, actor);
        _context.WorkOrders.Add(order);
        await _context.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, order.Id, "Unidad relacionada correctamente."));
    }
}
