using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<string>> SplitCxpOrReadCfdiXmlWave20Async(
        SplitCxpOrReadCfdiXmlWave20Request request,
        CancellationToken cancellationToken = default)
    {
        var invoice = await _context.AccountsReceivableInvoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CompanyId == request.CompanyId && i.Id == request.InvoiceId && !i.IsDeleted, cancellationToken);
        if (invoice is null)
        {
            return Result<string>.Failure($"Documento fiscal/CXP {request.InvoiceId} no encontrado.");
        }

        var kind = request.ActionKind.Trim().ToUpperInvariant();
        _context.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "CxpSplitOrXmlReader",
            ReferenceId = invoice.Id.ToString(),
            Folio = invoice.InvoiceFolio,
            OperationCategory = kind,
            OperationSubType = string.IsNullOrWhiteSpace(request.PaymentMethodCode) ? "PPD" : request.PaymentMethodCode.Trim(),
            OperationName = $"{invoice.InvoiceFolio}.xml",
            FormatTag = ".xml",
            ReferencePath = $"/billing/wave20/{invoice.Id}",
            Amount = request.SplitAmount,
            Status = "PROCESADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Operacion {kind} registrada para {invoice.InvoiceFolio} (${request.SplitAmount:0.00}).");
    }
}
