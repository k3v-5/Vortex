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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<List<ImportedInvoiceClientReassignLegacyDto>>> QueryImportedInvoiceClientsLegacyAsync(
        int companyId,
        string? invoiceSerie = null,
        int? invoiceFolio = null,
        string? search = null,
        bool? onlyPending = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ImportedInvoiceClientReassignLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ImportedInvoiceClientReassignRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(invoiceSerie))
        {
            var s = invoiceSerie.Trim().ToUpperInvariant();
            query = query.Where(x => x.InvoiceSerie == s);
        }

        if (invoiceFolio.HasValue && invoiceFolio.Value > 0)
            query = query.Where(x => x.InvoiceFolio == invoiceFolio.Value);

        if (onlyPending == true)
            query = query.Where(x => !x.IsApplied);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.CfdiUuid.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.PreviousClientRfc.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ReassignedClientRfc.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.ReassignedClientName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var list = await query.OrderByDescending(x => x.InvoiceFolio).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ImportedInvoiceClientReassignLegacyDto>>.Success(list.Select(MapImportedInvoiceDto).ToList());
    }

    public async Task<Result<ImportedInvoiceClientReassignLegacyDto>> RegisterOrReassignImportedInvoiceClientLegacyAsync(
        ReassignImportedInvoiceClientLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new ReassignImportedInvoiceClientLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ImportedInvoiceClientReassignLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        if (request.PreviousClientId > 0 && request.PreviousClientId == request.ReassignedClientId)
            return Result<ImportedInvoiceClientReassignLegacyDto>.Failure(
                "El cliente destino debe ser distinto al cliente actual de la factura importada.",
                "SAME_TARGET_CLIENT");

        var serie = request.InvoiceSerie.Trim().ToUpperInvariant();
        var prevRfc = request.PreviousClientRfc.Trim().ToUpperInvariant();
        var nextRfc = request.ReassignedClientRfc.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        var entity = await _dbContext.ImportedInvoiceClientReassignRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.InvoiceSerie == serie && x.InvoiceFolio == request.InvoiceFolio, ct);

        if (entity == null)
        {
            entity = new ImportedInvoiceClientReassignRecord
            {
                CompanyId = request.CompanyId,
                InvoiceSerie = serie,
                InvoiceFolio = request.InvoiceFolio,
                CfdiUuid = request.CfdiUuid.Trim().ToUpperInvariant(),
                PreviousClientId = request.PreviousClientId,
                PreviousClientRfc = prevRfc,
                PreviousClientName = request.PreviousClientName.Trim(),
                ReassignedClientId = request.ReassignedClientId,
                ReassignedClientRfc = nextRfc,
                ReassignedClientName = request.ReassignedClientName.Trim(),
                ReassignmentReason = request.ReassignmentReason.Trim(),
                IsApplied = true,
                AppliedAtUtc = now,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.ImportedInvoiceClientReassignRecords.Add(entity);
        }
        else
        {
            if (entity.ReassignedClientId == request.ReassignedClientId && entity.ReassignedClientRfc == nextRfc)
                return Result<ImportedInvoiceClientReassignLegacyDto>.Failure(
                    "La factura importada ya se encuentra asignada al cliente indicado.",
                    "SAME_TARGET_CLIENT");

            entity.PreviousClientId = entity.ReassignedClientId > 0 ? entity.ReassignedClientId : request.PreviousClientId;
            entity.PreviousClientRfc = !string.IsNullOrWhiteSpace(entity.ReassignedClientRfc) ? entity.ReassignedClientRfc : prevRfc;
            entity.PreviousClientName = !string.IsNullOrWhiteSpace(entity.ReassignedClientName) ? entity.ReassignedClientName : request.PreviousClientName.Trim();
            entity.ReassignedClientId = request.ReassignedClientId;
            entity.ReassignedClientRfc = nextRfc;
            entity.ReassignedClientName = request.ReassignedClientName.Trim();
            entity.ReassignmentReason = request.ReassignmentReason.Trim();
            entity.IsApplied = true;
            entity.AppliedAtUtc = now;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ImportedInvoiceClientReassignLegacyDto>.Success(MapImportedInvoiceDto(entity));
    }

    private static ImportedInvoiceClientReassignLegacyDto MapImportedInvoiceDto(ImportedInvoiceClientReassignRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.InvoiceSerie,
            e.InvoiceFolio,
            e.CfdiUuid,
            e.PreviousClientId,
            e.PreviousClientRfc,
            e.PreviousClientName,
            e.ReassignedClientId,
            e.ReassignedClientRfc,
            e.ReassignedClientName,
            e.ReassignmentReason,
            e.IsApplied,
            e.AppliedAtUtc);
}
