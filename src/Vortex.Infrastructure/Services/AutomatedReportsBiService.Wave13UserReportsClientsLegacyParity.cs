using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<IReadOnlyList<UserReportAssignmentWave13Dto>>> ManageUserReportAssignmentWave13Async(
        int companyId, ManageUserReportAssignmentWave13Request request, string user = "system", CancellationToken ct = default)
    {
        var def = await _dbContext.GenericReportDefinitions
            .FirstOrDefaultAsync(x => x.Id == request.ReportDefinitionId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (def == null)
            return Result<IReadOnlyList<UserReportAssignmentWave13Dto>>.Failure("Definicion de reporte no encontrada.", "REPORT_DEF_NOT_FOUND");

        def.Status = request.Assign ? $"ASIGNADO:{request.TargetUserName.Trim()}" : "DISPONIBLE";
        def.UpdatedAtUtc = DateTime.UtcNow;
        def.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        var targetTag = $"ASIGNADO:{request.TargetUserName.Trim()}";
        var all = await _dbContext.GenericReportDefinitions.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Take(200)
            .Select(x => new UserReportAssignmentWave13Dto(
                x.Id, x.Name, x.ReportTitle, x.Status, x.Status == targetTag))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UserReportAssignmentWave13Dto>>.Success(all);
    }

    public async Task<Result<IReadOnlyList<ClientStampingRequirementWave13Dto>>> GetClientStampingRequirementsWave13Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.BeneficiaryMasters.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsCustomer);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim();
            query = query.Where(x => x.LegalName.Contains(q) || x.TaxId.Contains(q) || x.BeneficiaryCode.Contains(q));
        }

        var rows = await query.OrderBy(x => x.LegalName).Take(200)
            .Select(x => new { x.Id, x.BeneficiaryCode, x.LegalName, x.TaxId })
            .ToListAsync(ct);

        var result = rows.Select(x =>
        {
            var missing = new List<string>();
            if (string.IsNullOrWhiteSpace(x.TaxId) || x.TaxId.Trim().Length < 12) missing.Add("RFC");
            if (string.IsNullOrWhiteSpace(x.LegalName)) missing.Add("RAZON_SOCIAL");
            return new ClientStampingRequirementWave13Dto(
                x.Id, x.BeneficiaryCode, x.LegalName, x.TaxId, missing.Count == 0, string.Join(",", missing));
        }).ToList();

        return Result<IReadOnlyList<ClientStampingRequirementWave13Dto>>.Success(result);
    }
}
