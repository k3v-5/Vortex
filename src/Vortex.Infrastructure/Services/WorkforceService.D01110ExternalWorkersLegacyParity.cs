using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<IReadOnlyList<ExternalWorkerLegacyDto>>> ListExternalWorkersLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalWorkerLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _dbContext.ExternalWorkers
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.FullName.ToUpper().Contains(term) ||
                x.ExternalCompanyName.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ExternalWorkerLegacyDto>>.Success(items.Select(MapExternalWorkerDto).ToList());
    }

    public async Task<Result<ExternalWorkerLegacyDto>> GetExternalWorkerLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ExternalWorkerLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.ExternalWorkers
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        return entity is null
            ? Result<ExternalWorkerLegacyDto>.Failure("Trabajador externo no encontrado.", "NOT_FOUND")
            : Result<ExternalWorkerLegacyDto>.Success(MapExternalWorkerDto(entity));
    }

    public async Task<Result<ExternalWorkerLegacyDto>> SaveExternalWorkerLegacyAsync(
        int companyId,
        SaveExternalWorkerLegacyRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<ExternalWorkerLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var fullName = (request.Nombre ?? string.Empty).Trim();
        var externalCompany = (request.Empresa ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
            return Result<ExternalWorkerLegacyDto>.Failure("El nombre del trabajador externo es requerido y máximo 100 caracteres.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(externalCompany) || externalCompany.Length > 100)
            return Result<ExternalWorkerLegacyDto>.Failure("La empresa externa es requerida y máximo 100 caracteres.", "VALIDATION_ERROR");

        if (request.Clave is not null && request.Clave.Length > 25)
            return Result<ExternalWorkerLegacyDto>.Failure("La clave no puede superar 25 caracteres.", "VALIDATION_ERROR");

        var nameUpper = fullName.ToUpperInvariant();
        var companyUpper = externalCompany.ToUpperInvariant();

        var duplicate = await _dbContext.ExternalWorkers
            .IgnoreQueryFilters()
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO"
                && x.Id != request.Id
                && x.FullName.ToUpper() == nameUpper
                && x.ExternalCompanyName.ToUpper() == companyUpper, cancellationToken);

        if (duplicate)
            return Result<ExternalWorkerLegacyDto>.Failure("Ya existe un trabajador externo activo con ese nombre y empresa.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        ExternalWorkerRecord? entity;
        if (request.Id > 0)
        {
            entity = await _dbContext.ExternalWorkers
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == request.Id && !x.IsDeleted, cancellationToken);

            if (entity is null)
                return Result<ExternalWorkerLegacyDto>.Failure("Trabajador externo no encontrado.", "NOT_FOUND");

            entity.FullName = fullName;
            entity.ExternalCompanyName = externalCompany;
            entity.CanReceiveMaterial = request.RecibirMaterial;
            entity.HasWorkshopPortalAccess = request.AccesoTaller;
            if (!string.IsNullOrWhiteSpace(request.Clave))
            {
                entity.AccessKeyHash = HashExternalWorkerKey(companyId, request.Clave.Trim());
                entity.HasAccessKey = true;
            }
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            var hasKey = !string.IsNullOrWhiteSpace(request.Clave);
            entity = new ExternalWorkerRecord
            {
                CompanyId = companyId,
                FullName = fullName,
                ExternalCompanyName = externalCompany,
                AccessKeyHash = hasKey ? HashExternalWorkerKey(companyId, request.Clave!.Trim()) : null,
                HasAccessKey = hasKey,
                CanReceiveMaterial = request.RecibirMaterial,
                HasWorkshopPortalAccess = request.AccesoTaller,
                Status = "ACTIVO",
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.ExternalWorkers.Add(entity);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<ExternalWorkerLegacyDto>.Success(MapExternalWorkerDto(entity));
    }

    public async Task<Result<string>> DeleteExternalWorkerLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.ExternalWorkers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Id == id && !x.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Trabajador externo no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El registro ha sido Eliminado.");
    }

    private static string HashExternalWorkerKey(int companyId, string rawKey)
    {
        var salt = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        var digest = SecurityHelper.ComputeSha256Hash($"{companyId}:{salt}:{rawKey}");
        return $"{salt}:{digest}";
    }

    private static ExternalWorkerLegacyDto MapExternalWorkerDto(ExternalWorkerRecord entity) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.FullName,
            entity.ExternalCompanyName,
            entity.HasAccessKey,
            entity.CanReceiveMaterial,
            entity.HasWorkshopPortalAccess,
            entity.Status,
            entity.CreatedAtUtc);
}
