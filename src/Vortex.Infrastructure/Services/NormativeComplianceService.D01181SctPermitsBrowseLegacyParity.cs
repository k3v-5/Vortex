using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class NormativeComplianceService
{
    public async Task<Result<SctPermitsLegacyBrowseResultDto>> GetSctPermitsLegacyBrowseAsync(
        int companyId,
        string? permitType = null,
        string? status = null,
        string? economicNumber = null,
        string? permitFolio = null,
        bool onlyExpired = false,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SctPermitsLegacyBrowseResultDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SctRegulatoryPermits
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(permitType))
        {
            var pt = permitType.Trim().ToUpperInvariant();
            query = query.Where(p => p.PermitType.ToUpper() == pt);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(p => p.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(economicNumber))
        {
            var econ = economicNumber.Trim().ToUpperInvariant();
            query = query.Where(p => p.EconomicNumber.ToUpper().Contains(econ));
        }

        if (!string.IsNullOrWhiteSpace(permitFolio))
        {
            var folio = permitFolio.Trim().ToUpperInvariant();
            query = query.Where(p => p.PermitFolio.ToUpper().Contains(folio));
        }

        var nowUtc = DateTime.UtcNow;
        if (onlyExpired)
            query = query.Where(p => p.Status == "VENCIDO" || p.ExpirationDateUtc <= nowUtc);

        var list = await query
            .OrderBy(p => p.ExpirationDateUtc)
            .ThenBy(p => p.PermitFolio)
            .Select(p => MapToPermitDto(p))
            .ToListAsync(cancellationToken);

        int expiredCount = list.Count(p => p.Status == "VENCIDO" || p.ExpirationDateUtc <= nowUtc);
        int activeCount = list.Count - expiredCount;

        return Result<SctPermitsLegacyBrowseResultDto>.Success(new SctPermitsLegacyBrowseResultDto(
            list.Count,
            activeCount,
            expiredCount,
            list));
    }
}
