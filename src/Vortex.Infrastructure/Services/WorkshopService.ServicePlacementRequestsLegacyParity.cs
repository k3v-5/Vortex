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

public partial class WorkshopService
{
    public async Task<Result<IReadOnlyList<FleetUnitSubTypeItemDto>>> ListUnitSubTypesForServiceRequestLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.FleetUnitSubTypeCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.ShowInServiceRequest && x.Status == "ACTIVO")
            .OrderBy(x => x.Name)
            .Select(x => new FleetUnitSubTypeItemDto(
                x.Id, x.CompanyId, x.Name, x.VehicleLoadCapacity, x.SubTypeClassId,
                x.SubTypeClassName, x.IsRefrigerated, x.ShowInServiceRequest, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FleetUnitSubTypeItemDto>>.Success(items);
    }

    public async Task<Result<FleetUnitSubTypeItemDto>> SaveUnitSubTypeForServiceRequestLegacyAsync(
        int companyId,
        SaveFleetUnitSubTypeRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.Name))
            return Result<FleetUnitSubTypeItemDto>.Failure("CompanyId y nombre de subtipo son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        FleetUnitSubTypeCatalogItem? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.FleetUnitSubTypeCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<FleetUnitSubTypeItemDto>.Failure("Subtipo de unidad no encontrado.");

            entity.Name = request.Name.Trim();
            entity.VehicleLoadCapacity = request.VehicleLoadCapacity;
            entity.SubTypeClassId = request.SubTypeClassId;
            entity.SubTypeClassName = request.SubTypeClassName?.Trim() ?? string.Empty;
            entity.IsRefrigerated = request.IsRefrigerated;
            entity.ShowInServiceRequest = request.ShowInServiceRequest;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
        }
        else
        {
            entity = new FleetUnitSubTypeCatalogItem
            {
                CompanyId = companyId,
                Name = request.Name.Trim(),
                VehicleLoadCapacity = request.VehicleLoadCapacity,
                SubTypeClassId = request.SubTypeClassId,
                SubTypeClassName = request.SubTypeClassName?.Trim() ?? string.Empty,
                IsRefrigerated = request.IsRefrigerated,
                ShowInServiceRequest = request.ShowInServiceRequest,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _dbContext.FleetUnitSubTypeCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<FleetUnitSubTypeItemDto>.Success(new FleetUnitSubTypeItemDto(
            entity.Id, entity.CompanyId, entity.Name, entity.VehicleLoadCapacity, entity.SubTypeClassId,
            entity.SubTypeClassName, entity.IsRefrigerated, entity.ShowInServiceRequest, entity.Status));
    }

    public async Task<Result<IReadOnlyList<TrailerBoxLineItemDto>>> ListTrailerBoxLinesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.TrailerBoxLineCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO")
            .OrderBy(x => x.Name)
            .Select(x => new TrailerBoxLineItemDto(x.Id, x.CompanyId, x.Code, x.Name, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TrailerBoxLineItemDto>>.Success(items);
    }

    public async Task<Result<TrailerBoxLineItemDto>> SaveTrailerBoxLineLegacyAsync(
        int companyId,
        SaveTrailerBoxLineRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.Name))
            return Result<TrailerBoxLineItemDto>.Failure("CompanyId, clave y nombre de línea son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var code = request.Code.Trim().ToUpperInvariant();
        TrailerBoxLineCatalogItem? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.TrailerBoxLineCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<TrailerBoxLineItemDto>.Failure("Línea de caja no encontrada.");

            entity.Code = code;
            entity.Name = request.Name.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
        }
        else
        {
            entity = new TrailerBoxLineCatalogItem
            {
                CompanyId = companyId,
                Code = code,
                Name = request.Name.Trim(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _dbContext.TrailerBoxLineCatalogItems.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<TrailerBoxLineItemDto>.Success(new TrailerBoxLineItemDto(entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.Status));
    }

    public async Task<Result<IReadOnlyList<AvailableTrailerPickDto>>> FindAvailableTrailersForServiceLegacyAsync(
        int companyId,
        string? filter = null,
        string? containerLine = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.Units
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && !u.IsDeleted && u.Status != "BAJA");

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(u =>
                u.EconomicNumber.ToLower().Contains(term) ||
                u.UnitType.ToLower().Contains(term) ||
                u.Brand.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(u => u.EconomicNumber)
            .Take(100)
            .Select(u => new AvailableTrailerPickDto(
                u.Id, u.EconomicNumber, u.UnitType, u.Brand, null, null, u.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AvailableTrailerPickDto>>.Success(items);
    }

    public async Task<Result<ServicePlacementRequestDto>> SaveServicePlacementRequestLegacyAsync(
        int companyId,
        SaveServicePlacementRequestLegacy request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.PlacementLocationId <= 0 ||
            string.IsNullOrWhiteSpace(request.EquipmentRequired) ||
            string.IsNullOrWhiteSpace(request.RequestedBy))
        {
            return Result<ServicePlacementRequestDto>.Failure("Equipo requerido, solicitante y lugar de colocación son obligatorios.");
        }

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var placementDate = request.PlacementDateUtc == default ? DateTime.UtcNow : request.PlacementDateUtc;
        ServicePlacementRequest? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.ServicePlacementRequests
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<ServicePlacementRequestDto>.Failure("Solicitud de servicio no encontrada.");

            if (entity.Status != "REGISTRADO")
                return Result<ServicePlacementRequestDto>.Failure($"No se puede editar una solicitud en estatus {entity.Status}.");

            ApplyRequestFields(entity, request, placementDate);
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
        }
        else
        {
            entity = new ServicePlacementRequest
            {
                CompanyId = companyId,
                Folio = $"SRV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                Status = "REGISTRADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            ApplyRequestFields(entity, request, placementDate);
            _dbContext.ServicePlacementRequests.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ServicePlacementRequestDto>.Success(MapServicePlacementDto(entity));
    }

    public async Task<Result<ServicePlacementRequestDto>> GetServicePlacementRequestByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.ServicePlacementRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        return entity is null
            ? Result<ServicePlacementRequestDto>.Failure("Solicitud de servicio no encontrada.")
            : Result<ServicePlacementRequestDto>.Success(MapServicePlacementDto(entity));
    }

    public async Task<Result<IReadOnlyList<ServicePlacementRequestDto>>> PickServicePlacementRequestsLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        var query = _dbContext.ServicePlacementRequests
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(x =>
                x.Folio.ToLower().Contains(term) ||
                x.EquipmentRequired.ToLower().Contains(term) ||
                x.RequestedBy.ToLower().Contains(term) ||
                x.TrailerEconomicNumber.ToLower().Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.Id).Take(200).ToListAsync(ct);
        return Result<IReadOnlyList<ServicePlacementRequestDto>>.Success(rows.Select(MapServicePlacementDto).ToList());
    }

    public async Task<Result<ServicePlacementRequestDto>> PlaceServiceRequestLegacyAsync(
        int companyId,
        int id,
        PlaceServiceRequestPayload payload,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.ServicePlacementRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<ServicePlacementRequestDto>.Failure("Solicitud de servicio no encontrada.");

        if (entity.Status != "REGISTRADO")
            return Result<ServicePlacementRequestDto>.Failure($"La solicitud se encuentra en estatus {entity.Status} y no puede colocarse.");

        var trailerId = payload.TrailerId ?? entity.TrailerId;
        var trailerEcon = payload.TrailerEconomicNumber ?? entity.TrailerEconomicNumber;
        if ((trailerId ?? 0) <= 0 && string.IsNullOrWhiteSpace(trailerEcon))
            return Result<ServicePlacementRequestDto>.Failure("Debe especificar un remolque válido para colocar la solicitud de servicio.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.TrailerId = trailerId;
        entity.TrailerEconomicNumber = trailerEcon?.Trim() ?? string.Empty;
        entity.TrailerOriginId = payload.TrailerOriginId ?? entity.TrailerOriginId;
        entity.TransferProviderId = payload.TransferProviderId ?? entity.TransferProviderId;
        if (!string.IsNullOrWhiteSpace(payload.Observations))
            entity.Observations = payload.Observations.Trim();
        entity.Status = "COLOCADO";
        entity.PlacedAtUtc = DateTime.UtcNow;
        entity.PlacedBy = normalizedUser;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<ServicePlacementRequestDto>.Success(MapServicePlacementDto(entity));
    }

    public async Task<Result<string>> DeleteServicePlacementRequestLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.ServicePlacementRequests
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure("Solicitud de servicio no encontrada.");

        if (entity.Status == "COLOCADO")
            return Result<string>.Failure("No se puede eliminar una solicitud de servicio que ya fue colocada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.Status = "CANCELADO";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = normalizedUser;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = normalizedUser;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Solicitud de servicio eliminada correctamente.");
    }

    public async Task<Result<IReadOnlyList<ServicePlacementRequestDto>>> ReplicateServicePlacementRequestLegacyAsync(
        int companyId,
        int id,
        ReplicateServicePlacementRequestPayload payload,
        string user,
        CancellationToken ct = default)
    {
        if (payload.ReplicaCount <= 0)
            return Result<IReadOnlyList<ServicePlacementRequestDto>>.Failure("La cantidad de réplicas debe ser mayor a cero.");

        var configuredLimit = await _policyProvider.GetRuleValueAsync<int>(companyId, "LIMITE_REPLICAS_SOLICITUD_SERVICIO", 10, ct);
        var maxLimit = configuredLimit > 0 ? configuredLimit : 10;
        if (payload.ReplicaCount > maxLimit)
            return Result<IReadOnlyList<ServicePlacementRequestDto>>.Failure($"La cantidad solicitada ({payload.ReplicaCount}) excede el límite configurado para réplicas ({maxLimit}).");

        var source = await _dbContext.ServicePlacementRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (source is null)
            return Result<IReadOnlyList<ServicePlacementRequestDto>>.Failure("Solicitud de servicio origen no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var clones = new List<ServicePlacementRequest>();

        for (var i = 1; i <= payload.ReplicaCount; i++)
        {
            var clone = new ServicePlacementRequest
            {
                CompanyId = companyId,
                Folio = $"SRV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                PlacementDateUtc = payload.TargetPlacementDateUtc ?? source.PlacementDateUtc,
                EquipmentRequired = source.EquipmentRequired,
                RequestedBy = source.RequestedBy,
                ContainerLine = source.ContainerLine,
                Observations = source.Observations,
                PlacementLocationId = source.PlacementLocationId,
                PlacementLocationName = source.PlacementLocationName,
                ClientId = source.ClientId,
                DestinationId = source.DestinationId,
                ShippingOrderId = source.ShippingOrderId,
                ReplicatedFromRequestId = source.Id,
                Status = "REGISTRADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            clones.Add(clone);
            _dbContext.ServicePlacementRequests.Add(clone);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<IReadOnlyList<ServicePlacementRequestDto>>.Success(clones.Select(MapServicePlacementDto).ToList());
    }

    private static void ApplyRequestFields(
        ServicePlacementRequest entity,
        SaveServicePlacementRequestLegacy request,
        DateTime placementDate)
    {
        entity.PlacementDateUtc = placementDate;
        entity.EquipmentRequired = request.EquipmentRequired.Trim();
        entity.RequestedBy = request.RequestedBy.Trim();
        entity.ContainerLine = request.ContainerLine?.Trim() ?? string.Empty;
        entity.Observations = request.Observations?.Trim() ?? string.Empty;
        entity.PlacementLocationId = request.PlacementLocationId;
        entity.PlacementLocationName = request.PlacementLocationName?.Trim() ?? string.Empty;
        entity.TrailerId = request.TrailerId;
        entity.TrailerEconomicNumber = request.TrailerEconomicNumber?.Trim() ?? string.Empty;
        entity.ClientId = request.ClientId;
        entity.DestinationId = request.DestinationId;
        entity.ShippingOrderId = request.ShippingOrderId;
        entity.TrailerOriginId = request.TrailerOriginId;
        entity.TransferProviderId = request.TransferProviderId;
    }

    private static ServicePlacementRequestDto MapServicePlacementDto(ServicePlacementRequest e) =>
        new(
            e.Id, e.CompanyId, e.Folio, e.PlacementDateUtc, e.PlacedAtUtc, e.PlacedBy,
            e.EquipmentRequired, e.RequestedBy, e.ContainerLine, e.Observations,
            e.PlacementLocationId, e.PlacementLocationName, e.TrailerId, e.TrailerEconomicNumber,
            e.ClientId, e.DestinationId, e.ShippingOrderId, e.TrailerOriginId,
            e.TransferProviderId, e.ReplicatedFromRequestId, e.Status);
}
