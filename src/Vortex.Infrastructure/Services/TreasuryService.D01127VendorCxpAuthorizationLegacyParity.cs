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
    public async Task<Result<IReadOnlyList<VendorAccountsPayableAuthDto>>> ListVendorAccountsPayableAuthLegacyAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? status = null,
        string? folio = null,
        string? vendor = null,
        string? user = null,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var query = _context.VendorAccountsPayableAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted);

            if (startDate.HasValue)
            {
                var startUtc = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                query = query.Where(r => r.RegistrationDate >= startUtc);
            }

            if (endDate.HasValue)
            {
                var endUtc = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
                query = query.Where(r => r.RegistrationDate <= endUtc);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(r => r.AuthorizationStatus == upperStatus);
            }

            if (!string.IsNullOrWhiteSpace(folio))
            {
                var trimmedFolio = folio.Trim();
                query = query.Where(r => r.Folio.Contains(trimmedFolio));
            }

            if (!string.IsNullOrWhiteSpace(vendor))
            {
                var trimmedVendor = vendor.Trim();
                query = query.Where(r => r.VendorName.Contains(trimmedVendor));
            }

            if (!string.IsNullOrWhiteSpace(user))
            {
                var trimmedUser = user.Trim();
                query = query.Where(r => r.RegisteredBy.Contains(trimmedUser));
            }

            var list = await query
                .OrderByDescending(r => r.RegistrationDate)
                .Select(r => new VendorAccountsPayableAuthDto(
                    r.Id,
                    r.CompanyId,
                    r.Folio,
                    r.VendorId,
                    r.VendorName,
                    r.InvoiceSeries,
                    r.InvoiceNumber,
                    r.FiscalUuid,
                    r.TotalAmount,
                    r.CurrencyCode,
                    r.Origin,
                    r.PurchaseInvoiceId,
                    r.AuthorizationStatus,
                    r.AuthorizedBy,
                    r.AuthorizedAtUtc,
                    r.RejectionReason,
                    r.RegisteredBy,
                    r.RegistrationDate))
                .ToListAsync(ct);

            return Result<IReadOnlyList<VendorAccountsPayableAuthDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar autorizaciones de CXP legacy para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<VendorAccountsPayableAuthDto>>.Failure($"Error al consultar autorizaciones CXP: {ex.Message}");
        }
    }

    public async Task<Result<VendorAccountsPayableAuthDto>> GetVendorAccountsPayableAuthByIdLegacyAsync(
        int companyId,
        long id,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorAccountsPayableAuthorizationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAccountsPayableAuthDto>.Failure($"No se encontró la CXP con ID {id}.");
            }

            var dto = new VendorAccountsPayableAuthDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.VendorId,
                record.VendorName,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.TotalAmount,
                record.CurrencyCode,
                record.Origin,
                record.PurchaseInvoiceId,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RejectionReason,
                record.RegisteredBy,
                record.RegistrationDate);

            return Result<VendorAccountsPayableAuthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener CXP {Id}", id);
            return Result<VendorAccountsPayableAuthDto>.Failure($"Error al obtener CXP: {ex.Message}");
        }
    }

    public async Task<Result<VendorAccountsPayableAuthDto>> CreateVendorAccountsPayableAuthLegacyAsync(
        int companyId,
        CreateVendorAccountsPayableAuthRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = new VendorAccountsPayableAuthorizationRecord
            {
                CompanyId = effectiveCompanyId,
                Folio = request.Folio.Trim(),
                VendorId = request.VendorId,
                VendorName = request.VendorName.Trim(),
                InvoiceSeries = request.InvoiceSeries.Trim(),
                InvoiceNumber = request.InvoiceNumber.Trim(),
                FiscalUuid = request.FiscalUuid.Trim(),
                TotalAmount = request.TotalAmount,
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant(),
                Origin = string.IsNullOrWhiteSpace(request.Origin) ? "COMPRAS" : request.Origin.Trim().ToUpperInvariant(),
                PurchaseInvoiceId = request.PurchaseInvoiceId,
                AuthorizationStatus = "PENDIENTE",
                RegisteredBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                RegistrationDate = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.VendorAccountsPayableAuthorizationRecords.Add(record);
            await _context.SaveChangesAsync(ct);

            var dto = new VendorAccountsPayableAuthDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.VendorId,
                record.VendorName,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.TotalAmount,
                record.CurrencyCode,
                record.Origin,
                record.PurchaseInvoiceId,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RejectionReason,
                record.RegisteredBy,
                record.RegistrationDate);

            return Result<VendorAccountsPayableAuthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear autorización de CXP para folio {Folio}", request.Folio);
            return Result<VendorAccountsPayableAuthDto>.Failure($"Error al crear autorización CXP: {ex.Message}");
        }
    }

    public async Task<Result<VendorAccountsPayableAuthDto>> AuthorizeVendorAccountsPayableLegacyAsync(
        int companyId,
        long id,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorAccountsPayableAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAccountsPayableAuthDto>.Failure($"No fue posible autorizar la CXP, registro {id} no encontrado.");
            }

            if (record.AuthorizationStatus == "AUTORIZADA")
            {
                return Result<VendorAccountsPayableAuthDto>.Failure("La CXP ya fue autorizada previamente.");
            }

            record.AuthorizationStatus = "AUTORIZADA";
            record.AuthorizedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
            record.AuthorizedAtUtc = DateTime.UtcNow;
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = record.AuthorizedBy;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAccountsPayableAuthDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.VendorId,
                record.VendorName,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.TotalAmount,
                record.CurrencyCode,
                record.Origin,
                record.PurchaseInvoiceId,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RejectionReason,
                record.RegisteredBy,
                record.RegistrationDate);

            return Result<VendorAccountsPayableAuthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar CXP {Id}", id);
            return Result<VendorAccountsPayableAuthDto>.Failure("No fue posible autorizar la CXP, por favor intente de nuevo.");
        }
    }

    public async Task<Result<VendorAccountsPayableAuthDto>> RejectVendorAccountsPayableLegacyAsync(
        int companyId,
        long id,
        RejectVendorCxpRequest request,
        string username,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var record = await _context.VendorAccountsPayableAuthorizationRecords
                .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == effectiveCompanyId && !r.IsDeleted, ct);

            if (record == null)
            {
                return Result<VendorAccountsPayableAuthDto>.Failure($"No fue posible rechazar la CXP, registro {id} no encontrado.");
            }

            record.AuthorizationStatus = "RECHAZADA";
            record.AuthorizedBy = string.IsNullOrWhiteSpace(username) ? "ADMIN" : username.Trim();
            record.AuthorizedAtUtc = DateTime.UtcNow;
            record.RejectionReason = request.Reason?.Trim();
            record.UpdatedAtUtc = DateTime.UtcNow;
            record.UpdatedBy = record.AuthorizedBy;

            await _context.SaveChangesAsync(ct);

            var dto = new VendorAccountsPayableAuthDto(
                record.Id,
                record.CompanyId,
                record.Folio,
                record.VendorId,
                record.VendorName,
                record.InvoiceSeries,
                record.InvoiceNumber,
                record.FiscalUuid,
                record.TotalAmount,
                record.CurrencyCode,
                record.Origin,
                record.PurchaseInvoiceId,
                record.AuthorizationStatus,
                record.AuthorizedBy,
                record.AuthorizedAtUtc,
                record.RejectionReason,
                record.RegisteredBy,
                record.RegistrationDate);

            return Result<VendorAccountsPayableAuthDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al rechazar CXP {Id}", id);
            return Result<VendorAccountsPayableAuthDto>.Failure("No fue posible rechazar la CXP, por favor intente de nuevo.");
        }
    }

    public async Task<Result<VendorAccountsPayableSummaryDto>> GetVendorAccountsPayableSummaryLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        try
        {
            var effectiveCompanyId = ResolveEffectiveCompanyId(companyId);
            var records = await _context.VendorAccountsPayableAuthorizationRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .ToListAsync(ct);

            var total = records.Count;
            var pending = records.Count(r => r.AuthorizationStatus == "PENDIENTE");
            var authorized = records.Count(r => r.AuthorizationStatus == "AUTORIZADA");
            var rejected = records.Count(r => r.AuthorizationStatus == "RECHAZADA");
            var totalAmount = records.Where(r => r.AuthorizationStatus == "AUTORIZADA").Sum(r => r.TotalAmount);

            var summary = new VendorAccountsPayableSummaryDto(total, pending, authorized, rejected, totalAmount);
            return Result<VendorAccountsPayableSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de CXP para empresa {CompanyId}", companyId);
            return Result<VendorAccountsPayableSummaryDto>.Failure($"Error al obtener resumen de CXP: {ex.Message}");
        }
    }
}
