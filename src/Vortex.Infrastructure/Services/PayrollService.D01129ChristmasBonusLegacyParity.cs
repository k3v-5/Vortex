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
    // 2. Christmas Bonus Legacy Parity (brwAutorizarAguinaldo.aspx / L657)
    // =========================================================================

    public async Task<PagedResult<ChristmasBonusItemDto>> SearchChristmasBonusRecordsAsync(
        ChristmasBonusSearchRequest request,
        CancellationToken ct = default)
    {
        var targetCompanyId = request.CompanyId ?? (_tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId);
        var query = _dbContext.ChristmasBonusAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (request.PeriodId.HasValue && request.PeriodId.Value > 0)
        {
            query = query.Where(x => x.PeriodId == request.PeriodId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
        {
            query = query.Where(x => x.EmployeeCode.Contains(request.EmployeeCode) || x.EmployeeName.Contains(request.EmployeeCode));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        var total = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.PeriodId)
            .ThenBy(x => x.EmployeeName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ChristmasBonusItemDto(
                x.Id,
                x.CompanyId,
                x.PeriodId,
                x.EmployeeCode,
                x.EmployeeName,
                x.PayrollName,
                x.WorkerCategoryName,
                x.PeriodNumber,
                x.CalculatedBonusAmount,
                x.AuthorizedBonusAmount,
                x.Status,
                x.AuthorizedBy,
                x.AuthorizedAtUtc))
            .ToListAsync(ct);

        return new PagedResult<ChristmasBonusItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<List<ChristmasBonusSummaryDto>>> GetChristmasBonusSummaryAsync(
        int? companyId,
        int? periodId,
        CancellationToken ct = default)
    {
        var targetCompanyId = companyId ?? (_tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId);
        var query = _dbContext.ChristmasBonusAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(x => x.PeriodId == periodId.Value);
        }

        var summary = await query
            .GroupBy(x => new { x.PeriodId, x.CompanyId, x.Status })
            .Select(g => new ChristmasBonusSummaryDto(
                g.Key.PeriodId,
                g.Key.CompanyId,
                "Empresa " + g.Key.CompanyId,
                g.Count(),
                g.Sum(x => x.CalculatedBonusAmount),
                g.Sum(x => x.AuthorizedBonusAmount),
                g.Key.Status))
            .ToListAsync(ct);

        return Result<List<ChristmasBonusSummaryDto>>.Success(summary);
    }

    public async Task<Result<int>> AuthorizeChristmasBonusAsync(
        AuthorizeChristmasBonusRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.Type == "DETALLE")
        {
            if (!request.RecordId.HasValue || request.RecordId.Value <= 0)
            {
                return Result<int>.Failure("Debe especificar un ID de recibo de aguinaldo válido.");
            }

            var record = await _dbContext.ChristmasBonusAuthorizationRecords
                .FirstOrDefaultAsync(x => x.Id == request.RecordId.Value && !x.IsDeleted, ct);

            if (record == null)
            {
                return Result<int>.Failure("No se encontró el registro de aguinaldo solicitado.");
            }

            if (record.Status == "AUTORIZADO")
            {
                return Result<int>.Failure("El recibo de aguinaldo ya fue autorizado previamente.");
            }

            record.Status = "AUTORIZADO";
            record.AuthorizedBonusAmount = record.CalculatedBonusAmount;
            record.AuthorizedBy = request.AuthorizedBy;
            record.AuthorizedAtUtc = now;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = request.AuthorizedBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(1);
        }
        else
        {
            if (!request.PeriodId.HasValue || request.PeriodId.Value <= 0)
            {
                return Result<int>.Failure("Favor de seleccionar un periodo.");
            }

            var pendingRecords = await _dbContext.ChristmasBonusAuthorizationRecords
                .Where(x => x.PeriodId == request.PeriodId.Value && x.Status == "PENDIENTE" && !x.IsDeleted)
                .ToListAsync(ct);

            if (pendingRecords.Count == 0)
            {
                return Result<int>.Failure("No se encontraron recibos de aguinaldo pendientes para autorizar en el periodo.");
            }

            foreach (var rec in pendingRecords)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBonusAmount = rec.CalculatedBonusAmount;
                rec.AuthorizedBy = request.AuthorizedBy;
                rec.AuthorizedAtUtc = now;
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.AuthorizedBy;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(pendingRecords.Count);
        }
    }

    public async Task<Result<int>> CancelChristmasBonusAuthorizationAsync(
        CancelChristmasBonusRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.Type == "DETALLE")
        {
            if (!request.RecordId.HasValue || request.RecordId.Value <= 0)
            {
                return Result<int>.Failure("Debe especificar un ID de recibo de aguinaldo válido.");
            }

            var record = await _dbContext.ChristmasBonusAuthorizationRecords
                .FirstOrDefaultAsync(x => x.Id == request.RecordId.Value && !x.IsDeleted, ct);

            if (record == null)
            {
                return Result<int>.Failure("No se encontró el registro de aguinaldo especificado.");
            }

            if (record.Status != "AUTORIZADO")
            {
                return Result<int>.Failure("Solo se pueden cancelar recibos que se encuentren en estatus AUTORIZADO.");
            }

            record.Status = "CANCELADO";
            record.AuthorizedBonusAmount = 0;
            record.AuthorizedBy = null;
            record.AuthorizedAtUtc = null;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = request.CanceledBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(1);
        }
        else
        {
            if (!request.PeriodId.HasValue || request.PeriodId.Value <= 0)
            {
                return Result<int>.Failure("Favor de seleccionar un periodo.");
            }

            var authorizedRecords = await _dbContext.ChristmasBonusAuthorizationRecords
                .Where(x => x.PeriodId == request.PeriodId.Value && x.Status == "AUTORIZADO" && !x.IsDeleted)
                .ToListAsync(ct);

            if (authorizedRecords.Count == 0)
            {
                return Result<int>.Failure("No hay recibos de aguinaldo autorizados para cancelar en este periodo.");
            }

            foreach (var rec in authorizedRecords)
            {
                rec.Status = "CANCELADO";
                rec.AuthorizedBonusAmount = 0;
                rec.AuthorizedBy = null;
                rec.AuthorizedAtUtc = null;
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.CanceledBy;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(authorizedRecords.Count);
        }
    }
}
