using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<IReadOnlyList<VendorInvoiceValidationRowWave04Dto>>> GetVendorInvoiceValidationGridWave04Async(
        int companyId, string? status = null, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.VendorPayableInvoices.AsNoTracking()
            .Where(i => i.CompanyId == companyId && !i.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(i => i.Status.ToUpper() == status.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(i =>
                i.VendorName.ToLower().Contains(term) ||
                i.VendorRfc.ToLower().Contains(term) ||
                i.InvoiceFolio.ToLower().Contains(term) ||
                (i.UuidFiscal != null && i.UuidFiscal.ToLower().Contains(term)));
        }

        var rows = await query.OrderByDescending(i => i.Id).Take(300)
            .Select(i => new VendorInvoiceValidationRowWave04Dto(
                i.Id, i.VendorRfc, i.VendorName, i.InvoiceSeries, i.InvoiceFolio,
                i.UuidFiscal, i.IssueDate, i.TotalAmount, i.Status, i.ApprovalNotes, i.AuthorizedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VendorInvoiceValidationRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<VendorInvoiceValidationResultWave04Dto>> DecideVendorInvoiceValidationWave04Async(
        int companyId, DecideVendorInvoiceValidationWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Comments))
            return Result<VendorInvoiceValidationResultWave04Dto>.Failure("Favor de registrar comentarios antes de realizar una acción.");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId && i.CompanyId == companyId && !i.IsDeleted, ct);
        if (invoice is null)
            return Result<VendorInvoiceValidationResultWave04Dto>.Failure("Factura de proveedor no encontrada.");

        var decision = (request.Decision ?? string.Empty).Trim().ToUpperInvariant();
        if (decision is not ("AUTHORIZE" or "REJECT"))
            return Result<VendorInvoiceValidationResultWave04Dto>.Failure("Acción de validación inválida.");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        invoice.Status = decision == "AUTHORIZE" ? "AUTORIZADA" : "RECHAZADA";
        invoice.ApprovalNotes = request.Comments.Trim();
        invoice.AuthorizedBy = actor;
        if (decision == "AUTHORIZE")
            invoice.ApprovalDate = now;
        invoice.UpdatedAtUtc = now;
        invoice.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<VendorInvoiceValidationResultWave04Dto>.Success(new VendorInvoiceValidationResultWave04Dto(
            invoice.Id, invoice.Status, $"Factura {(decision == "AUTHORIZE" ? "autorizada" : "rechazada")} correctamente."));
    }
}
