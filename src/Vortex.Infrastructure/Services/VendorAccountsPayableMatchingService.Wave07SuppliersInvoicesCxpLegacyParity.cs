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

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<IReadOnlyList<MaintenanceSupplierRowWave07Dto>>> GetMaintenanceSuppliersBrowserWave07Async(
        int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.DisbursementPaymentBeneficiaries.AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(b =>
                b.BusinessName.ToLower().Contains(term) ||
                b.Rfc.ToLower().Contains(term) ||
                b.BeneficiaryCode.ToLower().Contains(term));
        }

        var rows = await query.OrderBy(b => b.BusinessName).Take(300)
            .Select(b => new MaintenanceSupplierRowWave07Dto(
                b.Id, b.BeneficiaryCode, b.Rfc, b.BusinessName, b.BankClabe))
            .ToListAsync(ct);
        return Result<IReadOnlyList<MaintenanceSupplierRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> SaveOrDeleteVendorExternalInvoiceWave07Async(
        int companyId, UpsertVendorExternalInvoiceWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var now = DateTime.UtcNow;

        if (request.Delete && request.InvoiceId.HasValue)
        {
            var existing = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId.Value && i.CompanyId == companyId && !i.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Factura de proveedor no encontrada.");
            existing.IsDeleted = true;
            existing.DeletedAtUtc = now;
            existing.DeletedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Factura de proveedor eliminada."));
        }

        if (request.InvoiceId.HasValue && request.InvoiceId.Value > 0)
        {
            var existing = await _dbContext.VendorPayableInvoices
                .FirstOrDefaultAsync(i => i.Id == request.InvoiceId.Value && i.CompanyId == companyId && !i.IsDeleted, ct);
            if (existing is null)
                return Result<LegacyPickActionResultWave07Dto>.Failure("Factura de proveedor no encontrada.");
            existing.Subtotal = request.Subtotal;
            existing.TaxIva = request.TaxIva;
            existing.TotalAmount = request.TotalAmount;
            existing.CurrentBalance = request.TotalAmount - existing.PaidAmount;
            existing.IsWithoutXml = request.IsWithoutXml;
            existing.UpdatedAtUtc = now;
            existing.UpdatedBy = actor;
            await _dbContext.SaveChangesAsync(ct);
            return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, existing.Id, "Factura actualizada correctamente."));
        }

        var inv = new VendorPayableInvoice
        {
            CompanyId = companyId,
            BeneficiaryId = request.BeneficiaryId,
            VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
            VendorName = request.VendorName.Trim(),
            InvoiceSeries = request.InvoiceSeries.Trim(),
            InvoiceFolio = request.InvoiceFolio.Trim(),
            IssueDate = now,
            DueDate = now.AddDays(30),
            ReceptionDate = now,
            Subtotal = request.Subtotal,
            TaxIva = request.TaxIva,
            TotalAmount = request.TotalAmount,
            CurrentBalance = request.TotalAmount,
            IsWithoutXml = request.IsWithoutXml,
            Status = "PENDIENTE",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.VendorPayableInvoices.Add(inv);
        await _dbContext.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, inv.Id, "Archivo Cargado Correctamente"));
    }

    public async Task<Result<IReadOnlyList<VendorCxpApplicationRowWave07Dto>>> GetVendorAdvancesAndCxpApplicationsWave07Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.VendorPayableInvoices.AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(i => i.Status.ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(i => i.VendorName.ToLower().Contains(term) || i.InvoiceFolio.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(i => i.Id).Take(300)
            .Select(i => new VendorCxpApplicationRowWave07Dto(
                i.Id, i.VendorName, i.InvoiceFolio, i.TotalAmount, i.PaidAmount, i.CurrentBalance, i.Status))
            .ToListAsync(ct);
        return Result<IReadOnlyList<VendorCxpApplicationRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> ReleaseCxpCreditNoteApplicationWave07Async(
        int companyId, int invoiceId, string user = "system", CancellationToken ct = default)
    {
        var inv = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.Id == invoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (inv is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Factura CXP no encontrada.");

        inv.PaidAmount = 0m;
        inv.CurrentBalance = inv.TotalAmount;
        inv.Status = "LIBERADA";
        inv.UpdatedAtUtc = DateTime.UtcNow;
        inv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, inv.Id, "Aplicación CXP liberada correctamente."));
    }
}
