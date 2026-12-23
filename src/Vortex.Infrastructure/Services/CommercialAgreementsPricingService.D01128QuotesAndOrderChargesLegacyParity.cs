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
    public async Task<Result<PagedResult<OrderAdditionalChargeAuthorizationDto>>> SearchOrderAdditionalChargeAuthorizationsLegacyAsync(
        OrderAdditionalChargeAuthorizationSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.OrderAdditionalChargeAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x =>
                x.OrderFolio.Contains(term) ||
                x.AdditionalChargeTypeCode.Contains(term) ||
                x.AdditionalChargeDescription.Contains(term) ||
                x.RequestedBy.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new OrderAdditionalChargeAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.OrderId,
                x.OrderFolio,
                x.AdditionalChargeTypeCode,
                x.AdditionalChargeDescription,
                x.RequestedAmount,
                x.AuthorizedAmount,
                x.CurrencyCode,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Comments))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<OrderAdditionalChargeAuthorizationDto>>.Success(
            new PagedResult<OrderAdditionalChargeAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<OrderAdditionalChargeAuthorizationActionResult>> AuthorizeOrderAdditionalChargeLegacyAsync(
        AuthorizeOrderAdditionalChargeRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.OrderAdditionalChargeAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);

        if (record == null)
        {
            return Result<OrderAdditionalChargeAuthorizationActionResult>.Failure("Solicitud de cargo adicional no encontrada.");
        }

        if (record.AuthorizationStatus != "PENDIENTE")
        {
            return Result<OrderAdditionalChargeAuthorizationActionResult>.Failure(
                $"La solicitud de cargo adicional ya fue procesada anteriormente con estatus '{record.AuthorizationStatus}'.");
        }

        var isApprove = request.Decision.Equals("AUTORIZAR", StringComparison.OrdinalIgnoreCase);
        record.AuthorizationStatus = isApprove ? "AUTORIZADO" : "RECHAZADO";
        record.AuthorizedAmount = isApprove
            ? (request.AuthorizedAmount > 0 ? request.AuthorizedAmount : record.RequestedAmount)
            : 0m;
        record.AuthorizedBy = user;
        record.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Comments))
        {
            record.Comments = request.Comments;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var msg = isApprove
            ? $"Cargo adicional autorizado correctamente con importe de {record.AuthorizedAmount:C}."
            : "Cargo adicional rechazado correctamente.";

        return Result<OrderAdditionalChargeAuthorizationActionResult>.Success(
            new OrderAdditionalChargeAuthorizationActionResult(true, msg, record.AuthorizationStatus, record.AuthorizedAmount));
    }

    public async Task<Result<PagedResult<CommercialQuoteAuthorizationDto>>> SearchCommercialQuoteAuthorizationsLegacyAsync(
        CommercialQuoteAuthorizationSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CommercialQuoteAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == request.CompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (request.StartDate.HasValue)
        {
            query = query.Where(x => x.RequestedAtUtc >= request.StartDate.Value);
        }

        if (request.EndDate.HasValue)
        {
            query = query.Where(x => x.RequestedAtUtc <= request.EndDate.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x =>
                x.QuoteFolio.Contains(term) ||
                x.CustomerName.Contains(term) ||
                x.OriginLocation.Contains(term) ||
                x.DestinationLocation.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CommercialQuoteAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.QuoteFolio,
                x.CustomerId,
                x.CustomerName,
                x.OriginLocation,
                x.DestinationLocation,
                x.TotalFreightRate,
                x.DiscountPercentage,
                x.NetFreightRate,
                x.CurrencyCode,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Remarks))
            .ToListAsync(cancellationToken);

        return Result<PagedResult<CommercialQuoteAuthorizationDto>>.Success(
            new PagedResult<CommercialQuoteAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<CommercialQuoteAuthorizationActionResult>> AuthorizeCommercialQuoteLegacyAsync(
        AuthorizeCommercialQuoteRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var record = await _dbContext.CommercialQuoteAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken);

        if (record == null)
        {
            return Result<CommercialQuoteAuthorizationActionResult>.Failure("Cotización no encontrada.");
        }

        var isApprove = request.Decision.Equals("AUTORIZAR", StringComparison.OrdinalIgnoreCase);
        if (record.AuthorizationStatus == "AUTORIZADA" && isApprove)
        {
            return Result<CommercialQuoteAuthorizationActionResult>.Failure("LA COTIZACION YA FUE AUTORIZADA.");
        }

        record.AuthorizationStatus = isApprove ? "AUTORIZADA" : "RECHAZADA";
        record.AuthorizedBy = user;
        record.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Remarks))
        {
            record.Remarks = request.Remarks;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var msg = isApprove
            ? $"Cotización '{record.QuoteFolio}' autorizada exitosamente."
            : $"Cotización '{record.QuoteFolio}' rechazada exitosamente.";

        return Result<CommercialQuoteAuthorizationActionResult>.Success(
            new CommercialQuoteAuthorizationActionResult(true, msg, 1));
    }

    public async Task<Result<CommercialQuoteAuthorizationActionResult>> BatchAuthorizeCommercialQuotesLegacyAsync(
        BatchAuthorizeCommercialQuotesRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        var records = await _dbContext.CommercialQuoteAuthorizationRecords
            .Where(x => request.QuoteIds.Contains(x.Id) && x.CompanyId == request.CompanyId && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        var isApprove = request.Decision.Equals("AUTORIZAR", StringComparison.OrdinalIgnoreCase);
        var targetStatus = isApprove ? "AUTORIZADA" : "RECHAZADA";
        var processed = 0;

        foreach (var record in records)
        {
            if (record.AuthorizationStatus != "PENDIENTE")
            {
                continue;
            }

            record.AuthorizationStatus = targetStatus;
            record.AuthorizedBy = user;
            record.AuthorizedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.Remarks))
            {
                record.Remarks = request.Remarks;
            }
            processed++;
        }

        if (processed > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var msg = $"{processed} cotizaciones procesadas como '{targetStatus}'.";
        return Result<CommercialQuoteAuthorizationActionResult>.Success(
            new CommercialQuoteAuthorizationActionResult(true, msg, processed));
    }
}
