using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.BeneficiaryMaster.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class BeneficiaryMasterService
{
    public async Task<Result<IReadOnlyList<ContactClassificationCatalogDto>>> GetContactClassificationsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.ContactClassificationCatalogs
            .AsNoTracking()
            .Where(c => (companyId == 0 || c.CompanyId == companyId) && !c.IsDeleted)
            .OrderBy(c => c.Description)
            .Select(c => new ContactClassificationCatalogDto(c.Id, c.CompanyId, c.Description, c.IsActive, string.Empty))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ContactClassificationCatalogDto>>.Success(list);
    }

    public async Task<Result<ContactClassificationCatalogDto>> GetContactClassificationByIdAsync(
        int id,
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var item = await _dbContext.ContactClassificationCatalogs
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && (companyId == 0 || c.CompanyId == companyId) && !c.IsDeleted, cancellationToken);

        if (item == null)
            return Result<ContactClassificationCatalogDto>.Failure("Clasificación no encontrada.");

        return Result<ContactClassificationCatalogDto>.Success(
            new ContactClassificationCatalogDto(item.Id, item.CompanyId, item.Description, item.IsActive, string.Empty));
    }

    public async Task<Result<ContactClassificationCatalogDto>> SaveContactClassificationAsync(
        int companyId,
        SaveContactClassificationRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
            return Result<ContactClassificationCatalogDto>.Failure(
                "No se pudo guardar la Clasificacion, por favor contacte a soporte");

        var description = request.Description.Trim().ToUpperInvariant();
        var performer = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        ContactClassificationCatalog entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ContactClassificationCatalogs
                .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

            if (existing == null)
                return Result<ContactClassificationCatalogDto>.Failure(
                    "No se pudo guardar la Clasificacion, por favor contacte a soporte");

            existing.Description = description;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new ContactClassificationCatalog
            {
                CompanyId = companyId,
                Description = description,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.ContactClassificationCatalogs.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<ContactClassificationCatalogDto>.Success(
            new ContactClassificationCatalogDto(
                entity.Id,
                entity.CompanyId,
                entity.Description,
                entity.IsActive,
                "Clasificacion Guardada Correctamente"));
    }

    public async Task<Result<string>> DeleteContactClassificationAsync(
        int id,
        int companyId,
        string user,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.ContactClassificationCatalogs
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (existing == null)
            return Result<string>.Failure("No se pudo eliminar la Clasificacion, por favor contacte a soporte");

        existing.IsDeleted = true;
        existing.IsActive = false;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Clasificacion Eliminada Correctamente");
    }
}
