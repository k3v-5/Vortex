using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<ProductSupplierQuotationLegacyDto>>> GetProductQuotationsLegacyAsync(
        int companyId, int? itemId = null, int? id = null, CancellationToken ct = default)
    {
        var query = _dbContext.ProductSupplierQuotations
            .AsNoTracking()
            .Where(q => q.CompanyId == companyId && !q.IsDeleted);

        if (id.HasValue && id.Value > 0)
            query = query.Where(q => q.Id == id.Value);

        if (itemId.HasValue && itemId.Value > 0)
            query = query.Where(q => q.ItemId == itemId.Value);

        var items = await query.OrderByDescending(q => q.Id).ToListAsync(ct);
        return Result<List<ProductSupplierQuotationLegacyDto>>.Success(
            items.Select(q => MapToProductQuotationDto(q, string.Empty)).ToList());
    }

    public async Task<Result<ProductSupplierQuotationLegacyDto>> SaveProductQuotationLegacyAsync(
        int companyId, SaveProductSupplierQuotationLegacyRequest request, string user, CancellationToken ct = default)
    {
        if (request.IdProveedor <= 0)
            return Result<ProductSupplierQuotationLegacyDto>.Failure("Proveedor es requerido.");
        if (request.IdArticulo <= 0)
            return Result<ProductSupplierQuotationLegacyDto>.Failure("Artículo es requerido.");
        if (request.Precio < 0m)
            return Result<ProductSupplierQuotationLegacyDto>.Failure("Precio inválido.");
        if (!TryParseProductQuotationDate(request.Fecha, out var quoteDate))
        {
            return Result<ProductSupplierQuotationLegacyDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        var expirationDate = quoteDate;
        if (!string.IsNullOrWhiteSpace(request.FechaVigencia) &&
            !TryParseProductQuotationDate(request.FechaVigencia, out expirationDate))
        {
            return Result<ProductSupplierQuotationLegacyDto>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        var actor = !string.IsNullOrWhiteSpace(request.User)
            ? request.User.Trim()
            : (!string.IsNullOrWhiteSpace(user) ? user.Trim() : "SYSTEM");

        ProductSupplierQuotation? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.ProductSupplierQuotations
                .FirstOrDefaultAsync(q => q.CompanyId == companyId && q.Id == request.Id && !q.IsDeleted, ct);
            if (entity == null)
                return Result<ProductSupplierQuotationLegacyDto>.Failure(
                    "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }
        else
        {
            entity = new ProductSupplierQuotation
            {
                CompanyId = companyId,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.ProductSupplierQuotations.Add(entity);
        }

        entity.SupplierId = request.IdProveedor;
        entity.ItemId = request.IdArticulo;
        entity.UnitPrice = request.Precio;
        entity.Currency = string.IsNullOrWhiteSpace(request.Moneda) ? "MXN" : request.Moneda.Trim().ToUpperInvariant();
        entity.Description = request.Descripcion?.Trim() ?? string.Empty;
        entity.QuotationDateUtc = quoteDate;
        entity.ExpirationDateUtc = expirationDate;
        entity.Observations = (request.Observaciones ?? string.Empty).Trim().ToUpperInvariant();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductSupplierQuotationLegacyDto>.Success(
            MapToProductQuotationDto(entity, $"Cotizacion {entity.Id} Guardada"));
    }

    public async Task<Result<string>> DeleteProductQuotationLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        var entity = await _dbContext.ProductSupplierQuotations
            .FirstOrDefaultAsync(q => q.CompanyId == companyId && q.Id == id && !q.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure(
                "El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "BAJA";
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue eliminado!.");
    }

    private static ProductSupplierQuotationLegacyDto MapToProductQuotationDto(
        ProductSupplierQuotation q, string message) =>
        new(
            q.Id, q.CompanyId, q.SupplierId, q.ItemId, q.UnitPrice, q.Currency,
            q.Description,
            q.QuotationDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            q.ExpirationDateUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            q.Observations, q.Status, message);

    private static bool TryParseProductQuotationDate(string? value, out DateTime parsed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            parsed = default;
            return false;
        }

        string[] formats = ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy"];
        return DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed)
               || DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out parsed);
    }
}
