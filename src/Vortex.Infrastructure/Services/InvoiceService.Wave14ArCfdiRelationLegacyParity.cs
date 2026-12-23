using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<string>> RelateArInvoiceCfdiWave14Async(
        int companyId, RelateInvoiceCfdiWave14Request request, string user = "system", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.FiscalUuid))
            return Result<string>.Failure("Es necesario seleccionar un documento.", "CFDI_DOCUMENT_REQUIRED");

        var invoice = await _context.AccountsReceivableInvoices
            .FirstOrDefaultAsync(x => x.Id == request.InvoiceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<string>.Failure("Factura de cliente no encontrada.", "AR_INVOICE_NOT_FOUND");

        invoice.FiscalUuid = request.FiscalUuid.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(request.RelationNotes))
            invoice.Notes = request.RelationNotes.Trim();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"CFDI {invoice.FiscalUuid} relacionado a factura {invoice.InvoiceFolio}.");
    }
}
