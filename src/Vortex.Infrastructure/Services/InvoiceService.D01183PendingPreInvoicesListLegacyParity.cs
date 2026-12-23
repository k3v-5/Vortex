using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<List<PendingPreInvoiceListItemLegacyDto>>> QueryPendingPreInvoicesListLegacyAsync(
        int companyId,
        int? preInvoiceId = null,
        string? customerName = null,
        string? originCity = null,
        string? destinationCity = null,
        string? serie = null,
        string? folio = null,
        string? dateFilter = null,
        decimal? totalAmount = null,
        string? modifiedBy = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PendingPreInvoiceListItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.PendingStampPreInvoiceRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (preInvoiceId.HasValue && preInvoiceId.Value > 0)
            query = query.Where(x => x.Id == preInvoiceId.Value);
        if (!string.IsNullOrWhiteSpace(customerName))
            query = query.Where(x => x.CustomerName.ToUpper().Contains(customerName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(originCity))
            query = query.Where(x => x.OriginCity.ToUpper().Contains(originCity.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(destinationCity))
            query = query.Where(x => x.DestinationCity.ToUpper().Contains(destinationCity.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(serie))
            query = query.Where(x => x.Serie.ToUpper().Contains(serie.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(x => x.Folio.ToUpper().Contains(folio.Trim().ToUpperInvariant()));
        if (totalAmount.HasValue && totalAmount.Value > 0)
            query = query.Where(x => x.TotalAmount == totalAmount.Value);
        if (!string.IsNullOrWhiteSpace(modifiedBy))
        {
            var mod = modifiedBy.Trim().ToUpperInvariant();
            query = query.Where(x => (x.UpdatedBy ?? x.CreatedBy).ToUpper().Contains(mod));
        }
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status.ToUpper() == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(dateFilter) && dateFilter.Trim() != "__/__/____")
        {
            if (DateTime.TryParseExact(dateFilter.Trim(), new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsedDate))
            {
                var dayStart = parsedDate.Date;
                var dayEnd = dayStart.AddDays(1);
                query = query.Where(x => x.IssueDateUtc >= dayStart && x.IssueDateUtc < dayEnd);
            }
        }

        var rows = await query.OrderByDescending(x => x.IssueDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PendingPreInvoiceListItemLegacyDto>>.Success(rows.Select(r => new PendingPreInvoiceListItemLegacyDto(
            r.Id, r.CompanyId, r.CustomerId, r.CustomerName, r.OriginCity, r.DestinationCity,
            r.Serie, r.Folio, r.IssueDateUtc, r.TotalAmount, r.Status,
            r.UpdatedBy ?? r.CreatedBy,
            string.Equals(r.Status, "PREFACTURADO", StringComparison.OrdinalIgnoreCase))).ToList());
    }

    public async Task<Result<bool>> CancelPendingPreInvoiceLegacyAsync(
        int companyId,
        int preInvoiceId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || preInvoiceId <= 0)
            return Result<bool>.Failure("CompanyId y PreInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _context.PendingStampPreInvoiceRecords
            .FirstOrDefaultAsync(x => x.Id == preInvoiceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<bool>.Failure($"Prefactura #{preInvoiceId} no encontrada.", "NOT_FOUND");

        if (!string.Equals(entity.Status, "PREFACTURADO", StringComparison.OrdinalIgnoreCase))
            return Result<bool>.Failure("Solo prefacturas en estatus PREFACTURADO pueden eliminarse.", "SOLO_PREFACTURADO_CANCELABLE");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
