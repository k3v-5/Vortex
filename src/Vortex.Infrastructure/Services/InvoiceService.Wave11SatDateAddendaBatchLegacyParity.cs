using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<string>> UpdateCfdiSatCancelledDateWave11Async(
        long companyId, UpdateCfdiSatCancellationDateWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var doc = await _context.CfdiBillingDocuments
            .FirstOrDefaultAsync(d => d.Id == request.CfdiDocumentId && d.CompanyId == companyId && !d.IsDeleted, ct);
        if (doc == null)
            return Result<string>.Failure("Comprobante CFDI no encontrado.", "CFDI_NOT_FOUND");

        doc.EstadoTimbrado = "CanceladoSAT";
        doc.MensajePac = $"CANCELADO_SAT:{request.SatCancelledDateUtc:yyyy-MM-ddTHH:mm:ssZ}";
        doc.UpdatedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Fecha cancelacion SAT registrada en {doc.Serie}-{doc.Folio}.");
    }

    public async Task<Result<BatchGenerateAddendaWave11Response>> GenerateOrDeleteBatchAddendaWave11Async(
        int companyId, BatchGenerateAddendaWave11Request request, string user = "system", CancellationToken ct = default)
    {
        var ids = request.FreightInvoiceIds.Distinct().ToList();
        var invs = await _context.FreightInvoices
            .Where(i => i.CompanyId == companyId && ids.Contains(i.Id) && !i.IsDeleted)
            .ToListAsync(ct);
        if (invs.Count == 0)
            return Result<BatchGenerateAddendaWave11Response>.Failure("No se encontraron facturas para addenda masiva.", "INVOICES_NOT_FOUND");

        var now = DateTime.UtcNow;
        var existingPayloads = await _context.FreightInvoiceAddendaPayloads
            .Where(p => ids.Contains(p.FreightInvoiceId) && !p.IsDeleted)
            .ToListAsync(ct);

        if (request.DeleteAddenda)
        {
            foreach (var p in existingPayloads)
            {
                p.IsDeleted = true;
                p.Status = "Deleted";
                p.DeletedAtUtc = now;
                p.DeletedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
            }
            await _context.SaveChangesAsync(ct);
            return Result<BatchGenerateAddendaWave11Response>.Success(
                new BatchGenerateAddendaWave11Response(existingPayloads.Count, request.AddendaFormat, "Addenda eliminada."));
        }

        if (request.RegenerateExisting)
        {
            foreach (var p in existingPayloads)
            {
                p.IsDeleted = true;
                p.DeletedAtUtc = now;
                p.DeletedBy = user;
            }
        }

        foreach (var inv in invs)
        {
            var fmt = request.AddendaFormat.Trim().ToUpperInvariant();
            _context.FreightInvoiceAddendaPayloads.Add(new FreightInvoiceAddendaPayload
            {
                FreightInvoiceId = inv.Id,
                PurchaseOrderNumber = request.PurchaseOrderNumber,
                CedisStoreCode = request.CedisStoreCode,
                PayloadXml = $"<Addenda format=\"{fmt}\" folio=\"{inv.Serie}{inv.Folio}\" po=\"{request.PurchaseOrderNumber}\" />",
                GeneratedAtUtc = now,
                Status = "Generated",
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            });
            inv.HasAddenda = true;
        }

        await _dbSaveWorkaroundAsync(ct);
        return Result<BatchGenerateAddendaWave11Response>.Success(
            new BatchGenerateAddendaWave11Response(invs.Count, request.AddendaFormat, "Addenda guardada correctamente."));
    }

    private Task _dbSaveWorkaroundAsync(CancellationToken ct) => _context.SaveChangesAsync(ct);
}
