// —————————————————————————————————————————————————————————————————————————————
// <copyright file="BillingAndCfdiService.D01135CfdiCancellationLegacyParity.cs" company="Vortex">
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
    public partial class BillingAndCfdiService
    {
        // =========================================================================
        // L694: brwCancelaCFDIEstatusSAT.aspx (SatCfdiCancellationSyncRecords)
        // =========================================================================

        public async Task<Result<List<SatCfdiCancellationSyncDto>>> GetSatCfdiCancellationSyncListAsync(
            SatCfdiCancellationFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _dbContext.SatCfdiCancellationSyncRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.StartDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAtUtc >= request.StartDate.Value);
                }

                if (request.EndDate.HasValue)
                {
                    query = query.Where(x => x.CreatedAtUtc <= request.EndDate.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.InvoiceFolio))
                {
                    var folio = request.InvoiceFolio.Trim();
                    query = query.Where(x => x.InvoiceFolio.Contains(folio));
                }

                if (!string.IsNullOrWhiteSpace(request.FiscalUuid))
                {
                    var uuid = request.FiscalUuid.Trim();
                    query = query.Where(x => x.FiscalUuid.Contains(uuid));
                }

                if (!string.IsNullOrWhiteSpace(request.CustomerName))
                {
                    var customer = request.CustomerName.Trim();
                    query = query.Where(x => x.CustomerName.Contains(customer));
                }

                if (!string.IsNullOrWhiteSpace(request.SatCancellationStatus))
                {
                    var status = request.SatCancellationStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.SatCancellationStatus == status);
                }

                var items = await query
                    .OrderByDescending(x => x.InvoiceId)
                    .Select(x => new SatCfdiCancellationSyncDto(
                        x.Id,
                        x.CompanyId,
                        x.InvoiceId,
                        x.InvoiceFolio,
                        x.FiscalUuid,
                        x.ReceptorRfc,
                        x.CustomerName,
                        x.InvoiceTotalAmount,
                        x.CancellationMotiveCode,
                        x.ReplacementUuid,
                        x.SatCancellationStatus,
                        x.SatAcceptanceStatus,
                        x.RouteLockVerified,
                        x.AssetPolicyCancelled,
                        x.SatSynchronizedAtUtc,
                        x.SatSyncNotes,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<SatCfdiCancellationSyncDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar sincronización SAT de cancelación CFDI (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<SatCfdiCancellationSyncDto>>.Failure("Ocurrió un error al consultar el estatus de cancelación CFDI en SAT.");
            }
        }

        public async Task<Result<SatCfdiCancellationSyncDto>> SyncSatCfdiStatusAsync(
            SyncSatCfdiStatusRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _dbContext.SatCfdiCancellationSyncRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceId == request.InvoiceId, ct);

                if (record == null)
                {
                    record = new SatCfdiCancellationSyncRecord
                    {
                        CompanyId = request.CompanyId,
                        InvoiceId = request.InvoiceId,
                        InvoiceFolio = request.InvoiceFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = "SYSTEM"
                    };
                    _dbContext.SatCfdiCancellationSyncRecords.Add(record);
                }

                record.FiscalUuid = request.FiscalUuid.Trim();
                record.ReceptorRfc = request.ReceptorRfc.Trim();
                record.CustomerName = request.CustomerName?.Trim() ?? string.Empty;
                record.InvoiceTotalAmount = request.InvoiceTotalAmount;
                record.CancellationMotiveCode = request.CancellationMotiveCode.Trim();
                record.ReplacementUuid = request.ReplacementUuid?.Trim() ?? string.Empty;
                record.SatCancellationStatus = request.SatCancellationStatus.Trim().ToUpperInvariant();
                record.SatAcceptanceStatus = request.SatAcceptanceStatus.Trim().ToUpperInvariant();
                record.RouteLockVerified = request.RouteLockVerified;
                record.AssetPolicyCancelled = request.AssetPolicyCancelled;
                record.SatSynchronizedAtUtc = DateTime.UtcNow;
                record.SatSyncNotes = request.SyncNotes?.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);

                var dto = new SatCfdiCancellationSyncDto(
                    record.Id,
                    record.CompanyId,
                    record.InvoiceId,
                    record.InvoiceFolio,
                    record.FiscalUuid,
                    record.ReceptorRfc,
                    record.CustomerName,
                    record.InvoiceTotalAmount,
                    record.CancellationMotiveCode,
                    record.ReplacementUuid,
                    record.SatCancellationStatus,
                    record.SatAcceptanceStatus,
                    record.RouteLockVerified,
                    record.AssetPolicyCancelled,
                    record.SatSynchronizedAtUtc,
                    record.SatSyncNotes,
                    record.CreatedAtUtc
                );

                return Result<SatCfdiCancellationSyncDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al sincronizar estatus SAT de factura (InvoiceId: {InvoiceId})", request.InvoiceId);
                return Result<SatCfdiCancellationSyncDto>.Failure("Ocurrió un error al sincronizar el estatus de cancelación ante el SAT.");
            }
        }

        public async Task<Result<bool>> ReactivateSatCfdiInvoiceAsync(
            ReactivateSatCfdiInvoiceRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _dbContext.SatCfdiCancellationSyncRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceId == request.InvoiceId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró registro de cancelación para la factura {request.InvoiceId}.");
                }

                record.SatCancellationStatus = "REACTIVADA";
                record.SatAcceptanceStatus = "RECHAZADA_POR_RECEPTOR";
                record.SatSyncNotes = request.JustificationNotes.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al reactivar factura rechazada en SAT (InvoiceId: {InvoiceId})", request.InvoiceId);
                return Result<bool>.Failure("Ocurrió un error al reactivar la factura.");
            }
        }

        // =========================================================================
        // L697: brwCancelacionCFDI.aspx (InvoiceCancellationWorkflowRecords)
        // =========================================================================

        public async Task<Result<List<InvoiceCancellationWorkflowDto>>> GetInvoiceCancellationWorkflowsAsync(
            InvoiceCancellationWorkflowFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _dbContext.InvoiceCancellationWorkflowRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.StartDate.HasValue)
                {
                    query = query.Where(x => x.CancelledAtUtc >= request.StartDate.Value);
                }

                if (request.EndDate.HasValue)
                {
                    query = query.Where(x => x.CancelledAtUtc <= request.EndDate.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.InvoiceFolio))
                {
                    var folio = request.InvoiceFolio.Trim();
                    query = query.Where(x => x.InvoiceFolio.Contains(folio));
                }

                if (!string.IsNullOrWhiteSpace(request.FiscalUuid))
                {
                    var uuid = request.FiscalUuid.Trim();
                    query = query.Where(x => x.FiscalUuid.Contains(uuid));
                }

                if (!string.IsNullOrWhiteSpace(request.WorkflowStatus))
                {
                    var status = request.WorkflowStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.WorkflowStatus == status);
                }

                var items = await query
                    .OrderByDescending(x => x.InvoiceId)
                    .Select(x => new InvoiceCancellationWorkflowDto(
                        x.Id,
                        x.CompanyId,
                        x.InvoiceId,
                        x.InvoiceFolio,
                        x.FiscalUuid,
                        x.CancellationReasonCode,
                        x.ReplacementInvoiceFolio,
                        x.ReplacementFiscalUuid,
                        x.RouteLockValidated,
                        x.ActiveOrdersRelinked,
                        x.OriginalInvoiceAmount,
                        x.RecalculatedTripAmount,
                        x.WorkflowStatus,
                        x.CancelledAtUtc,
                        x.CancelledBy,
                        x.CancellationNotes,
                        x.CreatedAtUtc
                    ))
                    .ToListAsync(ct);

                return Result<List<InvoiceCancellationWorkflowDto>>.Success(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al consultar flujos de cancelación CFDI (Empresa: {CompanyId})", request.CompanyId);
                return Result<List<InvoiceCancellationWorkflowDto>>.Failure("Ocurrió un error al consultar los flujos de cancelación de CFDI.");
            }
        }

        public async Task<Result<InvoiceCancellationWorkflowDto>> ProcessInvoiceCancellationWorkflowAsync(
            ProcessInvoiceCancellationWorkflowRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _dbContext.InvoiceCancellationWorkflowRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceId == request.InvoiceId, ct);

                if (record == null)
                {
                    record = new InvoiceCancellationWorkflowRecord
                    {
                        CompanyId = request.CompanyId,
                        InvoiceId = request.InvoiceId,
                        InvoiceFolio = request.InvoiceFolio.Trim(),
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = "SYSTEM"
                    };
                    _dbContext.InvoiceCancellationWorkflowRecords.Add(record);
                }

                record.FiscalUuid = request.FiscalUuid.Trim();
                record.CancellationReasonCode = request.CancellationReasonCode.Trim();
                record.ReplacementInvoiceFolio = request.ReplacementInvoiceFolio?.Trim() ?? string.Empty;
                record.ReplacementFiscalUuid = request.ReplacementFiscalUuid?.Trim() ?? string.Empty;
                record.RouteLockValidated = request.RouteLockValidated;
                record.ActiveOrdersRelinked = request.ActiveOrdersRelinked;
                record.OriginalInvoiceAmount = request.OriginalInvoiceAmount;
                record.RecalculatedTripAmount = request.RecalculatedTripAmount;
                record.WorkflowStatus = "CANCELADO";
                record.CancelledAtUtc = DateTime.UtcNow;
                record.CancelledBy = "SYSTEM";
                record.CancellationNotes = request.CancellationNotes?.Trim();
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);

                var dto = new InvoiceCancellationWorkflowDto(
                    record.Id,
                    record.CompanyId,
                    record.InvoiceId,
                    record.InvoiceFolio,
                    record.FiscalUuid,
                    record.CancellationReasonCode,
                    record.ReplacementInvoiceFolio,
                    record.ReplacementFiscalUuid,
                    record.RouteLockValidated,
                    record.ActiveOrdersRelinked,
                    record.OriginalInvoiceAmount,
                    record.RecalculatedTripAmount,
                    record.WorkflowStatus,
                    record.CancelledAtUtc,
                    record.CancelledBy,
                    record.CancellationNotes,
                    record.CreatedAtUtc
                );

                return Result<InvoiceCancellationWorkflowDto>.Success(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar flujo de cancelación CFDI (InvoiceId: {InvoiceId})", request.InvoiceId);
                return Result<InvoiceCancellationWorkflowDto>.Failure("Ocurrió un error al procesar la cancelación de la factura.");
            }
        }

        public async Task<Result<bool>> RelinkOrderToReplacementInvoiceAsync(
            RelinkOrderToReplacementInvoiceRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _dbContext.InvoiceCancellationWorkflowRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.WorkflowRecordId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró flujo de cancelación con ID {request.WorkflowRecordId}.");
                }

                record.ReplacementInvoiceFolio = request.ReplacementInvoiceFolio.Trim();
                record.ReplacementFiscalUuid = request.ReplacementFiscalUuid.Trim();
                record.ActiveOrdersRelinked = true;
                record.WorkflowStatus = "SUSTITUIDO";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al re-ligar pedido a factura sustituta (WorkflowId: {Id})", request.WorkflowRecordId);
                return Result<bool>.Failure("Ocurrió un error al re-ligar el pedido a la factura sustituta.");
            }
        }
    }
}
