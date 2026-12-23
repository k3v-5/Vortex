using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService
{
    public async Task<Result<IReadOnlyList<IsoHierarchyItemWave10Dto>>> GetIsoHierarchyWave10Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.IsoDocumentHierarchies
            .AsNoTracking()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted)
            .OrderBy(h => h.HierarchyCode)
            .Select(h => new IsoHierarchyItemWave10Dto(h.Id, h.HierarchyCode, h.LevelName, h.ProcessArea))
            .ToListAsync(ct);
        return Result<IReadOnlyList<IsoHierarchyItemWave10Dto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<IsoDocTypeItemWave10Dto>>> GetIsoDocTypesWave10Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.IsoDocumentTypeCatalogs
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted)
            .OrderBy(t => t.HierarchyRank)
            .Select(t => new IsoDocTypeItemWave10Dto(t.Id, t.TypeCode, t.TypeName, t.HierarchyRank))
            .ToListAsync(ct);
        return Result<IReadOnlyList<IsoDocTypeItemWave10Dto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<IsoRetentionPolicyItemWave10Dto>>> GetIsoRetentionPoliciesWave10Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.IsoDocumentRetentionPolicies
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .OrderBy(p => p.PolicyCode)
            .Select(p => new IsoRetentionPolicyItemWave10Dto(
                p.Id, p.PolicyCode, p.PolicyName, p.ActiveArchiveYears, p.InactiveArchiveYears, p.FinalDispositionMethod))
            .ToListAsync(ct);
        return Result<IReadOnlyList<IsoRetentionPolicyItemWave10Dto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<IsoControllerContactWave10Dto>>> GetIsoDocumentControllersWave10Async(
        int companyId, CancellationToken ct = default)
    {
        var list = await _context.Employees
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.Status == "ACTIVO")
            .OrderBy(e => e.FullName)
            .Take(100)
            .Select(e => new IsoControllerContactWave10Dto(e.Id, e.FullName, e.JobTitle, e.Email))
            .ToListAsync(ct);
        return Result<IReadOnlyList<IsoControllerContactWave10Dto>>.Success(list);
    }
}
