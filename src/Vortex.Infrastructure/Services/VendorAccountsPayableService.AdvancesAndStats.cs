using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableService
{
    public async Task<Result<IReadOnlyList<VendorAdvancePaymentDto>>> GetAdvancesAsync(
        int companyId,
        int? vendorId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.VendorAdvancePayments
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId);

            if (vendorId.HasValue)
            {
                query = query.Where(a => a.VendorId == vendorId.Value);
            }

            var list = await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            var dtos = list.Select(MapToAdvanceDto).ToList();
            return Result<IReadOnlyList<VendorAdvancePaymentDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar anticipos para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<VendorAdvancePaymentDto>>.Failure($"Error al consultar anticipos: {ex.Message}");
        }
    }

    public async Task<Result<VendorAdvancePaymentDto>> CreateAdvanceAsync(
        CreateVendorAdvanceCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            string folio = $"ANT-PROV-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpperInvariant()}";

            var advance = new VendorAdvancePayment
            {
                CompanyId = command.CompanyId,
                Folio = folio,
                VendorId = command.VendorId,
                VendorName = command.VendorName,
                VendorRfc = command.VendorRfc.Trim().ToUpperInvariant(),
                BankName = command.BankName,
                AccountOrClabe = command.AccountOrClabe,
                RequestedAmount = command.RequestedAmount,
                AmortizedAmount = 0m,
                RemainingBalance = command.RequestedAmount,
                Status = VendorAdvanceStatus.Requested,
                Reason = command.Reason,
                RequestedByUser = command.RequestedByUser
            };

            _dbContext.VendorAdvancePayments.Add(advance);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<VendorAdvancePaymentDto>.Success(MapToAdvanceDto(advance));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear anticipo a proveedor para empresa {CompanyId}", command.CompanyId);
            return Result<VendorAdvancePaymentDto>.Failure($"Error al crear anticipo: {ex.Message}");
        }
    }

    public async Task<Result<VendorAdvancePaymentDto>> AuthorizeAdvanceAsync(
        int id,
        AuthorizeVendorAdvanceCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var advance = await _dbContext.VendorAdvancePayments
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

            if (advance == null)
            {
                return Result<VendorAdvancePaymentDto>.Failure($"No se encontró el anticipo con ID {id}.");
            }

            advance.Status = VendorAdvanceStatus.Authorized;
            advance.AuthorizedByUser = command.AuthorizedByUser;
            advance.AuthorizedAtUtc = DateTime.UtcNow;
            advance.DisbursementReference = command.DisbursementReference;
            advance.DispersedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<VendorAdvancePaymentDto>.Success(MapToAdvanceDto(advance));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar anticipo ID {Id}", id);
            return Result<VendorAdvancePaymentDto>.Failure($"Error al autorizar anticipo: {ex.Message}");
        }
    }

    public async Task<Result<AccountsPayableStatsDto>> GetStatsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var invoices = await _dbContext.VendorFiscalInvoices
                .AsNoTracking()
                .Where(v => v.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            var neteos = await _dbContext.CustomerVendorNeteos
                .AsNoTracking()
                .Where(n => n.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            var advances = await _dbContext.VendorAdvancePayments
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            var stats = new AccountsPayableStatsDto(
                CompanyId: companyId,
                TotalInvoicesCount: invoices.Count,
                PendingValidationCount: invoices.Count(v => v.Status == VendorInvoiceStatus.PendingValidation),
                PendingPaymentAuthorizationCount: invoices.Count(v => v.Status == VendorInvoiceStatus.Valid && !v.IsPaymentAuthorized),
                TotalPendingAccountsPayableAmount: invoices.Sum(v => v.PendingBalance),
                NeteosCount: neteos.Count,
                TotalNeteadoAmount: neteos.Sum(n => n.AmountNeteado),
                ActiveAdvancesCount: advances.Count(a => a.Status == VendorAdvanceStatus.Requested || a.Status == VendorAdvanceStatus.Authorized),
                TotalPendingAdvancesAmount: advances.Where(a => a.Status != VendorAdvanceStatus.Amortized && a.Status != VendorAdvanceStatus.Cancelled).Sum(a => a.RemainingBalance));

            return Result<AccountsPayableStatsDto>.Success(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular estadísticas de CxP para empresa {CompanyId}", companyId);
            return Result<AccountsPayableStatsDto>.Failure($"Error al calcular estadísticas: {ex.Message}");
        }
    }

    private static VendorAdvancePaymentDto MapToAdvanceDto(VendorAdvancePayment a) =>
        new(
            Id: a.Id,
            CompanyId: a.CompanyId,
            Folio: a.Folio,
            VendorId: a.VendorId,
            VendorName: a.VendorName,
            VendorRfc: a.VendorRfc,
            BankName: a.BankName,
            AccountOrClabe: a.AccountOrClabe,
            RequestedAmount: a.RequestedAmount,
            AmortizedAmount: a.AmortizedAmount,
            RemainingBalance: a.RemainingBalance,
            Status: a.Status,
            Reason: a.Reason,
            RequestedByUser: a.RequestedByUser,
            AuthorizedByUser: a.AuthorizedByUser,
            AuthorizedAtUtc: a.AuthorizedAtUtc,
            DisbursementReference: a.DisbursementReference,
            DispersedAtUtc: a.DispersedAtUtc,
            CreatedAtUtc: a.CreatedAtUtc);
}
