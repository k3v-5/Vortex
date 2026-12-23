using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CartaPorte31Service
{
    public async Task<Result<CartaPorteLocationDetailDto>> CreateLocationAsync(AddCartaPorteLocationDto dto, CancellationToken ct = default)
    {
        var val = await _addLocationValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorteLocationDetailDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var comprobante = await _dbContext.CartaPorteComprobantes.FirstOrDefaultAsync(c => c.Id == dto.CartaPorteComprobanteId && !c.IsDeleted, ct);
        if (comprobante == null)
            return Result<CartaPorteLocationDetailDto>.Failure("El comprobante no existe.");

        var policy = _policyProvider.GetPolicy<ICartaPorte31Policy>(comprobante.CompanyId);
        if (policy.RequiresGeoreferencedCoordinates() && (dto.Latitude == null || dto.Longitude == null))
        {
            return Result<CartaPorteLocationDetailDto>.Failure("La política multi-tenant exige registrar Latitud y Longitud GPS para cada ubicación.");
        }

        var loc = new CartaPorteLocationDetail
        {
            CartaPorteComprobanteId = dto.CartaPorteComprobanteId,
            LocationType = dto.LocationType,
            SequenceNumber = dto.SequenceNumber,
            LocationIdSat = dto.LocationIdSat,
            LocationName = dto.LocationName.Trim(),
            RfcRemitenteDestinatario = dto.RfcRemitenteDestinatario.Trim().ToUpperInvariant(),
            NombreRemitenteDestinatario = dto.NombreRemitenteDestinatario.Trim(),
            ScheduledDateUtc = dto.ScheduledDateUtc,
            PostalCode = dto.PostalCode.Trim(),
            State = dto.State.Trim(),
            City = dto.City.Trim(),
            Municipality = dto.Municipality?.Trim(),
            Colony = dto.Colony?.Trim(),
            StreetAddress = dto.StreetAddress.Trim(),
            DistanceKmFromPrevious = dto.DistanceKmFromPrevious,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            CreatedBy = "Sistema",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CartaPorteLocationDetails.Add(loc);

        comprobante.TotalDistanceKm += dto.DistanceKmFromPrevious;
        comprobante.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<CartaPorteLocationDetailDto>.Success(MapLocationToDto(loc));
    }

    public async Task<Result<bool>> DeleteLocationAsync(int locationId, CancellationToken ct = default)
    {
        var loc = await _dbContext.CartaPorteLocationDetails.FirstOrDefaultAsync(l => l.Id == locationId && !l.IsDeleted, ct);
        if (loc == null)
            return Result<bool>.Failure("La ubicación no existe.");

        loc.IsDeleted = true;
        loc.DeletedAtUtc = DateTime.UtcNow;
        loc.DeletedBy = "Sistema";

        var comprobante = await _dbContext.CartaPorteComprobantes.FirstOrDefaultAsync(c => c.Id == loc.CartaPorteComprobanteId, ct);
        if (comprobante != null)
        {
            comprobante.TotalDistanceKm = Math.Max(0, comprobante.TotalDistanceKm - loc.DistanceKmFromPrevious);
            comprobante.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CartaPorteLocationDetailDto>>> GetLocationsByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default)
    {
        var list = await _dbContext.CartaPorteLocationDetails
            .Where(l => l.CartaPorteComprobanteId == comprobanteId && !l.IsDeleted)
            .OrderBy(l => l.SequenceNumber)
            .ToListAsync(ct);

        return Result<List<CartaPorteLocationDetailDto>>.Success(list.Select(MapLocationToDto).ToList());
    }

    public async Task<Result<CartaPorteHighwayStretchDto>> CreateStretchAsync(AddCartaPorteStretchDto dto, CancellationToken ct = default)
    {
        var val = await _addStretchValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<CartaPorteHighwayStretchDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var stretch = new CartaPorteHighwayStretch
        {
            CartaPorteComprobanteId = dto.CartaPorteComprobanteId,
            StretchOrder = dto.StretchOrder,
            OriginLocationName = dto.OriginLocationName.Trim(),
            DestinationLocationName = dto.DestinationLocationName.Trim(),
            DistanceKm = dto.DistanceKm,
            IsFederalJurisdiction = dto.IsFederalJurisdiction,
            HighwayCode = dto.HighwayCode?.Trim(),
            EstimatedTravelTimeMinutes = dto.EstimatedTravelTimeMinutes,
            IsHazardousMaterialRoute = dto.IsHazardousMaterialRoute,
            IsCriticalSecurityRoute = dto.IsCriticalSecurityRoute,
            HasTollBooths = dto.HasTollBooths,
            TollsCount = dto.TollsCount,
            ExpectedTollCostMxn = dto.ExpectedTollCostMxn,
            CreatedBy = "Sistema",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.CartaPorteHighwayStretches.Add(stretch);
        await _dbContext.SaveChangesAsync(ct);
        return Result<CartaPorteHighwayStretchDto>.Success(MapStretchToDto(stretch));
    }

    public async Task<Result<bool>> DeleteStretchAsync(int stretchId, CancellationToken ct = default)
    {
        var stretch = await _dbContext.CartaPorteHighwayStretches.FirstOrDefaultAsync(s => s.Id == stretchId && !s.IsDeleted, ct);
        if (stretch == null)
            return Result<bool>.Failure("El tramo no existe.");

        stretch.IsDeleted = true;
        stretch.DeletedAtUtc = DateTime.UtcNow;
        stretch.DeletedBy = "Sistema";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<List<CartaPorteHighwayStretchDto>>> GetStretchesByComprobanteIdAsync(int comprobanteId, CancellationToken ct = default)
    {
        var list = await _dbContext.CartaPorteHighwayStretches
            .Where(s => s.CartaPorteComprobanteId == comprobanteId && !s.IsDeleted)
            .OrderBy(s => s.StretchOrder)
            .ToListAsync(ct);

        return Result<List<CartaPorteHighwayStretchDto>>.Success(list.Select(MapStretchToDto).ToList());
    }

    public async Task<Result<List<CartaPorteHighwayStretchDto>>> ReorderStretchesAsync(ReorderCartaPorteStretchesDto dto, CancellationToken ct = default)
    {
        var val = await _reorderValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<List<CartaPorteHighwayStretchDto>>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var stretches = await _dbContext.CartaPorteHighwayStretches
            .Where(s => s.CartaPorteComprobanteId == dto.CartaPorteComprobanteId && !s.IsDeleted)
            .ToListAsync(ct);

        for (int i = 0; i < dto.StretchIdsInOrder.Count; i++)
        {
            var id = dto.StretchIdsInOrder[i];
            var item = stretches.FirstOrDefault(s => s.Id == id);
            if (item != null)
            {
                item.StretchOrder = i + 1;
                item.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        var ordered = stretches.OrderBy(s => s.StretchOrder).Select(MapStretchToDto).ToList();
        return Result<List<CartaPorteHighwayStretchDto>>.Success(ordered);
    }
}
