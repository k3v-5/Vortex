using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Domain.Common;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableService
{
    public async Task<Result<IReadOnlyList<CustomerVendorNeteoSummaryDto>>> GetNeteosAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var neteos = await _dbContext.CustomerVendorNeteos
                .AsNoTracking()
                .Where(n => n.CompanyId == companyId)
                .OrderByDescending(n => n.AppliedAtUtc)
                .ToListAsync(cancellationToken);

            var dtos = neteos.Select(MapToNeteoSummaryDto).ToList();
            return Result<IReadOnlyList<CustomerVendorNeteoSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar neteos para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<CustomerVendorNeteoSummaryDto>>.Failure($"Error al consultar neteos: {ex.Message}");
        }
    }

    public async Task<Result<ApplyNeteoResult>> ApplyNeteoAsync(
        ApplyNeteoCommand command,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IVendorAccountsPayablePolicy>(command.CompanyId);

            var customerInvoice = await _dbContext.FreightInvoices
                .FirstOrDefaultAsync(f => f.Id == command.CustomerFreightInvoiceId, cancellationToken);

            if (customerInvoice == null)
            {
                return Result<ApplyNeteoResult>.Failure($"No se encontró la factura flete cliente con ID {command.CustomerFreightInvoiceId}.");
            }

            var vendorInvoice = await _dbContext.VendorFiscalInvoices
                .FirstOrDefaultAsync(v => v.Id == command.VendorInvoiceId, cancellationToken);

            if (vendorInvoice == null)
            {
                return Result<ApplyNeteoResult>.Failure($"No se encontró la factura de proveedor con ID {command.VendorInvoiceId}.");
            }

            var validation = policy.ValidateNeteoApplication(
                customerInvoice,
                vendorInvoice,
                command.AmountToNeteo,
                command.AgreementReference);

            if (!validation.IsAllowed)
            {
                return Result<ApplyNeteoResult>.Failure(validation.RejectionReason ?? "No se permite la compensación solicitada.");
            }

            var priorCreditApps = await _dbContext.CreditNoteApplications
                .Where(a => a.FreightInvoiceId == customerInvoice.Id)
                .SumAsync(a => (decimal?)a.AppliedAmount, cancellationToken) ?? 0m;
            var priorNeteos = await _dbContext.CustomerVendorNeteos
                .Where(n => n.CustomerFreightInvoiceId == customerInvoice.Id && n.Status == NeteoStatus.Applied)
                .SumAsync(n => (decimal?)n.AmountNeteado, cancellationToken) ?? 0m;
            decimal custPrev = Math.Max(0m, customerInvoice.TotalAmount - priorCreditApps - priorNeteos);
            decimal custRem = Math.Max(0m, custPrev - command.AmountToNeteo);

            decimal vendPrev = vendorInvoice.PendingBalance;
            decimal vendRem = Math.Max(0m, vendPrev - command.AmountToNeteo);
            vendorInvoice.PendingBalance = vendRem;

            if (vendRem == 0m)
            {
                vendorInvoice.Status = VendorInvoiceStatus.Neteada;
            }

            string folioNeteo = $"NETEO-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString().Substring(0, 5).ToUpperInvariant()}";
            string auditToken = SecurityHelper.ComputeSha256Hash($"{command.CompanyId}|{folioNeteo}|{customerInvoice.Folio}|{vendorInvoice.Folio}|{command.AmountToNeteo}");

            var neteo = new CustomerVendorNeteo
            {
                CompanyId = command.CompanyId,
                Folio = folioNeteo,
                CustomerId = customerInvoice.CustomerId,
                CustomerName = customerInvoice.CustomerName,
                VendorId = vendorInvoice.VendorId,
                VendorName = vendorInvoice.VendorName,
                CustomerFreightInvoiceId = customerInvoice.Id,
                CustomerInvoiceFolio = customerInvoice.Folio,
                VendorInvoiceId = vendorInvoice.Id,
                VendorInvoiceFolio = vendorInvoice.Folio,
                AmountNeteado = command.AmountToNeteo,
                CustomerInvoicePreviousBalance = custPrev,
                CustomerInvoiceRemainingBalance = custRem,
                VendorInvoicePreviousBalance = vendPrev,
                VendorInvoiceRemainingBalance = vendRem,
                Status = NeteoStatus.Applied,
                AgreementReference = command.AgreementReference,
                AppliedByUser = command.AppliedByUser,
                AppliedAtUtc = DateTime.UtcNow,
                AuditTokenSha256 = auditToken,
                Notes = command.Notes
            };

            _dbContext.CustomerVendorNeteos.Add(neteo);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var result = new ApplyNeteoResult(
                NeteoId: neteo.Id,
                Folio: folioNeteo,
                AmountNeteado: command.AmountToNeteo,
                CustomerRemainingBalance: custRem,
                VendorRemainingBalance: vendRem,
                AuditTokenSha256: auditToken,
                AppliedAtUtc: neteo.AppliedAtUtc);

            return Result<ApplyNeteoResult>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar neteo para empresa {CompanyId}", command.CompanyId);
            return Result<ApplyNeteoResult>.Failure($"Error al aplicar neteo: {ex.Message}");
        }
    }

    private static CustomerVendorNeteoSummaryDto MapToNeteoSummaryDto(CustomerVendorNeteo n) =>
        new(
            Id: n.Id,
            CompanyId: n.CompanyId,
            Folio: n.Folio,
            CustomerId: n.CustomerId,
            CustomerName: n.CustomerName,
            VendorId: n.VendorId,
            VendorName: n.VendorName,
            CustomerFreightInvoiceId: n.CustomerFreightInvoiceId,
            CustomerInvoiceFolio: n.CustomerInvoiceFolio,
            VendorInvoiceId: n.VendorInvoiceId,
            VendorInvoiceFolio: n.VendorInvoiceFolio,
            AmountNeteado: n.AmountNeteado,
            CustomerInvoicePreviousBalance: n.CustomerInvoicePreviousBalance,
            CustomerInvoiceRemainingBalance: n.CustomerInvoiceRemainingBalance,
            VendorInvoicePreviousBalance: n.VendorInvoicePreviousBalance,
            VendorInvoiceRemainingBalance: n.VendorInvoiceRemainingBalance,
            Status: n.Status,
            AgreementReference: n.AgreementReference,
            AppliedByUser: n.AppliedByUser,
            AppliedAtUtc: n.AppliedAtUtc,
            AuditTokenSha256: n.AuditTokenSha256);
}
