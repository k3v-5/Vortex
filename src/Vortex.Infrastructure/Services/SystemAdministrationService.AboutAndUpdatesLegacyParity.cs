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

public partial class SystemAdministrationService
{
    public async Task<Result<SystemAboutInfoLegacyDto>> GetSystemAboutInfoLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SystemAboutInfoLegacyDto>.Failure("CompanyId inválido.", "VALIDATION");

        var company = await _dbContext.Companies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        if (company == null)
            return Result<SystemAboutInfoLegacyDto>.Failure("Empresa no encontrada.", "NOT_FOUND");

        var version = typeof(SystemAdministrationService).Assembly.GetName().Version?.ToString() ?? "2.0.0.0";
        return Result<SystemAboutInfoLegacyDto>.Success(new SystemAboutInfoLegacyDto(
            company.Id,
            "Vortex ERP",
            "Vortex Cloud ERP",
            company.BusinessName,
            company.TradeName,
            "Production",
            version,
            DateTime.UtcNow));
    }

    public async Task<Result<IReadOnlyList<SystemReleaseNoteLegacyDto>>> GetSystemReleaseNotesLegacyAsync(
        int companyId,
        string? moduleTag = null,
        bool onlyPublished = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SystemReleaseNoteLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.SystemReleaseNotes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(n => !n.IsDeleted && (n.CompanyId == companyId || n.CompanyId == 0));

        if (onlyPublished)
            query = query.Where(n => n.IsPublished);

        if (!string.IsNullOrWhiteSpace(moduleTag))
        {
            var tag = moduleTag.Trim().ToUpperInvariant();
            query = query.Where(n => n.ModuleTag.ToUpper() == tag);
        }

        var items = await query
            .OrderByDescending(n => n.ReleasedAtUtc)
            .ThenByDescending(n => n.Id)
            .ToListAsync(ct);

        return Result<IReadOnlyList<SystemReleaseNoteLegacyDto>>.Success(
            items.Select(MapReleaseNoteDto).ToList());
    }

    public async Task<Result<SystemReleaseNoteLegacyDto>> SaveSystemReleaseNoteLegacyAsync(
        SaveSystemReleaseNoteLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveSystemReleaseNoteLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SystemReleaseNoteLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var version = request.VersionNumber.Trim();

        SystemReleaseNote entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.SystemReleaseNotes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(n => n.Id == request.Id.Value && !n.IsDeleted, ct);
            if (existing == null)
                return Result<SystemReleaseNoteLegacyDto>.Failure("Nota de actualización no encontrada.", "NOT_FOUND");

            entity = existing;
            entity.VersionNumber = version;
            entity.ReleaseTitle = request.ReleaseTitle.Trim();
            entity.Summary = request.Summary.Trim();
            entity.ModuleTag = request.ModuleTag.Trim().ToUpperInvariant();
            entity.ChangeType = request.ChangeType.Trim().ToUpperInvariant();
            entity.VideoUrl = string.IsNullOrWhiteSpace(request.VideoUrl) ? null : request.VideoUrl.Trim();
            entity.ReleasedAtUtc = request.ReleasedAtUtc ?? entity.ReleasedAtUtc;
            entity.IsPublished = request.IsPublished;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var duplicate = await _dbContext.SystemReleaseNotes
                .IgnoreQueryFilters()
                .AnyAsync(n => n.CompanyId == request.CompanyId
                               && !n.IsDeleted
                               && n.VersionNumber.ToUpper() == version.ToUpperInvariant(), ct);
            if (duplicate)
                return Result<SystemReleaseNoteLegacyDto>.Failure(
                    $"La versión '{version}' ya se encuentra registrada.", "CONFLICT");

            entity = new SystemReleaseNote
            {
                CompanyId = request.CompanyId,
                VersionNumber = version,
                ReleaseTitle = request.ReleaseTitle.Trim(),
                Summary = request.Summary.Trim(),
                ModuleTag = request.ModuleTag.Trim().ToUpperInvariant(),
                ChangeType = request.ChangeType.Trim().ToUpperInvariant(),
                VideoUrl = string.IsNullOrWhiteSpace(request.VideoUrl) ? null : request.VideoUrl.Trim(),
                ReleasedAtUtc = request.ReleasedAtUtc ?? now,
                IsPublished = request.IsPublished,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.SystemReleaseNotes.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<SystemReleaseNoteLegacyDto>.Success(MapReleaseNoteDto(entity));
    }

    private static SystemReleaseNoteLegacyDto MapReleaseNoteDto(SystemReleaseNote n) =>
        new(
            n.Id,
            n.CompanyId,
            n.VersionNumber,
            n.ReleaseTitle,
            n.Summary,
            n.ModuleTag,
            n.ChangeType,
            n.VideoUrl,
            n.ReleasedAtUtc,
            n.IsPublished);
}
