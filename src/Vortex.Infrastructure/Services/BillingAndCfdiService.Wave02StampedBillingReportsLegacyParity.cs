using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<StampedBillingDocumentsReportWave02Dto>> QueryStampedBillingDocumentsWave02Async(
        long companyId,
        string? documentKind = "FACTURA",
        string? serie = null,
        string? folio = null,
        string? customerSearch = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        bool? onlyActive = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<StampedBillingDocumentsReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var kind = string.IsNullOrWhiteSpace(documentKind) ? "FACTURA" : documentKind.Trim().ToUpperInvariant();
        var query = _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId);

        query = kind == "RECIBO"
            ? query.Where(d => d.TipoComprobante == "P" || d.TipoComprobante == "N" || d.TipoComprobante == "E")
            : query.Where(d => d.TipoComprobante == "I");

        if (!string.IsNullOrWhiteSpace(serie))
        {
            var term = serie.Trim();
            query = query.Where(d => d.Serie.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(d => d.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim();
            query = query.Where(d => d.RazonSocialReceptor.Contains(term) || d.RfcReceptor.Contains(term));
        }

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(d => d.FechaEmision >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(d => d.FechaEmision <= e);
        }

        if (onlyActive == true)
            query = query.Where(d => d.EstadoTimbrado != "CANCELADO");

        var items = await query
            .OrderByDescending(d => d.FechaEmision)
            .ThenByDescending(d => d.Id)
            .Select(d => new StampedBillingDocumentItemWave02Dto(
                d.Id,
                d.Serie,
                d.Folio,
                d.TipoComprobante,
                d.UuidSat,
                d.RfcReceptor,
                d.RazonSocialReceptor,
                d.FechaEmision,
                d.FechaTimbrado,
                d.Subtotal,
                d.Total,
                d.EstadoTimbrado))
            .ToListAsync(ct);

        return Result<StampedBillingDocumentsReportWave02Dto>.Success(
            new StampedBillingDocumentsReportWave02Dto(companyId, kind, items.Count, items.Sum(i => i.Total), items));
    }

    public async Task<Result<CancelStampedInvoiceWave02Response>> CancelStampedInvoiceWave02Async(
        long companyId,
        CancelStampedInvoiceWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.DocumentId <= 0)
            return Result<CancelStampedInvoiceWave02Response>.Failure("Parámetros de cancelación inválidos.", "VALIDATION_ERROR");

        var doc = await _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == request.DocumentId, ct);

        if (doc is null)
            return Result<CancelStampedInvoiceWave02Response>.Failure("Comprobante no encontrado.", "NOT_FOUND");

        if (string.Equals(doc.EstadoTimbrado, "CANCELADO", StringComparison.OrdinalIgnoreCase))
            return Result<CancelStampedInvoiceWave02Response>.Failure("El comprobante ya se encuentra cancelado.", "CONFLICT");

        var now = DateTime.UtcNow;
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{companyId}|{doc.Id}|{doc.UuidSat}|{now:O}")));

        doc.EstadoTimbrado = "CANCELADO";
        doc.UpdatedBy = user;
        doc.UpdatedAtUtc = now;

        _dbContext.CfdiCancellationRequests.Add(new CfdiCancellationRequest
        {
            CompanyId = companyId,
            CfdiBillingDocumentId = doc.Id,
            UuidOriginal = doc.UuidSat ?? string.Empty,
            MotivoCancelacion = string.IsNullOrWhiteSpace(request.CancellationReason) ? "02" : request.CancellationReason.Trim(),
            JustificacionCancelacion = request.Justification ?? "Cancelación desde reporte de timbrado",
            FechaSolicitud = now,
            FechaRespuestaSat = now,
            EstatusCancelacion = "CANCELADO",
            SolicitadoPor = user,
            AutorizadoPor = user,
            HashSeguridad = hash,
            CreatedBy = user,
            CreatedAtUtc = now
        });

        await _dbContext.SaveChangesAsync(ct);

        return Result<CancelStampedInvoiceWave02Response>.Success(
            new CancelStampedInvoiceWave02Response(doc.Id, doc.Folio, doc.EstadoTimbrado, "Factura cancelada correctamente."));
    }

    public async Task<Result<ExportStampedDocumentsPackageWave02Response>> ExportStampedDocumentsPackageWave02Async(
        long companyId,
        ExportStampedDocumentsPackageWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.DocumentIds is null || request.DocumentIds.Count == 0)
            return Result<ExportStampedDocumentsPackageWave02Response>.Failure("No fue seleccionado ningun archivo!.", "VALIDATION_ERROR");

        var docs = await _dbContext.CfdiBillingDocuments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && request.DocumentIds.Contains(d.Id))
            .ToListAsync(ct);

        if (docs.Count == 0)
            return Result<ExportStampedDocumentsPackageWave02Response>.Failure("No fue seleccionado ningun archivo!.", "VALIDATION_ERROR");

        var folios = docs.Select(d => $"{d.Serie}{d.Folio}").ToList();
        var mode = string.IsNullOrWhiteSpace(request.DeliveryMode) ? "ZIP" : request.DeliveryMode.Trim().ToUpperInvariant();
        var token = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{companyId}|{mode}|{string.Join(",", folios)}"))).Substring(0, 24);
        var pdfCount = docs.Count;
        var xmlCount = mode == "PDF" ? 0 : docs.Count;

        return Result<ExportStampedDocumentsPackageWave02Response>.Success(
            new ExportStampedDocumentsPackageWave02Response(mode, docs.Count, pdfCount, xmlCount, token, folios));
    }
}
