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

public partial class FleetEquipmentTaxonomyService
{
    public async Task<Result<IReadOnlyList<ManufacturerLegacyOperationDto>>> GetManufacturersLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ManufacturerLegacyOperationDto>>.Failure("Debe especificar una empresa válida.");

        var query = _dbContext.EquipmentManufacturers
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(m => m.Code.ToUpper().Contains(term) || m.Name.ToUpper().Contains(term));
        }

        var list = await query
            .OrderBy(m => m.Name)
            .Select(m => new ManufacturerLegacyOperationDto(
                m.Id,
                m.CompanyId,
                m.Code,
                m.Name,
                m.CountryOfOrigin,
                m.Category,
                m.TaxId,
                m.ContactEmail,
                m.IsActive,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ManufacturerLegacyOperationDto>>.Success(list);
    }

    public async Task<Result<ManufacturerLegacyOperationDto>> SaveManufacturerLegacyAsync(
        SaveManufacturerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ManufacturerLegacyOperationDto>.Failure("Debe especificar una empresa válida.");

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result<ManufacturerLegacyOperationDto>.Failure("El campo Código es requerido.");

        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ManufacturerLegacyOperationDto>.Failure("El campo Nombre es requerido.");

        var code = request.Code.Trim().ToUpperInvariant();
        var name = request.Name.Trim().ToUpperInvariant();
        var country = string.IsNullOrWhiteSpace(request.CountryOfOrigin) ? "MEX" : request.CountryOfOrigin.Trim().ToUpperInvariant();
        var category = string.IsNullOrWhiteSpace(request.Category) ? "OEM_TRUCKS" : request.Category.Trim().ToUpperInvariant();
        var taxId = string.IsNullOrWhiteSpace(request.TaxId) ? string.Empty : request.TaxId.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicateCode = await _dbContext.EquipmentManufacturers
            .AnyAsync(m => m.CompanyId == request.CompanyId && !m.IsDeleted && m.Id != request.Id && m.Code == code, ct);
        if (duplicateCode)
            return Result<ManufacturerLegacyOperationDto>.Failure($"Ya existe un fabricante registrado con el código {code}.");

        EquipmentManufacturer? entity = null;
        string legacyMessage;

        if (request.Id > 0)
        {
            entity = await _dbContext.EquipmentManufacturers
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);
            if (entity == null)
                return Result<ManufacturerLegacyOperationDto>.Failure($"Fabricante #{request.Id} no encontrado.");

            entity.Code = code;
            entity.Name = name;
            entity.CountryOfOrigin = country;
            entity.Category = category;
            entity.TaxId = taxId;
            entity.ContactEmail = request.NotifyEmail?.Trim();
            entity.SupportPhone = request.SupportPhone?.Trim();
            entity.WebsiteUrl = request.WebsiteUrl?.Trim();
            entity.RequiresCertifiedTechnicians = request.RequiresCertifiedTechnicians;
            entity.HasDirectWarrantyChannel = request.HasDirectWarrantyChannel;
            entity.Notes = request.Notes?.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
            legacyMessage = $"El registro {entity.Name} fue actualizado!.";
        }
        else
        {
            entity = new EquipmentManufacturer
            {
                CompanyId = request.CompanyId,
                Code = code,
                Name = name,
                CountryOfOrigin = country,
                Category = category,
                TaxId = taxId,
                ContactEmail = request.NotifyEmail?.Trim(),
                SupportPhone = request.SupportPhone?.Trim(),
                WebsiteUrl = request.WebsiteUrl?.Trim(),
                IsActive = true,
                RequiresCertifiedTechnicians = request.RequiresCertifiedTechnicians,
                HasDirectWarrantyChannel = request.HasDirectWarrantyChannel,
                Notes = request.Notes?.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _dbContext.EquipmentManufacturers.AddAsync(entity, ct);
            legacyMessage = $"El registro {entity.Name} fue Agregado!.";
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<ManufacturerLegacyOperationDto>.Success(new ManufacturerLegacyOperationDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.CountryOfOrigin,
            entity.Category,
            entity.TaxId,
            entity.ContactEmail,
            entity.IsActive,
            legacyMessage));
    }

    public async Task<Result<string>> DeleteManufacturerLegacyAsync(
        int companyId,
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Debe especificar una empresa válida.");

        var entity = await _dbContext.EquipmentManufacturers
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure($"Fabricante #{id} no encontrado.");

        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = entity.DeletedBy;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {entity.Name} fue eliminado!.");
    }
}
