using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService : ITreasuryService
{
    // =========================================================================
    // L666: brwAutorizarLiquidacion.aspx
    // =========================================================================

    public async Task<Result<List<DriverSettlementItemDto>>> GetDriverSettlementsForAuthorizationAsync(
        DriverSettlementFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _context.DriverSettlementAuthorizationRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

            if (!string.IsNullOrWhiteSpace(filter.OperatorName))
            {
                query = query.Where(x => x.OperatorName.Contains(filter.OperatorName));
            }

            if (!string.IsNullOrWhiteSpace(filter.UserName))
            {
                query = query.Where(x => x.CreatedBy.Contains(filter.UserName) || (x.AuthorizedBy != null && x.AuthorizedBy.Contains(filter.UserName)));
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(x => x.CreatedAtUtc <= filter.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(x => x.Status == filter.Status);
            }

            if (!string.IsNullOrWhiteSpace(filter.BaseName))
            {
                query = query.Where(x => x.BaseName == filter.BaseName);
            }

            if (filter.OperatorId.HasValue && filter.OperatorId.Value > 0)
            {
                query = query.Where(x => x.OperatorId == filter.OperatorId.Value);
            }

            if (filter.SettlementId.HasValue && filter.SettlementId.Value > 0)
            {
                query = query.Where(x => x.Id == filter.SettlementId.Value);
            }

            var items = await query
                .OrderByDescending(x => x.Id)
                .Select(x => new DriverSettlementItemDto(
                    x.Id,
                    x.CompanyId,
                    x.SettlementFolio,
                    x.OperatorId,
                    x.OperatorName,
                    x.BaseName,
                    x.TripFolio,
                    x.GrossAmount,
                    x.DeductionsAmount,
                    x.NetAmount,
                    x.IsNegativeBalance,
                    x.AgreementAuthorized,
                    x.Status,
                    x.FiscalUuid,
                    x.AuthorizedBy,
                    x.AuthorizedAtUtc,
                    x.NotificationSent
                ))
                .ToListAsync(ct);

            return Result<List<DriverSettlementItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving driver settlements for company {CompanyId}", filter.CompanyId);
            return Result<List<DriverSettlementItemDto>>.Failure("Ocurrió un error al consultar las liquidaciones de operadores.");
        }
    }

    public async Task<Result<AuthorizeDriverSettlementBatchResponse>> AuthorizeDriverSettlementBatchAsync(
        AuthorizeDriverSettlementBatchRequest request,
        CancellationToken ct = default)
    {
        try
        {
            // Legacy guard: Accounting period check
            if (!request.IsAccountingPeriodOpen)
            {
                return Result<AuthorizeDriverSettlementBatchResponse>.Failure("No se puede autorizar porque no hay ningún periodo contable abierto.");
            }

            var records = await _context.DriverSettlementAuthorizationRecords
                .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.SettlementIds.Contains(x.Id))
                .ToListAsync(ct);

            if (records.Count == 0)
            {
                return Result<AuthorizeDriverSettlementBatchResponse>.Failure("No hay Registros Seleccionados.");
            }

            int authorizedCount = 0;
            decimal positiveTotal = 0;
            decimal negativeTotal = 0;
            int negativeAgreements = 0;
            int stampedCount = 0;
            int notificationsSent = 0;

            foreach (var rec in records)
            {
                if (rec.NetAmount < 0)
                {
                    negativeTotal += Math.Abs(rec.NetAmount);
                    rec.IsNegativeBalance = true;
                    // Auto-authorize negative balance agreement
                    rec.AgreementAuthorized = true;
                    negativeAgreements++;
                }
                else
                {
                    positiveTotal += rec.NetAmount;
                }

                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.UserName;
                rec.AuthorizedAtUtc = DateTime.UtcNow;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = request.UserName;

                // Digital stamping emulation
                rec.FiscalUuid = Guid.NewGuid().ToString().ToUpperInvariant();
                stampedCount++;

                // Operator notification emulation
                rec.NotificationSent = true;
                notificationsSent++;

                authorizedCount++;
            }

            await _context.SaveChangesAsync(ct);

            return Result<AuthorizeDriverSettlementBatchResponse>.Success(new AuthorizeDriverSettlementBatchResponse(
                authorizedCount,
                positiveTotal,
                negativeTotal,
                negativeAgreements,
                stampedCount,
                notificationsSent,
                $"Se autorizaron los registros seleccionados. Total: {authorizedCount} liquidaciones."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing driver settlements batch for company {CompanyId}", request.CompanyId);
            return Result<AuthorizeDriverSettlementBatchResponse>.Failure("Ocurrió un error al autorizar las liquidaciones.");
        }
    }
}
