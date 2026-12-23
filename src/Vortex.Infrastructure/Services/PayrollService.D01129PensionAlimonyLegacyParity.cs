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
    // 1. Pension Alimony Legacy Parity (brwAutorizaPension.aspx / L656)
    // =========================================================================

    public async Task<PagedResult<PensionAlimonyItemDto>> SearchPensionAlimonyRecordsAsync(
        PensionAlimonySearchRequest request,
        CancellationToken ct = default)
    {
        var targetCompanyId = request.CompanyId ?? (_tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId);
        var query = _dbContext.PensionAlimonyAuthorizationRecords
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
            .Select(x => new PensionAlimonyItemDto(
                x.Id,
                x.CompanyId,
                x.PeriodId,
                x.EmployeeCode,
                x.EmployeeName,
                x.PayrollName,
                x.WorkerCategoryName,
                x.PeriodNumber,
                x.AuthorizedAmount,
                x.Status,
                x.AuthorizedBy,
                x.AuthorizedAtUtc))
            .ToListAsync(ct);

        return new PagedResult<PensionAlimonyItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<List<PensionAlimonySummaryDto>>> GetPensionAlimonySummaryAsync(
        int? companyId,
        int? periodId,
        CancellationToken ct = default)
    {
        var targetCompanyId = companyId ?? (_tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId);
        var query = _dbContext.PensionAlimonyAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (periodId.HasValue && periodId.Value > 0)
        {
            query = query.Where(x => x.PeriodId == periodId.Value);
        }

        var summary = await query
            .GroupBy(x => new { x.PeriodId, x.CompanyId, x.Status })
            .Select(g => new PensionAlimonySummaryDto(
                g.Key.PeriodId,
                g.Key.CompanyId,
                "Empresa " + g.Key.CompanyId,
                g.Count(),
                g.Sum(x => x.AuthorizedAmount),
                g.Key.Status))
            .ToListAsync(ct);

        return Result<List<PensionAlimonySummaryDto>>.Success(summary);
    }

    public async Task<Result<int>> AuthorizePensionAlimonyAsync(
        AuthorizePensionAlimonyRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.Type == "DETALLE")
        {
            if (!request.RecordId.HasValue || request.RecordId.Value <= 0)
            {
                return Result<int>.Failure("Debe especificar un ID de recibo de pensión válido.");
            }

            var record = await _dbContext.PensionAlimonyAuthorizationRecords
                .FirstOrDefaultAsync(x => x.Id == request.RecordId.Value && !x.IsDeleted, ct);

            if (record == null)
            {
                return Result<int>.Failure("No se encontró el registro de pensión solicitado.");
            }

            if (record.Status == "AUTORIZADO")
            {
                return Result<int>.Failure("El recibo de pensión ya fue autorizado previamente.");
            }

            record.Status = "AUTORIZADO";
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

            var pendingRecords = await _dbContext.PensionAlimonyAuthorizationRecords
                .Where(x => x.PeriodId == request.PeriodId.Value && x.Status == "PENDIENTE" && !x.IsDeleted)
                .ToListAsync(ct);

            if (pendingRecords.Count == 0)
            {
                return Result<int>.Failure("No se encontraron recibos de pensión pendientes para autorizar en el periodo.");
            }

            foreach (var rec in pendingRecords)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.AuthorizedBy;
                rec.AuthorizedAtUtc = now;
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.AuthorizedBy;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<int>.Success(pendingRecords.Count);
        }
    }

    public async Task<Result<int>> CancelPensionAlimonyAuthorizationAsync(
        CancelPensionAlimonyRequest request,
        CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        if (request.Type == "DETALLE")
        {
            if (!request.RecordId.HasValue || request.RecordId.Value <= 0)
            {
                return Result<int>.Failure("Debe especificar un ID de recibo de pensión válido.");
            }

            var record = await _dbContext.PensionAlimonyAuthorizationRecords
                .FirstOrDefaultAsync(x => x.Id == request.RecordId.Value && !x.IsDeleted, ct);

            if (record == null)
            {
                return Result<int>.Failure("No se encontró el registro de pensión especificado.");
            }

            if (record.Status != "AUTORIZADO")
            {
                return Result<int>.Failure("Solo se pueden cancelar recibos que se encuentren en estatus AUTORIZADO.");
            }

            record.Status = "CANCELADO";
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

            var authorizedRecords = await _dbContext.PensionAlimonyAuthorizationRecords
                .Where(x => x.PeriodId == request.PeriodId.Value && x.Status == "AUTORIZADO" && !x.IsDeleted)
                .ToListAsync(ct);

            if (authorizedRecords.Count == 0)
            {
                return Result<int>.Failure("No hay recibos autorizados para cancelar en este periodo.");
            }

            foreach (var rec in authorizedRecords)
            {
                rec.Status = "CANCELADO";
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
