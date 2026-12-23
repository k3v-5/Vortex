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
    // =========================================================================
    // 5. Commercial Freight Agreements Legacy Parity (brwAutorizarConvenios.aspx / L660)
    // =========================================================================

    public async Task<PagedResult<CommercialFreightAgreementItemDto>> SearchCommercialFreightAgreementsAsync(
        CommercialFreightAgreementSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var targetCompanyId = request.CompanyId ?? 1;
        var query = _dbContext.CommercialFreightAgreementAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(request.AgreementCode))
        {
            query = query.Where(x => x.AgreementCode.Contains(request.AgreementCode));
        }

        if (!string.IsNullOrWhiteSpace(request.CustomerName))
        {
            query = query.Where(x => x.CustomerName.Contains(request.CustomerName));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        var total = await query.CountAsync(cancellationToken);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RegisteredAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CommercialFreightAgreementItemDto(
                x.Id,
                x.CompanyId,
                x.AgreementCode,
                x.BusinessUnit,
                x.CustomerId,
                x.CustomerName,
                x.OriginCustomerName,
                x.DestinationCustomerName,
                x.TripType,
                x.TripFolio,
                x.FreightCost,
                x.RegisteredAtUtc,
                x.ValidThroughUtc,
                x.AssignedLegsCount,
                x.Status,
                x.AuthorizedBy,
                x.AuthorizedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<CommercialFreightAgreementItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<bool>> AuthorizeCommercialFreightAgreementAsync(
        AuthorizeCommercialFreightAgreementRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.AgreementId <= 0)
        {
            return Result<bool>.Failure("Debe seleccionar un convenio válido.");
        }

        var record = await _dbContext.CommercialFreightAgreementAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.AgreementId && !x.IsDeleted, cancellationToken);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró el convenio solicitado.");
        }

        if (record.Status == "AUTORIZADO")
        {
            return Result<bool>.Failure("El convenio ya fue autorizado previamente.");
        }

        if (record.AssignedLegsCount <= 0)
        {
            return Result<bool>.Failure("El convenio no tiene tramos asignados.");
        }

        var now = DateTime.UtcNow;
        record.Status = "AUTORIZADO";
        record.AuthorizedBy = request.AuthorizedBy;
        record.AuthorizedAtUtc = now;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.AuthorizedBy;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> BatchAuthorizeCommercialFreightAgreementsAsync(
        BatchAuthorizeCommercialFreightAgreementRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.AgreementIds == null || request.AgreementIds.Count == 0)
        {
            return Result<int>.Failure("Debe seleccionar un convenio.");
        }

        var records = await _dbContext.CommercialFreightAgreementAuthorizationRecords
            .Where(x => request.AgreementIds.Contains(x.Id) && x.Status == "PENDIENTE" && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        if (records.Count == 0)
        {
            return Result<int>.Failure("No se encontraron convenios pendientes para autorizar entre los seleccionados.");
        }

        var authorizedCount = 0;
        var now = DateTime.UtcNow;

        foreach (var rec in records)
        {
            if (rec.AssignedLegsCount > 0)
            {
                rec.Status = "AUTORIZADO";
                rec.AuthorizedBy = request.AuthorizedBy;
                rec.AuthorizedAtUtc = now;
                rec.UpdatedAtUtc = now;
                rec.UpdatedBy = request.AuthorizedBy;
                authorizedCount++;
            }
        }

        if (authorizedCount == 0)
        {
            return Result<int>.Failure("Ninguno de los convenios seleccionados cuenta con tramos asignados.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(authorizedCount);
    }

    // =========================================================================
    // 6. Commercial Sales Agreement Rate Change Legacy Parity (brwAutorizarConvenioVenta.aspx / L661)
    // =========================================================================

    public async Task<PagedResult<CommercialSalesAgreementRateChangeItemDto>> SearchSalesAgreementRateChangesAsync(
        CommercialSalesAgreementRateChangeSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        var targetCompanyId = request.CompanyId ?? 1;
        var query = _dbContext.CommercialSalesAgreementRateChangeAuthorizationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(request.AgreementName))
        {
            query = query.Where(x => x.AgreementName.Contains(request.AgreementName));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.Status == request.Status);
        }

        var total = await query.CountAsync(cancellationToken);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CommercialSalesAgreementRateChangeItemDto(
                x.Id,
                x.CompanyId,
                x.AgreementName,
                x.ModifiedByUser,
                x.PreviousOriginName,
                x.CurrentOriginName,
                x.PreviousDestinationName,
                x.CurrentDestinationName,
                x.PreviousRateAmount,
                x.CurrentRateAmount,
                x.Status,
                x.AuthorizedBy,
                x.AuthorizedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResult<CommercialSalesAgreementRateChangeItemDto>(items, total, page, pageSize);
    }

    public async Task<Result<bool>> AuthorizeSalesAgreementRateChangeAsync(
        AuthorizeSalesAgreementRateChangeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.RateChangeId <= 0)
        {
            return Result<bool>.Failure("Debe especificar un ID de modificación de convenio válido.");
        }

        var record = await _dbContext.CommercialSalesAgreementRateChangeAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.RateChangeId && !x.IsDeleted, cancellationToken);

        if (record == null)
        {
            return Result<bool>.Failure("No se encontró la modificación de convenio solicitada.");
        }

        if (record.Status == "AUTORIZADO")
        {
            return Result<bool>.Failure("El convenio ya fue autorizado previamente.");
        }

        var now = DateTime.UtcNow;
        record.Status = "AUTORIZADO";
        record.AuthorizedBy = request.AuthorizedBy;
        record.AuthorizedAtUtc = now;
        record.UpdatedAtUtc = now;
        record.UpdatedBy = request.AuthorizedBy;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
