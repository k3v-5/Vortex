using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class VendorAccountsPayableMatchingService
{
    public async Task<Result<string>> RelateVendorInvoiceCfdiWave14Async(
        int companyId, RelateInvoiceCfdiWave14Request request, string user = "system", CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.FiscalUuid))
            return Result<string>.Failure("Es necesario seleccionar un documento.", "CFDI_DOCUMENT_REQUIRED");

        var invoice = await _dbContext.VendorPayableInvoices
            .FirstOrDefaultAsync(x => x.Id == request.InvoiceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (invoice == null)
            return Result<string>.Failure("Comprobante fiscal de proveedor no encontrado.", "VENDOR_INVOICE_NOT_FOUND");

        invoice.UuidFiscal = request.FiscalUuid.Trim().ToUpperInvariant();
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"CFDI {invoice.UuidFiscal} relacionado a factura {invoice.InvoiceFolio}.");
    }
}
