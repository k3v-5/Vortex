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

public partial class ExecutiveBiService
{
    public async Task<Result<IReadOnlyList<IdleUnitWithoutTripRowDto>>> ListIdleUnitsWithoutActiveTripsLegacyAsync(
        int companyId,
        string? operatorFilter = null,
        string? unitFilter = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool canEditUnitStatus = true,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IdleUnitWithoutTripRowDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await QueryIdleUnitsWithoutTripsAsync(
            companyId, operatorFilter, unitFilter, startDate, endDate, cancellationToken);

        return Result<IReadOnlyList<IdleUnitWithoutTripRowDto>>.Success(
            rows.Select(x => MapIdleUnitRow(x, canEditUnitStatus)).ToList());
    }

    public async Task<Result<IReadOnlyList<IdleUnitLookupOptionDto>>> ListIdleUnitYardsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IdleUnitLookupOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var yards = await _dbContext.YardLocations
            .AsNoTracking()
            .Where(y => y.CompanyId == companyId && y.IsActive && !y.IsDeleted)
            .OrderBy(y => y.Name)
            .Select(y => new IdleUnitLookupOptionDto(y.Id, y.Name))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<IdleUnitLookupOptionDto>>.Success(yards);
    }

    public async Task<Result<IReadOnlyList<IdleUnitLookupOptionDto>>> ListIdleUnitObservationStatusesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IdleUnitLookupOptionDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var statuses = await _dbContext.IdleUnitWithoutActiveTripRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.UnitStatus != "")
            .Select(x => x.UnitStatus)
            .Distinct()
            .ToListAsync(cancellationToken);

        string[] canonicalDefaults = ["DISPONIBLE", "MANTENIMIENTO", "EN_PATIO", "SIN_OPERADOR", "BAJA_TEMPORAL"];
        var combined = canonicalDefaults
            .Concat(statuses)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select((desc, idx) => new IdleUnitLookupOptionDto(idx + 1, desc))
            .ToList();

        return Result<IReadOnlyList<IdleUnitLookupOptionDto>>.Success(combined);
    }

    public async Task<Result<string>> SaveIdleUnitWithoutTripStatusLegacyAsync(
        int companyId,
        SaveIdleUnitWithoutTripStatusRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || request.UnitId <= 0)
            return Result<string>.Failure("Ocurrio un error al guardar los datos. Favor de contactar a soporte.", "VALIDATION_ERROR");

        if (!request.HasEditPermission)
            return Result<string>.Failure(
                "Usuario sin permiso PUEDE_EDITAR_ESTATUS_UNIDAD.",
                "FORBIDDEN_RULE");

        var record = await _dbContext.IdleUnitWithoutActiveTripRecords
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.UnitId == request.UnitId && !x.IsDeleted, cancellationToken);

        if (record == null)
            return Result<string>.Failure(
                "Ocurrio un error al guardar los datos. Favor de contactar a soporte.",
                "NOT_FOUND");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        string yardName = record.YardName;
        if (request.YardId > 0)
        {
            var yard = await _dbContext.YardLocations
                .AsNoTracking()
                .FirstOrDefaultAsync(y => y.Id == request.YardId && y.CompanyId == companyId && !y.IsDeleted, cancellationToken);
            if (yard != null)
                yardName = yard.Name;
        }

        record.UnitStatus = request.UnitStatus.Trim();
        record.Observations = request.Observations?.Trim() ?? string.Empty;
        record.YardId = request.YardId > 0 ? request.YardId : null;
        record.YardName = yardName;
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Datos Guardados.");
    }

    public async Task<Result<IdleUnitWithoutTripRowDto>> ToggleHideOperatorIdleUnitLegacyAsync(
        int companyId,
        ToggleHideOperatorIdleUnitRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || request.UnitId <= 0)
            return Result<IdleUnitWithoutTripRowDto>.Failure("Parámetros inválidos.", "VALIDATION_ERROR");

        var query = _dbContext.IdleUnitWithoutActiveTripRecords
            .Where(x => x.CompanyId == companyId && x.UnitId == request.UnitId && !x.IsDeleted);

        if (request.TripId.HasValue)
            query = query.Where(x => x.TripId == request.TripId.Value);

        var record = await query.FirstOrDefaultAsync(cancellationToken);
        if (record == null)
            return Result<IdleUnitWithoutTripRowDto>.Failure("Unidad sin viaje activo no encontrada.", "NOT_FOUND");

        record.HideOperator = !record.HideOperator;
        record.UpdatedAtUtc = DateTime.UtcNow;
        record.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<IdleUnitWithoutTripRowDto>.Success(MapIdleUnitRow(record, true));
    }

    public async Task<Result<IdleUnitWithoutTripExportDto>> ExportIdleUnitsWithoutTripsLegacyAsync(
        int companyId,
        string? operatorFilter = null,
        string? unitFilter = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool canEditUnitStatus = true,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IdleUnitWithoutTripExportDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var rows = await QueryIdleUnitsWithoutTripsAsync(
            companyId, operatorFilter, unitFilter, startDate, endDate, cancellationToken);

        string fileName = $"ActualizacionUnidadesSinViajesActivo{DateTime.UtcNow:ddMMyyHHmmss}.xls";
        return Result<IdleUnitWithoutTripExportDto>.Success(new IdleUnitWithoutTripExportDto(
            FileName: fileName,
            Rows: rows.Select(x => MapIdleUnitRow(x, canEditUnitStatus)).ToList()));
    }

    private async Task<List<IdleUnitWithoutActiveTripRecord>> QueryIdleUnitsWithoutTripsAsync(
        int companyId,
        string? operatorFilter,
        string? unitFilter,
        DateTime? startDate,
        DateTime? endDate,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.IdleUnitWithoutActiveTripRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(operatorFilter))
        {
            string op = operatorFilter.Trim();
            query = query.Where(x => x.OperatorFullName.Contains(op));
        }

        if (!string.IsNullOrWhiteSpace(unitFilter))
        {
            string un = unitFilter.Trim();
            query = query.Where(x => x.UnitEconomicNumber.Contains(un));
        }

        if (startDate.HasValue)
            query = query.Where(x => x.LastMovementAtUtc >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.LastMovementAtUtc <= endDate.Value);

        return await query
            .OrderByDescending(x => x.LastMovementAtUtc)
            .ThenBy(x => x.UnitId)
            .ToListAsync(cancellationToken);
    }

    private static IdleUnitWithoutTripRowDto MapIdleUnitRow(IdleUnitWithoutActiveTripRecord x, bool canEdit) => new(
        x.Id,
        x.CompanyId,
        x.UnitId,
        x.TripId,
        x.UnitEconomicNumber,
        x.OperatorId,
        x.HideOperator ? string.Empty : x.OperatorFullName,
        x.UnitStatus,
        x.Observations,
        x.YardId,
        x.YardName,
        x.HideOperator,
        x.LastMovementAtUtc,
        canEdit);
}
