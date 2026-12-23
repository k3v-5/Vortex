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

public partial class FleetTeamAndCrewService
{
    public async Task<Result<IReadOnlyList<FleetUnitGroupItemDto>>> GetFleetUnitGroupsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var targetCompany = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var groups = await _dbContext.FleetUnitGroups
            .AsNoTracking()
            .Where(g => g.CompanyId == targetCompany && !g.IsDeleted)
            .OrderBy(g => g.Name)
            .ToListAsync(ct);

        var groupIds = groups.Select(g => g.Id).ToList();

        var links = await _dbContext.FleetUnitGroupLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == targetCompany && groupIds.Contains(l.GroupId) && l.Status == "ACTIVO" && !l.IsDeleted)
            .ToListAsync(ct);

        var counts = links
            .GroupBy(l => l.GroupId)
            .ToDictionary(g => g.Key, g => g.Count());

        var dtos = groups.Select(g => new FleetUnitGroupItemDto(
            GroupId: g.Id,
            GroupName: g.Name,
            Description: g.Description,
            AssignedUnitCount: counts.TryGetValue(g.Id, out var count) ? count : 0
        )).ToList();

        return Result<IReadOnlyList<FleetUnitGroupItemDto>>.Success(dtos);
    }

    public async Task<Result<IReadOnlyList<FleetUnitOptionDto>>> GetAvailableUnitsForGroupAsync(
        int companyId,
        int groupId,
        string? filter,
        CancellationToken ct = default)
    {
        var targetCompany = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var assignedUnitIds = await _dbContext.FleetUnitGroupLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == targetCompany && l.GroupId == groupId && l.Status == "ACTIVO" && !l.IsDeleted)
            .Select(l => l.UnitId)
            .ToListAsync(ct);

        var query = _dbContext.Units
            .AsNoTracking()
            .Where(v => v.CompanyId == targetCompany && !assignedUnitIds.Contains(v.Id) && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var search = filter.Trim().ToUpperInvariant();
            query = query.Where(v => v.EconomicNumber.Contains(search) || (!string.IsNullOrEmpty(v.Plate) && v.Plate.Contains(search)));
        }

        var units = await query
            .OrderBy(v => v.EconomicNumber)
            .Take(200)
            .Select(v => new FleetUnitOptionDto(
                v.Id,
                v.EconomicNumber,
                v.Plate,
                v.UnitType,
                v.Status
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FleetUnitOptionDto>>.Success(units);
    }

    public async Task<Result<IReadOnlyList<FleetUnitOptionDto>>> GetAssignedUnitsForGroupAsync(
        int companyId,
        int groupId,
        string? filter,
        CancellationToken ct = default)
    {
        var targetCompany = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var links = await _dbContext.FleetUnitGroupLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == targetCompany && l.GroupId == groupId && l.Status == "ACTIVO" && !l.IsDeleted)
            .ToListAsync(ct);

        var unitIds = links.Select(l => l.UnitId).Distinct().ToList();

        var query = _dbContext.Units
            .AsNoTracking()
            .Where(v => v.CompanyId == targetCompany && unitIds.Contains(v.Id) && !v.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var search = filter.Trim().ToUpperInvariant();
            query = query.Where(v => v.EconomicNumber.Contains(search) || (!string.IsNullOrEmpty(v.Plate) && v.Plate.Contains(search)));
        }

        var units = await query
            .OrderBy(v => v.EconomicNumber)
            .Select(v => new FleetUnitOptionDto(
                v.Id,
                v.EconomicNumber,
                v.Plate,
                v.UnitType,
                v.Status
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FleetUnitOptionDto>>.Success(units);
    }

    public async Task<Result<UnitGroupAssignmentOperationResultDto>> AssignUnitToGroupAsync(
        AssignUnitToGroupRequest request,
        string username,
        CancellationToken ct = default)
    {
        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        var existing = await _dbContext.FleetUnitGroupLinkRecords
            .FirstOrDefaultAsync(l => l.CompanyId == request.CompanyId &&
                                      l.GroupId == request.GroupId &&
                                      l.UnitId == request.UnitId &&
                                      !l.IsDeleted, ct);

        if (existing != null && existing.Status == "ACTIVO")
        {
            return Result<UnitGroupAssignmentOperationResultDto>.Success(new UnitGroupAssignmentOperationResultDto(
                UnitId: request.UnitId,
                StatusCode: 409,
                Status: "Advertencia",
                Message: "La unidad ya estaba asignada al grupo."
            ));
        }

        var unit = await _dbContext.Units.AsNoTracking().FirstOrDefaultAsync(v => v.Id == request.UnitId, ct);

        if (existing == null)
        {
            existing = new FleetUnitGroupLinkRecord
            {
                CompanyId = request.CompanyId,
                GroupId = request.GroupId,
                UnitId = request.UnitId,
                UnitEconomicNumber = unit?.EconomicNumber,
                AssignedAtUtc = now,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = user
            };
            _dbContext.FleetUnitGroupLinkRecords.Add(existing);
        }
        else
        {
            existing.Status = "ACTIVO";
            existing.AssignedAtUtc = now;
            existing.UnitEconomicNumber = unit?.EconomicNumber;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = user;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<UnitGroupAssignmentOperationResultDto>.Success(new UnitGroupAssignmentOperationResultDto(
            UnitId: request.UnitId,
            StatusCode: 200,
            Status: "Procesado",
            Message: "Unidad asignada correctamente."
        ));
    }

    public async Task<Result<IReadOnlyList<UnitGroupAssignmentOperationResultDto>>> BatchAssignUnitsToGroupAsync(
        BatchAssignUnitsToGroupRequest request,
        string username,
        CancellationToken ct = default)
    {
        var results = new List<UnitGroupAssignmentOperationResultDto>();

        foreach (var unitId in request.UnitIds)
        {
            var res = await AssignUnitToGroupAsync(
                new AssignUnitToGroupRequest(request.CompanyId, request.GroupId, unitId),
                username,
                ct);

            if (res.IsSuccess)
            {
                results.Add(res.Value);
            }
            else
            {
                results.Add(new UnitGroupAssignmentOperationResultDto(
                    UnitId: unitId,
                    StatusCode: 500,
                    Status: "Error",
                    Message: res.Error ?? "Error al asignar unidad."
                ));
            }
        }

        return Result<IReadOnlyList<UnitGroupAssignmentOperationResultDto>>.Success(results);
    }

    public async Task<Result<bool>> RemoveUnitFromGroupAsync(
        int groupId,
        int unitId,
        string username,
        CancellationToken ct = default)
    {
        var records = await _dbContext.FleetUnitGroupLinkRecords
            .Where(l => l.GroupId == groupId && l.UnitId == unitId && !l.IsDeleted)
            .ToListAsync(ct);

        if (!records.Any())
        {
            return Result<bool>.Failure("No se encontró la asignación de la unidad al grupo.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        foreach (var record in records)
        {
            record.IsDeleted = true;
            record.Status = "INACTIVO";
            record.DeletedAtUtc = now;
            record.DeletedBy = user;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> RemoveAllUnitsFromGroupAsync(
        int groupId,
        string username,
        CancellationToken ct = default)
    {
        var records = await _dbContext.FleetUnitGroupLinkRecords
            .Where(l => l.GroupId == groupId && l.Status == "ACTIVO" && !l.IsDeleted)
            .ToListAsync(ct);

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        foreach (var record in records)
        {
            record.IsDeleted = true;
            record.Status = "INACTIVO";
            record.DeletedAtUtc = now;
            record.DeletedBy = user;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(records.Count);
    }
}
