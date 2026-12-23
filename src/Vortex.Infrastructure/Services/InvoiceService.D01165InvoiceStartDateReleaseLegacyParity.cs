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
    public async Task<Result<List<InvoiceStartDateReleaseLegacyDto>>> QueryInvoiceStartDateReleasesLegacyAsync(
        int companyId,
        int? invoiceId = null,
        int? folio = null,
        string? customerName = null,
        string? currency = null,
        string? releaseStatus = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<InvoiceStartDateReleaseLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.InvoiceStartDateReleaseRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (invoiceId is > 0)
            query = query.Where(x => x.InvoiceId == invoiceId.Value);

        if (folio is > 0)
            query = query.Where(x => x.Folio == folio.Value);

        if (!string.IsNullOrWhiteSpace(customerName))
            query = query.Where(x => x.CustomerName.Contains(customerName.Trim()));

        if (!string.IsNullOrWhiteSpace(currency) && currency != "-1")
            query = query.Where(x => x.Currency == currency.Trim().ToUpperInvariant());

        if (releaseStatus == "0")
            query = query.Where(x => !x.IsReleased);
        else if (releaseStatus == "1")
            query = query.Where(x => x.IsReleased);

        var rows = await query.OrderByDescending(x => x.RouteStartDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<InvoiceStartDateReleaseLegacyDto>>.Success(rows.Select(MapReleaseDto).ToList());
    }

    public async Task<Result<InvoiceStartDateReleaseLegacyDto>> UpsertInvoiceStartDateReleaseLegacyAsync(
        UpsertInvoiceStartDateReleaseLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertInvoiceStartDateReleaseLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InvoiceStartDateReleaseLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        InvoiceStartDateReleaseRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.InvoiceStartDateReleaseRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<InvoiceStartDateReleaseLegacyDto>.Failure($"Factura de liberación #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new InvoiceStartDateReleaseRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.InvoiceStartDateReleaseRecords.Add(entity);
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.InvoiceId = request.InvoiceId;
        entity.Serie = request.Serie.Trim().ToUpperInvariant();
        entity.Folio = request.Folio;
        entity.CustomerId = request.CustomerId;
        entity.CustomerName = request.CustomerName.Trim();
        entity.RouteStartDateUtc = request.RouteStartDateUtc;
        entity.CartaPorteId = request.CartaPorteId;
        entity.OrderId = request.OrderId;
        entity.Currency = request.Currency.Trim().ToUpperInvariant();
        entity.TotalAmount = request.TotalAmount;
        entity.IsReleased = request.IsReleased;
        entity.LastActionBy = actor;
        entity.LastActionAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<InvoiceStartDateReleaseLegacyDto>.Success(MapReleaseDto(entity));
    }

    public async Task<Result<InvoiceStartDateReleaseLegacyDto>> ToggleInvoiceStartDateReleaseLegacyAsync(
        ToggleInvoiceReleaseStatusLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.InvoiceId <= 0)
            return Result<InvoiceStartDateReleaseLegacyDto>.Failure("CompanyId e InvoiceId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.InvoiceStartDateReleaseRecords
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.InvoiceId == request.InvoiceId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<InvoiceStartDateReleaseLegacyDto>.Failure($"Factura #{request.InvoiceId} no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.IsReleased = request.Release;
        entity.LastActionBy = actor;
        entity.LastActionAtUtc = DateTime.UtcNow;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<InvoiceStartDateReleaseLegacyDto>.Success(MapReleaseDto(entity));
    }

    private static InvoiceStartDateReleaseLegacyDto MapReleaseDto(InvoiceStartDateReleaseRecord x) => new(
        x.Id, x.CompanyId, x.InvoiceId, x.Serie, x.Folio, x.CustomerId, x.CustomerName,
        x.RouteStartDateUtc, x.CartaPorteId, x.OrderId, x.Currency, x.TotalAmount,
        x.IsReleased, x.LastActionBy, x.LastActionAtUtc);
}
