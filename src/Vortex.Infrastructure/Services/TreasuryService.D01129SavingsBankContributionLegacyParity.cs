using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    // =========================================================================
    // 3. Savings Bank Contribution Legacy Parity (brwAutorizarAportacionaCajadeAhorro.aspx / L658)
    // =========================================================================

    public async Task<PagedResult<SavingsBankContributionItemDto>> SearchSavingsBankContributionsAsync(
        SavingsBankContributionSearchRequest request,
        CancellationToken ct = default)
    {
        var targetCompanyId = request.CompanyId ?? (_tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId);
        var query = _context.SavingsBankContributionAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (request.EmployeeId.HasValue && request.EmployeeId.Value > 0)
        {
            query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.RequestFolio))
        {
            query = query.Where(x => x.RequestFolio.Contains(request.RequestFolio));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        var total = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SavingsBankContributionItemDto(
                x.Id,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeName,
                x.RequestFolio,
                x.FixedDeductionAmount,
                x.RequestedDeductionAmount,
                x.Status,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RejectionReason))
            .ToListAsync(ct);

        return new PagedResult<SavingsBankContributionItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<bool>> AuthorizeSavingsBankContributionAsync(
        AuthorizeSavingsBankContributionRequest request,
        CancellationToken ct = default)
    {
        if (request.RequestId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de solicitud válido.");
        }

        var record = await _context.SavingsBankContributionAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.RequestId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la solicitud de aportación a caja de ahorro.");
        }

        if (record.Status != "PENDIENTE")
        {
            return Result<bool>.Failure($"La solicitud no puede ser autorizada porque se encuentra en estatus {record.Status}.");
        }

        var now = DateTime.UtcNow;
        record.Status = "AUTORIZADA";
        record.AuthorizedBy = request.AuthorizedBy;
        record.AuthorizedAtUtc = now;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.AuthorizedBy;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> RejectSavingsBankContributionAsync(
        RejectSavingsBankContributionRequest request,
        CancellationToken ct = default)
    {
        if (request.RequestId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de solicitud válido.");
        }

        var record = await _context.SavingsBankContributionAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.RequestId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la solicitud de aportación a caja de ahorro.");
        }

        if (record.Status != "PENDIENTE")
        {
            return Result<bool>.Failure($"La solicitud no puede ser rechazada porque se encuentra en estatus {record.Status}.");
        }

        var now = DateTime.UtcNow;
        record.Status = "RECHAZADA";
        record.RejectionReason = request.Reason;
        record.AuthorizedBy = request.RejectedBy;
        record.AuthorizedAtUtc = now;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.RejectedBy;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
