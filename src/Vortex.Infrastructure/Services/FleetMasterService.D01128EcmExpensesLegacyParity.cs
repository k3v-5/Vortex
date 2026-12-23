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

public partial class FleetMasterService
{
    public async Task<Result<PagedResult<EcmDownloadExpenseAuthorizationDto>>> SearchEcmDownloadExpensesLegacyAsync(
        EcmDownloadExpenseAuthorizationSearchRequest request,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
        var query = _context.EcmDownloadExpenseAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == effectiveCompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.UnitNumber))
        {
            var unit = request.UnitNumber.Trim();
            query = query.Where(x => x.UnitNumber.Contains(unit));
        }

        var totalCount = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new EcmDownloadExpenseAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.UnitNumber,
                x.DownloadDate,
                x.OperatorEmployeeId,
                x.OperatorName,
                x.OriginalExpenseAmount,
                x.DeductibleExpenseAmount,
                x.CurrencyCode,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Observations))
            .ToListAsync(ct);

        return Result<PagedResult<EcmDownloadExpenseAuthorizationDto>>.Success(
            new PagedResult<EcmDownloadExpenseAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<EcmDownloadExpenseActionResult>> AuthorizeEcmDownloadExpenseLegacyAsync(
        AuthorizeEcmDownloadExpenseRequest request,
        string username,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = request.CompanyId > 0 ? request.CompanyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);
        var record = await _context.EcmDownloadExpenseAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == effectiveCompanyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<EcmDownloadExpenseActionResult>.Failure("Gasto de descarga ECM no encontrado.");
        }

        var isApprove = request.Decision.Equals("AUTORIZAR", StringComparison.OrdinalIgnoreCase);

        if (record.AuthorizationStatus == "AUTORIZADO" && isApprove)
        {
            return Result<EcmDownloadExpenseActionResult>.Failure("Ya se habia autorizado este gasto anteriormente.");
        }

        record.AuthorizationStatus = isApprove ? "AUTORIZADO" : "RECHAZADO";
        record.DeductibleExpenseAmount = isApprove
            ? (request.DeductibleAmount > 0 ? request.DeductibleAmount : record.OriginalExpenseAmount)
            : 0m;
        record.AuthorizedBy = username;
        record.AuthorizedAtUtc = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.Observations))
        {
            record.Observations = request.Observations;
        }

        await _context.SaveChangesAsync(ct);

        var msg = isApprove
            ? $"Gasto de descarga ECM autorizado correctamente con deducción de {record.DeductibleExpenseAmount:C}."
            : "Gasto de descarga ECM rechazado correctamente.";

        return Result<EcmDownloadExpenseActionResult>.Success(
            new EcmDownloadExpenseActionResult(true, msg, record.AuthorizationStatus));
    }
}
