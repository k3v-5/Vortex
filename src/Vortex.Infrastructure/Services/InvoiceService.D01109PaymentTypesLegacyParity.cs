using System;
using System.Collections.Generic;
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
    public async Task<Result<IReadOnlyList<LegacyPaymentTypeDto>>> ListPaymentTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LegacyPaymentTypeDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.LegacyPaymentTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Clave.ToUpper().Contains(term) ||
                x.Nombre.ToUpper().Contains(term) ||
                x.NombreCorto.ToUpper().Contains(term) ||
                x.CodigoSat.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Nombre)
            .Select(x => MapLegacyPaymentTypeDto(x, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<LegacyPaymentTypeDto>>.Success(items);
    }

    public async Task<Result<LegacyPaymentTypeDto>> GetPaymentTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyPaymentTypeDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<LegacyPaymentTypeDto>.Failure("Tipo de pago no encontrado.", "NOT_FOUND");

        var entity = await _context.LegacyPaymentTypeCatalogRecords
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        return entity is null
            ? Result<LegacyPaymentTypeDto>.Failure("Tipo de pago no encontrado.", "NOT_FOUND")
            : Result<LegacyPaymentTypeDto>.Success(MapLegacyPaymentTypeDto(entity, ""));
    }

    public async Task<Result<LegacyPaymentTypeDto>> SavePaymentTypeLegacyAsync(
        int companyId,
        SaveLegacyPaymentTypeRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<LegacyPaymentTypeDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var clave = (request.Clave ?? string.Empty).Trim().ToUpperInvariant();
        var nombre = (request.Nombre ?? string.Empty).Trim();
        var nombreCorto = (request.NombreCorto ?? string.Empty).Trim().ToUpperInvariant();
        var codigoSat = (request.CodigoSat ?? string.Empty).Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (string.IsNullOrWhiteSpace(clave) || clave.Length > 30)
            return Result<LegacyPaymentTypeDto>.Failure("La clave del tipo de pago es requerida y máximo 30 caracteres.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
            return Result<LegacyPaymentTypeDto>.Failure("El nombre del tipo de pago es requerido y máximo 50 caracteres.", "VALIDATION_ERROR");

        if (nombreCorto.Length > 10 || codigoSat.Length > 20)
            return Result<LegacyPaymentTypeDto>.Failure("Nombre corto (<=10) o código SAT (<=20) exceden longitud permitida.", "VALIDATION_ERROR");

        var nombreUpper = nombre.ToUpperInvariant();
        var duplicate = await _context.LegacyPaymentTypeCatalogRecords
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.Id != request.Id &&
                (x.Clave.ToUpper() == clave || x.Nombre.ToUpper() == nombreUpper), ct);

        if (duplicate)
            return Result<LegacyPaymentTypeDto>.Failure("Ya existe un tipo de pago activo con esa clave o nombre.", "CONFLICT");

        var now = DateTime.UtcNow;
        LegacyPaymentTypeCatalogRecord? entity;
        string msg;

        if (request.Id > 0)
        {
            entity = await _context.LegacyPaymentTypeCatalogRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity is null)
                return Result<LegacyPaymentTypeDto>.Failure("Tipo de pago no encontrado.", "NOT_FOUND");

            entity.Clave = clave;
            entity.Nombre = nombre;
            entity.NombreCorto = nombreCorto;
            entity.CodigoSat = codigoSat;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Tipo de pago actualizado correctamente.";
        }
        else
        {
            entity = new LegacyPaymentTypeCatalogRecord
            {
                CompanyId = companyId,
                Clave = clave,
                Nombre = nombre,
                NombreCorto = nombreCorto,
                CodigoSat = codigoSat,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.LegacyPaymentTypeCatalogRecords.Add(entity);
            msg = "Tipo de pago registrado correctamente.";
        }

        await _context.SaveChangesAsync(ct);
        return Result<LegacyPaymentTypeDto>.Success(MapLegacyPaymentTypeDto(entity, msg));
    }

    public async Task<Result<string>> DeletePaymentTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _context.LegacyPaymentTypeCatalogRecords
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de pago no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tipo de pago eliminado correctamente.");
    }

    private static LegacyPaymentTypeDto MapLegacyPaymentTypeDto(LegacyPaymentTypeCatalogRecord e, string message) =>
        new(e.Id, e.CompanyId, e.Clave, e.Nombre, e.NombreCorto, e.CodigoSat, e.Status, message);
}
