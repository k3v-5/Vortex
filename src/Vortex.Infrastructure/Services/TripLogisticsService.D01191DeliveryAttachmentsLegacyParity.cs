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

public partial class TripLogisticsService
{
    public async Task<Result<IReadOnlyList<DeliveryAttachmentReportItemLegacyDto>>> QueryDeliveryAttachmentsReportLegacyAsync(
        int companyId,
        string? folio = null,
        string? unitSearch = null,
        string? operatorSearch = null,
        bool? hasDocuments = null,
        bool? releasedOnly = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<DeliveryAttachmentReportItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TripMasterLogs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var f = folio.Trim().ToUpperInvariant();
            query = query.Where(t => t.Folio.ToUpper().Contains(f));
        }
        if (!string.IsNullOrWhiteSpace(unitSearch))
        {
            var u = unitSearch.Trim().ToUpperInvariant();
            query = query.Where(t => t.UnitEconomicNumber.ToUpper().Contains(u));
        }
        if (!string.IsNullOrWhiteSpace(operatorSearch))
        {
            var op = operatorSearch.Trim().ToUpperInvariant();
            query = query.Where(t => t.PrimaryOperatorName.ToUpper().Contains(op));
        }
        if (startDateUtc.HasValue)
            query = query.Where(t => t.ScheduledDepartureUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(t => t.ScheduledDepartureUtc < endDateUtc.Value.Date.AddDays(1));

        var trips = await query.OrderByDescending(t => t.Id).Take(200).ToListAsync(cancellationToken);
        var orderIds = trips.Select(t => t.AssignmentOrderId).Distinct().ToList();
        var tripIds = trips.Select(t => t.Id).ToList();

        var trackingMap = await _dbContext.AssignmentOrders
            .AsNoTracking()
            .Include(o => o.Tracking)
            .Where(o => o.CompanyId == companyId && orderIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, o => o.Tracking?.EvidencesStatus ?? "SIN_EVIDENCIAS", cancellationToken);

        var logs = await _dbContext.OperationalStatusAuditLogs
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted
                        && l.EntityType == "BITACORA_LIBERACION" && tripIds.Contains(l.EntityId))
            .OrderByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        var list = trips.Select(t =>
        {
            var evStatus = trackingMap.TryGetValue(t.AssignmentOrderId, out var s) ? s : "SIN_EVIDENCIAS";
            bool hasDocs = !string.Equals(evStatus, "SIN_EVIDENCIAS", StringComparison.OrdinalIgnoreCase);
            bool mcRel = logs.FirstOrDefault(l => l.EntityId == t.Id && l.PreviousStatus == "LiberaMC")?.NewStatus == "LIBERADA";
            bool cxcRel = logs.FirstOrDefault(l => l.EntityId == t.Id && l.PreviousStatus == "LiberaCxC")?.NewStatus == "LIBERADA";

            return new DeliveryAttachmentReportItemLegacyDto(
                t.Id, t.AssignmentOrderId, t.Folio, t.UnitEconomicNumber, t.PrimaryOperatorName,
                t.OriginTerminal, t.DestinationTerminal, evStatus, hasDocs, mcRel, cxcRel, t.Status);
        }).ToList();

        if (hasDocuments.HasValue)
            list = list.Where(x => x.HasDocuments == hasDocuments.Value).ToList();
        if (releasedOnly == true)
            list = list.Where(x => x.IsMesaControlReleased && x.IsCollectionsReleased).ToList();

