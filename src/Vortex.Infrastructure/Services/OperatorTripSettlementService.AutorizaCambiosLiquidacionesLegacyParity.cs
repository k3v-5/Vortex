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

public partial class OperatorTripSettlementService
{
    public async Task<Result<IReadOnlyList<SettlementModificationAuthorizationRowLegacyDto>>> ListPendingSettlementModificationRequestsLegacyAsync(
        int companyId,
        DateTime? referenceUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SettlementModificationAuthorizationRowLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        DateTime cutoffUtc = (referenceUtc?.ToUniversalTime() ?? DateTime.UtcNow).AddHours(-24);

        var rows = await _dbContext.SettlementModificationAuthorizationRequests
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.Status == "PENDIENTE" && r.CreatedAtUtc > cutoffUtc)
            .OrderByDescending(r => r.Id)
            .Select(r => new SettlementModificationAuthorizationRowLegacyDto(
                r.Id,
                r.CompanyId,
                r.SettlementId,
                r.OperatorId,
                r.OperatorFullName,
                r.ConceptId,
                r.ConceptDescription,
                r.IsSelected,
                r.OriginalAmount,
                r.ModifiedAmount,
                r.Comments,
                r.Status,
                r.AuthorizedByUserId,
                r.AuthorizedByUserName,
                r.AuthorizedAtUtc,
                r.CreatedBy,
                r.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<SettlementModificationAuthorizationRowLegacyDto>>.Success(rows);
    }

    public async Task<Result<SettlementModificationAuthorizationRowLegacyDto>> CreateSettlementModificationRequestLegacyAsync(
        CreateSettlementModificationAuthorizationLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new CreateSettlementModificationAuthorizationLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<SettlementModificationAuthorizationRowLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = new SettlementModificationAuthorizationRequest
        {
            CompanyId = request.CompanyId,
            SettlementId = request.SettlementId,
            OperatorId = request.OperatorId,
            OperatorFullName = request.OperatorFullName.Trim(),
            ConceptId = request.ConceptId,
            ConceptDescription = request.ConceptDescription.Trim(),
            IsSelected = request.IsSelected,
            OriginalAmount = request.OriginalAmount,
            ModifiedAmount = request.ModifiedAmount,
            Comments = request.Comments.Trim(),
            Status = "PENDIENTE",
            CreatedBy = request.User.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.SettlementModificationAuthorizationRequests.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<SettlementModificationAuthorizationRowLegacyDto>.Success(MapModificationRow(entity));
    }

    public async Task<Result<SettlementModificationAuthorizationRowLegacyDto>> ResolveSettlementModificationRequestLegacyAsync(
        ResolveSettlementModificationAuthorizationLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new ResolveSettlementModificationAuthorizationLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<SettlementModificationAuthorizationRowLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.SettlementModificationAuthorizationRequests
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.CompanyId == request.CompanyId && !r.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<SettlementModificationAuthorizationRowLegacyDto>.Failure("Solicitud de cambio no encontrada.", "NOT_FOUND");

        if (!string.Equals(entity.Status, "PENDIENTE", StringComparison.OrdinalIgnoreCase))
            return Result<SettlementModificationAuthorizationRowLegacyDto>.Failure("La solicitud ya fue procesada.", "BUSINESS_RULE");

        var now = DateTime.UtcNow;
        var actor = request.User.Trim();

        entity.Status = request.Status.Trim().ToUpperInvariant();
        entity.AuthorizedByUserId = request.AuthorizedByUserId;
        entity.AuthorizedByUserName = actor;
        entity.AuthorizedAtUtc = now;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<SettlementModificationAuthorizationRowLegacyDto>.Success(MapModificationRow(entity));
    }

    private static SettlementModificationAuthorizationRowLegacyDto MapModificationRow(SettlementModificationAuthorizationRequest r) =>
        new(
            r.Id,
            r.CompanyId,
            r.SettlementId,
            r.OperatorId,
            r.OperatorFullName,
            r.ConceptId,
            r.ConceptDescription,
            r.IsSelected,
            r.OriginalAmount,
            r.ModifiedAmount,
            r.Comments,
            r.Status,
            r.AuthorizedByUserId,
            r.AuthorizedByUserName,
            r.AuthorizedAtUtc,
            r.CreatedBy,
            r.CreatedAtUtc);
}
