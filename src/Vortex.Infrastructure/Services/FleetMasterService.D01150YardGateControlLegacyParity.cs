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

public partial class FleetMasterService
{
    public async Task<Result<List<YardGateUnitMovementLegacyDto>>> ListYardGateMovementsLegacyAsync(
        int companyId,
        string? yardName = null,
        string? unitNumber = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<YardGateUnitMovementLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.YardGateUnitMovementRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(yardName))
            query = query.Where(x => x.YardName.Contains(yardName.Trim()));

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.CheckInUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<YardGateUnitMovementLegacyDto>>.Success(rows.Select(MapYardGateMovementDto).ToList());
    }

    public async Task<Result<YardGateUnitMovementLegacyDto>> RegisterYardGateCheckInLegacyAsync(
        RegisterYardGateCheckInLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterYardGateCheckInLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardGateUnitMovementLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var unit = request.UnitNumber.Trim().ToUpperInvariant();
        var alreadyInYard = await _context.YardGateUnitMovementRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.UnitNumber == unit && x.Status == "EN_PATIO", ct);

        if (alreadyInYard)
            return Result<YardGateUnitMovementLegacyDto>.Failure("La unidad ya se encuentra registrada en patio.", "UNIT_ALREADY_IN_YARD");

        var nowUtc = DateTime.UtcNow;
        var entity = new YardGateUnitMovementRecord
        {
            CompanyId = request.CompanyId,
            UnitNumber = unit,
            TrailerNumber = string.IsNullOrWhiteSpace(request.TrailerNumber) ? null : request.TrailerNumber.Trim().ToUpperInvariant(),
            YardName = request.YardName.Trim(),
            GateNumber = request.GateNumber.Trim().ToUpperInvariant(),
            DriverName = request.DriverName.Trim(),
            SealNumber = string.IsNullOrWhiteSpace(request.SealNumber) ? null : request.SealNumber.Trim(),
            CheckInUtc = request.CheckInUtc ?? nowUtc,
            Status = "EN_PATIO",
            CreatedAtUtc = nowUtc,
            CreatedBy = request.User.Trim()
        };

        _context.YardGateUnitMovementRecords.Add(entity);
        await _context.SaveChangesAsync(ct);
        return Result<YardGateUnitMovementLegacyDto>.Success(MapYardGateMovementDto(entity));
    }

    public async Task<Result<YardGateUnitMovementLegacyDto>> RegisterYardGateCheckOutLegacyAsync(
        RegisterYardGateCheckOutLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RegisterYardGateCheckOutLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<YardGateUnitMovementLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.YardGateUnitMovementRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.MovementId, ct);

        if (entity == null)
            return Result<YardGateUnitMovementLegacyDto>.Failure("Movimiento de patio no encontrado.", "NOT_FOUND");

        if (entity.Status != "EN_PATIO")
            return Result<YardGateUnitMovementLegacyDto>.Failure("La unidad ya fue despachada del patio.", "ALREADY_CHECKED_OUT");

        var nowUtc = DateTime.UtcNow;
        entity.CheckOutUtc = request.CheckOutUtc ?? nowUtc;
        entity.Status = "DESPACHADA";
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<YardGateUnitMovementLegacyDto>.Success(MapYardGateMovementDto(entity));
    }

    private static YardGateUnitMovementLegacyDto MapYardGateMovementDto(YardGateUnitMovementRecord x) =>
        new(
            x.Id,
            x.CompanyId,
            x.UnitNumber,
            x.TrailerNumber,
            x.YardName,
            x.GateNumber,
            x.DriverName,
            x.SealNumber,
            x.CheckInUtc,
            x.CheckOutUtc,
            x.Status);
}
