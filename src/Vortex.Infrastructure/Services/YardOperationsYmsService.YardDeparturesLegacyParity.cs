using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para <c>abcSalidasPatio.aspx.cs</c>
/// (<c>stp_Muestra_VIN_Entrada_Activo</c>, <c>stp_SalidaPatio_Insert_v1</c>,
/// <c>stp_SalidaPatio_Insert_Detalle_v1</c>, <c>stp_EntradaSalidaPatio_Select</c>).
/// </summary>
public partial class YardOperationsYmsService
{
    public async Task<Result<IReadOnlyList<YardPendingEntryLegacyDto>>> ListActiveYardEntriesLegacyAsync(
        int companyId,
        int? parkingTerminalId = null,
        int? entryId = null,
        string? vin = null,
        string? warehouseLocation = null,
        string? nameFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardPendingEntryLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.YardVehicleMovementRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "EN_PATIO");

        if (parkingTerminalId.HasValue && parkingTerminalId.Value > 0)
            query = query.Where(x => x.ParkingTerminalId == parkingTerminalId.Value);
        if (entryId.HasValue && entryId.Value > 0)
            query = query.Where(x => x.Id == entryId.Value);
        if (!string.IsNullOrWhiteSpace(vin))
        {
            var term = vin.Trim().ToUpperInvariant();
            query = query.Where(x => x.Vin.ToUpper().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(warehouseLocation))
        {
            var loc = warehouseLocation.Trim().ToUpperInvariant();
            query = query.Where(x => x.WarehouseLocation.ToUpper().Contains(loc));
        }
        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            var term = nameFilter.Trim().ToUpperInvariant();
            query = query.Where(x =>
                x.DriverName.ToUpper().Contains(term) ||
                x.TruckEconomicNumber.ToUpper().Contains(term) ||
                x.LicensePlates.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var dtos = rows.Select(x => new YardPendingEntryLegacyDto(
            x.Id,
            x.ParkingTerminalId,
            x.Vin,
            x.TruckEconomicNumber,
            x.DriverName,
            x.LicensePlates,
            x.OperationType,
            x.BlockName,
            x.StallName,
            x.RowName,
            x.WarehouseLocation,
            x.Status,
            x.CreatedAtUtc)).ToList();

        return Result<IReadOnlyList<YardPendingEntryLegacyDto>>.Success(dtos);
    }

    public async Task<Result<IReadOnlyList<YardDepartureBatchLegacyDto>>> ListYardDeparturesLegacyAsync(
        int companyId,
        int? parkingTerminalId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardDepartureBatchLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.YardDepartureBatchLegacyRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted && b.Status != "ELIMINADO");

        if (parkingTerminalId.HasValue && parkingTerminalId.Value > 0)
            query = query.Where(b => b.ParkingTerminalId == parkingTerminalId.Value);

        var batches = await query
            .OrderByDescending(b => b.DepartureDateUtc)
            .ThenByDescending(b => b.Id)
            .ToListAsync(ct);

        var batchIds = batches.Select(b => b.Id).ToList();
        var details = await _dbContext.YardDepartureDetailLegacyRecords
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted && batchIds.Contains(d.YardDepartureBatchId))
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

        var detailsByBatch = details.GroupBy(d => d.YardDepartureBatchId).ToDictionary(g => g.Key, g => g.ToList());

        var result = batches.Select(b => MapDepartureBatchDto(
            b,
            detailsByBatch.TryGetValue(b.Id, out var list) ? list : [])).ToList();