        return Result<IReadOnlyList<DeliveryAttachmentReportItemLegacyDto>>.Success(list);
    }

    public async Task<Result<DeliveryAttachmentReportItemLegacyDto>> SaveTripLiberationCheckLegacyAsync(
        SaveTripLiberationCheckLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.TripMasterLogId <= 0)
            return Result<DeliveryAttachmentReportItemLegacyDto>.Failure("CompanyId y TripMasterLogId son obligatorios.", "VALIDATION_ERROR");

        var field = request.LiberationType?.Trim() ?? string.Empty;
        if (field is not ("LiberaMC" or "LiberaCxC"))
            return Result<DeliveryAttachmentReportItemLegacyDto>.Failure("Tipo debe ser LiberaMC o LiberaCxC.", "INVALID_TYPE");

        if (!request.IsChecked)
        {
            if (string.IsNullOrWhiteSpace(request.Comments))
                return Result<DeliveryAttachmentReportItemLegacyDto>.Failure("El comentario es requerido.", "COMMENT_REQUIRED");
            if (request.Comments.Trim().Length < 5)
                return Result<DeliveryAttachmentReportItemLegacyDto>.Failure("El comentario debe de contar con mas de 5 caracteres.", "COMMENT_TOO_SHORT");
        }

        var trip = await _dbContext.TripMasterLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.TripMasterLogId && t.CompanyId == request.CompanyId && !t.IsDeleted, cancellationToken);
        if (trip is null)
            return Result<DeliveryAttachmentReportItemLegacyDto>.Failure("Bitácora no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        _dbContext.OperationalStatusAuditLogs.Add(new OperationalStatusAuditLog
        {
            CompanyId = request.CompanyId,
            EntityType = "BITACORA_LIBERACION",
            EntityId = trip.Id,
            EntityFolio = trip.Folio,
            PreviousStatus = field,
            NewStatus = request.IsChecked ? "LIBERADA" : "BLOQUEADA",
            ChangedByUser = actor,
            ChangedAtUtc = DateTime.UtcNow,
            Notes = request.Comments?.Trim(),
            CreatedBy = actor
        });
        await _dbContext.SaveChangesAsync(cancellationToken);

        var updated = await QueryDeliveryAttachmentsReportLegacyAsync(request.CompanyId, trip.Folio, cancellationToken: cancellationToken);
        var item = updated.Value?.FirstOrDefault(x => x.TripMasterLogId == trip.Id)
                   ?? new DeliveryAttachmentReportItemLegacyDto(
                       trip.Id, trip.AssignmentOrderId, trip.Folio, trip.UnitEconomicNumber, trip.PrimaryOperatorName,
                       trip.OriginTerminal, trip.DestinationTerminal, "SIN_EVIDENCIAS", false,
                       field == "LiberaMC" && request.IsChecked, field == "LiberaCxC" && request.IsChecked, trip.Status);

        return Result<DeliveryAttachmentReportItemLegacyDto>.Success(item);
    }

    public async Task<Result<string>> BatchLiberateTripsLegacyAsync(
        BatchLiberateTripsLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.TripMasterLogIds is null || request.TripMasterLogIds.Count == 0)
            return Result<string>.Failure("Seleccione al menos un registro.", "EMPTY_SELECTION");

        var ids = request.TripMasterLogIds.Distinct().ToList();
        var trips = await _dbContext.TripMasterLogs
            .AsNoTracking()
            .Where(t => t.CompanyId == request.CompanyId && !t.IsDeleted && ids.Contains(t.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var t in trips)
        {
            _dbContext.OperationalStatusAuditLogs.Add(new OperationalStatusAuditLog
            {
                CompanyId = request.CompanyId,
                EntityType = "BITACORA_LIBERACION",
                EntityId = t.Id,
                EntityFolio = t.Folio,
                PreviousStatus = "LiberaMC",
                NewStatus = "LIBERADA",
                ChangedByUser = actor,
                ChangedAtUtc = now,
                CreatedBy = actor
            });
            _dbContext.OperationalStatusAuditLogs.Add(new OperationalStatusAuditLog
            {
                CompanyId = request.CompanyId,
                EntityType = "BITACORA_LIBERACION",
                EntityId = t.Id,
                EntityFolio = t.Folio,
                PreviousStatus = "LiberaCxC",
                NewStatus = "LIBERADA",
                ChangedByUser = actor,
                ChangedAtUtc = now,
                CreatedBy = actor
            });
        }

        if (trips.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Liberación masiva realizada correctamente.");
    }
}
