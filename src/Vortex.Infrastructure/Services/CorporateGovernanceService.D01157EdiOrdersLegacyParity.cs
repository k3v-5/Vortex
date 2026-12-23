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

public partial class CorporateGovernanceService
{
    public async Task<Result<ExternalEdiOrdersQueryResultLegacyDto>> QueryReceivedEdiOrdersLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? status = null,
        string? clientName = null,
        string? ediReference = null,
        string? originCity = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExternalEdiOrdersQueryResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var baseQuery = _dbContext.ExternalEdiOrderLegacyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
            baseQuery = baseQuery.Where(x => x.ReceivedAtUtc >= startDateUtc.Value);
        if (endDateUtc.HasValue)
            baseQuery = baseQuery.Where(x => x.ReceivedAtUtc <= endDateUtc.Value);

        int errorCount = await baseQuery.CountAsync(x => x.Status == "ERROR", ct);

        var query = baseQuery;
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));
        if (!string.IsNullOrWhiteSpace(ediReference))
            query = query.Where(x => x.EdiReference.Contains(ediReference.Trim()));
        if (!string.IsNullOrWhiteSpace(originCity))
            query = query.Where(x => x.OriginCity.Contains(originCity.Trim()));

        var rows = await query.OrderByDescending(x => x.ReceivedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<ExternalEdiOrdersQueryResultLegacyDto>.Success(new ExternalEdiOrdersQueryResultLegacyDto(
            errorCount, rows.Select(MapEdiOrderDto).ToList()));
    }

    public async Task<Result<ExternalEdiOrderLegacyDto>> UpsertReceivedEdiOrderLegacyAsync(
        UpsertExternalEdiOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertExternalEdiOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExternalEdiOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var reference = request.EdiReference.Trim().ToUpperInvariant();
        var entity = await _dbContext.ExternalEdiOrderLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.EdiReference == reference, ct);

        if (entity == null)
        {
            entity = new ExternalEdiOrderLegacyRecord
            {
                CompanyId = request.CompanyId,
                EdiReference = reference,
                Status = string.IsNullOrWhiteSpace(request.InitialStatus) ? "PENDIENTE" : request.InitialStatus.Trim().ToUpperInvariant(),
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.ExternalEdiOrderLegacyRecords.Add(entity);
        }

        entity.ExternalPickupId = request.ExternalPickupId;
        entity.ClientName = request.ClientName.Trim();
        entity.OriginCity = request.OriginCity.Trim();
        entity.DestinationCity = request.DestinationCity.Trim();
        entity.ReceivedAtUtc = request.ReceivedAtUtc;
        entity.RequiresAgreementLink = request.RequiresAgreementLink;
        entity.MerchandiseSummary = request.MerchandiseSummary?.Trim();
        entity.StopsSummary = request.StopsSummary?.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExternalEdiOrderLegacyDto>.Success(MapEdiOrderDto(entity));
    }

    public async Task<Result<ExternalEdiOrderLegacyDto>> AuthorizeReceivedEdiOrderLegacyAsync(
        AuthorizeExternalEdiOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AuthorizeExternalEdiOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExternalEdiOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.ExternalEdiOrderLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.EdiOrderId, ct);

        if (entity == null)
            return Result<ExternalEdiOrderLegacyDto>.Failure("Pedido EDI no encontrado.", "NOT_FOUND");

        if (entity.RequiresAgreementLink && (!request.LinkedClientId.HasValue || request.LinkedClientId.Value <= 0 || !request.LinkedAgreementId.HasValue || request.LinkedAgreementId.Value <= 0))
            return Result<ExternalEdiOrderLegacyDto>.Failure("Regla LIGA_CONVENIO_PEDIDO_EXTERNO_EDI activa: seleccione Cliente y Convenio.", "AGREEMENT_REQUIRED");

        entity.LinkedClientId = request.LinkedClientId;
        entity.LinkedAgreementId = request.LinkedAgreementId;
        entity.RateCategoryName = request.RateCategoryName?.Trim();
        entity.Status = "AUTORIZADO";
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExternalEdiOrderLegacyDto>.Success(MapEdiOrderDto(entity));
    }

    public async Task<Result<ExternalEdiOrderLegacyDto>> RejectReceivedEdiOrderLegacyAsync(
        RejectExternalEdiOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RejectExternalEdiOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExternalEdiOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var entity = await _dbContext.ExternalEdiOrderLegacyRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.EdiOrderId, ct);

        if (entity == null)
            return Result<ExternalEdiOrderLegacyDto>.Failure("Pedido EDI no encontrado.", "NOT_FOUND");

        entity.Status = "RECHAZADO";
        entity.RejectionReason = request.RejectionReason.Trim();
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExternalEdiOrderLegacyDto>.Success(MapEdiOrderDto(entity));
    }

    private static ExternalEdiOrderLegacyDto MapEdiOrderDto(ExternalEdiOrderLegacyRecord x)
    {
        return new ExternalEdiOrderLegacyDto(
            x.Id, x.CompanyId, x.EdiReference, x.ExternalPickupId, x.ClientName,
            x.OriginCity, x.DestinationCity, x.ReceivedAtUtc, x.Status, x.RequiresAgreementLink,
            x.LinkedClientId, x.LinkedAgreementId, x.RateCategoryName, x.RejectionReason,
            x.MerchandiseSummary, x.StopsSummary);
    }
}
