using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<IReadOnlyList<TrafficExpenseAuthorizationRowLegacyDto>>> GetTrafficExpensesForAuthorizationLegacyAsync(
        TrafficExpenseAuthorizationFilterLegacyDto filter, CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<TrafficExpenseAuthorizationRowLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.TrafficExpenseAuthorizationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == filter.CompanyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter.TripBitacoraFolio))
        {
            string bit = filter.TripBitacoraFolio.Trim();
            query = query.Where(r => r.TripBitacoraFolio.Contains(bit));
        }
        if (!string.IsNullOrWhiteSpace(filter.OperatorSearch))
        {
            string op = filter.OperatorSearch.Trim();
            query = query.Where(r => r.OperatorName.Contains(op) || r.OperatorId.ToString() == op);
        }
        if (!string.IsNullOrWhiteSpace(filter.CreatedByUser))
        {
            string usr = filter.CreatedByUser.Trim();
            query = query.Where(r => r.CreatedBy.Contains(usr));
        }
        if (!string.IsNullOrWhiteSpace(filter.UnitCode))
        {
            string unit = filter.UnitCode.Trim();
            query = query.Where(r => r.UnitCode.Contains(unit));
        }
        if (!string.IsNullOrWhiteSpace(filter.StatusFilter) && !string.Equals(filter.StatusFilter.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            string st = filter.StatusFilter.Trim().ToUpperInvariant();
            query = query.Where(r => r.Status == st);
        }
        if (!string.IsNullOrWhiteSpace(filter.CoordinatorSearch))
        {
            string coord = filter.CoordinatorSearch.Trim();
            query = query.Where(r => r.CoordinatorName.Contains(coord));
        }

        var rows = await query
            .OrderByDescending(r => r.Id)
            .ToListAsync(ct);

        var result = rows.Select(r => new TrafficExpenseAuthorizationRowLegacyDto(
            r.Id,
            r.OperatorId,
            r.OriginCode,
            r.ItemNumber,
            r.OperatorName,
            r.Amount,
            r.VoucherCode,
            r.ConceptName,
            r.TripBitacoraFolio,
            r.UnitCode,
            r.ExpenseDateUtc,
            r.Observations,
            r.DetailedObservations,
            r.Status,
            r.CreatedBy,
            r.CreatedAtUtc,
            r.SettlementReceiptId,
            r.DepositId,
            r.IsCritical,
            CanEditCritical: string.Equals(r.Status, "PENDIENTE", StringComparison.OrdinalIgnoreCase),
            r.AuthorizedAtUtc,
            r.AuthorizedBy)).ToList();

        return Result<IReadOnlyList<TrafficExpenseAuthorizationRowLegacyDto>>.Success(result);
    }

    public async Task<Result<TrafficExpenseBatchActionResultLegacyDto>> AuthorizeTrafficExpensesLegacyAsync(
        AuthorizeOrCancelTrafficExpensesLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new AuthorizeOrCancelTrafficExpensesLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TrafficExpenseBatchActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        int processed = 0;
        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        foreach (var item in request.Items)
        {
            var record = await _dbContext.TrafficExpenseAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == item.Id && r.CompanyId == request.CompanyId && r.OriginCode == item.OriginCode && !r.IsDeleted, ct);

            if (record == null)
                continue;

            bool isPending = string.Equals(record.Status, "PENDIENTE", StringComparison.OrdinalIgnoreCase);
            bool notSettledOrDeposited = !record.SettlementReceiptId.HasValue && !record.DepositId.HasValue;
            if (!isPending || !notSettledOrDeposited)
                continue;

            record.Status = "AUTORIZADO";
            record.AuthorizedBy = actor;
            record.AuthorizedAtUtc = now;
            record.IsCritical = item.IsCritical;
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;
            processed++;
        }

        if (processed > 0)
            await _dbContext.SaveChangesAsync(ct);

        string msg = processed == 0 ? "No se Autorizó ningún Gasto" : $"Se Autorizaron <b>{processed}</b>";
        return Result<TrafficExpenseBatchActionResultLegacyDto>.Success(new TrafficExpenseBatchActionResultLegacyDto(processed, msg));
    }

    public async Task<Result<TrafficExpenseBatchActionResultLegacyDto>> CancelTrafficExpensesAuthorizationLegacyAsync(
        AuthorizeOrCancelTrafficExpensesLegacyRequest request, CancellationToken ct = default)
    {
        var validation = await new AuthorizeOrCancelTrafficExpensesLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TrafficExpenseBatchActionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        int processed = 0;
        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        foreach (var item in request.Items)
        {
            var record = await _dbContext.TrafficExpenseAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == item.Id && r.CompanyId == request.CompanyId && r.OriginCode == item.OriginCode && !r.IsDeleted, ct);

            if (record == null)
                continue;

            bool notSettledOrDeposited = !record.SettlementReceiptId.HasValue && !record.DepositId.HasValue;
            if (!notSettledOrDeposited || !string.Equals(record.Status, "AUTORIZADO", StringComparison.OrdinalIgnoreCase))
                continue;

            record.Status = "PENDIENTE";
            record.AuthorizedBy = null;
            record.AuthorizedAtUtc = null;
            record.IsCritical = false;
            record.UpdatedBy = actor;
            record.UpdatedAtUtc = now;
            processed++;
        }

        if (processed > 0)
            await _dbContext.SaveChangesAsync(ct);

        string msg = processed == 0 ? "No se Cancelo ningún Gasto" : $"Se Cancelaron <b>{processed}</b>";
        return Result<TrafficExpenseBatchActionResultLegacyDto>.Success(new TrafficExpenseBatchActionResultLegacyDto(processed, msg));
    }
}