        return Result<IReadOnlyList<YardDepartureBatchLegacyDto>>.Success(result);
    }

    public async Task<Result<(string Message, YardDepartureBatchLegacyDto Data)>> RegisterYardDepartureBatchLegacyAsync(
        int companyId,
        RegisterYardDepartureBatchLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<(string, YardDepartureBatchLegacyDto)>.Failure("Empresa requerida.");

        var validationError = ValidateDepartureBatchRequest(request);
        if (validationError is not null)
            return Result<(string, YardDepartureBatchLegacyDto)>.Failure(validationError);

        var distinctEntryIds = request.SelectedEntryIds.Where(id => id > 0).Distinct().ToList();
        var entries = await _dbContext.YardVehicleMovementRecords
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && distinctEntryIds.Contains(e.Id))
            .ToListAsync(ct);

        if (entries.Count != distinctEntryIds.Count)
            return Result<(string, YardDepartureBatchLegacyDto)>.Failure("Uno o mas registros de entrada en patio no existen.");

        var inactive = entries.FirstOrDefault(e => e.Status != "EN_PATIO");
        if (inactive is not null)
            return Result<(string, YardDepartureBatchLegacyDto)>.Failure($"La unidad VIN '{inactive.Vin}' ya no se encuentra EN_PATIO.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var batch = new YardDepartureBatchLegacyRecord
        {
            CompanyId = companyId,
            ParkingTerminalId = request.ParkingTerminalId > 0 ? request.ParkingTerminalId : entries[0].ParkingTerminalId,
            LicensePlates = request.LicensePlates.Trim().ToUpperInvariant(),
            OperationType = request.OperationType.Trim().ToUpperInvariant(),
            DriverName = request.DriverName.Trim(),
            TruckEconomicNumber = request.TruckEconomicNumber.Trim().ToUpperInvariant(),
            OriginLocation = request.OriginLocation?.Trim() ?? string.Empty,
            DestinationLocation = request.DestinationLocation?.Trim() ?? string.Empty,
            DepartureDateUtc = request.DepartureDateUtc!.Value,
            Comments = request.Comments?.Trim() ?? string.Empty,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = normalizedUser
        };

        _dbContext.YardDepartureBatchLegacyRecords.Add(batch);
        await _dbContext.SaveChangesAsync(ct);

        var createdDetails = new List<YardDepartureDetailLegacyRecord>(entries.Count);
        foreach (var entry in entries)
        {
            var detail = new YardDepartureDetailLegacyRecord
            {
                CompanyId = companyId,
                YardDepartureBatchId = batch.Id,
                YardVehicleMovementId = entry.Id,
                Vin = entry.Vin,
                PreviousEntryStatus = entry.Status,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            createdDetails.Add(detail);
            _dbContext.YardDepartureDetailLegacyRecords.Add(detail);

            entry.Status = "FUERA_DE_PATIO";
            entry.UpdatedAtUtc = now;
            entry.UpdatedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<(string, YardDepartureBatchLegacyDto)>.Success(
            ("Salida Generada correctamente", MapDepartureBatchDto(batch, createdDetails)));
    }

    public async Task<Result<string>> DeleteYardDepartureBatchLegacyAsync(
        int companyId,
        int batchId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var batch = await _dbContext.YardDepartureBatchLegacyRecords
            .FirstOrDefaultAsync(b => b.Id == batchId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (batch is null)
            return Result<string>.Failure($"Salida de patio #{batchId} no encontrada.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        batch.Status = "ELIMINADO";
        batch.IsDeleted = true;
        batch.DeletedAtUtc = now;
        batch.DeletedBy = normalizedUser;
        batch.UpdatedAtUtc = now;
        batch.UpdatedBy = normalizedUser;

        var details = await _dbContext.YardDepartureDetailLegacyRecords
            .Where(d => d.CompanyId == companyId && d.YardDepartureBatchId == batchId && !d.IsDeleted)
            .ToListAsync(ct);

        var movementIds = details.Select(d => d.YardVehicleMovementId).Distinct().ToList();
        var movements = await _dbContext.YardVehicleMovementRecords
            .Where(m => m.CompanyId == companyId && !m.IsDeleted && movementIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, ct);

        foreach (var detail in details)
        {
            if (movements.TryGetValue(detail.YardVehicleMovementId, out var mov))
            {
                mov.Status = string.IsNullOrWhiteSpace(detail.PreviousEntryStatus) ? "EN_PATIO" : detail.PreviousEntryStatus;
                mov.UpdatedAtUtc = now;
                mov.UpdatedBy = normalizedUser;
            }
            detail.Status = "CANCELADO";
            detail.IsDeleted = true;
            detail.DeletedAtUtc = now;
            detail.DeletedBy = normalizedUser;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado.");
    }

    private static string? ValidateDepartureBatchRequest(RegisterYardDepartureBatchLegacyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.LicensePlates))
            return "Placa Requerido.";
        if (string.IsNullOrWhiteSpace(request.OperationType))
            return "Tipo de Operacion Requerido.";
        if (string.IsNullOrWhiteSpace(request.DriverName))
            return "operador requerido.";
        if (string.IsNullOrWhiteSpace(request.TruckEconomicNumber))
            return "Camion Requerido.";
        if (!request.DepartureDateUtc.HasValue || request.DepartureDateUtc.Value == default)
            return "Fecha salida requerida.";
        if (request.SelectedEntryIds is null || request.SelectedEntryIds.Count == 0 || !request.SelectedEntryIds.Any(id => id > 0))
            return "No hay registros seleccionados para generar la Salida";
        return null;
    }

    private static YardDepartureBatchLegacyDto MapDepartureBatchDto(
        YardDepartureBatchLegacyRecord batch,
        IReadOnlyList<YardDepartureDetailLegacyRecord> details) => new(
        batch.Id,
        batch.CompanyId,
        batch.ParkingTerminalId,
        batch.LicensePlates,
        batch.OperationType,
        batch.DriverName,
        batch.TruckEconomicNumber,
        batch.OriginLocation,
        batch.DestinationLocation,
        batch.DepartureDateUtc,
        batch.Comments,
        batch.Status,
        details.Select(d => new YardDepartureDetailLegacyDto(
            d.Id,
            d.YardDepartureBatchId,
            d.YardVehicleMovementId,
            d.Vin,
            d.PreviousEntryStatus,
            d.Status)).ToList(),
        batch.CreatedAtUtc);
}
