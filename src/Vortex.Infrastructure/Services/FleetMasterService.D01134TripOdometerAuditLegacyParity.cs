// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetMasterService.D01134TripOdometerAuditLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class FleetMasterService
    {
        // =========================================================================
        // L690: brwBitacorasyKilometrosRecorridos.aspx (TripDistanceOdometerAuditRecords)
        // =========================================================================

        public async Task<Result<List<TripDistanceOdometerAuditDto>>> GetTripDistanceOdometerAuditsAsync(
            TripDistanceOdometerFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _context.TripDistanceOdometerAuditRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.TripId.HasValue && request.TripId.Value > 0)
                {
                    query = query.Where(x => x.TripId == request.TripId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.UnitNumber))
                {
                    var cleanUnit = request.UnitNumber.Trim();
                    query = query.Where(x => x.UnitNumber == cleanUnit);
                }

                if (!string.IsNullOrWhiteSpace(request.AuditStatus))
                {
                    var cleanStatus = request.AuditStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.AuditStatus == cleanStatus);
                }

                var items = await query
                    .OrderByDescending(x => x.TripId)
                    .Select(x => new TripDistanceOdometerAuditDto(
                        x.Id,
                        x.CompanyId,
                        x.TripId,
                        x.TripFolio,
                        x.UnitNumber,
                        x.InitialHubOdometerKm,
                        x.FinalHubOdometerKm,
                        x.HubDistanceKm,
                        x.GpsDistanceKm,
                        x.EcmDistanceKm,
                        x.ToleranceThresholdKm,
                        x.VarianceKm,
                        x.IsDiscrepancyFlagged,
                        x.AuditStatus,
                        x.AuditNotes,
                        x.AuditedAtUtc,
                        x.AuditedBy,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<TripDistanceOdometerAuditDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar auditorías de contadores y kilómetros (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<TripDistanceOdometerAuditDto>>.Failure("Ocurrió un error al consultar las auditorías de odómetros.");
            }
        }

        public async Task<Result<TripDistanceOdometerAuditDto>> RecordTripOdometerAuditAsync(
            RecordTripOdometerAuditRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var hubDist = Math.Max(0m, request.FinalHubOdometerKm - request.InitialHubOdometerKm);
                var maxRef = Math.Max(request.GpsDistanceKm, request.EcmDistanceKm);
                var variance = Math.Abs(hubDist - maxRef);
                var flagged = variance > request.ToleranceThresholdKm;

                var record = await _context.TripDistanceOdometerAuditRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    record = new TripDistanceOdometerAuditRecord
                    {
                        CompanyId = request.CompanyId,
                        TripId = request.TripId,
                        TripFolio = request.TripFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripDistanceOdometerAuditRecords.Add(record);
                }

                record.UnitNumber = request.UnitNumber.Trim();
                record.InitialHubOdometerKm = request.InitialHubOdometerKm;
                record.FinalHubOdometerKm = request.FinalHubOdometerKm;
                record.HubDistanceKm = hubDist;
                record.GpsDistanceKm = request.GpsDistanceKm;
                record.EcmDistanceKm = request.EcmDistanceKm;
                record.ToleranceThresholdKm = request.ToleranceThresholdKm;
                record.VarianceKm = variance;
                record.IsDiscrepancyFlagged = flagged;
                record.AuditStatus = flagged ? "OBSERVADO" : "CONCILIADO";
                record.AuditNotes = request.AuditNotes;
                record.AuditedAtUtc = DateTime.UtcNow;
                record.AuditedBy = _tenantContext.CurrentUser ?? "SYSTEM";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);

                var dto = new TripDistanceOdometerAuditDto(
                    record.Id,
                    record.CompanyId,
                    record.TripId,
                    record.TripFolio,
                    record.UnitNumber,
                    record.InitialHubOdometerKm,
                    record.FinalHubOdometerKm,
                    record.HubDistanceKm,
                    record.GpsDistanceKm,
                    record.EcmDistanceKm,
                    record.ToleranceThresholdKm,
                    record.VarianceKm,
                    record.IsDiscrepancyFlagged,
                    record.AuditStatus,
                    record.AuditNotes,
                    record.AuditedAtUtc,
                    record.AuditedBy,
                    record.CreatedAtUtc
                );

                return Result<TripDistanceOdometerAuditDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar auditoría de odómetro (TripId: {TripId})", request.TripId);
                return Result<TripDistanceOdometerAuditDto>.Failure("Ocurrió un error al registrar la auditoría de odómetro.");
            }
        }

        public async Task<Result<bool>> ReconcileTripOdometerAuditAsync(
            ReconcileTripOdometerAuditRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDistanceOdometerAuditRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AuditRecordId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró registro de auditoría con ID {request.AuditRecordId}.");
                }

                record.AuditStatus = request.AuditStatus.Trim().ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(request.AuditNotes))
                {
                    record.AuditNotes = request.AuditNotes.Trim();
                }
                record.AuditedAtUtc = DateTime.UtcNow;
                record.AuditedBy = _tenantContext.CurrentUser ?? "SYSTEM";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al conciliar registro de auditoría de odómetro (Id: {AuditRecordId})", request.AuditRecordId);
                return Result<bool>.Failure("Ocurrió un error al conciliar el registro de auditoría de odómetro.");
            }
        }
    }
}
