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

public partial class VendorPortalService
{
    public async Task<Result<IReadOnlyList<VendorEvidenceTypeLegacyDto>>> ListEvidenceTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VendorEvidenceTypeLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.VendorEvidenceTypes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.Name.ToUpper().Contains(term) ||
                x.Description.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Id)
            .Select(x => MapEvidenceTypeDto(x, ""))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VendorEvidenceTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<VendorEvidenceTypeLegacyDto>> GetEvidenceTypeLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Tipo de evidencia no encontrado.", "NOT_FOUND");

        var entity = await _context.VendorEvidenceTypes
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted && x.IsActive, ct);

        return entity is null
            ? Result<VendorEvidenceTypeLegacyDto>.Failure("Tipo de evidencia no encontrado.", "NOT_FOUND")
            : Result<VendorEvidenceTypeLegacyDto>.Success(MapEvidenceTypeDto(entity, ""));
    }

    public async Task<Result<VendorEvidenceTypeLegacyDto>> SaveEvidenceTypeLegacyAsync(
        int companyId,
        SaveVendorEvidenceTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var nombre = (request.Nombre ?? string.Empty).Trim();
        var descripcion = (request.Descripcion ?? string.Empty).Trim();
        var extensions = string.IsNullOrWhiteSpace(request.AllowedExtensions)
            ? ".pdf,.jpg,.jpeg,.png"
            : request.AllowedExtensions.Trim();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Ingresar el Nombre.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(descripcion) || descripcion.Length > 250)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Ingresar la Descripción.", "VALIDATION_ERROR");

        if (extensions.Length > 100)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Las extensiones permitidas no pueden superar 100 caracteres.", "VALIDATION_ERROR");

        var nombreUpper = nombre.ToUpperInvariant();
        var duplicate = await _context.VendorEvidenceTypes
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.CompanyId == companyId &&
                !x.IsDeleted &&
                x.IsActive &&
                x.Id != request.Id &&
                x.Name.ToUpper() == nombreUpper, ct);

        if (duplicate)
            return Result<VendorEvidenceTypeLegacyDto>.Failure("Ya existe un tipo de evidencia activo con ese nombre.", "CONFLICT");

        var now = DateTime.UtcNow;
        VendorEvidenceType? entity;
        string msg;

        if (request.Id > 0)
        {
            entity = await _context.VendorEvidenceTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (entity is null)
                return Result<VendorEvidenceTypeLegacyDto>.Failure("Tipo de evidencia no encontrado.", "NOT_FOUND");

            entity.Name = nombre;
            entity.Description = descripcion;
            entity.IsMandatoryForPayment = request.IsMandatoryForPayment;
            entity.AllowedExtensions = extensions;
            entity.IsActive = true;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
            msg = "Registro actualizado correctamente";
        }
        else
        {
            entity = new VendorEvidenceType
            {
                CompanyId = companyId,
                Name = nombre,
                Description = descripcion,
                IsMandatoryForPayment = request.IsMandatoryForPayment,
                AllowedExtensions = extensions,
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _context.VendorEvidenceTypes.Add(entity);
            msg = "Registro guardado correctamente";
        }

        await _context.SaveChangesAsync(ct);
        return Result<VendorEvidenceTypeLegacyDto>.Success(MapEvidenceTypeDto(entity, msg));
    }

    public async Task<Result<string>> DeleteEvidenceTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (id <= 0)
            return Result<string>.Failure("Debe seleccionar un registro.", "VALIDATION_ERROR");

        var entity = await _context.VendorEvidenceTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de evidencia no encontrado.", "NOT_FOUND");

        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado exitosamente.");
    }

    private static VendorEvidenceTypeLegacyDto MapEvidenceTypeDto(VendorEvidenceType e, string message) =>
        new(e.Id, e.CompanyId, e.Name, e.Description, e.IsMandatoryForPayment, e.AllowedExtensions, e.IsActive, message);
}
