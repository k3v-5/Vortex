using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TreasuryService
{
    private int ResolveEffectiveCompanyId(int companyId) =>
        companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<PagedResult<PettyCashAuthorizationDto>>> ListPettyCashAuthorizationsLegacyAsync(
        int companyId,
        PettyCashAuthorizationFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var query = _context.PettyCashExpenseAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(r => r.Status == filter.Status.Trim().ToUpperInvariant());
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(r => r.RequestDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(r => r.RequestDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var page = filter.Page > 0 ? filter.Page : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(r => r.RequestDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new PettyCashAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.PettyCashMovementId,
                    r.Concept,
                    r.NetAmount,
                    r.RequesterName,
                    r.RequestDate,
                    r.Status,
                    r.AuthorizedBy,
                    r.AuthorizedDate,
                    r.CreatedByUsername,
                    r.Notes
                ))
                .ToListAsync(ct);

            return Result<PagedResult<PettyCashAuthorizationDto>>.Success(
                new PagedResult<PettyCashAuthorizationDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing petty cash authorizations for CompanyId {CompanyId}", companyId);
            return Result<PagedResult<PettyCashAuthorizationDto>>.Failure("Error al listar autorizaciones de gastos de caja chica.");
        }
    }

    public async Task<Result<PettyCashAuthorizationDto>> GetPettyCashAuthorizationByIdLegacyAsync(
        long id,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.PettyCashExpenseAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<PettyCashAuthorizationDto>.Failure("No se encontró el movimiento de caja chica.");
            }

            var dto = new PettyCashAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.PettyCashMovementId,
                record.Concept,
                record.NetAmount,
                record.RequesterName,
                record.RequestDate,
                record.Status,
                record.AuthorizedBy,
                record.AuthorizedDate,
                record.CreatedByUsername,
                record.Notes
            );

            return Result<PettyCashAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting petty cash authorization for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<PettyCashAuthorizationDto>.Failure("Error al consultar el movimiento de caja chica.");
        }
    }

    public async Task<Result<PettyCashAuthorizationDto>> ProcessPettyCashAuthorizationLegacyAsync(
        long id,
        int companyId,
        AuthorizePettyCashExpenseRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.PettyCashExpenseAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<PettyCashAuthorizationDto>.Failure("No se encontró el movimiento de caja chica.");
            }

            if (request.AuthorizeFlag == 1)
            {
                switch (record.Status)
                {
                    case "AUTORIZADA":
                        return Result<PettyCashAuthorizationDto>.Failure("EL GASTO YA FUE AUTORIZADO.");
                    case "ELIMINADO":
                        return Result<PettyCashAuthorizationDto>.Failure("EL GASTO YA FUE ELIMINADO.");
                    case "CANCELADA":
                        return Result<PettyCashAuthorizationDto>.Failure("EL GASTO YA FUE RECHAZADO.");
                }

                record.Status = "AUTORIZADA";
            }
            else
            {
                if (record.Status == "CANCELADA")
                {
                    return Result<PettyCashAuthorizationDto>.Failure("EL GASTO YA FUE RECHAZADO.");
                }

                record.Status = "CANCELADA";
            }

            record.AuthorizedBy = request.AuthorizerUsername.Trim();
            record.AuthorizedDate = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                record.Notes = string.IsNullOrWhiteSpace(record.Notes) ? request.Notes : $"{record.Notes} | {request.Notes}".Trim();
            }
            record.UpdatedBy = username;
            record.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new PettyCashAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.PettyCashMovementId,
                record.Concept,
                record.NetAmount,
                record.RequesterName,
                record.RequestDate,
                record.Status,
                record.AuthorizedBy,
                record.AuthorizedDate,
                record.CreatedByUsername,
                record.Notes
            );

            return Result<PettyCashAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing petty cash authorization for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<PettyCashAuthorizationDto>.Failure("Error al procesar la autorización de caja chica.");
        }
    }
}
