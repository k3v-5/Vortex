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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<CrmCompanyDirectoryLegacyDto>>> ListCrmCompaniesLegacyAsync(
        int companyId,
        string? commercialName = null,
        string? taxRfc = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CrmCompanyDirectoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CrmCompanyDirectoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(commercialName))
            query = query.Where(x => x.CommercialName.Contains(commercialName.Trim()));
        if (!string.IsNullOrWhiteSpace(taxRfc))
            query = query.Where(x => x.TaxRfc != null && x.TaxRfc.Contains(taxRfc.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderBy(x => x.CommercialName).ToListAsync(ct);
        return Result<List<CrmCompanyDirectoryLegacyDto>>.Success(rows.Select(MapCrmCompanyDto).ToList());
    }

    public async Task<Result<CrmCompanyDirectoryLegacyDto>> SaveCrmCompanyLegacyAsync(
        SaveCrmCompanyDirectoryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCrmCompanyDirectoryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmCompanyDirectoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        CrmCompanyDirectoryRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.CrmCompanyDirectoryRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
        }

        if (entity == null)
        {
            entity = new CrmCompanyDirectoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.CrmCompanyDirectoryRecords.Add(entity);
        }

        entity.CommercialName = request.CommercialName.Trim();
        entity.LegalName = request.LegalName?.Trim();
        entity.TaxRfc = request.TaxRfc?.Trim().ToUpperInvariant();
        entity.CompanyTypeId = request.CompanyTypeId;
        entity.CompanyTypeName = request.CompanyTypeName.Trim();
        entity.IndustryName = request.IndustryName?.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Email = request.Email?.Trim();
        entity.Website = request.Website?.Trim();
        entity.ReferralChannelName = request.ReferralChannelName?.Trim();
        entity.ReferralDetails = request.ReferralDetails?.Trim();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVA" : request.Status.Trim().ToUpperInvariant();
        entity.AssignedExecutiveNames = request.AssignedExecutiveNames?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CrmCompanyDirectoryLegacyDto>.Success(MapCrmCompanyDto(entity));
    }

    private static CrmCompanyDirectoryLegacyDto MapCrmCompanyDto(CrmCompanyDirectoryRecord x)
    {
        return new CrmCompanyDirectoryLegacyDto(
            x.Id, x.CompanyId, x.CommercialName, x.LegalName, x.TaxRfc,
            x.CompanyTypeId, x.CompanyTypeName, x.IndustryName, x.Phone,
            x.Email, x.Website, x.ReferralChannelName, x.ReferralDetails,
            x.Status, x.AssignedExecutiveNames);
    }
}
