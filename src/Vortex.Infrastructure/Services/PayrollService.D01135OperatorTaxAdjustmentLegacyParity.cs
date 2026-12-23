// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollService.D01135OperatorTaxAdjustmentLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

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

public partial class PayrollService
{
    // =========================================================================
    // L693: brwCambioImpuestosOperador.aspx (OperatorTaxRateAdjustmentAuthorizationRecords)
    // =========================================================================

    public async Task<Result<List<OperatorTaxRateAdjustmentDto>>> GetOperatorTaxRateAdjustmentsAsync(
        OperatorTaxAdjustmentFilterRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.OperatorTaxRateAdjustmentAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

            if (!string.IsNullOrWhiteSpace(request.OperatorNameOrCode))
            {
                var term = request.OperatorNameOrCode.Trim();
                query = query.Where(x => x.OperatorCode.Contains(term) || x.OperatorFullName.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(request.AuthorizationStatus))
            {
                var status = request.AuthorizationStatus.Trim().ToUpperInvariant();
                query = query.Where(x => x.AuthorizationStatus == status);
            }

            if (request.HasInfonavitCredit.HasValue)
            {
                query = query.Where(x => x.HasInfonavitCredit == request.HasInfonavitCredit.Value);
            }

            var items = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new OperatorTaxRateAdjustmentDto(
                    x.Id,
                    x.CompanyId,
                    x.OperatorId,
                    x.OperatorCode,
                    x.OperatorFullName,
                    x.InfonavitCreditNumber,
                    x.HasInfonavitCredit,
                    x.InfonavitRetentionRateOrAmount,
                    x.TaxRegimeCode,
                    x.CurrentIsrRetentionRate,
                    x.RequestedIsrRetentionRate,
                    x.AdjustmentReason,
                    x.AuthorizationStatus,
                    x.EffectiveStartDateUtc,
                    x.AuthorizedAtUtc,
                    x.AuthorizedBy,
                    x.AuthorizationNotes,
                    x.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<OperatorTaxRateAdjustmentDto>>.Success(items);
        }
        catch (Exception)
        {
            return Result<List<OperatorTaxRateAdjustmentDto>>.Failure("Ocurrió un error al consultar las autorizaciones de ajuste de impuestos de operadores.");
        }
    }

    public async Task<Result<OperatorTaxRateAdjustmentDto>> AuthorizeOperatorTaxAdjustmentAsync(
        AuthorizeOperatorTaxAdjustmentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var existing = await _dbContext.OperatorTaxRateAdjustmentAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted &&
                    x.CompanyId == request.CompanyId &&
                    x.OperatorId == request.OperatorId &&
                    x.AuthorizationStatus == "PENDIENTE", ct);

            if (existing == null)
            {
                existing = new OperatorTaxRateAdjustmentAuthorizationRecord
                {
                    CompanyId = request.CompanyId,
                    OperatorId = request.OperatorId,
                    OperatorCode = request.OperatorCode.Trim(),
                    OperatorFullName = request.OperatorFullName.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                };
                _dbContext.OperatorTaxRateAdjustmentAuthorizationRecords.Add(existing);
            }

            existing.InfonavitCreditNumber = request.InfonavitCreditNumber?.Trim() ?? string.Empty;
            existing.HasInfonavitCredit = request.HasInfonavitCredit;
            existing.InfonavitRetentionRateOrAmount = request.InfonavitRetentionRateOrAmount;
            existing.TaxRegimeCode = request.TaxRegimeCode?.Trim() ?? string.Empty;
            existing.CurrentIsrRetentionRate = request.CurrentIsrRetentionRate;
            existing.RequestedIsrRetentionRate = request.RequestedIsrRetentionRate;
            existing.AdjustmentReason = request.AdjustmentReason?.Trim() ?? string.Empty;
            existing.AuthorizationStatus = "AUTORIZADO";
            existing.EffectiveStartDateUtc = request.EffectiveStartDateUtc ?? DateTime.UtcNow;
            existing.AuthorizedAtUtc = DateTime.UtcNow;
            existing.AuthorizedBy = _tenantContext.CurrentUser ?? "SYSTEM";
            existing.AuthorizationNotes = request.AuthorizationNotes?.Trim();
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);

            var dto = new OperatorTaxRateAdjustmentDto(
                existing.Id,
                existing.CompanyId,
                existing.OperatorId,
                existing.OperatorCode,
                existing.OperatorFullName,
                existing.InfonavitCreditNumber,
                existing.HasInfonavitCredit,
                existing.InfonavitRetentionRateOrAmount,
                existing.TaxRegimeCode,
                existing.CurrentIsrRetentionRate,
                existing.RequestedIsrRetentionRate,
                existing.AdjustmentReason,
                existing.AuthorizationStatus,
                existing.EffectiveStartDateUtc,
                existing.AuthorizedAtUtc,
                existing.AuthorizedBy,
                existing.AuthorizationNotes,
                existing.CreatedAtUtc
            );

            return Result<OperatorTaxRateAdjustmentDto>.Success(dto);
        }
        catch (Exception)
        {
            return Result<OperatorTaxRateAdjustmentDto>.Failure("Ocurrió un error al autorizar el ajuste de impuestos del operador.");
        }
    }

    public async Task<Result<bool>> RemoveOperatorTaxAdjustmentAsync(
        RemoveOperatorTaxAdjustmentRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var record = await _dbContext.OperatorTaxRateAdjustmentAuthorizationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RecordId, ct);

            if (record == null)
            {
                return Result<bool>.Failure($"No se encontró registro de autorización de impuestos con ID {request.RecordId}.");
            }

            record.AuthorizationStatus = "CANCELADO";
            record.AuthorizationNotes = request.RemovalReason.Trim();
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception)
        {
            return Result<bool>.Failure("Ocurrió un error al cancelar la autorización de impuestos del operador.");
        }
    }
}
