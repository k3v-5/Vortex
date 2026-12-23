using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    public async Task<Result<List<TripDispersionOrderLegacyDto>>> QueryTripDispersionOrdersLegacyAsync(
        TripDispersionOrderFilterLegacyRequest filter,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<List<TripDispersionOrderLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TripDispersionOrderRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == filter.CompanyId);

        if (filter.OrderId.HasValue && filter.OrderId.Value > 0)
            query = query.Where(x => x.OrderId == filter.OrderId.Value);

        if (!string.IsNullOrWhiteSpace(filter.AgreementName))
            query = query.Where(x => x.AgreementName.Contains(filter.AgreementName.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.TripType))
            query = query.Where(x => x.TripType == filter.TripType.Trim());

        if (!string.IsNullOrWhiteSpace(filter.ProviderName))
            query = query.Where(x => x.AssignedProviderName != null && x.AssignedProviderName.Contains(filter.ProviderName.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(x => x.DispersionStatus == filter.Status.Trim().ToUpperInvariant());

        if (filter.WeekNumber.HasValue && filter.WeekNumber.Value > 0)
            query = query.Where(x => x.WeekNumber == filter.WeekNumber.Value);

        if (!string.IsNullOrWhiteSpace(filter.LoadNumber))
            query = query.Where(x => x.LoadNumber.Contains(filter.LoadNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.OriginCity))
            query = query.Where(x => x.OriginCity.Contains(filter.OriginCity.Trim()));

        if (!string.IsNullOrWhiteSpace(filter.DestinationCity))
            query = query.Where(x => x.DestinationCity.Contains(filter.DestinationCity.Trim()));

        if (filter.MinStops.HasValue)
            query = query.Where(x => x.StopsCount >= filter.MinStops.Value);

        if (filter.MaxStops.HasValue)
            query = query.Where(x => x.StopsCount <= filter.MaxStops.Value);

        if (!filter.ShowAssigned)
            query = query.Where(x => x.AssignedProviderId == null || x.AssignedProviderId <= 0);

        if (!filter.ShowFinished)
            query = query.Where(x => x.DispersionStatus != "FINALIZADO");

        if (filter.ReceivedFromUtc.HasValue)
            query = query.Where(x => x.OrderReceivedAtUtc >= filter.ReceivedFromUtc.Value);

        if (filter.ReceivedToUtc.HasValue)
            query = query.Where(x => x.OrderReceivedAtUtc <= filter.ReceivedToUtc.Value);

        var rows = await query.OrderByDescending(x => x.OrderReceivedAtUtc).ThenBy(x => x.OrderId).ToListAsync(ct);
        return Result<List<TripDispersionOrderLegacyDto>>.Success(rows.Select(MapTripDispersionDto).ToList());
    }

    public async Task<Result<TripDispersionOrderLegacyDto>> UpsertTripDispersionOrderLegacyAsync(
        UpsertTripDispersionOrderLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertTripDispersionOrderLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<TripDispersionOrderLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var existing = await _dbContext.TripDispersionOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.OrderId == request.OrderId, ct);

        if (existing == null)
        {
            existing = new TripDispersionOrderRecord
            {
                CompanyId = request.CompanyId,
                OrderId = request.OrderId,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.TripDispersionOrderRecords.Add(existing);
        }

        existing.LoadNumber = request.LoadNumber.Trim();
        existing.AgreementName = request.AgreementName.Trim();
        existing.TripType = request.TripType.Trim();
        existing.NetRateAmount = request.NetRateAmount;
        existing.StopsCount = request.StopsCount;
        existing.OriginCity = request.OriginCity.Trim();
        existing.DestinationCity = request.DestinationCity.Trim();
        existing.OrderReceivedAtUtc = request.OrderReceivedAtUtc;
        existing.WeekNumber = request.WeekNumber;
        existing.SuatPayloadJson = request.SuatPayloadJson?.Trim();
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripDispersionOrderLegacyDto>.Success(MapTripDispersionDto(existing));
    }

    public async Task<Result<List<TripDispersionOrderLegacyDto>>> AssignCarrierToDispersionOrdersLegacyAsync(
        AssignCarrierToDispersionOrdersLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AssignCarrierToDispersionOrdersLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<List<TripDispersionOrderLegacyDto>>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var orderIds = request.Orders.Select(o => o.OrderId).Distinct().ToList();
        var rows = await _dbContext.TripDispersionOrderRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && orderIds.Contains(x.OrderId))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<List<TripDispersionOrderLegacyDto>>.Failure("No se selecciono ningún Pedido.", "NOT_FOUND");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        var itemMap = request.Orders.ToDictionary(o => o.OrderId);

        foreach (var row in rows)
        {
            row.AssignedProviderId = request.ProviderId;
            row.AssignedProviderName = request.ProviderName.Trim();
            row.DispersionStatus = "ASIGNADO";
            row.AssignedBy = actor;
            row.AssignedAtUtc = nowUtc;
            if (itemMap.TryGetValue(row.OrderId, out var spec) && spec.PowerUnitId.HasValue && spec.PowerUnitId.Value > 0)
            {
                row.AssignedPowerUnitId = spec.PowerUnitId.Value;
                row.AssignedPowerUnitCode = spec.PowerUnitCode?.Trim();
            }
            row.UpdatedBy = actor;
            row.UpdatedAtUtc = nowUtc;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<List<TripDispersionOrderLegacyDto>>.Success(rows.OrderBy(r => r.OrderId).Select(MapTripDispersionDto).ToList());
    }

    public async Task<Result<TripDispersionOrderLegacyDto>> UnassignCarrierFromDispersionOrderLegacyAsync(
        int companyId,
        int orderId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<TripDispersionOrderLegacyDto>.Failure("CompanyId, OrderId y User son obligatorios.", "VALIDATION_ERROR");

        var row = await _dbContext.TripDispersionOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.OrderId == orderId, ct);

        if (row == null)
            return Result<TripDispersionOrderLegacyDto>.Failure("Pedido no encontrado para desasignar proveedor.", "NOT_FOUND");

        row.AssignedProviderId = null;
        row.AssignedProviderName = null;
        row.AssignedPowerUnitId = null;
        row.AssignedPowerUnitCode = null;
        row.DispersionStatus = "PENDIENTE";
        row.UpdatedBy = user.Trim();
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripDispersionOrderLegacyDto>.Success(MapTripDispersionDto(row));
    }

    public async Task<Result<TripDispersionOrderLegacyDto>> UnassignPowerUnitFromDispersionOrderLegacyAsync(
        int companyId,
        int orderId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<TripDispersionOrderLegacyDto>.Failure("CompanyId, OrderId y User son obligatorios.", "VALIDATION_ERROR");

        var row = await _dbContext.TripDispersionOrderRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.OrderId == orderId, ct);

        if (row == null)
            return Result<TripDispersionOrderLegacyDto>.Failure("Pedido no encontrado para desasignar activo motriz.", "NOT_FOUND");

        row.AssignedPowerUnitId = null;
        row.AssignedPowerUnitCode = null;
        row.UpdatedBy = user.Trim();
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripDispersionOrderLegacyDto>.Success(MapTripDispersionDto(row));
    }

    public async Task<Result<TripDispersionSuatPayloadLegacyDto>> GetTripDispersionSuatRequestJsonLegacyAsync(
        int companyId,
        int orderId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || orderId <= 0)
            return Result<TripDispersionSuatPayloadLegacyDto>.Failure("CompanyId y OrderId son obligatorios.", "VALIDATION_ERROR");

        var row = await _dbContext.TripDispersionOrderRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.OrderId == orderId, ct);

        if (row == null)
            return Result<TripDispersionSuatPayloadLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var json = !string.IsNullOrWhiteSpace(row.SuatPayloadJson)
            ? row.SuatPayloadJson
            : JsonSerializer.Serialize(new
            {
                idPedido = row.OrderId,
                loadNumber = row.LoadNumber,
                convenio = row.AgreementName,
                tipoViaje = row.TripType,
                origenCarga = row.OriginCity,
                destinoDescarga = row.DestinationCity,
                permisionario = row.AssignedProviderName,
                activoMotriz = row.AssignedPowerUnitCode
            });

        return Result<TripDispersionSuatPayloadLegacyDto>.Success(new TripDispersionSuatPayloadLegacyDto(row.OrderId, row.LoadNumber, json));
    }

    private static TripDispersionOrderLegacyDto MapTripDispersionDto(TripDispersionOrderRecord x)
    {
        return new TripDispersionOrderLegacyDto(
            x.Id, x.CompanyId, x.OrderId, x.LoadNumber, x.AgreementName, x.TripType,
            x.NetRateAmount, x.StopsCount, x.OriginCity, x.DestinationCity,
            x.OrderReceivedAtUtc, x.AssignedProviderId, x.AssignedProviderName,
            x.AssignedPowerUnitId, x.AssignedPowerUnitCode, x.DispersionStatus, x.WeekNumber);
    }
}
