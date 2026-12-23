using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.Governance;

public sealed class GovernanceShareholdersService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;

    public GovernanceShareholdersService(VortexDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<List<CorporateShareholderDto>>> GetShareholdersAsync(CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.CorporateShareholders
            .Where(e => e.CompanyId == companyId)
            .OrderByDescending(e => e.ShareholdingPercentage)
            .Select(e => new CorporateShareholderDto(
                e.Id, e.CompanyId, e.FullName, e.Rfc, e.PostalCode, e.Nationality,
                e.ShareholdingPercentage, e.SharesCount, e.VotingPowerPercentage, e.Status, e.BoardRole, e.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<List<CorporateShareholderDto>>.Success(list);
    }

    public async Task<Result<CorporateShareholderDto>> CreateShareholderAsync(CreateCorporateShareholderRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var existingSharesPct = await _dbContext.CorporateShareholders
            .Where(e => e.CompanyId == companyId && e.Status == "ACTIVO")
            .SumAsync(e => e.ShareholdingPercentage, cancellationToken);

        if (existingSharesPct + request.ShareholdingPercentage > 100m)
            return Result<CorporateShareholderDto>.Failure($"El porcentaje accionario excede el 100% disponible. Total actual registrado: {existingSharesPct}%. Solicitado: {request.ShareholdingPercentage}%.");

        var shareholder = new CorporateShareholder
        {
            CompanyId = companyId,
            FullName = request.FullName.Trim(),
            Rfc = request.Rfc.Trim().ToUpperInvariant(),
            PostalCode = request.PostalCode.Trim(),
            Nationality = string.IsNullOrWhiteSpace(request.Nationality) ? "MEXICANA" : request.Nationality.Trim().ToUpperInvariant(),
            ShareholdingPercentage = request.ShareholdingPercentage,
            SharesCount = request.SharesCount,
            VotingPowerPercentage = request.VotingPowerPercentage,
            BoardRole = request.BoardRole.Trim().ToUpperInvariant(),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CorporateShareholders.Add(shareholder);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CorporateShareholderDto>.Success(new CorporateShareholderDto(
            shareholder.Id, shareholder.CompanyId, shareholder.FullName, shareholder.Rfc, shareholder.PostalCode,
            shareholder.Nationality, shareholder.ShareholdingPercentage, shareholder.SharesCount,
            shareholder.VotingPowerPercentage, shareholder.Status, shareholder.BoardRole, shareholder.CreatedAtUtc));
    }

    public async Task<Result<List<CorporateCompanyGroupDto>>> GetCompanyGroupsAsync(CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.CorporateCompanyGroups
            .Where(e => e.CompanyId == companyId)
            .OrderBy(e => e.GroupName)
            .Select(e => new CorporateCompanyGroupDto(
                e.Id, e.CompanyId, e.GroupCode, e.GroupName, e.GroupType, e.Description,
                e.ShareData, e.ShareCompanies, e.Status, e.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<List<CorporateCompanyGroupDto>>.Success(list);
    }

    public async Task<Result<CorporateCompanyGroupDto>> CreateCompanyGroupAsync(CreateCorporateCompanyGroupRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var group = new CorporateCompanyGroup
        {
            CompanyId = companyId,
            GroupCode = request.GroupCode.Trim().ToUpperInvariant(),
            GroupName = request.GroupName.Trim(),
            GroupType = request.GroupType.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            ShareData = request.ShareData,
            ShareCompanies = request.ShareCompanies,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CorporateCompanyGroups.Add(group);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<CorporateCompanyGroupDto>.Success(new CorporateCompanyGroupDto(
            group.Id, group.CompanyId, group.GroupCode, group.GroupName, group.GroupType,
            group.Description, group.ShareData, group.ShareCompanies, group.Status, group.CreatedAtUtc));
    }
}
