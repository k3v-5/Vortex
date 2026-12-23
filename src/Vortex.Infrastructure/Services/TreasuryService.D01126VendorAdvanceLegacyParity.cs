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
    public async Task<Result<PagedResult<VendorAdvanceAuthorizationDto>>> ListVendorAdvanceAuthorizationsLegacyAsync(
        int companyId,
        VendorAdvanceAuthorizationFilterDto filter,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var query = _context.VendorCashAdvanceAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == targetCompanyId && !r.IsDeleted);

            if (filter.VendorId.HasValue && filter.VendorId.Value > 0)
            {
                query = query.Where(r => r.VendorId == filter.VendorId.Value);
            }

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
                .Select(r => new VendorAdvanceAuthorizationDto(
                    r.Id,
                    r.CompanyId,
                    r.RequestId,
                    r.VendorId,
                    r.VendorName,
                    r.BankAccountNumber,
                    r.BankName,
                    r.Amount,
                    r.RequestDate,
                    r.Notes,
                    r.Status,
                    r.AuthorizedBy,
                    r.AuthorizedDate,
                    r.RejectionReason,
                    r.PurchaseOrderId,
                    r.IsDeposited
                ))
                .ToListAsync(ct);

            return Result<PagedResult<VendorAdvanceAuthorizationDto>>.Success(
                new PagedResult<VendorAdvanceAuthorizationDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing vendor advance authorizations for CompanyId {CompanyId}", companyId);
            return Result<PagedResult<VendorAdvanceAuthorizationDto>>.Failure("Error al listar solicitudes de anticipo a proveedores.");
        }
    }

    public async Task<Result<VendorAdvanceAuthorizationDto>> GetVendorAdvanceAuthorizationByIdLegacyAsync(
        long id,
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorCashAdvanceAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("No se encontró la solicitud de anticipo del proveedor.");
            }

            var dto = new VendorAdvanceAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.BankAccountNumber,
                record.BankName,
                record.Amount,
                record.RequestDate,
                record.Notes,
                record.Status,
                record.AuthorizedBy,
                record.AuthorizedDate,
                record.RejectionReason,
                record.PurchaseOrderId,
                record.IsDeposited
            );

            return Result<VendorAdvanceAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vendor advance authorization for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<VendorAdvanceAuthorizationDto>.Failure("Error al consultar la solicitud de anticipo.");
        }
    }

    public async Task<Result<VendorAdvanceAuthorizationDto>> AuthorizeVendorAdvanceLegacyAsync(
        long id,
        int companyId,
        AuthorizeVendorAdvanceLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorCashAdvanceAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("No se encontró la solicitud de anticipo del proveedor.");
            }

            if (record.Status == "AUTORIZADA")
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("La solicitud de anticipo ya fue previamente autorizada.");
            }

            record.Status = "AUTORIZADA";
            record.AuthorizedBy = request.AuthorizerEmail.Trim();
            record.AuthorizedDate = DateTime.UtcNow;
            record.Notes = string.IsNullOrWhiteSpace(request.Comments) ? record.Notes : $"{record.Notes} | {request.Comments}".Trim();
            record.UpdatedBy = username;
            record.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAdvanceAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.BankAccountNumber,
                record.BankName,
                record.Amount,
                record.RequestDate,
                record.Notes,
                record.Status,
                record.AuthorizedBy,
                record.AuthorizedDate,
                record.RejectionReason,
                record.PurchaseOrderId,
                record.IsDeposited
            );

            return Result<VendorAdvanceAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error authorizing vendor advance for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<VendorAdvanceAuthorizationDto>.Failure("Error al autorizar la solicitud de anticipo.");
        }
    }

    public async Task<Result<VendorAdvanceAuthorizationDto>> RejectVendorAdvanceLegacyAsync(
        long id,
        int companyId,
        RejectVendorAdvanceLegacyRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var targetCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorCashAdvanceAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == targetCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("No se encontró la solicitud de anticipo del proveedor.");
            }

            if (record.IsDeposited)
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("No es posible Eliminar La Orden de Compra, ya se Deposito.");
            }

            if (record.Status == "CANCELADA")
            {
                return Result<VendorAdvanceAuthorizationDto>.Failure("La solicitud ya se encuentra cancelada.");
            }

            record.Status = "CANCELADA";
            record.RejectionReason = request.RejectionReason.Trim();
            record.AuthorizedBy = request.CancelerEmail.Trim();
            record.AuthorizedDate = DateTime.UtcNow;
            record.UpdatedBy = username;
            record.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAdvanceAuthorizationDto(
                record.Id,
                record.CompanyId,
                record.RequestId,
                record.VendorId,
                record.VendorName,
                record.BankAccountNumber,
                record.BankName,
                record.Amount,
                record.RequestDate,
                record.Notes,
                record.Status,
                record.AuthorizedBy,
                record.AuthorizedDate,
                record.RejectionReason,
                record.PurchaseOrderId,
                record.IsDeposited
            );

            return Result<VendorAdvanceAuthorizationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting vendor advance for Id {Id}, CompanyId {CompanyId}", id, companyId);
            return Result<VendorAdvanceAuthorizationDto>.Failure("Error al rechazar la solicitud de anticipo.");
        }
    }
}
