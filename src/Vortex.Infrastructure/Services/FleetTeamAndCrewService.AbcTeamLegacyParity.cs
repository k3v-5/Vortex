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

public partial class FleetTeamAndCrewService
{
    public async Task<Result<AbcTeamConfigOptionsLegacyDto>> GetAbcTeamConfigOptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AbcTeamConfigOptionsLegacyDto>.Failure("El identificador de empresa debe ser mayor a cero.");

        var isProjectVisible = await ResolveProjectVisibilityFlagAsync(companyId, ct);
        var projects = isProjectVisible
            ? await _dbContext.LogisticsProjects.AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.ProjectStatus != "CANCELADO")
                .OrderBy(p => p.Name)
                .Select(p => new AbcTeamLookupOptionDto(p.Id, p.ProjectCode, p.Name))
                .ToListAsync(ct)
            : new List<AbcTeamLookupOptionDto>();

        return Result<AbcTeamConfigOptionsLegacyDto>.Success(new AbcTeamConfigOptionsLegacyDto(companyId, isProjectVisible, projects));
    }

    public async Task<Result<IReadOnlyList<AbcTeamLegacyDto>>> GetAbcTeamsLegacyAsync(
        int companyId,
        bool? onlyActive = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AbcTeamLegacyDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var isProjectVisible = await ResolveProjectVisibilityFlagAsync(companyId, ct);
        var query = _dbContext.FleetTeamCrews.AsNoTracking().Where(t => t.CompanyId == companyId && !t.IsDeleted);
        if (onlyActive.HasValue)
            query = onlyActive.Value ? query.Where(t => t.Status == "Activo") : query.Where(t => t.Status != "Activo");

        var teams = await query.OrderByDescending(t => t.Id).ToListAsync(ct);
        if (teams.Count == 0)
            return Result<IReadOnlyList<AbcTeamLegacyDto>>.Success(Array.Empty<AbcTeamLegacyDto>());

        var unitIds = teams.SelectMany(t => new[] { (int?)t.TractorUnitId, t.Trailer1Id, t.Trailer2Id, t.DollyId })
            .Where(id => id.HasValue && id.Value > 0).Select(id => id!.Value).Distinct().ToList();
        var units = unitIds.Count == 0
            ? new Dictionary<int, Unit>()
            : await _dbContext.Units.AsNoTracking().Where(u => unitIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, ct);

        var opIds = teams.SelectMany(t => new[] { (int?)t.PrimaryOperatorId, t.SecondaryOperatorId })
            .Where(id => id.HasValue && id.Value > 0).Select(id => id!.Value).Distinct().ToList();
        var operators = opIds.Count == 0
            ? new Dictionary<int, string>()
            : await _dbContext.Employees.AsNoTracking().Where(e => opIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.FullName, ct);

        var result = teams.Select(t => MapAbcTeamLegacyDto(t, units, operators, isProjectVisible)).ToList();
        return Result<IReadOnlyList<AbcTeamLegacyDto>>.Success(result);
    }

    public async Task<Result<AbcTeamLegacyDto>> GetAbcTeamByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<AbcTeamLegacyDto>.Failure("Empresa e identificador Team son obligatorios.");

        var allResult = await GetAbcTeamsLegacyAsync(companyId, null, ct);
        if (!allResult.IsSuccess)
            return Result<AbcTeamLegacyDto>.Failure(allResult.Error!);

        var item = allResult.Value!.FirstOrDefault(x => x.Id == id);
        return item is null
            ? Result<AbcTeamLegacyDto>.Failure($"Team {id} no encontrado.")
            : Result<AbcTeamLegacyDto>.Success(item);
    }

    public async Task<Result<AbcTeamLegacyDto>> SaveAbcTeamLegacyAsync(
        SaveAbcTeamLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveAbcTeamLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AbcTeamLegacyDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var tractor = await _dbContext.Units.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.TractorUnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);
        if (tractor is null)
            return Result<AbcTeamLegacyDto>.Failure($"Tractor {request.TractorUnitId} no encontrado.");

        var primaryOp = await _dbContext.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.PrimaryOperatorId && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
        if (primaryOp is null)
            return Result<AbcTeamLegacyDto>.Failure($"Operador principal {request.PrimaryOperatorId} no encontrado.");

        Employee? secondaryOp = null;
        if (request.SecondaryOperatorId.HasValue && request.SecondaryOperatorId.Value > 0)
        {
            secondaryOp = await _dbContext.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.SecondaryOperatorId.Value && e.CompanyId == request.CompanyId && !e.IsDeleted, ct);
            if (secondaryOp is null)
                return Result<AbcTeamLegacyDto>.Failure($"Operador secundario {request.SecondaryOperatorId.Value} no encontrado.");
        }

        var unitIds = new[] { request.Trailer1Id, request.Trailer2Id, request.DollyId }
            .Where(x => x.HasValue && x.Value > 0).Select(x => x!.Value).Distinct().ToList();
        var equipmentUnits = unitIds.Count == 0
            ? new Dictionary<int, Unit>()
            : await _dbContext.Units.AsNoTracking().Where(u => u.CompanyId == request.CompanyId && !u.IsDeleted && unitIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, ct);

        if (request.Trailer1Id.HasValue && !equipmentUnits.ContainsKey(request.Trailer1Id.Value))
            return Result<AbcTeamLegacyDto>.Failure($"Remolque 1 {request.Trailer1Id.Value} no encontrado.");
        if (request.Trailer2Id.HasValue && !equipmentUnits.ContainsKey(request.Trailer2Id.Value))
            return Result<AbcTeamLegacyDto>.Failure($"Remolque 2 {request.Trailer2Id.Value} no encontrado.");
        if (request.DollyId.HasValue && !equipmentUnits.ContainsKey(request.DollyId.Value))
            return Result<AbcTeamLegacyDto>.Failure($"Dolly {request.DollyId.Value} no encontrado.");

        LogisticsProject? project = null;
        if (request.ProjectId.HasValue && request.ProjectId.Value > 0)
        {
            project = await _dbContext.LogisticsProjects.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == request.ProjectId.Value && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
            if (project is null)
                return Result<AbcTeamLegacyDto>.Failure($"Proyecto {request.ProjectId.Value} no encontrado.");
        }

        if (request.IsActive)
        {
            var conflict = await FindActiveTeamConflictAsync(request, ct);
            if (conflict is not null)
                return Result<AbcTeamLegacyDto>.Failure(conflict);
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var teamCode = string.IsNullOrWhiteSpace(request.TeamCode) ? $"TEAM-{tractor.EconomicNumber}" : request.TeamCode.Trim().ToUpperInvariant();
        var teamName = string.IsNullOrWhiteSpace(request.Name) ? $"{tractor.EconomicNumber} / {primaryOp.FullName}" : request.Name.Trim();
        var now = DateTime.UtcNow;

        FleetTeamCrew entity;
        string actionType;
        if (request.Id > 0)
        {
            var existing = await _dbContext.FleetTeamCrews.FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);
            if (existing is null)
                return Result<AbcTeamLegacyDto>.Failure($"Team {request.Id} no encontrado.");

            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
            actionType = "UPDATE";
        }
        else
        {
            entity = new FleetTeamCrew { CompanyId = request.CompanyId, CreatedBy = actor, CreatedAtUtc = now };
            _dbContext.FleetTeamCrews.Add(entity);
            actionType = "CREATE";
        }

        entity.TeamCode = teamCode;
        entity.Name = teamName;
        entity.TractorUnitId = tractor.Id;
        entity.TractorUnitEconomicNumber = tractor.EconomicNumber;
        entity.PrimaryOperatorId = primaryOp.Id;
        entity.PrimaryOperatorName = primaryOp.FullName;
        entity.SecondaryOperatorId = secondaryOp?.Id;
        entity.SecondaryOperatorName = secondaryOp?.FullName ?? string.Empty;
        entity.Trailer1Id = request.Trailer1Id;
        entity.Trailer1EconomicNumber = request.Trailer1Id.HasValue ? equipmentUnits[request.Trailer1Id.Value].EconomicNumber : string.Empty;
        entity.Trailer2Id = request.Trailer2Id;
        entity.Trailer2EconomicNumber = request.Trailer2Id.HasValue ? equipmentUnits[request.Trailer2Id.Value].EconomicNumber : string.Empty;
        entity.DollyId = request.DollyId;
        entity.DollyEconomicNumber = request.DollyId.HasValue ? equipmentUnits[request.DollyId.Value].EconomicNumber : string.Empty;
        entity.ProjectId = project?.Id;
        entity.ProjectName = project?.Name ?? string.Empty;
        entity.Status = request.IsActive ? "Activo" : "Inactivo";
        entity.IsMultipleTripsAllowed = request.IsMultipleTripsAllowed;
        entity.Comments = request.SubStatus?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(ct);

        _dbContext.FleetTeamCompositionHistories.Add(new FleetTeamCompositionHistory
        {
            CompanyId = entity.CompanyId,
            TeamId = entity.Id,
            TractorUnitId = entity.TractorUnitId,
            DollyId = entity.DollyId,
            Trailer1Id = entity.Trailer1Id,
            Trailer2Id = entity.Trailer2Id,
            PrimaryOperatorId = entity.PrimaryOperatorId,
            SecondaryOperatorId = entity.SecondaryOperatorId,
            StatusReg = request.IsActive,
            IsMultipleTripsAllowed = entity.IsMultipleTripsAllowed,
            ProjectId = entity.ProjectId,
            ActionType = actionType,
            CreatedBy = actor,
            CreatedAtUtc = now
        });
        await _dbContext.SaveChangesAsync(ct);

        return await GetAbcTeamByIdLegacyAsync(request.CompanyId, entity.Id, ct);
    }

    public async Task<Result<string>> DeleteAbcTeamLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Empresa e identificador Team son obligatorios.");

        var entity = await _dbContext.FleetTeamCrews
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Team {id} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "Inactivo";
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        _dbContext.FleetTeamCompositionHistories.Add(new FleetTeamCompositionHistory
        {
            CompanyId = entity.CompanyId,
            TeamId = entity.Id,
            TractorUnitId = entity.TractorUnitId,
            DollyId = entity.DollyId,
            Trailer1Id = entity.Trailer1Id,
            Trailer2Id = entity.Trailer2Id,
            PrimaryOperatorId = entity.PrimaryOperatorId,
            SecondaryOperatorId = entity.SecondaryOperatorId,
            StatusReg = false,
            IsMultipleTripsAllowed = entity.IsMultipleTripsAllowed,
            ProjectId = entity.ProjectId,
            ActionType = "DELETE",
            CreatedBy = actor,
            CreatedAtUtc = now
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Articulación Team eliminada correctamente.");
    }

    private async Task<bool> ResolveProjectVisibilityFlagAsync(int companyId, CancellationToken ct)
    {
        var param = await _dbContext.CompanyParameterSettings.AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.CompanyId == companyId &&
                !p.IsDeleted &&
                (p.ParameterKey == "VIEW_PROJECT_TEAM" || p.ParameterKey == "ViewProyectTeam"), ct);

        if (param is null)
            return false;

        var v = param.ParameterValue.Trim().ToUpperInvariant();
        return v is "1" or "TRUE" or "SI" or "S";
    }

    private async Task<string?> FindActiveTeamConflictAsync(SaveAbcTeamLegacyRequest request, CancellationToken ct)
    {
        var others = await _dbContext.FleetTeamCrews.AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Status == "Activo" && x.Id != request.Id)
            .ToListAsync(ct);

        if (others.Any(x => x.TractorUnitId == request.TractorUnitId))
            return "El tractor seleccionado ya pertenece a otro Team activo.";

        if (others.Any(x => x.PrimaryOperatorId == request.PrimaryOperatorId || x.SecondaryOperatorId == request.PrimaryOperatorId))
            return "El operador principal ya pertenece a otro Team activo.";

        if (request.SecondaryOperatorId.HasValue && others.Any(x =>
                x.PrimaryOperatorId == request.SecondaryOperatorId.Value ||
                x.SecondaryOperatorId == request.SecondaryOperatorId.Value))
            return "El operador secundario ya pertenece a otro Team activo.";

        if (request.DollyId.HasValue && others.Any(x => x.DollyId == request.DollyId.Value))
            return "El dolly seleccionado ya pertenece a otro Team activo.";

        if (request.Trailer1Id.HasValue && others.Any(x => x.Trailer1Id == request.Trailer1Id.Value || x.Trailer2Id == request.Trailer1Id.Value))
            return "El remolque 1 ya pertenece a otro Team activo.";

        if (request.Trailer2Id.HasValue && others.Any(x => x.Trailer1Id == request.Trailer2Id.Value || x.Trailer2Id == request.Trailer2Id.Value))
            return "El remolque 2 ya pertenece a otro Team activo.";

        return null;
    }

    private static AbcTeamLegacyDto MapAbcTeamLegacyDto(
        FleetTeamCrew t,
        IReadOnlyDictionary<int, Unit> units,
        IReadOnlyDictionary<int, string> operators,
        bool isProjectVisible)
    {
        units.TryGetValue(t.TractorUnitId, out var tractor);
        Unit? t1 = t.Trailer1Id.HasValue && units.TryGetValue(t.Trailer1Id.Value, out var u1) ? u1 : null;
        Unit? t2 = t.Trailer2Id.HasValue && units.TryGetValue(t.Trailer2Id.Value, out var u2) ? u2 : null;
        Unit? dolly = t.DollyId.HasValue && units.TryGetValue(t.DollyId.Value, out var ud) ? ud : null;

        return new AbcTeamLegacyDto(
            t.Id, t.CompanyId, t.TeamCode, t.Name,
            t.TractorUnitId, tractor?.EconomicNumber ?? t.TractorUnitEconomicNumber, tractor?.Vin ?? string.Empty, tractor?.Plate ?? string.Empty,
            t.PrimaryOperatorId, operators.TryGetValue(t.PrimaryOperatorId, out var op1) ? op1 : t.PrimaryOperatorName,
            t.SecondaryOperatorId, t.SecondaryOperatorId.HasValue && operators.TryGetValue(t.SecondaryOperatorId.Value, out var op2) ? op2 : t.SecondaryOperatorName,
            t.Trailer1Id, t1?.EconomicNumber ?? t.Trailer1EconomicNumber, t1?.Vin ?? string.Empty, t1?.Plate ?? string.Empty,
            t.Trailer2Id, t2?.EconomicNumber ?? t.Trailer2EconomicNumber, t2?.Vin ?? string.Empty, t2?.Plate ?? string.Empty,
            t.DollyId, dolly?.EconomicNumber ?? t.DollyEconomicNumber, dolly?.Vin ?? string.Empty, dolly?.Plate ?? string.Empty,
            t.ProjectId, string.IsNullOrWhiteSpace(t.ProjectName) ? null : t.ProjectName,
            string.Equals(t.Status, "Activo", StringComparison.OrdinalIgnoreCase),
            t.IsMultipleTripsAllowed, t.Comments, isProjectVisible, t.CreatedAtUtc);
    }
}
