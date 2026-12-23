using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CommercialCrmService
{
    public async Task<Result<CrmCatalogBrowserWave04ResponseDto>> GetCrmCatalogBrowserWave04Async(
        int companyId, string catalogKey, string? search = null, CancellationToken ct = default)
    {
        var key = (catalogKey ?? string.Empty).Trim().ToUpperInvariant();
        var term = string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLowerInvariant();
        var items = new List<CrmCatalogItemWave04Dto>();

        if (key == "COMPANY_TYPES")
        {
            var accounts = await _dbContext.CrmCompanyAccounts.AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .Select(a => a.IndustryGiro)
                .ToListAsync(ct);

            items = accounts
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .GroupBy(g => g.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new CrmCatalogItemWave04Dto(key, g.Key.ToUpperInvariant(), g.Key, g.Count(), true))
                .OrderBy(i => i.Name)
                .ToList();
        }
        else if (key == "CONTACT_TYPES")
        {
            var contacts = await _dbContext.CrmContactDirectoryRecords.AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .Select(c => new { c.ContactType, c.IsActive })
                .ToListAsync(ct);

            items = contacts
                .Where(c => !string.IsNullOrWhiteSpace(c.ContactType))
                .GroupBy(c => c.ContactType.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new CrmCatalogItemWave04Dto(key, g.Key.ToUpperInvariant(), g.Key, g.Count(), g.Any(x => x.IsActive)))
                .OrderBy(i => i.Name)
                .ToList();
        }
        else if (key == "SERVICE_TYPES")
        {
            var contacts = await _dbContext.CrmContactDirectoryRecords.AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.ServiceType != null)
                .Select(c => new { ServiceType = c.ServiceType!, c.IsActive })
                .ToListAsync(ct);

            items = contacts
                .Where(c => !string.IsNullOrWhiteSpace(c.ServiceType))
                .GroupBy(c => c.ServiceType.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new CrmCatalogItemWave04Dto(key, g.Key.ToUpperInvariant(), g.Key, g.Count(), g.Any(x => x.IsActive)))
                .OrderBy(i => i.Name)
                .ToList();
        }
        else if (key == "SALES_AGENTS")
        {
            var executives = await _dbContext.CrmExecutiveDirectoryRecords.AsNoTracking()
                .Where(e => e.CompanyId == companyId && !e.IsDeleted)
                .OrderBy(e => e.ExecutiveName)
                .ToListAsync(ct);

            items = executives
                .Select(e => new CrmCatalogItemWave04Dto(
                    key, $"EXEC-{e.Id}", e.ExecutiveName, 1,
                    string.Equals(e.Status, "ACTIVO", StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
        else
        {
            return Result<CrmCatalogBrowserWave04ResponseDto>.Failure($"Catálogo CRM no reconocido: {catalogKey}");
        }

        if (term is not null)
            items = items.Where(i => i.Name.ToLowerInvariant().Contains(term) || i.Code.ToLowerInvariant().Contains(term)).ToList();

        return Result<CrmCatalogBrowserWave04ResponseDto>.Success(
            new CrmCatalogBrowserWave04ResponseDto(key, items.Count, items));
    }
}
