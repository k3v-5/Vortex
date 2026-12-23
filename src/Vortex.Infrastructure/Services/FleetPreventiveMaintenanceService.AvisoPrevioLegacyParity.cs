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

public partial class FleetPreventiveMaintenanceService
{
    public async Task<Result<IReadOnlyList<NoticeOfFaultLegacyDto>>> GetNoticesOfFaultLegacyAsync(
        int companyId,
        int? vehicleId = null,
        string? filter = null,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.WorkshopNoticeOfFaults
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => n.CompanyId == cid && !n.IsDeleted);

        if (vehicleId.HasValue && vehicleId.Value > 0)
            query = query.Where(n => n.VehicleId == vehicleId.Value);

        var parents = await query.OrderByDescending(n => n.CreatedAtUtc).ThenByDescending(n => n.Id).ToListAsync(ct);
        var ids = parents.Select(p => p.Id).ToList();
        var exts = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(e => e.CompanyId == cid && !e.IsDeleted && ids.Contains(e.WorkshopNoticeOfFaultId))
            .ToDictionaryAsync(e => e.WorkshopNoticeOfFaultId, ct);

        IEnumerable<NoticeOfFaultLegacyDto> list = parents
            .Select(p => MapNoticeOfFaultLegacyDto(p, exts.GetValueOrDefault(p.Id), string.Empty));

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            list = list.Where(i =>
                i.NoticeFolio.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.EconomicNumber.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.OperatorName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || i.ClaimNumber.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return Result<IReadOnlyList<NoticeOfFaultLegacyDto>>.Success(list.ToList());
    }

