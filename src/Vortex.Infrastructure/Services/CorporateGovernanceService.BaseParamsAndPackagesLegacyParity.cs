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

public partial class CorporateGovernanceService
{
    private const string BaseParamsLegacyNote =
        "abcparametrosbase.aspx (WebForms vacío) consolidado sobre Governance.OperatingBaseParameters.";

    private const string SystemPackageLegacyNote =
        "abcpaquetesistema.aspx (WebForms vacío) delegado a Operations.TripDocumentPackages.";

    public async Task<Result<IReadOnlyList<OperatingBaseParameterLegacyDto>>> ListBaseParametersLegacyAsync(
        int companyId,
        int? baseId = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<OperatingBaseParameterLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.OperatingBaseParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (baseId is > 0)
            query = query.Where(p => p.BaseId == baseId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.ParameterKey.ToUpper().Contains(term) ||
                p.ParameterName.ToUpper().Contains(term) ||
                p.Description.ToUpper().Contains(term));
        }

        var items = await query
            .OrderBy(p => p.BaseId)
            .ThenBy(p => p.ParameterKey)
            .ToListAsync(ct);

        return Result<IReadOnlyList<OperatingBaseParameterLegacyDto>>.Success(
            items.Select(MapBaseParameterLegacy).ToList());
    }

    public async Task<Result<OperatingBaseParameterLegacyDto>> GetBaseParameterLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OperatingBaseParameterLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatingBaseParameters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (entity == null)
            return Result<OperatingBaseParameterLegacyDto>.Failure("No se encontró el parámetro de base operativa.");

        return Result<OperatingBaseParameterLegacyDto>.Success(MapBaseParameterLegacy(entity));
    }

    public async Task<Result<OperatingBaseParameterLegacyDto>> SaveBaseParameterLegacyAsync(
        SaveOperatingBaseParameterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<OperatingBaseParameterLegacyDto>.Failure("Empresa requerida.");

        if (request.BaseId <= 0 || string.IsNullOrWhiteSpace(request.ParameterKey))
            return Result<OperatingBaseParameterLegacyDto>.Failure("La base operativa y clave de parámetro son requeridas.");

        var key = request.ParameterKey.Trim().ToUpperInvariant();
        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var duplicate = await _dbContext.OperatingBaseParameters
            .IgnoreQueryFilters()
            .AnyAsync(
                p => p.CompanyId == request.CompanyId &&
                     p.BaseId == request.BaseId &&
                     !p.IsDeleted &&
                     (!request.Id.HasValue || p.Id != request.Id.Value) &&
                     p.ParameterKey.ToUpper() == key,
                ct);

        if (duplicate)
            return Result<OperatingBaseParameterLegacyDto>.Failure(
                "Ya existe un parámetro con la misma clave para la base operativa.");

        OperatingBaseParameter entity;
        if (request.Id is > 0)
        {
            var existing = await _dbContext.OperatingBaseParameters
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.Id.Value && !p.IsDeleted, ct);

            if (existing == null)
                return Result<OperatingBaseParameterLegacyDto>.Failure("No se encontró el parámetro de base operativa para actualizar.");

            existing.BaseId = request.BaseId;
            existing.ParameterKey = key;
            existing.ParameterName = string.IsNullOrWhiteSpace(request.ParameterName) ? key : request.ParameterName.Trim();
            existing.ParameterValue = request.ParameterValue?.Trim() ?? string.Empty;
            existing.DataType = string.IsNullOrWhiteSpace(request.DataType) ? "STRING" : request.DataType.Trim().ToUpperInvariant();
            existing.Description = request.Description?.Trim() ?? string.Empty;
            existing.UpdatedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            entity = existing;
        }
        else
        {
            entity = new OperatingBaseParameter
            {
                CompanyId = request.CompanyId,
                BaseId = request.BaseId,
                ParameterKey = key,
                ParameterName = string.IsNullOrWhiteSpace(request.ParameterName) ? key : request.ParameterName.Trim(),
                ParameterValue = request.ParameterValue?.Trim() ?? string.Empty,
                DataType = string.IsNullOrWhiteSpace(request.DataType) ? "STRING" : request.DataType.Trim().ToUpperInvariant(),
                Description = request.Description?.Trim() ?? string.Empty,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.OperatingBaseParameters.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<OperatingBaseParameterLegacyDto>.Success(MapBaseParameterLegacy(entity));
    }

    public async Task<Result<string>> DeleteBaseParameterLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.OperatingBaseParameters
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se encontró el parámetro de base operativa a eliminar.");

        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Parámetro de base operativa eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<SystemPackageLegacyDto>>> ListSystemPackagesLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<SystemPackageLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.TripDocumentPackages
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<DocumentPackageStatus>(status.Trim(), true, out var parsedStatus))
        {
            query = query.Where(p => p.Status == parsedStatus);
        }

        var items = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(ct);

        return Result<IReadOnlyList<SystemPackageLegacyDto>>.Success(
            items.Select(MapSystemPackageLegacy).ToList());
    }

    public async Task<Result<SystemPackageLegacyDto>> SaveSystemPackageLegacyAsync(
        SaveSystemPackageLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<SystemPackageLegacyDto>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.TripFolio) || string.IsNullOrWhiteSpace(request.Origin) || string.IsNullOrWhiteSpace(request.Destination))
            return Result<SystemPackageLegacyDto>.Failure("El folio de viaje, origen y destino son requeridos.");

        var user = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        TripDocumentPackage entity;

        if (request.Id is > 0)
        {
            var existing = await _dbContext.TripDocumentPackages
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.Id.Value && !p.IsDeleted, ct);

            if (existing == null)
                return Result<SystemPackageLegacyDto>.Failure("No se encontró el paquete documental para actualizar.");

            existing.TripFolio = request.TripFolio.Trim();
            existing.AssignmentOrderFolio = request.AssignmentOrderFolio?.Trim() ?? request.TripFolio.Trim();
            existing.ClientId = request.ClientId;
            existing.ClientName = request.ClientName?.Trim() ?? string.Empty;
            existing.Origin = request.Origin.Trim();
            existing.Destination = request.Destination.Trim();
            existing.DriverName = request.DriverName?.Trim() ?? string.Empty;
            existing.TractorNumber = request.TractorNumber?.Trim() ?? string.Empty;
            existing.Notes = request.Notes?.Trim();
            existing.UpdatedBy = user;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.TripDocumentPackages
                .IgnoreQueryFilters()
                .CountAsync(p => p.CompanyId == request.CompanyId, ct);

            entity = new TripDocumentPackage
            {
                CompanyId = request.CompanyId,
                Folio = $"PAQ-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D4}",
                TripFolio = request.TripFolio.Trim(),
                AssignmentOrderFolio = request.AssignmentOrderFolio?.Trim() ?? request.TripFolio.Trim(),
                ClientId = request.ClientId,
                ClientName = request.ClientName?.Trim() ?? string.Empty,
                Origin = request.Origin.Trim(),
                Destination = request.Destination.Trim(),
                DriverName = request.DriverName?.Trim() ?? string.Empty,
                TractorNumber = request.TractorNumber?.Trim() ?? string.Empty,
                Status = DocumentPackageStatus.PENDIENTE,
                DeliveryDateUtc = DateTime.UtcNow,
                TotalRequiredDocuments = 2,
                Notes = request.Notes?.Trim(),
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _dbContext.TripDocumentPackages.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<SystemPackageLegacyDto>.Success(MapSystemPackageLegacy(entity));
    }

    public async Task<Result<string>> DeleteSystemPackageLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _dbContext.TripDocumentPackages
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == id && !p.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("No se encontró el paquete documental a eliminar.");

        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Paquete documental eliminado correctamente.");
    }

    private static OperatingBaseParameterLegacyDto MapBaseParameterLegacy(OperatingBaseParameter p) => new(
        p.Id,
        p.CompanyId,
        p.BaseId,
        p.ParameterKey,
        p.ParameterName,
        p.ParameterValue,
        p.DataType,
        p.Description,
        BaseParamsLegacyNote);

    private static SystemPackageLegacyDto MapSystemPackageLegacy(TripDocumentPackage p) => new(
        p.Id,
        p.CompanyId,
        p.Folio,
        p.TripFolio,
        p.AssignmentOrderFolio,
        p.ClientId,
        p.ClientName,
        p.Origin,
        p.Destination,
        p.DriverName,
        p.TractorNumber,
        p.Status.ToString(),
        p.TotalRequiredDocuments,
        p.UploadedDocumentsCount,
        p.ValidatedDocumentsCount,
        p.Notes,
        SystemPackageLegacyNote);
}
