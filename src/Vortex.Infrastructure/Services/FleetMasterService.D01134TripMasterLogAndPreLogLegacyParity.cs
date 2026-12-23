// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetMasterService.D01134TripMasterLogAndPreLogLegacyParity.cs" company="Vortex">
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
        // L686: brwBitacoraInfo.aspx (TripMasterLogOperationalSummaryRecords)
        // =========================================================================

        public async Task<Result<List<TripMasterLogOperationalSummaryDto>>> GetTripMasterLogOperationalSummariesAsync(
            TripMasterLogFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _context.TripMasterLogOperationalSummaryRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.TripId.HasValue && request.TripId.Value > 0)
                {
                    query = query.Where(x => x.TripId == request.TripId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.TripFolio))
                {
                    var cleanFolio = request.TripFolio.Trim();
                    query = query.Where(x => x.TripFolio.Contains(cleanFolio));
                }

                if (request.BusinessUnitId.HasValue && request.BusinessUnitId.Value > 0)
                {
                    query = query.Where(x => x.BusinessUnitId == request.BusinessUnitId.Value);
                }

                if (request.RouteId.HasValue && request.RouteId.Value > 0)
                {
                    query = query.Where(x => x.RouteId == request.RouteId.Value);
                }

                var items = await query
                    .OrderByDescending(x => x.TripId)
                    .Select(x => new TripMasterLogOperationalSummaryDto(
                        x.Id,
                        x.CompanyId,
                        x.TripId,
                        x.TripFolio,
                        x.BusinessUnitId,
                        x.BusinessUnitName,
                        x.RouteId,
                        x.RouteName,
                        x.OriginLocation,
                        x.DestinationLocation,
                        x.FinalSectionId,
                        x.EmptyDistanceKm,
                        x.LoadedDistanceKm,
                        x.TotalTollCost,
                        x.ContainerSize,
                        x.AssignmentStatus,
                        x.SpecialConsiderations,
                        x.OperatorObservations,
                        x.OperationsObservations,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<TripMasterLogOperationalSummaryDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar resumen operacional de bitácora de viaje (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<TripMasterLogOperationalSummaryDto>>.Failure("Ocurrió un error al consultar el resumen operacional de la bitácora.");
            }
        }

        public async Task<Result<TripMasterLogOperationalSummaryDto>> SaveTripMasterLogOperationalSummaryAsync(
            SaveTripMasterLogOperationalSummaryRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripMasterLogOperationalSummaryRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    record = new TripMasterLogOperationalSummaryRecord
                    {
                        CompanyId = request.CompanyId,
                        TripId = request.TripId,
                        TripFolio = request.TripFolio.Trim(),
                        BusinessUnitId = request.BusinessUnitId,
                        BusinessUnitName = request.BusinessUnitName,
                        RouteId = request.RouteId,
                        RouteName = request.RouteName,
                        OriginLocation = request.OriginLocation,
                        DestinationLocation = request.DestinationLocation,
                        FinalSectionId = request.FinalSectionId,
                        EmptyDistanceKm = request.EmptyDistanceKm,
                        LoadedDistanceKm = request.LoadedDistanceKm,
                        TotalTollCost = request.TotalTollCost,
                        ContainerSize = request.ContainerSize,
                        AssignmentStatus = request.AssignmentStatus ?? "ACTIVO",
                        SpecialConsiderations = request.SpecialConsiderations,
                        OperatorObservations = request.OperatorObservations,
                        OperationsObservations = request.OperationsObservations,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripMasterLogOperationalSummaryRecords.Add(record);
                }
                else
                {
                    record.TripFolio = request.TripFolio.Trim();
                    record.BusinessUnitId = request.BusinessUnitId;
                    record.BusinessUnitName = request.BusinessUnitName;
                    record.RouteId = request.RouteId;
                    record.RouteName = request.RouteName;
                    record.OriginLocation = request.OriginLocation;
                    record.DestinationLocation = request.DestinationLocation;
                    record.FinalSectionId = request.FinalSectionId;
                    record.EmptyDistanceKm = request.EmptyDistanceKm;
                    record.LoadedDistanceKm = request.LoadedDistanceKm;
                    record.TotalTollCost = request.TotalTollCost;
                    record.ContainerSize = request.ContainerSize;
                    record.AssignmentStatus = request.AssignmentStatus ?? record.AssignmentStatus;
                    record.SpecialConsiderations = request.SpecialConsiderations;
                    record.OperatorObservations = request.OperatorObservations;
                    record.OperationsObservations = request.OperationsObservations;
                    record.UpdatedAtUtc = DateTime.UtcNow;
                    record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";
                }

                await _context.SaveChangesAsync(ct);

                var dto = new TripMasterLogOperationalSummaryDto(
                    record.Id,
                    record.CompanyId,
                    record.TripId,
                    record.TripFolio,
                    record.BusinessUnitId,
                    record.BusinessUnitName,
                    record.RouteId,
                    record.RouteName,
                    record.OriginLocation,
                    record.DestinationLocation,
                    record.FinalSectionId,
                    record.EmptyDistanceKm,
                    record.LoadedDistanceKm,
                    record.TotalTollCost,
                    record.ContainerSize,
                    record.AssignmentStatus,
                    record.SpecialConsiderations,
                    record.OperatorObservations,
                    record.OperationsObservations,
                    record.CreatedAtUtc
                );

                return Result<TripMasterLogOperationalSummaryDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar resumen operacional de bitácora (Viaje: {TripId})", request.TripId);
                return Result<TripMasterLogOperationalSummaryDto>.Failure("Ocurrió un error al guardar el resumen operacional de la bitácora.");
            }
        }

        // =========================================================================
        // L687: brwBitacoraMaster.aspx (TripMasterPreLogConversionRecords)
        // =========================================================================

        public async Task<Result<List<TripMasterPreLogConversionDto>>> GetTripMasterPreLogConversionsAsync(
            TripMasterPreLogFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _context.TripMasterPreLogConversionRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.PreTripId.HasValue && request.PreTripId.Value > 0)
                {
                    query = query.Where(x => x.PreTripId == request.PreTripId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.ConversionStatus))
                {
                    var cleanStatus = request.ConversionStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.ConversionStatus == cleanStatus);
                }

                var items = await query
                    .OrderByDescending(x => x.PreTripId)
                    .Select(x => new TripMasterPreLogConversionDto(
                        x.Id,
                        x.CompanyId,
                        x.PreTripId,
                        x.PreTripFolio,
                        x.ConvertedTripId,
                        x.ConvertedTripFolio,
                        x.TeamId,
                        x.ScheduledDepartureUtc,
                        x.ScheduledArrivalUtc,
                        x.AlternateRouteId,
                        x.IsFullCarHauler,
                        x.RecalculatedExpensesAmount,
                        x.RecalculatedAdvancesAmount,
                        x.ConversionStatus,
                        x.CancellationReason,
                        x.ConversionNotes,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<TripMasterPreLogConversionDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar conversiones de prebitácoras (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<TripMasterPreLogConversionDto>>.Failure("Ocurrió un error al consultar las conversiones de prebitácoras.");
            }
        }

        public async Task<Result<TripMasterPreLogConversionDto>> ConvertPreLogToBitacoraAsync(
            ConvertPreLogToBitacoraRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var existing = await _context.TripMasterPreLogConversionRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PreTripId == request.PreTripId, ct);

                if (existing != null && existing.ConversionStatus == "CONVERTIDO")
                {
                    return Result<TripMasterPreLogConversionDto>.Failure("La prebitácora ya ha sido convertida previamente.");
                }

                if (existing == null)
                {
                    existing = new TripMasterPreLogConversionRecord
                    {
                        CompanyId = request.CompanyId,
                        PreTripId = request.PreTripId,
                        PreTripFolio = request.PreTripFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripMasterPreLogConversionRecords.Add(existing);
                }

                existing.ConvertedTripId = request.ConvertedTripId;
                existing.ConvertedTripFolio = request.ConvertedTripFolio.Trim();
                existing.TeamId = request.TeamId;
                existing.ScheduledDepartureUtc = request.ScheduledDepartureUtc;
                existing.ScheduledArrivalUtc = request.ScheduledArrivalUtc;
                existing.AlternateRouteId = request.AlternateRouteId;
                existing.IsFullCarHauler = request.IsFullCarHauler;
                existing.RecalculatedExpensesAmount = request.RecalculatedExpensesAmount;
                existing.RecalculatedAdvancesAmount = request.RecalculatedAdvancesAmount;
                existing.ConversionStatus = "CONVERTIDO";
                existing.ConversionNotes = request.ConversionNotes;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);

                var dto = new TripMasterPreLogConversionDto(
                    existing.Id,
                    existing.CompanyId,
                    existing.PreTripId,
                    existing.PreTripFolio,
                    existing.ConvertedTripId,
                    existing.ConvertedTripFolio,
                    existing.TeamId,
                    existing.ScheduledDepartureUtc,
                    existing.ScheduledArrivalUtc,
                    existing.AlternateRouteId,
                    existing.IsFullCarHauler,
                    existing.RecalculatedExpensesAmount,
                    existing.RecalculatedAdvancesAmount,
                    existing.ConversionStatus,
                    existing.CancellationReason,
                    existing.ConversionNotes,
                    existing.CreatedAtUtc
                );

                return Result<TripMasterPreLogConversionDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al convertir prebitácora a bitácora (PreTripId: {PreTripId})", request.PreTripId);
                return Result<TripMasterPreLogConversionDto>.Failure("Ocurrió un error al convertir la prebitácora a bitácora.");
            }
        }

        public async Task<Result<bool>> CancelPreLogAsync(
            CancelPreLogRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripMasterPreLogConversionRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PreTripId == request.PreTripId, ct);

                if (record == null)
                {
                    record = new TripMasterPreLogConversionRecord
                    {
                        CompanyId = request.CompanyId,
                        PreTripId = request.PreTripId,
                        PreTripFolio = $"PRE-{request.PreTripId}",
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripMasterPreLogConversionRecords.Add(record);
                }

                record.ConversionStatus = "CANCELADO";
                record.CancellationReason = request.CancellationReason.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar prebitácora (PreTripId: {PreTripId})", request.PreTripId);
                return Result<bool>.Failure("Ocurrió un error al cancelar la prebitácora.");
            }
        }
    }
}
