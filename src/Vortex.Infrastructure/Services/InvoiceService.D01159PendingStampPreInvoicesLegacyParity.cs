using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<List<PendingStampPreInvoiceLegacyDto>>> ListPendingStampPreInvoicesLegacyAsync(
        int companyId,
        int? customerId = null,
        string? clientChannel = null,
        string? originCity = null,
        string? destinationCity = null,
        string? serie = null,
        string? folio = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingStampPreInvoiceLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PendingStampPreInvoiceRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (customerId is > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(clientChannel) && !string.Equals(clientChannel, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var channelNorm = clientChannel.Trim().ToUpperInvariant();
            query = query.Where(x => x.ClientChannel == channelNorm);
        }

        if (!string.IsNullOrWhiteSpace(originCity))
            query = query.Where(x => x.OriginCity.Contains(originCity.Trim()));

        if (!string.IsNullOrWhiteSpace(destinationCity))
            query = query.Where(x => x.DestinationCity.Contains(destinationCity.Trim()));

        if (!string.IsNullOrWhiteSpace(serie))
            query = query.Where(x => x.Serie.Contains(serie.Trim()));

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(x => x.Folio.Contains(folio.Trim()));

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == statusNorm);
        }

        var rows = await query
            .OrderByDescending(x => x.IssueDateUtc)
            .ThenBy(x => x.Folio)
            .ToListAsync(ct);

        return Result<List<PendingStampPreInvoiceLegacyDto>>.Success(rows.Select(MapPendingStampDto).ToList());
    }

    public async Task<Result<PendingStampPreInvoiceLegacyDto>> UpsertPendingStampPreInvoiceLegacyAsync(
        UpsertPendingStampPreInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertPendingStampPreInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingStampPreInvoiceLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        PendingStampPreInvoiceRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.PendingStampPreInvoiceRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<PendingStampPreInvoiceLegacyDto>.Failure($"Prefactura #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new PendingStampPreInvoiceRecord
            {
                CompanyId = request.CompanyId,
                Status = "PENDIENTE",
                CreatedBy = "SYSTEM"
            };
            _context.PendingStampPreInvoiceRecords.Add(entity);
        }

        var channelNorm = request.ClientChannel.Trim().ToUpperInvariant();
        var adjustment = channelNorm == "NISSAN" ? decimal.Round(request.FuelAdjustmentAmount, 4) : 0m;

        entity.CustomerId = request.CustomerId;
        entity.ClientChannel = channelNorm;
        entity.Serie = request.Serie.Trim().ToUpperInvariant();
        entity.Folio = request.Folio.Trim();
        entity.CustomerName = request.CustomerName.Trim();
        entity.CustomerRfc = request.CustomerRfc.Trim().ToUpperInvariant();
        entity.OriginCity = request.OriginCity.Trim();
        entity.DestinationCity = request.DestinationCity.Trim();
        entity.OriginDistributor = request.OriginDistributor.Trim();
        entity.DestinationDistributor = request.DestinationDistributor.Trim();
        entity.IssueDateUtc = request.IssueDateUtc;
        entity.BaseAmount = decimal.Round(request.BaseAmount, 4);
        entity.FuelAdjustmentAmount = adjustment;
        entity.TotalAmount = decimal.Round(entity.BaseAmount + entity.FuelAdjustmentAmount, 4);
        entity.HasAddenda = request.HasAddenda;
        entity.HasCartaPorteComplement = request.HasCartaPorteComplement || channelNorm == "NISSAN";
        entity.AddendaType = string.IsNullOrWhiteSpace(request.AddendaType) ? null : request.AddendaType.Trim().ToUpperInvariant();
        entity.UpdatedBy = "SYSTEM";

        await _context.SaveChangesAsync(ct);
        return Result<PendingStampPreInvoiceLegacyDto>.Success(MapPendingStampDto(entity));
    }

    public async Task<Result<PendingStampPreInvoiceLegacyDto>> AttachSupportToPendingStampPreInvoiceLegacyAsync(
        AttachSupportToPendingStampPreInvoiceLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AttachSupportToPendingStampPreInvoiceLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PendingStampPreInvoiceLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _context.PendingStampPreInvoiceRecords
            .FirstOrDefaultAsync(x => x.Id == request.PreInvoiceId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<PendingStampPreInvoiceLegacyDto>.Failure($"Prefactura #{request.PreInvoiceId} no encontrada.", "NOT_FOUND");

        var ext = request.FileExtension.Trim().TrimStart('.').ToLowerInvariant();
        entity.SupportDocumentFolio = $"{request.SupportFileName.Trim()} ({ext})";
        if (entity.Status == "PENDIENTE")
            entity.Status = "SOPORTE_CARGADO";
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<PendingStampPreInvoiceLegacyDto>.Success(MapPendingStampDto(entity));
    }

    private static PendingStampPreInvoiceLegacyDto MapPendingStampDto(PendingStampPreInvoiceRecord r) => new(
        r.Id,
        r.CompanyId,
        r.CustomerId,
        r.ClientChannel,
        r.Serie,
        r.Folio,
        r.CustomerName,
        r.CustomerRfc,
        r.OriginCity,
        r.DestinationCity,
        r.OriginDistributor,
        r.DestinationDistributor,
        r.IssueDateUtc,
        r.BaseAmount,
        r.FuelAdjustmentAmount,
        r.TotalAmount,
        r.HasAddenda,
        r.HasCartaPorteComplement,
        r.AddendaType,
        r.SupportDocumentFolio,
        r.Status);
}
