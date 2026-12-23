using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class RouteHighwayService
{
    private IValidator<SaveTransferWarehouseBodegaRequest>? _bodegaValidator;

    private IValidator<SaveTransferWarehouseBodegaRequest> GetBodegaValidator() =>
        _bodegaValidator ??= new SaveTransferWarehouseBodegaRequestValidator();

    private string CurrentUserName => string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? "SYSTEM" : _tenantContext.CurrentUser;

    public async Task<IReadOnlyList<TransferWarehouseBodegaDto>> GetBodegasAsync(
        string? filter,
        CancellationToken ct = default)
    {
        var query = _dbContext.GeographicLocalities
            .AsNoTracking()
            .Where(l => l.CompanyId == CurrentCompanyId && l.HubType == GeographicHubType.BODEGA && !l.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(l =>
                l.LocalityCode.ToLower().Contains(term) ||
                l.Name.ToLower().Contains(term) ||
                l.Observations.ToLower().Contains(term));
        }

        var list = await query.OrderBy(l => l.LocalityCode).ToListAsync(ct);
        return list.Select(MapBodegaToDto).ToList();
    }

    public async Task<Result<TransferWarehouseBodegaDto>> GetBodegaByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.GeographicLocalities
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == CurrentCompanyId && !l.IsDeleted, ct);

        if (entity == null)
            return Result<TransferWarehouseBodegaDto>.Failure($"La bodega con ID {id} no existe.");

        return Result<TransferWarehouseBodegaDto>.Success(MapBodegaToDto(entity));
    }

    public async Task<Result<TransferWarehouseBodegaDto>> SaveBodegaAsync(
        SaveTransferWarehouseBodegaRequest request,
        CancellationToken ct = default)
    {
        var validation = await GetBodegaValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<TransferWarehouseBodegaDto>.Failure(validation.Errors[0].ErrorMessage);

        GeographicLocality entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.GeographicLocalities
                .FirstOrDefaultAsync(l => l.Id == request.Id.Value && l.CompanyId == CurrentCompanyId && !l.IsDeleted, ct)
                ?? null!;

            if (entity == null)
                return Result<TransferWarehouseBodegaDto>.Failure("Error al guardar la Bodega");

            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = CurrentUserName;
        }
        else
        {
            var duplicate = await _dbContext.GeographicLocalities
                .AnyAsync(l => l.CompanyId == CurrentCompanyId && l.LocalityCode == request.Clave.Trim() && !l.IsDeleted, ct);

            if (duplicate)
                return Result<TransferWarehouseBodegaDto>.Failure("Error al guardar la Bodega");

            entity = new GeographicLocality
            {
                CompanyId = CurrentCompanyId,
                HubType = GeographicHubType.BODEGA,
                State = "BODEGA",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = CurrentUserName
            };
            _dbContext.GeographicLocalities.Add(entity);
        }

        entity.LocalityCode = request.Clave.Trim();
        entity.Name = request.NombreBodega.Trim();
        entity.CountryId = request.CountryId;
        entity.Observations = request.Observations?.Trim() ?? string.Empty;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TransferWarehouseBodegaDto>.Success(MapBodegaToDto(entity));
    }

    public async Task<Result<string>> DeleteBodegaAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("No a seleccionado un registro para eliminar");

        var entity = await _dbContext.GeographicLocalities
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == CurrentCompanyId && !l.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure("El registro no se pudo eliminar");

        var inUse = await _dbContext.HighwaySegments
            .AnyAsync(s => s.CompanyId == CurrentCompanyId && !s.IsDeleted &&
                (s.OriginLocalityId == id || s.DestinationLocalityId == id), ct);

        if (inUse)
            return Result<string>.Failure("El registro no se pudo eliminar");

        entity.IsDeleted = true;
        entity.IsActive = false;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = CurrentUserName;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = CurrentUserName;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro {entity.Id} fue Cancelado!.");
    }

    private static TransferWarehouseBodegaDto MapBodegaToDto(GeographicLocality l) => new(
        l.Id,
        l.CompanyId,
        l.LocalityCode,
        l.Name,
        l.CountryId ?? 0,
        l.Observations,
        l.IsActive,
        l.CreatedAtUtc
    );
}
