using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<int>> SaveInvoiceFactoringOrCxpDocumentWave24Async(
        InvoiceFactoringNettingCxpCreditNoteWave24Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.PaymentMethodCode))
            return Result<int>.Failure("Seleccione un Método de Pago del catálogo es Requerido");

        if (request.IsUsaInvoice && !request.AllowsUsaBilling)
            return Result<int>.Failure("La empresa actual no está configurada para emitir facturas americanas");

        if (request.IsPayableCxp)
        {
            if (string.IsNullOrWhiteSpace(request.CfdiUuid))
                return Result<int>.Failure("La CxP requiere de un CFDI .");

            var hasClosedPeriod = await _context.AccountingPeriods
                .AsNoTracking()
                .AnyAsync(p => p.CompanyId == request.CompanyId
                    && request.PostingDateUtc >= p.StartDateUtc
                    && request.PostingDateUtc <= p.EndDateUtc
                    && p.Status != "ABIERTO", cancellationToken);
            if (hasClosedPeriod)
                return Result<int>.Failure("El periodo de la poliza de la CxP no esta abierto, se va a impedir Guardar la CxP");

            var uuidNorm = request.CfdiUuid.Trim().ToUpperInvariant();
            var dupCxp = await _context.CxpInvoiceReferenceRecords
                .AsNoTracking()
                .AnyAsync(d => d.CompanyId == request.CompanyId
                    && d.IsPayableCxp
                    && d.ReferenceCode == uuidNorm
                    && !d.IsDeleted, cancellationToken);
            if (dupCxp)
                return Result<int>.Failure("Existe otra CxP que hace referencia a la misma factura.");
        }

        var rec = new CxpInvoiceReferenceRecord
        {
            CompanyId = request.CompanyId,
            IsPayableCxp = request.IsPayableCxp,
            ReferenceCode = (request.CfdiUuid ?? request.Folio).Trim().ToUpperInvariant(),
            Folio = request.Folio.Trim(),
            DocumentKind = request.DocumentKind.Trim(),
            PaymentMethodCode = request.PaymentMethodCode.Trim(),
            TotalAmount = request.TotalAmount,
            Status = "TIMBRADO_VALIDO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.CxpInvoiceReferenceRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
