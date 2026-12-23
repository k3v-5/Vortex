// —————————————————————————————————————————————————————————————————————————————
// <copyright file="FleetMasterService.D01134TripDispatchLegacyParity.cs" company="Vortex">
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

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
    {
        // =========================================================================
        // L688: brwBitacorasDespacho.aspx (TripDispatchEquipmentAssignmentRecords)
        // =========================================================================

        public async Task<Result<List<TripDispatchEquipmentAssignmentDto>>> GetTripDispatchEquipmentAssignmentsAsync(
            TripDispatchEquipmentFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _context.TripDispatchEquipmentAssignmentRecords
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

                if (!string.IsNullOrWhiteSpace(request.DispatchStatus))
                {
                    var cleanStatus = request.DispatchStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.DispatchStatus == cleanStatus);
                }

                var items = await query
                    .OrderByDescending(x => x.TripId)
                    .Select(x => new TripDispatchEquipmentAssignmentDto(
                        x.Id,
                        x.CompanyId,
                        x.TripId,
                        x.TripFolio,
                        x.TractorUnitId,
                        x.TractorUnitNumber,
                        x.DollyId,
                        x.DollyNumber,
                        x.Trailer1Id,
                        x.Trailer1Number,
                        x.Trailer2Id,
                        x.Trailer2Number,
                        x.LeadOperatorId,
                        x.LeadOperatorName,
                        x.ReliefOperatorId,
                        x.ReliefOperatorName,
                        x.HasLashingManeuver,
                        x.HasAccessoryDelivery,
                        x.FuelVoucherFolio,
                        x.WorkshopAppointmentVerified,
                        x.DispatchStatus,
                        x.DispatchedAtUtc,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<TripDispatchEquipmentAssignmentDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar asignaciones de despacho (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<TripDispatchEquipmentAssignmentDto>>.Failure("Ocurrió un error al consultar las asignaciones de despacho.");
            }
        }

        public async Task<Result<TripDispatchEquipmentAssignmentDto>> AssignDispatchEquipmentAsync(
            AssignDispatchEquipmentRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDispatchEquipmentAssignmentRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    record = new TripDispatchEquipmentAssignmentRecord
                    {
                        CompanyId = request.CompanyId,
                        TripId = request.TripId,
                        TripFolio = request.TripFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripDispatchEquipmentAssignmentRecords.Add(record);
                }

                record.TractorUnitId = request.TractorUnitId;
                record.TractorUnitNumber = request.TractorUnitNumber?.Trim();
                record.DollyId = request.DollyId;
                record.DollyNumber = request.DollyNumber?.Trim();
                record.Trailer1Id = request.Trailer1Id;
                record.Trailer1Number = request.Trailer1Number?.Trim();
                record.Trailer2Id = request.Trailer2Id;
                record.Trailer2Number = request.Trailer2Number?.Trim();
                record.LeadOperatorId = request.LeadOperatorId;
                record.LeadOperatorName = request.LeadOperatorName?.Trim();
                record.ReliefOperatorId = request.ReliefOperatorId;
                record.ReliefOperatorName = request.ReliefOperatorName?.Trim();
                record.HasLashingManeuver = request.HasLashingManeuver;
                record.HasAccessoryDelivery = request.HasAccessoryDelivery;
                record.FuelVoucherFolio = request.FuelVoucherFolio?.Trim();
                record.WorkshopAppointmentVerified = request.WorkshopAppointmentVerified;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);

                var dto = new TripDispatchEquipmentAssignmentDto(
                    record.Id,
                    record.CompanyId,
                    record.TripId,
                    record.TripFolio,
                    record.TractorUnitId,
                    record.TractorUnitNumber,
                    record.DollyId,
                    record.DollyNumber,
                    record.Trailer1Id,
                    record.Trailer1Number,
                    record.Trailer2Id,
                    record.Trailer2Number,
                    record.LeadOperatorId,
                    record.LeadOperatorName,
                    record.ReliefOperatorId,
                    record.ReliefOperatorName,
                    record.HasLashingManeuver,
                    record.HasAccessoryDelivery,
                    record.FuelVoucherFolio,
                    record.WorkshopAppointmentVerified,
                    record.DispatchStatus,
                    record.DispatchedAtUtc,
                    record.CreatedAtUtc
                );

                return Result<TripDispatchEquipmentAssignmentDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar equipos y operadores de despacho (TripId: {TripId})", request.TripId);
                return Result<TripDispatchEquipmentAssignmentDto>.Failure("Ocurrió un error al asignar los equipos y operadores de despacho.");
            }
        }

        public async Task<Result<bool>> ConfirmDispatchDepartureAsync(
            ConfirmDispatchDepartureRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDispatchEquipmentAssignmentRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró asignación de despacho para el viaje {request.TripId}.");
                }

                if (string.IsNullOrWhiteSpace(record.TractorUnitNumber) || string.IsNullOrWhiteSpace(record.LeadOperatorName))
                {
                    return Result<bool>.Failure("No se puede despachar: se requiere unidad tractora y operador titular asignados.");
                }

                record.DispatchStatus = "DESPACHADO";
                record.DispatchedAtUtc = DateTime.UtcNow;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al confirmar salida de despacho (TripId: {TripId})", request.TripId);
                return Result<bool>.Failure("Ocurrió un error al confirmar la salida del despacho.");
            }
        }

        public async Task<Result<bool>> CancelDispatchDepartureAsync(
            CancelDispatchDepartureRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDispatchEquipmentAssignmentRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró asignación de despacho para el viaje {request.TripId}.");
                }

                record.DispatchStatus = "CANCELADO";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar despacho (TripId: {TripId})", request.TripId);
                return Result<bool>.Failure("Ocurrió un error al cancelar el despacho.");
            }
        }

        // =========================================================================
        // L689: brwBitacorasDespacho_v2.aspx (TripDispatchStampingNotificationRecords)
        // =========================================================================

        public async Task<Result<List<TripDispatchStampingNotificationDto>>> GetTripDispatchStampingNotificationsAsync(
            TripDispatchStampingFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _context.TripDispatchStampingNotificationRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.TripId.HasValue && request.TripId.Value > 0)
                {
                    query = query.Where(x => x.TripId == request.TripId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.StampingStatus))
                {
                    var cleanStatus = request.StampingStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.StampingStatus == cleanStatus);
                }

                if (!string.IsNullOrWhiteSpace(request.NotificationStatus))
                {
                    var cleanNotification = request.NotificationStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.NotificationStatus == cleanNotification);
                }

                var items = await query
                    .OrderByDescending(x => x.TripId)
                    .Select(x => new TripDispatchStampingNotificationDto(
                        x.Id,
                        x.CompanyId,
                        x.TripId,
                        x.TripFolio,
                        x.CartaPorteDocumentId,
                        x.RequiresElectronicStamping,
                        x.StampingStatus,
                        x.FiscalUuid,
                        x.DistributionCenterName,
                        x.DistributionCenterEmail,
                        x.NotificationStatus,
                        x.NotificationSentAtUtc,
                        x.NotificationSentBy,
                        x.NotificationErrorDetails,
                        x.PdfAttached,
                        x.XmlAttached,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<TripDispatchStampingNotificationDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar notificaciones y timbrado de despacho (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<TripDispatchStampingNotificationDto>>.Failure("Ocurrió un error al consultar las notificaciones de despacho.");
            }
        }

        public async Task<Result<TripDispatchStampingNotificationDto>> UpdateStampingNotificationStatusAsync(
            UpdateStampingNotificationStatusRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDispatchStampingNotificationRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    record = new TripDispatchStampingNotificationRecord
                    {
                        CompanyId = request.CompanyId,
                        TripId = request.TripId,
                        TripFolio = request.TripFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripDispatchStampingNotificationRecords.Add(record);
                }

                record.CartaPorteDocumentId = request.CartaPorteDocumentId;
                record.RequiresElectronicStamping = request.RequiresElectronicStamping;
                record.StampingStatus = request.StampingStatus.Trim().ToUpperInvariant();
                record.FiscalUuid = request.FiscalUuid?.Trim();
                record.DistributionCenterName = request.DistributionCenterName?.Trim();
                record.DistributionCenterEmail = request.DistributionCenterEmail?.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);

                var dto = new TripDispatchStampingNotificationDto(
                    record.Id,
                    record.CompanyId,
                    record.TripId,
                    record.TripFolio,
                    record.CartaPorteDocumentId,
                    record.RequiresElectronicStamping,
                    record.StampingStatus,
                    record.FiscalUuid,
                    record.DistributionCenterName,
                    record.DistributionCenterEmail,
                    record.NotificationStatus,
                    record.NotificationSentAtUtc,
                    record.NotificationSentBy,
                    record.NotificationErrorDetails,
                    record.PdfAttached,
                    record.XmlAttached,
                    record.CreatedAtUtc
                );

                return Result<TripDispatchStampingNotificationDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estatus de timbrado en despacho (TripId: {TripId})", request.TripId);
                return Result<TripDispatchStampingNotificationDto>.Failure("Ocurrió un error al actualizar el estatus de timbrado del despacho.");
            }
        }

        public async Task<Result<bool>> SendDistributionEmailNotificationAsync(
            SendDistributionEmailNotificationRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _context.TripDispatchStampingNotificationRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.TripId == request.TripId, ct);

                if (record == null)
                {
                    record = new TripDispatchStampingNotificationRecord
                    {
                        CompanyId = request.CompanyId,
                        TripId = request.TripId,
                        TripFolio = $"VIAJE-{request.TripId}",
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _context.TripDispatchStampingNotificationRecords.Add(record);
                }

                record.DistributionCenterEmail = request.DistributionCenterEmail.Trim();
                record.DistributionCenterName = request.DistributionCenterName.Trim();
                record.PdfAttached = request.AttachPdf;
                record.XmlAttached = request.AttachXml;
                record.NotificationStatus = "ENVIADO";
                record.NotificationSentAtUtc = DateTime.UtcNow;
                record.NotificationSentBy = _tenantContext.CurrentUser ?? "SYSTEM";
                record.NotificationErrorDetails = null;
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _context.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar envío de correo a distribuidor (TripId: {TripId})", request.TripId);
                return Result<bool>.Failure("Ocurrió un error al enviar la notificación al centro de distribución.");
            }
        }
    }
