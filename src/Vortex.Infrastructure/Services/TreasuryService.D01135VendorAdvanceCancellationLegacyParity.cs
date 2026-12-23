// —————————————————————————————————————————————————————————————————————————————
// <copyright file="TreasuryService.D01135VendorAdvanceCancellationLegacyParity.cs" company="Vortex">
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

public partial class TreasuryService
{
    // =========================================================================
    // L695: brwCancelacionAnticiposProveedor.aspx (VendorAdvanceCancellationRecords)
    // =========================================================================

    public async Task<Result<List<VendorAdvanceCancellationDto>>> GetVendorAdvanceCancellationsAsync(
        VendorAdvanceCancellationFilterRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.VendorAdvanceCancellationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

            if (request.StartDate.HasValue)
            {
                query = query.Where(x => x.CancellationDateUtc >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(x => x.CancellationDateUtc <= request.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.VendorName))
            {
                var term = request.VendorName.Trim();
                query = query.Where(x => x.VendorName.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(request.CancellationStatus))
            {
                var status = request.CancellationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.CancellationStatus == status);
            }

            var items = await query
                .OrderByDescending(x => x.AdvanceId)
                .Select(x => new VendorAdvanceCancellationDto(
                    x.Id,
                    x.CompanyId,
                    x.AdvanceId,
                    x.AdvanceFolio,
                    x.VendorId,
                    x.VendorName,
                    x.ExpenseConcept,
                    x.AccountingAccountId,
                    x.AccountingAccountNumber,
                    x.AdvanceOriginalAmount,
                    x.AdvanceCancelledAmount,
                    x.CancellationDateUtc,
                    x.CancellationStatus,
                    x.CancellationReason,
                    x.CancelledBy,
                    x.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<VendorAdvanceCancellationDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar cancelaciones de anticipos de proveedores (Empresa: {CompanyId})", request.CompanyId);
            return Result<List<VendorAdvanceCancellationDto>>.Failure("Ocurrió un error al consultar las cancelaciones de anticipos de proveedores.");
        }
    }

    public async Task<Result<VendorAdvanceCancellationDto>> CancelVendorAdvanceAsync(
        CancelVendorAdvanceRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var user = _tenantContext.CurrentUser ?? "SYSTEM";
            var record = await _context.VendorAdvanceCancellationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AdvanceId == request.AdvanceId, ct);

            if (record == null)
            {
                record = new VendorAdvanceCancellationRecord
                {
                    CompanyId = request.CompanyId,
                    AdvanceId = request.AdvanceId,
                    AdvanceFolio = request.AdvanceFolio.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _context.VendorAdvanceCancellationRecords.Add(record);
            }

            record.VendorId = request.VendorId;
            record.VendorName = request.VendorName.Trim();
            record.ExpenseConcept = request.ExpenseConcept?.Trim() ?? string.Empty;
            record.AccountingAccountId = request.AccountingAccountId;
            record.AccountingAccountNumber = request.AccountingAccountNumber?.Trim() ?? string.Empty;
            record.AdvanceOriginalAmount = request.AdvanceOriginalAmount;
            record.AdvanceCancelledAmount = request.AdvanceCancelledAmount;
            record.CancellationDateUtc = DateTime.UtcNow;
            record.CancellationStatus = "CANCELADO";
            record.CancellationReason = request.CancellationReason.Trim();
            record.CancelledBy = user;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = user;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAdvanceCancellationDto(
                record.Id,
                record.CompanyId,
                record.AdvanceId,
                record.AdvanceFolio,
                record.VendorId,
                record.VendorName,
                record.ExpenseConcept,
                record.AccountingAccountId,
                record.AccountingAccountNumber,
                record.AdvanceOriginalAmount,
                record.AdvanceCancelledAmount,
                record.CancellationDateUtc,
                record.CancellationStatus,
                record.CancellationReason,
                record.CancelledBy,
                record.CreatedAtUtc
            );

            return Result<VendorAdvanceCancellationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar anticipo a proveedor (AdvanceId: {AdvanceId})", request.AdvanceId);
            return Result<VendorAdvanceCancellationDto>.Failure("Ocurrió un error al cancelar el anticipo del proveedor.");
        }
    }

    public async Task<Result<bool>> UncancelVendorAdvanceAsync(
        UncancelVendorAdvanceRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var user = _tenantContext.CurrentUser ?? "SYSTEM";
            var record = await _context.VendorAdvanceCancellationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AdvanceCancellationRecordId, ct);

            if (record == null)
            {
                return Result<bool>.Failure($"No se encontró registro de cancelación con ID {request.AdvanceCancellationRecordId}.");
            }

            record.CancellationStatus = "REACTIVADO";
            record.CancellationReason = request.UncancelReason.Trim();
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = user;

            await _context.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reactivar anticipo cancelado (Id: {RecordId})", request.AdvanceCancellationRecordId);
            return Result<bool>.Failure("Ocurrió un error al reactivar el anticipo.");
        }
    }

    // =========================================================================
    // L696: brwCancelacionAnticiposProveedor_v2.aspx (VendorAdvanceBalanceAdjustmentRecords)
    // =========================================================================

    public async Task<Result<List<VendorAdvanceBalanceAdjustmentDto>>> GetVendorAdvanceBalanceAdjustmentsAsync(
        VendorAdvanceBalanceAdjustmentFilterRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.VendorAdvanceBalanceAdjustmentRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

            if (!string.IsNullOrWhiteSpace(request.VendorName))
            {
                var term = request.VendorName.Trim();
                query = query.Where(x => x.VendorName.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(request.AdjustmentStatus))
            {
                var status = request.AdjustmentStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.AdjustmentStatus == status);
            }

            if (request.OnlyWithoutPolicy.HasValue && request.OnlyWithoutPolicy.Value)
            {
                query = query.Where(x => x.IsWithoutPolicy);
            }

            var items = await query
                .OrderByDescending(x => x.AdvanceId)
                .Select(x => new VendorAdvanceBalanceAdjustmentDto(
                    x.Id,
                    x.CompanyId,
                    x.AdvanceId,
                    x.AdvanceFolio,
                    x.VendorId,
                    x.VendorName,
                    x.OriginalBalanceAmount,
                    x.AdjustedBalanceAmount,
                    x.ReleasedAmount,
                    x.IsWithoutPolicy,
                    x.AdjustmentType,
                    x.AdjustmentStatus,
                    x.JustificationNotes,
                    x.AdjustedAtUtc,
                    x.AdjustedBy,
                    x.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<VendorAdvanceBalanceAdjustmentDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar ajustes de saldo de anticipos a proveedores (Empresa: {CompanyId})", request.CompanyId);
            return Result<List<VendorAdvanceBalanceAdjustmentDto>>.Failure("Ocurrió un error al consultar los ajustes de saldo de anticipos.");
        }
    }

    public async Task<Result<VendorAdvanceBalanceAdjustmentDto>> AdjustVendorAdvanceBalanceAsync(
        AdjustVendorAdvanceBalanceRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var user = _tenantContext.CurrentUser ?? "SYSTEM";
            var record = await _context.VendorAdvanceBalanceAdjustmentRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.AdvanceId == request.AdvanceId, ct);

            if (record == null)
            {
                record = new VendorAdvanceBalanceAdjustmentRecord
                {
                    CompanyId = request.CompanyId,
                    AdvanceId = request.AdvanceId,
                    AdvanceFolio = request.AdvanceFolio.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _context.VendorAdvanceBalanceAdjustmentRecords.Add(record);
            }

            record.VendorId = request.VendorId;
            record.VendorName = request.VendorName.Trim();
            record.OriginalBalanceAmount = request.OriginalBalanceAmount;
            record.AdjustedBalanceAmount = request.AdjustedBalanceAmount;
            record.ReleasedAmount = request.ReleasedAmount;
            record.IsWithoutPolicy = request.IsWithoutPolicy;
            record.AdjustmentType = request.AdjustmentType?.Trim() ?? "SALDO_REMANENTE";
            record.AdjustmentStatus = "APLICADO";
            record.JustificationNotes = request.JustificationNotes.Trim();
            record.AdjustedAtUtc = DateTime.UtcNow;
            record.AdjustedBy = user;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = user;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAdvanceBalanceAdjustmentDto(
                record.Id,
                record.CompanyId,
                record.AdvanceId,
                record.AdvanceFolio,
                record.VendorId,
                record.VendorName,
                record.OriginalBalanceAmount,
                record.AdjustedBalanceAmount,
                record.ReleasedAmount,
                record.IsWithoutPolicy,
                record.AdjustmentType,
                record.AdjustmentStatus,
                record.JustificationNotes,
                record.AdjustedAtUtc,
                record.AdjustedBy,
                record.CreatedAtUtc
            );

            return Result<VendorAdvanceBalanceAdjustmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al ajustar saldo de anticipo a proveedor (AdvanceId: {AdvanceId})", request.AdvanceId);
            return Result<VendorAdvanceBalanceAdjustmentDto>.Failure("Ocurrió un error al registrar el ajuste de saldo de anticipo.");
        }
    }
}
