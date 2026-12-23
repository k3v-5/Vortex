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
    public async Task<Result<List<CrmExecutiveDirectoryLegacyDto>>> ListCrmExecutivesLegacyAsync(
        int companyId,
        string? nameFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CrmExecutiveDirectoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.CrmExecutiveDirectoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(nameFilter))
            query = query.Where(x => x.ExecutiveName.Contains(nameFilter.Trim()));

        var executives = await query.OrderBy(x => x.ExecutiveName).ToListAsync(ct);
        var counts = await _dbContext.CrmExecutiveCompanyLinkRecords
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId)
            .GroupBy(l => l.CrmExecutiveId)
            .Select(g => new { ExecutiveId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ExecutiveId, x => x.Count, ct);

        return Result<List<CrmExecutiveDirectoryLegacyDto>>.Success(executives.Select(e => new CrmExecutiveDirectoryLegacyDto(
            e.Id, e.CompanyId, e.ExecutiveName, e.Status, counts.TryGetValue(e.Id, out var c) ? c : 0)).ToList());
    }

    public async Task<Result<CrmExecutiveDirectoryLegacyDto>> SaveCrmExecutiveLegacyAsync(
        SaveCrmExecutiveLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCrmExecutiveLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmExecutiveDirectoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        CrmExecutiveDirectoryRecord? entity = null;
        if (request.Id > 0)
        {
            entity = await _dbContext.CrmExecutiveDirectoryRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);
        }

        if (entity == null)
        {
            entity = new CrmExecutiveDirectoryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.CrmExecutiveDirectoryRecords.Add(entity);
        }

        entity.ExecutiveName = request.ExecutiveName.Trim();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        int linkedCount = await _dbContext.CrmExecutiveCompanyLinkRecords
            .CountAsync(l => !l.IsDeleted && l.CompanyId == request.CompanyId && l.CrmExecutiveId == entity.Id, ct);

        return Result<CrmExecutiveDirectoryLegacyDto>.Success(new CrmExecutiveDirectoryLegacyDto(
            entity.Id, entity.CompanyId, entity.ExecutiveName, entity.Status, linkedCount));
    }

    public async Task<Result<bool>> DeleteCrmExecutiveLegacyAsync(
        int companyId,
        int executiveId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || executiveId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<bool>.Failure("CompanyId, ExecutiveId y User son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.CrmExecutiveDirectoryRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == executiveId, ct);

        if (entity == null)
            return Result<bool>.Failure("Ejecutivo CRM no encontrado.", "NOT_FOUND");

        int assignedCount = await _dbContext.CrmExecutiveCompanyLinkRecords
            .CountAsync(l => !l.IsDeleted && l.CompanyId == companyId && l.CrmExecutiveId == executiveId, ct);

        if (assignedCount > 0)
            return Result<bool>.Failure(
                $"No es posible eliminar al ejecutivo porque actualmente tiene {assignedCount} empresa(s) asignada(s).",
                "EXECUTIVE_HAS_ASSIGNED_COMPANIES");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CrmExecutiveAssignedCompanyLegacyDto>>> ListExecutiveAssignedCompaniesLegacyAsync(
        int companyId,
        int crmExecutiveId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || crmExecutiveId <= 0)
            return Result<List<CrmExecutiveAssignedCompanyLegacyDto>>.Failure("CompanyId y CrmExecutiveId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _dbContext.CrmExecutiveCompanyLinkRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.CrmExecutiveId == crmExecutiveId)
            .OrderBy(x => x.CommercialName)
            .ToListAsync(ct);

        return Result<List<CrmExecutiveAssignedCompanyLegacyDto>>.Success(rows.Select(l =>
            new CrmExecutiveAssignedCompanyLegacyDto(l.Id, l.CrmExecutiveId, l.CommercialName, l.TaxRfc, l.PhoneNumber)).ToList());
    }

    public async Task<Result<CrmExecutiveAssignedCompanyLegacyDto>> AssignCompanyToCrmExecutiveLegacyAsync(
        AssignCompanyToCrmExecutiveLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AssignCompanyToCrmExecutiveLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmExecutiveAssignedCompanyLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new CrmExecutiveCompanyLinkRecord
        {
            CompanyId = request.CompanyId,
            CrmExecutiveId = request.CrmExecutiveId,
            CommercialName = request.CommercialName.Trim(),
            TaxRfc = request.TaxRfc.Trim().ToUpperInvariant(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CrmExecutiveCompanyLinkRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CrmExecutiveAssignedCompanyLegacyDto>.Success(new CrmExecutiveAssignedCompanyLegacyDto(
            entity.Id, entity.CrmExecutiveId, entity.CommercialName, entity.TaxRfc, entity.PhoneNumber));
    }

    public async Task<Result<bool>> UnlinkCompanyFromCrmExecutiveLegacyAsync(
        int companyId,
        int linkId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || linkId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<bool>.Failure("CompanyId, LinkId y User son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.CrmExecutiveCompanyLinkRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == linkId, ct);

        if (entity == null)
            return Result<bool>.Failure("Vínculo no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
