using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableService
{
    public async Task<Result<CustomerVendorNeteoLegacyResultDto>> GetNeteoLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var neteo = await _dbContext.CustomerVendorNeteos
            .AsNoTracking()
            .FirstOrDefaultAsync(n => n.CompanyId == companyId && n.Id == id && !n.IsDeleted, ct);
        if (neteo == null)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure($"Neteo #{id} no encontrado.");

        return Result<CustomerVendorNeteoLegacyResultDto>.Success(MapNeteoLegacyDto(neteo, string.Empty));
    }

    public async Task<Result<CustomerVendorNeteoLegacyResultDto>> SaveNeteoLegacyAsync(
        SaveCustomerVendorNeteoLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.CustomerFreightInvoiceId <= 0 || request.VendorInvoiceId <= 0)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        if (request.AmountToNeteo <= 0)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El monto a aplicar del neteo debe ser mayor a cero.");

        var customerInvoice = await _dbContext.FreightInvoices
            .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.Id == request.CustomerFreightInvoiceId && !f.IsDeleted, ct);
        var vendorInvoice = await _dbContext.VendorFiscalInvoices
            .FirstOrDefaultAsync(v => v.CompanyId == request.CompanyId && v.Id == request.VendorInvoiceId && !v.IsDeleted, ct);
        if (customerInvoice == null || vendorInvoice == null)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        CustomerVendorNeteo? existing = null;
        if (request.Id > 0)
        {
            existing = await _dbContext.CustomerVendorNeteos
                .FirstOrDefaultAsync(n => n.CompanyId == request.CompanyId && n.Id == request.Id && !n.IsDeleted, ct);
            if (existing == null || existing.Status == NeteoStatus.Cancelled)
                return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            vendorInvoice.PendingBalance += existing.AmountNeteado;
        }

        var priorCredits = await _dbContext.CreditNoteApplications
            .Where(a => a.FreightInvoiceId == customerInvoice.Id)
            .SumAsync(a => (decimal?)a.AppliedAmount, ct) ?? 0m;
        var priorNeteos = await _dbContext.CustomerVendorNeteos
            .Where(n => n.CustomerFreightInvoiceId == customerInvoice.Id && n.Status == NeteoStatus.Applied && !n.IsDeleted && n.Id != request.Id)
            .SumAsync(n => (decimal?)n.AmountNeteado, ct) ?? 0m;

        var custPrev = Math.Max(0m, customerInvoice.TotalAmount - priorCredits - priorNeteos);
        if (request.AmountToNeteo > custPrev)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El monto a aplicar excede el saldo de la factura del cliente.");

        var vendPrev = vendorInvoice.PendingBalance;
        if (request.AmountToNeteo > vendPrev)
            return Result<CustomerVendorNeteoLegacyResultDto>.Failure("El monto a aplicar excede el saldo de la factura CxP del proveedor.");

        var custRem = Math.Max(0m, custPrev - request.AmountToNeteo);
        var vendRem = Math.Max(0m, vendPrev - request.AmountToNeteo);

        vendorInvoice.PendingBalance = vendRem;
        vendorInvoice.Status = vendRem == 0m ? VendorInvoiceStatus.Neteada : VendorInvoiceStatus.Valid;
        vendorInvoice.UpdatedAtUtc = DateTime.UtcNow;
        vendorInvoice.UpdatedBy = actor;

        var sourceTable = string.IsNullOrWhiteSpace(request.CustomerInvoiceSourceTable) ? "e_ComprobanteFiscal" : request.CustomerInvoiceSourceTable.Trim();
        var refText = string.IsNullOrWhiteSpace(request.AgreementReference) ? sourceTable : request.AgreementReference.Trim();

        if (existing == null)
        {
            var count = await _dbContext.CustomerVendorNeteos.CountAsync(n => n.CompanyId == request.CompanyId, ct);
            var folio = $"NETEO-{request.ApplicationDateUtc:yyyyMM}-{(count + 1):D5}";
            existing = new CustomerVendorNeteo
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                CustomerId = customerInvoice.CustomerId,
                CustomerName = customerInvoice.CustomerName,
                VendorId = vendorInvoice.VendorId,
                VendorName = vendorInvoice.VendorName,
                CustomerFreightInvoiceId = customerInvoice.Id,
                CustomerInvoiceFolio = customerInvoice.Folio,
                VendorInvoiceId = vendorInvoice.Id,
                VendorInvoiceFolio = vendorInvoice.Folio,
                AmountNeteado = request.AmountToNeteo,
                CustomerInvoicePreviousBalance = custPrev,
                CustomerInvoiceRemainingBalance = custRem,
                VendorInvoicePreviousBalance = vendPrev,
                VendorInvoiceRemainingBalance = vendRem,
                Status = NeteoStatus.Applied,
                AgreementReference = refText,
                AppliedByUser = actor,
                AppliedAtUtc = request.ApplicationDateUtc,
                AuditTokenSha256 = SecurityHelper.ComputeSha256Hash($"{request.CompanyId}|{folio}|{customerInvoice.Id}|{vendorInvoice.Id}|{request.AmountToNeteo}"),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _dbContext.CustomerVendorNeteos.Add(existing);
        }
        else
        {
            existing.AmountNeteado = request.AmountToNeteo;
            existing.CustomerInvoicePreviousBalance = custPrev;
            existing.CustomerInvoiceRemainingBalance = custRem;
            existing.VendorInvoicePreviousBalance = vendPrev;
            existing.VendorInvoiceRemainingBalance = vendRem;
            existing.AppliedAtUtc = request.ApplicationDateUtc;
            existing.AgreementReference = refText;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<CustomerVendorNeteoLegacyResultDto>.Success(
            MapNeteoLegacyDto(existing, $"El registro <b>{existing.Id}</b> fue actualizado!."));
    }

    public async Task<Result<string>> DeleteNeteoLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var neteo = await _dbContext.CustomerVendorNeteos
            .FirstOrDefaultAsync(n => n.CompanyId == companyId && n.Id == id && !n.IsDeleted, ct);
        if (neteo == null || neteo.Status == NeteoStatus.Cancelled)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var vendorInvoice = await _dbContext.VendorFiscalInvoices
            .FirstOrDefaultAsync(v => v.CompanyId == companyId && v.Id == neteo.VendorInvoiceId && !v.IsDeleted, ct);
        if (vendorInvoice != null)
        {
            vendorInvoice.PendingBalance += neteo.AmountNeteado;
            if (vendorInvoice.Status == VendorInvoiceStatus.Neteada && vendorInvoice.PendingBalance > 0m)
                vendorInvoice.Status = VendorInvoiceStatus.Valid;
            vendorInvoice.UpdatedAtUtc = DateTime.UtcNow;
            vendorInvoice.UpdatedBy = actor;
        }

        neteo.Status = NeteoStatus.Cancelled;
        neteo.IsDeleted = true;
        neteo.DeletedAtUtc = DateTime.UtcNow;
        neteo.DeletedBy = actor;
        neteo.UpdatedAtUtc = DateTime.UtcNow;
        neteo.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro {neteo.Id} fue Eliminado!.");
    }

    private static CustomerVendorNeteoLegacyResultDto MapNeteoLegacyDto(CustomerVendorNeteo n, string message) =>
        new(
            n.Id,
            n.CompanyId,
            n.Folio,
            n.CustomerFreightInvoiceId,
            n.CustomerInvoiceFolio,
            n.CustomerInvoiceRemainingBalance,
            n.VendorInvoiceId,
            n.VendorInvoiceFolio,
            n.VendorInvoiceRemainingBalance,
            n.AmountNeteado,
            n.AppliedAtUtc,
            n.Status.ToString(),
            message);
}
