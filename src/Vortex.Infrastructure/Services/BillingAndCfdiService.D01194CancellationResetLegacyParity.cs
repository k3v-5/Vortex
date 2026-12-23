using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class BillingAndCfdiService
{
    public async Task<Result<IReadOnlyList<CfdiPendingCancellationResetItemLegacyDto>>> QueryCfdisInCancellationProcessLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CfdiPendingCancellationResetItemLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var items = await _dbContext.CfdiCancellationRequests
            .AsNoTracking()
            .Include(r => r.BillingDocument)
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.EstatusCancelacion == "EnProceso")
            .OrderByDescending(r => r.FechaSolicitud)
            .ThenByDescending(r => r.Id)
            .Select(r => new CfdiPendingCancellationResetItemLegacyDto(
                r.Id,
                r.CfdiBillingDocumentId,
                r.BillingDocument != null ? r.BillingDocument.Serie : string.Empty,
                r.BillingDocument != null ? r.BillingDocument.Folio : string.Empty,
                r.UuidOriginal,
                r.BillingDocument != null ? r.BillingDocument.RazonSocialReceptor : string.Empty,
                r.BillingDocument != null ? r.BillingDocument.Total : 0m,
                r.MotivoCancelacion,
                r.EstatusCancelacion,
                r.FechaSolicitud))
            .ToListAsync(ct);

        return Result<IReadOnlyList<CfdiPendingCancellationResetItemLegacyDto>>.Success(items);
    }

    public async Task<Result<ResetCfdiCancellationResultLegacyDto>> ResetCfdiCancellationProcessLegacyAsync(
        int companyId,
        long billingDocumentId,
        string? performedBy = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || billingDocumentId <= 0)
            return Result<ResetCfdiCancellationResultLegacyDto>.Failure("CompanyId y BillingDocumentId son obligatorios.", "VALIDATION_ERROR");

        var doc = await _dbContext.CfdiBillingDocuments
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.Id == billingDocumentId, ct);

        if (doc == null)
            return Result<ResetCfdiCancellationResultLegacyDto>.Failure(
                "Hubo un error al reiniciar el proceso de cancelación",
                "NOT_FOUND");

        var activeRequests = await _dbContext.CfdiCancellationRequests
            .Where(r => !r.IsDeleted && r.CompanyId == companyId && r.CfdiBillingDocumentId == billingDocumentId && r.EstatusCancelacion == "EnProceso")
            .ToListAsync(ct);

        if (activeRequests.Count == 0)
            return Result<ResetCfdiCancellationResultLegacyDto>.Failure(
                "Hubo un error al reiniciar el proceso de cancelación",
                "NO_PENDING_CANCELLATION");

        var actor = string.IsNullOrWhiteSpace(performedBy) ? "SYSTEM" : performedBy.Trim();
        var nowUtc = DateTime.UtcNow;

        foreach (var req in activeRequests)
        {
            req.EstatusCancelacion = "Reiniciado";
            req.FechaRespuestaSat = nowUtc;
            req.AutorizadoPor = actor;
            req.UpdatedAtUtc = nowUtc;
            req.UpdatedBy = actor;
        }

        doc.EstadoTimbrado = "TimbradoSAT";
        doc.MensajePac = $"Proceso de cancelación reiniciado por {actor}";
        doc.UpdatedAtUtc = nowUtc;
        doc.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<ResetCfdiCancellationResultLegacyDto>.Success(
            new ResetCfdiCancellationResultLegacyDto(
                billingDocumentId,
                activeRequests.Count,
                doc.EstadoTimbrado,
                $"El proceso de cancelación de la factura [{billingDocumentId}] se reinició correctamente"));
    }
}
