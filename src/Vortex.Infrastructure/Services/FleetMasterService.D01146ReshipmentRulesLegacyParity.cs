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

public partial class FleetMasterService
{
    public async Task<Result<List<CompanyReshipmentRuleLegacyDto>>> ListCompanyReshipmentRulesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CompanyReshipmentRuleLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _context.CompanyReshipmentRuleConfigRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId)
            .OrderBy(x => x.RuleName)
            .ToListAsync(ct);

        return Result<List<CompanyReshipmentRuleLegacyDto>>.Success(rows.Select(MapReshipmentRuleDto).ToList());
    }

    public async Task<Result<CompanyReshipmentRuleLegacyDto>> UpsertCompanyReshipmentRuleLegacyAsync(
        UpsertCompanyReshipmentRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertCompanyReshipmentRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyReshipmentRuleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var code = request.RuleCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _context.CompanyReshipmentRuleConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.RuleCode == code, ct);

        if (entity == null)
        {
            entity = new CompanyReshipmentRuleConfigRecord
            {
                CompanyId = request.CompanyId,
                RuleCode = code,
                RuleName = request.RuleName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? string.Empty : request.Description.Trim(),
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _context.CompanyReshipmentRuleConfigRecords.Add(entity);
        }
        else
        {
            entity.RuleName = request.RuleName.Trim();
            entity.Description = string.IsNullOrWhiteSpace(request.Description) ? string.Empty : request.Description.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<CompanyReshipmentRuleLegacyDto>.Success(MapReshipmentRuleDto(entity));
    }

    public async Task<Result<CompanyReshipmentRuleLegacyDto>> ToggleCompanyReshipmentRuleLegacyAsync(
        ToggleCompanyReshipmentRuleLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ToggleCompanyReshipmentRuleLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CompanyReshipmentRuleLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _context.CompanyReshipmentRuleConfigRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RuleId, ct);

        if (entity == null)
            return Result<CompanyReshipmentRuleLegacyDto>.Failure("Regla de reembarque no encontrada.", "NOT_FOUND");

        entity.IsActive = request.IsActive;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<CompanyReshipmentRuleLegacyDto>.Success(MapReshipmentRuleDto(entity));
    }

    private static CompanyReshipmentRuleLegacyDto MapReshipmentRuleDto(CompanyReshipmentRuleConfigRecord x) =>
        new(x.Id, x.CompanyId, x.RuleCode, x.RuleName, x.Description, x.IsActive);
}
