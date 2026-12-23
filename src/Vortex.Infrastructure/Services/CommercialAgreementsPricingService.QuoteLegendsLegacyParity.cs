using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<QuoteLegendLegacyDto>>> ListQuoteLegendsLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<QuoteLegendLegacyDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.FreightQuoteClauses
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderByDescending(c => c.IsMandatory)
            .ThenBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .Select(c => new QuoteLegendLegacyDto(
                c.Id,
                c.ClauseCode,
                c.ClauseContentText,
                c.IsMandatory,
                c.IsActive,
                null))
            .ToListAsync(cancellationToken);

        return Result<List<QuoteLegendLegacyDto>>.Success(items);
    }

    public async Task<Result<QuoteLegendLegacyDto>> GetQuoteLegendByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<QuoteLegendLegacyDto>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<QuoteLegendLegacyDto>.Failure("Identificador de leyenda inválido.");

        var item = await _dbContext.FreightQuoteClauses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, cancellationToken);

        if (item is null)
            return Result<QuoteLegendLegacyDto>.Failure("Leyenda de cotización no encontrada.");

        return Result<QuoteLegendLegacyDto>.Success(MapQuoteLegendDto(item));
    }

    public async Task<Result<QuoteLegendLegacyDto>> SaveQuoteLegendLegacyAsync(
        int companyId,
        SaveQuoteLegendLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<QuoteLegendLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.LegendText))
            return Result<QuoteLegendLegacyDto>.Failure("Favor de capturar la leyenda de cotización.");

        var actor = ResolveLegendActor(user, request.User);
        var trimmed = request.LegendText.Trim();
        var title = trimmed.Length <= 80 ? trimmed : trimmed[..80];

        FreightQuoteClause entity;
        if (request.Id is > 0)
        {
            var existing = await _dbContext.FreightQuoteClauses
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id.Value && !c.IsDeleted, cancellationToken);

            if (existing is null)
                return Result<QuoteLegendLegacyDto>.Failure("Registro no guardado. Contacte a soporte.");

            existing.ClauseTitle = title;
            existing.ClauseContentText = trimmed;
            existing.IsMandatory = request.IsDefault;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            entity = existing;
        }
        else
        {
            var code = await GenerateUniqueLegendCodeAsync(companyId, cancellationToken);
            var maxOrder = await _dbContext.FreightQuoteClauses
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .Select(c => (int?)c.DisplayOrder)
                .MaxAsync(cancellationToken) ?? 0;

            entity = new FreightQuoteClause
            {
                CompanyId = companyId,
                ClauseCode = code,
                ClauseTitle = title,
                ClauseContentText = trimmed,
                IsMandatory = request.IsDefault,
                DisplayOrder = request.IsDefault ? 1 : maxOrder + 1,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.FreightQuoteClauses.Add(entity);
        }

        if (request.IsDefault)
        {
            await ClearOtherDefaultLegendsAsync(companyId, entity, actor, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<QuoteLegendLegacyDto>.Success(MapQuoteLegendDto(entity, "Registro guardado correctamente."));
    }

    public async Task<Result<string>> DeleteQuoteLegendLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (id <= 0)
            return Result<string>.Failure("Registro no eliminado. Contacte a soporte por favor.");

        var entity = await _dbContext.FreightQuoteClauses
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Registro no eliminado. Contacte a soporte por favor.");

        var actor = ResolveLegendActor(user, null);
        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.IsMandatory = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Registro eliminado correctamente.");
    }

    private async Task ClearOtherDefaultLegendsAsync(
        int companyId,
        FreightQuoteClause activeEntity,
        string actor,
        CancellationToken cancellationToken)
    {
        var others = await _dbContext.FreightQuoteClauses
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.IsMandatory && c != activeEntity)
            .ToListAsync(cancellationToken);

        foreach (var other in others)
        {
            other.IsMandatory = false;
            other.UpdatedAtUtc = DateTime.UtcNow;
            other.UpdatedBy = actor;
        }
    }

    private async Task<string> GenerateUniqueLegendCodeAsync(int companyId, CancellationToken cancellationToken)
    {
        var existingCodes = await _dbContext.FreightQuoteClauses
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId)
            .Select(c => c.ClauseCode)
            .ToListAsync(cancellationToken);

        var codeSet = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);
        var seq = codeSet.Count + 1;
        while (codeSet.Contains($"LEY-{seq:D4}"))
        {
            seq++;
        }

        return $"LEY-{seq:D4}";
    }

    private static string ResolveLegendActor(string? endpointUser, string? requestUser) =>
        !string.IsNullOrWhiteSpace(requestUser) ? requestUser.Trim()
        : !string.IsNullOrWhiteSpace(endpointUser) ? endpointUser.Trim()
        : "SYSTEM";

    private static QuoteLegendLegacyDto MapQuoteLegendDto(FreightQuoteClause entity, string? message = null) =>
        new(
            entity.Id,
            entity.ClauseCode,
            entity.ClauseContentText,
            entity.IsMandatory,
            entity.IsActive,
            message);
}