    public async Task<Result<NoticeOfFaultLegacyDto>> GetNoticeOfFaultLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkshopNoticeOfFaults
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id && n.CompanyId == cid && !n.IsDeleted, ct);

        if (entity is null)
            return Result<NoticeOfFaultLegacyDto>.Failure("Aviso previo de incidencia no encontrado.");

        var ext = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.WorkshopNoticeOfFaultId == id && e.CompanyId == cid && !e.IsDeleted, ct);

        return Result<NoticeOfFaultLegacyDto>.Success(MapNoticeOfFaultLegacyDto(entity, ext, string.Empty));
    }

    public async Task<Result<NoticeOfFaultLegacyDto>> SaveNoticeOfFaultLegacyAsync(
        int companyId,
        SaveNoticeOfFaultLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.VehicleId <= 0)
            return Result<NoticeOfFaultLegacyDto>.Failure("Unidad/Activo es requerido.");

        if (string.IsNullOrWhiteSpace(request.AssetType))
            return Result<NoticeOfFaultLegacyDto>.Failure("Tipo de activo es requerido.");

        if (request.OperatorWorkerId <= 0 || string.IsNullOrWhiteSpace(request.OperatorName))
            return Result<NoticeOfFaultLegacyDto>.Failure("Trabajador/Operador responsable es requerido.");

        if (request.Trailer2Id.HasValue && request.Trailer2Id.Value > 0 && (!request.Trailer1Id.HasValue || request.Trailer1Id.Value <= 0))
            return Result<NoticeOfFaultLegacyDto>.Failure("Seleccione el Remolque1");

        var cid = companyId > 0 ? companyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var incidentName = request.OperationsIncidentName?.Trim() ?? string.Empty;
        if (request.OperationsIncidentId.HasValue && request.OperationsIncidentId.Value > 0 && string.IsNullOrWhiteSpace(incidentName))
        {
            var cat = await _dbContext.OperationsIncidentCatalogItems
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == request.OperationsIncidentId.Value && i.CompanyId == cid && !i.IsDeleted, ct);
            incidentName = cat?.Name ?? incidentName;
        }

        var companyTotalCost = Math.Round(
            request.InfractionCost + request.MaintenanceCost + request.GratuityCost + request.InsuranceCost + request.TowingCost,
            2,
            MidpointRounding.AwayFromZero);

        WorkshopNoticeOfFault? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.WorkshopNoticeOfFaults
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(n => n.Id == request.Id.Value && n.CompanyId == cid && !n.IsDeleted, ct);
            if (entity is null)
                return Result<NoticeOfFaultLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        if (entity is null)
        {
            entity = new WorkshopNoticeOfFault
            {
                CompanyId = cid,
                NoticeFolio = $"AVP-{now:yyyyMMdd}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 10000:D4}",
                VehicleId = request.VehicleId,
                EconomicNumber = (request.EconomicNumber ?? string.Empty).Trim().ToUpperInvariant(),
                OperatorWorkerId = request.OperatorWorkerId,
                OperatorName = request.OperatorName.Trim(),
                Severity = string.IsNullOrWhiteSpace(request.Severity) ? "MEDIA" : request.Severity.Trim().ToUpperInvariant(),
                ReportedLocationDesc = request.Observations?.Trim() ?? string.Empty,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                OperatorComments = request.OperatorComments?.Trim() ?? string.Empty,
                Status = "PENDIENTE",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.WorkshopNoticeOfFaults.Add(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
        else
        {
            entity.VehicleId = request.VehicleId;
            entity.EconomicNumber = (request.EconomicNumber ?? string.Empty).Trim().ToUpperInvariant();
            entity.OperatorWorkerId = request.OperatorWorkerId;
            entity.OperatorName = request.OperatorName.Trim();
            entity.ReportedLocationDesc = request.Observations?.Trim() ?? string.Empty;
            entity.Latitude = request.Latitude;
            entity.Longitude = request.Longitude;
            entity.OperatorComments = request.OperatorComments?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        var ext = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkshopNoticeOfFaultId == entity.Id && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new WorkshopNoticeOfFaultLegacyExtension
            {
                CompanyId = cid,
                WorkshopNoticeOfFaultId = entity.Id,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.WorkshopNoticeOfFaultLegacyExtensions.Add(ext);
        }

        ext.IncidentDateTimeUtc = request.IncidentDateTimeUtc.HasValue && request.IncidentDateTimeUtc.Value != default
            ? DateTime.SpecifyKind(request.IncidentDateTimeUtc.Value, DateTimeKind.Utc)
            : now;
        ext.AssetType = request.AssetType.Trim();
        ext.ReportedByWorkerId = request.ReportedByWorkerId;
        ext.ReportedByWorkerName = request.ReportedByWorkerName?.Trim() ?? string.Empty;
        ext.OperationsIncidentId = request.OperationsIncidentId;
        ext.OperationsIncidentName = incidentName;
        ext.OriginBase = request.OriginBase?.Trim() ?? string.Empty;
        ext.DispatchBase = request.DispatchBase?.Trim() ?? string.Empty;
        ext.TripLogFolio = request.TripLogFolio?.Trim() ?? string.Empty;
        ext.DollyId = request.DollyId;
        ext.DollyEconomicNumber = request.DollyEconomicNumber?.Trim() ?? string.Empty;
        ext.Trailer1Id = request.Trailer1Id;
        ext.Trailer1EconomicNumber = request.Trailer1EconomicNumber?.Trim() ?? string.Empty;
        ext.Trailer2Id = request.Trailer2Id;
        ext.Trailer2EconomicNumber = request.Trailer2EconomicNumber?.Trim() ?? string.Empty;
        ext.ClaimNumber = request.ClaimNumber?.Trim() ?? string.Empty;
        ext.InsurerReportNumber = request.InsurerReportNumber?.Trim() ?? string.Empty;
        ext.ClaimType1 = request.ClaimType1?.Trim() ?? string.Empty;
        ext.ClaimType2 = request.ClaimType2?.Trim() ?? string.Empty;
        ext.IsResponsible = request.IsResponsible;
        ext.HasInjured = request.HasInjured;
        ext.HasFatalities = request.HasFatalities;
        ext.SiniestroType = request.SiniestroType?.Trim() ?? string.Empty;
        ext.InsurerName = request.InsurerName?.Trim() ?? string.Empty;
        ext.ClientName = request.ClientName?.Trim() ?? string.Empty;
        ext.ConclusionTractor = request.ConclusionTractor?.Trim() ?? string.Empty;
        ext.ConclusionTrailer1 = request.ConclusionTrailer1?.Trim() ?? string.Empty;
        ext.ConclusionTrailer2 = request.ConclusionTrailer2?.Trim() ?? string.Empty;
        ext.ConclusionDolly = request.ConclusionDolly?.Trim() ?? string.Empty;
        ext.DetailedObservation = request.DetailedObservation?.Trim() ?? string.Empty;
        ext.MaintenanceCost = request.MaintenanceCost;
        ext.GratuityCost = request.GratuityCost;
        ext.InsuranceCost = request.InsuranceCost;
        ext.TowingCost = request.TowingCost;
        ext.InfractionCost = request.InfractionCost;
        ext.CompanyTotalCost = companyTotalCost;
        ext.ChargeToOperator = request.ChargeToOperator;
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<NoticeOfFaultLegacyDto>.Success(
            MapNoticeOfFaultLegacyDto(entity, ext, $"El registro {entity.Id} fue guardado!."));
    }

    public async Task<Result<string>> DeleteNoticeOfFaultLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkshopNoticeOfFaults
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(n => n.Id == id && n.CompanyId == cid && !n.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Aviso previo de incidencia no encontrado.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;

        var ext = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkshopNoticeOfFaultId == id && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Aviso previo eliminado correctamente.");
    }

    public async Task<Result<NoticeOfFaultLegacyDto>> SendNoticeOfFaultEmailLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.WorkshopNoticeOfFaults
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.Id == id && n.CompanyId == cid && !n.IsDeleted, ct);

        if (entity is null)
            return Result<NoticeOfFaultLegacyDto>.Failure("¡Error al enviar correo! intente mas tarde o llame a soporte por favor.");

        var ext = await _dbContext.WorkshopNoticeOfFaultLegacyExtensions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => e.WorkshopNoticeOfFaultId == id && e.CompanyId == cid && !e.IsDeleted, ct);
        if (ext is null)
            return Result<NoticeOfFaultLegacyDto>.Failure("¡Error al enviar correo! intente mas tarde o llame a soporte por favor.");

        ext.EmailSentCount += 1;
        ext.LastEmailSentAtUtc = DateTime.UtcNow;
        ext.UpdatedAtUtc = DateTime.UtcNow;
        ext.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<NoticeOfFaultLegacyDto>.Success(
            MapNoticeOfFaultLegacyDto(entity, ext, "¡Correo enviado correctamente!"));
    }

    private static NoticeOfFaultLegacyDto MapNoticeOfFaultLegacyDto(
        WorkshopNoticeOfFault n,
        WorkshopNoticeOfFaultLegacyExtension? ext,
        string message) =>
        new(
            n.Id,
            n.CompanyId,
            n.NoticeFolio,
            n.VehicleId,
            n.EconomicNumber,
            ext?.AssetType ?? string.Empty,
            n.OperatorWorkerId,
            n.OperatorName,
            ext?.ReportedByWorkerId,
            ext?.ReportedByWorkerName ?? string.Empty,
            ext?.IncidentDateTimeUtc ?? n.CreatedAtUtc,
            ext?.OperationsIncidentId,
            ext?.OperationsIncidentName ?? string.Empty,
            ext?.OriginBase ?? string.Empty,
            ext?.DispatchBase ?? string.Empty,
            ext?.TripLogFolio ?? string.Empty,
            string.IsNullOrWhiteSpace(ext?.DispatchBase) && string.IsNullOrWhiteSpace(ext?.TripLogFolio),
            n.Latitude,
            n.Longitude,
            ext?.DollyId,
            ext?.DollyEconomicNumber ?? string.Empty,
            ext?.Trailer1Id,
            ext?.Trailer1EconomicNumber ?? string.Empty,
            ext?.Trailer2Id,
            ext?.Trailer2EconomicNumber ?? string.Empty,
            n.OperatorComments,
            ext?.ClaimNumber ?? string.Empty,
            ext?.InsurerReportNumber ?? string.Empty,
            ext?.ClaimType1 ?? string.Empty,
            ext?.ClaimType2 ?? string.Empty,
            ext?.IsResponsible ?? false,
            ext?.HasInjured ?? false,
            ext?.HasFatalities ?? false,
            ext?.SiniestroType ?? string.Empty,
            ext?.InsurerName ?? string.Empty,
            ext?.ClientName ?? string.Empty,
            ext?.ConclusionTractor ?? string.Empty,
            ext?.ConclusionTrailer1 ?? string.Empty,
            ext?.ConclusionTrailer2 ?? string.Empty,
            ext?.ConclusionDolly ?? string.Empty,
            ext?.DetailedObservation ?? string.Empty,
            ext?.MaintenanceCost ?? 0m,
            ext?.GratuityCost ?? 0m,
            ext?.InsuranceCost ?? 0m,
            ext?.TowingCost ?? 0m,
            ext?.InfractionCost ?? 0m,
            ext?.CompanyTotalCost ?? 0m,
            ext?.ChargeToOperator ?? false,
            n.Status,
            ext?.EmailSentCount ?? 0,
            ext?.LastEmailSentAtUtc,
            message);
}
