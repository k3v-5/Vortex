using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripOperationalIncidentService
{
    public async Task<Result<LegacyIncidentCatalogBundleDto>> GetLegacyIncidentCatalogsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyIncidentCatalogBundleDto>.Failure("Empresa requerida.");

        var causes = await _dbContext.OperationsIncidentCatalogItems.IgnoreQueryFilters().AsNoTracking()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId)
            .OrderBy(c => c.Name)
            .Select(c => new LegacyIncidentCatalogOptionDto(c.Id, c.Name, string.Empty))
            .ToListAsync(ct);

        var agreements = await _dbContext.IncidentAgreementCatalogs.IgnoreQueryFilters().AsNoTracking()
            .Where(a => !a.IsDeleted && a.CompanyId == companyId)
            .OrderBy(a => a.Name)
            .Select(a => new LegacyIncidentCatalogOptionDto(a.Id, a.Name, string.Empty))
            .ToListAsync(ct);

        var types = await _dbContext.TripIncidentTypeCatalogs.IgnoreQueryFilters().AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId)
            .OrderBy(t => t.TypeName)
            .Select(t => new LegacyIncidentCatalogOptionDto(t.Id, t.TypeName, t.TypeCode))
            .ToListAsync(ct);

        return Result<LegacyIncidentCatalogBundleDto>.Success(
            new LegacyIncidentCatalogBundleDto(causes, agreements, types));
    }

    public async Task<Result<IncidentBitacoraInfoDto>> GetBitacoraSummaryForIncidentAsync(
        int companyId,
        int assignmentOrderId,
        bool takeMonitorFollowUp,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentBitacoraInfoDto>.Failure("Empresa requerida.");

        var order = await _dbContext.AssignmentOrders.IgnoreQueryFilters()
            .Include(a => a.Resources)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.Id == assignmentOrderId, ct);

        if (order is null)
            return Result<IncidentBitacoraInfoDto>.Failure("Bitácora de viaje no encontrada.");

        var unitId = order.Resources?.UnitId ?? 0;
        var driverId = order.Resources?.PrimaryDriverId ?? 0;

        var unit = unitId > 0
            ? await _dbContext.Units.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.CompanyId == companyId && u.Id == unitId, ct)
            : null;

        var driver = driverId > 0
            ? await _dbContext.Employees.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.Id == driverId, ct)
            : null;

        var followUpNote = takeMonitorFollowUp
            ? $"Seguimiento asignado a {(string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim())}"
            : null;

        return Result<IncidentBitacoraInfoDto>.Success(new IncidentBitacoraInfoDto(
            order.Id,
            order.Folio,
            unit?.Id ?? unitId,
            unit?.EconomicNumber ?? string.Empty,
            unit?.UnitType ?? string.Empty,
            driver?.Id ?? driverId,
            driver?.FullName ?? string.Empty,
            followUpNote));
    }

    public async Task<Result<LegacyTripIncidentDetailDto>> GetLegacyIncidentByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyTripIncidentDetailDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripOperationalIncidents.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == id, ct);

        if (entity is null)
            return Result<LegacyTripIncidentDetailDto>.Failure("Incidencia no encontrada.");

        var ext = await _dbContext.TripIncidentLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TripOperationalIncidentId == entity.Id, ct);

        return Result<LegacyTripIncidentDetailDto>.Success(MapLegacyIncidentDetail(entity, ext));
    }

    public async Task<Result<LegacyTripIncidentDetailDto>> SaveLegacyIncidentAsync(
        int companyId,
        SaveLegacyTripIncidentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyTripIncidentDetailDto>.Failure("Empresa requerida.");
        if (request.TrafficIncidentTypeId <= 0)
            return Result<LegacyTripIncidentDetailDto>.Failure("Es necesario seleccionar un Tipo de Incidencia");

        var typeEntity = await _dbContext.TripIncidentTypeCatalogs.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(t => !t.IsDeleted && t.CompanyId == companyId && t.Id == request.TrafficIncidentTypeId, ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        TripOperationalIncident entity;
        if (request.Id > 0)
        {
            var found = await _dbContext.TripOperationalIncidents.IgnoreQueryFilters()
                .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == request.Id, ct);
            if (found is null)
                return Result<LegacyTripIncidentDetailDto>.Failure("Incidencia no encontrada.");
            entity = found;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new TripOperationalIncident
            {
                CompanyId = companyId,
                IncidentFolio = $"INC-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                Status = "ABIERTA",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TripOperationalIncidents.AddAsync(entity, ct);
        }

        entity.AssignmentOrderId = request.AssignmentOrderId;
        entity.UnitId = request.UnitId;
        entity.UnitEconomicNumber = request.UnitEconomicNumber?.Trim() ?? string.Empty;
        entity.OperatorId = request.OperatorId;
        entity.OperatorFullName = request.OperatorFullName?.Trim() ?? string.Empty;
        entity.IncidentTypeId = request.TrafficIncidentTypeId;
        entity.IncidentTypeCode = typeEntity?.TypeCode ?? $"T-{request.TrafficIncidentTypeId}";
        entity.IncidentLocation = request.IncidentLocation?.Trim() ?? string.Empty;
        entity.Description = request.Description?.Trim() ?? string.Empty;
        entity.IncidentDateUtc = request.IncidentDateUtc ?? now;

        await _dbContext.SaveChangesAsync(ct);

        var ext = await _dbContext.TripIncidentLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TripOperationalIncidentId == entity.Id, ct);

        if (ext is null)
        {
            ext = new TripIncidentLegacyExtension
            {
                CompanyId = companyId,
                TripOperationalIncidentId = entity.Id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TripIncidentLegacyExtensions.AddAsync(ext, ct);
        }
        else
        {
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = actor;
        }

        ext.TripLogBitacoraId = request.TripLogBitacoraId;
        ext.ReportedByEmployeeId = request.ReportedByEmployeeId;
        ext.ReportedByName = request.ReportedByName?.Trim() ?? string.Empty;
        ext.AssetType = request.AssetType?.Trim() ?? string.Empty;
        ext.SystemGroupId = request.SystemGroupId;
        ext.SystemGroupName = request.SystemGroupName?.Trim() ?? string.Empty;
        ext.FailureTaskId = request.FailureTaskId;
        ext.FailureTaskName = request.FailureTaskName?.Trim() ?? string.Empty;
        ext.OperatorComments = request.OperatorComments?.Trim() ?? string.Empty;
        ext.HrComments = request.HrComments?.Trim() ?? string.Empty;
        ext.OperationsCauseTypeId = request.OperationsCauseTypeId;
        ext.OperationsCauseTypeName = request.OperationsCauseTypeName?.Trim() ?? string.Empty;
        ext.AgreementId = request.AgreementId;
        ext.TrafficIncidentTypeId = request.TrafficIncidentTypeId;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyTripIncidentDetailDto>.Success(
            MapLegacyIncidentDetail(entity, ext, "El registro fue guardado exitosamente!."));
    }

    public async Task<Result<string>> DeleteLegacyIncidentAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripOperationalIncidents.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == id, ct);
        if (entity is null)
            return Result<string>.Failure("Incidencia no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.TripIncidentLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TripOperationalIncidentId == entity.Id, ct);
        if (ext != null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("El registro fue eliminado exitosamente!.");
    }

    private static LegacyTripIncidentDetailDto MapLegacyIncidentDetail(
        TripOperationalIncident entity,
        TripIncidentLegacyExtension? ext,
        string? message = null) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.IncidentFolio,
            entity.AssignmentOrderId,
            ext?.TripLogBitacoraId ?? entity.AssignmentOrderId,
            ext?.ReportedByEmployeeId ?? 0,
            ext?.ReportedByName ?? string.Empty,
            entity.UnitId,
            entity.UnitEconomicNumber,
            ext?.AssetType ?? string.Empty,
            entity.OperatorId,
            entity.OperatorFullName,
            ext?.SystemGroupId ?? 0,
            ext?.SystemGroupName ?? string.Empty,
            ext?.FailureTaskId ?? 0,
            ext?.FailureTaskName ?? string.Empty,
            ext?.OperatorComments ?? string.Empty,
            ext?.HrComments ?? string.Empty,
            ext?.OperationsCauseTypeId ?? 0,
            ext?.OperationsCauseTypeName ?? string.Empty,
            ext?.AgreementId ?? 0,
            ext?.TrafficIncidentTypeId ?? entity.IncidentTypeId,
            entity.IncidentLocation,
            entity.Description,
            ext?.ClosingComments ?? string.Empty,
            entity.Status,
            entity.IncidentDateUtc,
            message);
}
