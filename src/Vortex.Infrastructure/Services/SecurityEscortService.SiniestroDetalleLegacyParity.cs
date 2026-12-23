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

public partial class SecurityEscortService
{
    public async Task<Result<IReadOnlyList<TripRouteSiniestroStatusLegacyDto>>> ListTripRouteSiniestroLogsLegacyAsync(
        int companyId,
        int? assignmentOrderId = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TripRouteSiniestroStatusLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TripRouteSiniestroStatusLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted);

        if (assignmentOrderId is > 0)
            query = query.Where(l => l.AssignmentOrderId == assignmentOrderId.Value);

        var logs = await query
            .OrderByDescending(l => l.EventTimestampUtc)
            .ThenByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        var logIds = logs.Select(l => l.Id).ToList();
        var resources = await _dbContext.TripRouteSiniestroResourceStatuses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && logIds.Contains(r.TripRouteSiniestroStatusLogId))
            .ToListAsync(cancellationToken);

        var grouped = resources.GroupBy(r => r.TripRouteSiniestroStatusLogId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<TripRouteSiniestroResourceStatusDto>)g.Select(MapResourceStatus).ToList());

        var dtos = logs.Select(l => MapSiniestroLog(
            l,
            grouped.TryGetValue(l.Id, out var list) ? list : Array.Empty<TripRouteSiniestroResourceStatusDto>())).ToList();

        return Result<IReadOnlyList<TripRouteSiniestroStatusLegacyDto>>.Success(dtos);
    }

    public async Task<Result<TripRouteSiniestroStatusLegacyDto>> GetTripRouteSiniestroLogLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("Empresa requerida.");

        var log = await _dbContext.TripRouteSiniestroStatusLogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.CompanyId == companyId && l.Id == id && !l.IsDeleted, cancellationToken);

        if (log == null)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("Registro de siniestro de ruta no encontrado.", "NOT_FOUND");

        var resources = await _dbContext.TripRouteSiniestroResourceStatuses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.TripRouteSiniestroStatusLogId == log.Id && !r.IsDeleted)
            .Select(r => new TripRouteSiniestroResourceStatusDto(
                r.Id, r.ResourceRole, r.ResourceId, r.ResourceStatus, r.LocalityId, r.Observations, r.IsUpdated))
            .ToListAsync(cancellationToken);

        return Result<TripRouteSiniestroStatusLegacyDto>.Success(MapSiniestroLog(log, resources));
    }

    public async Task<Result<TripRouteSiniestroStatusLegacyDto>> SaveTripRouteSiniestroStatusLegacyAsync(
        SaveTripRouteSiniestroStatusLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("Empresa requerida.");

        if (!request.CanCancelOrCutAssignment)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("No cuenta con permiso para cortar/siniestrar la asignación.");

        if (request.AssignmentOrderId <= 0)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("Es necesario seleccionar un viaje");

        var targetStatus = ResolveAssignmentTargetStatus(request.ModeCode);
        if (targetStatus == null)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure("Estatus de asignación inválido. Valores permitidos: SINIESTRADO, CANCELADO, FINALIZADO.");

        var resourceInputs = CollectAndValidateResources(request, out var validationError);
        if (validationError != null)
            return Result<TripRouteSiniestroStatusLegacyDto>.Failure(validationError);

        AccidentClaimRecord? linkedClaim = null;
        if (request.AccidentClaimRecordId is > 0)
        {
            linkedClaim = await _dbContext.AccidentClaimRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Id == request.AccidentClaimRecordId.Value && !c.IsDeleted, cancellationToken);
            if (linkedClaim == null)
                return Result<TripRouteSiniestroStatusLegacyDto>.Failure("El siniestro referenciado no pertenece a la empresa.", "NOT_FOUND");
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var ordersCount = request.Orders?.Count ?? 0;

        var log = new TripRouteSiniestroStatusLog
        {
            CompanyId = request.CompanyId,
            AccidentClaimRecordId = linkedClaim?.Id,
            AssignmentOrderId = request.AssignmentOrderId,
            TargetAssignmentStatus = targetStatus,
            GeneralLocalityId = request.GeneralLocalityId,
            TotalKm = request.TotalKm,
            TotalDiesel = request.TotalDiesel,
            EventTimestampUtc = request.EventTimestampUtc ?? DateTime.UtcNow,
            GeneralObservations = request.GeneralObservations?.Trim() ?? string.Empty,
            OrdersUpdatedCount = ordersCount,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.TripRouteSiniestroStatusLogs.AddAsync(log, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var resourceEntities = new List<TripRouteSiniestroResourceStatus>(resourceInputs.Count);
        foreach (var item in resourceInputs)
        {
            resourceEntities.Add(new TripRouteSiniestroResourceStatus
            {
                CompanyId = request.CompanyId,
                TripRouteSiniestroStatusLogId = log.Id,
                ResourceRole = item.ResourceRole,
                ResourceId = item.ResourceId,
                ResourceStatus = item.ResourceStatus.Trim(),
                LocalityId = item.LocalityId,
                Observations = item.Observations?.Trim() ?? string.Empty,
                IsUpdated = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        if (resourceEntities.Count > 0)
            await _dbContext.TripRouteSiniestroResourceStatuses.AddRangeAsync(resourceEntities, cancellationToken);

        if (linkedClaim != null)
        {
            linkedClaim.Status = targetStatus;
            if (!string.IsNullOrWhiteSpace(request.UnitStatus))
                linkedClaim.StatusTractorEquipment = request.UnitStatus.Trim();
            if (!string.IsNullOrWhiteSpace(request.Trailer1Status))
                linkedClaim.StatusTrailerEquipment = request.Trailer1Status.Trim();
            linkedClaim.UpdatedBy = actor;
            linkedClaim.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<TripRouteSiniestroStatusLegacyDto>.Success(
            MapSiniestroLog(log, resourceEntities.Select(MapResourceStatus).ToList()));
    }

    private static string? ResolveAssignmentTargetStatus(string? modeCode)
    {
        if (string.IsNullOrWhiteSpace(modeCode))
            return null;

        return modeCode.Trim().ToUpperInvariant() switch
        {
            "S" or "SINIESTRADO" => "SINIESTRADO",
            "C" or "CANCELADO" => "CANCELADO",
            "F" or "FINALIZADO" => "FINALIZADO",
            _ => null
        };
    }

    private static List<TripRouteSiniestroResourceStatusInput> CollectAndValidateResources(
        SaveTripRouteSiniestroStatusLegacyRequest req,
        out string? error)
    {
        error = null;
        var list = new List<TripRouteSiniestroResourceStatusInput>();
        var statusErrors = 0;
        var localityErrors = 0;

        void CheckSingle(string role, int? id, string? status, int? localityId, string? obs)
        {
            if (id is not > 0)
                return;

            if (string.IsNullOrWhiteSpace(status) || status.Trim().ToUpperInvariant().Contains("SELECCI"))
                statusErrors++;

            if (localityId is not > 0)
                localityErrors++;

            list.Add(new TripRouteSiniestroResourceStatusInput(
                role,
                id.Value,
                status?.Trim() ?? string.Empty,
                localityId ?? 0,
                obs));
        }

        CheckSingle("UNIT", req.UnitId, req.UnitStatus, req.UnitLocalityId, req.UnitObservations);
        CheckSingle("DOLLY", req.DollyId, req.DollyStatus, req.DollyLocalityId, req.DollyObservations);
        CheckSingle("TRAILER_1", req.Trailer1Id, req.Trailer1Status, req.Trailer1LocalityId, req.Trailer1Observations);
        CheckSingle("TRAILER_2", req.Trailer2Id, req.Trailer2Status, req.Trailer2LocalityId, req.Trailer2Observations);
        CheckSingle("OPERATOR", req.OperatorId, req.OperatorSubStatus, req.OperatorLocalityId, req.OperatorObservations);
        CheckSingle("SECOND_OPERATOR", req.SecondaryOperatorId, req.SecondaryOperatorSubStatus, req.SecondaryOperatorLocalityId, req.SecondaryOperatorObservations);

        if (req.Orders != null)
        {
            foreach (var ord in req.Orders)
            {
                if (string.IsNullOrWhiteSpace(ord.ResourceStatus) || ord.ResourceStatus.Trim().ToUpperInvariant().Contains("SELECCI"))
                    statusErrors++;

                if (ord.LocalityId <= 0)
                    localityErrors++;

                list.Add(new TripRouteSiniestroResourceStatusInput(
                    "ORDER",
                    ord.ResourceId,
                    ord.ResourceStatus.Trim(),
                    ord.LocalityId,
                    ord.Observations));
            }
        }

        if (req.GeneralLocalityId <= 0)
            localityErrors++;

        if (statusErrors > 0)
            error = "Es necesario seleccionar los estatus";
        else if (localityErrors > 0)
            error = "Es necesario seleccionar todas las localidades";

        return list;
    }

    private static TripRouteSiniestroResourceStatusDto MapResourceStatus(TripRouteSiniestroResourceStatus r) => new(
        r.Id, r.ResourceRole, r.ResourceId, r.ResourceStatus, r.LocalityId, r.Observations, r.IsUpdated);

    private static TripRouteSiniestroStatusLegacyDto MapSiniestroLog(
        TripRouteSiniestroStatusLog l,
        IReadOnlyList<TripRouteSiniestroResourceStatusDto> resources) => new(
        l.Id,
        l.CompanyId,
        l.AccidentClaimRecordId,
        l.AssignmentOrderId,
        l.TargetAssignmentStatus,
        l.GeneralLocalityId,
        l.TotalKm,
        l.TotalDiesel,
        l.EventTimestampUtc,
        l.GeneralObservations,
        l.OrdersUpdatedCount,
        l.Status,
        resources);
}
