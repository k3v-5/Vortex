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

public partial class YardOperationsYmsService
{
    public async Task<Result<YardVehicleMovementLegacyDto>> SaveYardVehicleMovementLegacyAsync(
        SaveYardVehicleMovementLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<YardVehicleMovementLegacyDto>.Failure("La solicitud de movimiento de patio no puede ser nula.");

        if (request.CompanyId <= 0)
            return Result<YardVehicleMovementLegacyDto>.Failure("El identificador de empresa debe ser mayor a 0.");

        if (request.ParkingTerminalId <= 0)
            return Result<YardVehicleMovementLegacyDto>.Failure("Debe seleccionar una terminal de patio válida.");

        if (string.IsNullOrWhiteSpace(request.Vin) && string.IsNullOrWhiteSpace(request.TruckEconomicNumber))
            return Result<YardVehicleMovementLegacyDto>.Failure("Debe proporcionar al menos el VIN o el número económico de la unidad.");

        YardVehicleMovementRecord? entity;

        var opType = string.IsNullOrWhiteSpace(request.OperationType) ? "ENTRADA" : request.OperationType.ToUpperInvariant();
        var status = opType == "SALIDA" ? "FUERA_DE_PATIO" : "EN_PATIO";

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.YardVehicleMovements
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);

            if (entity == null)
                return Result<YardVehicleMovementLegacyDto>.Failure($"No se encontró el movimiento de patio con ID {request.Id.Value}.");

            entity.ParkingTerminalId = request.ParkingTerminalId;
            entity.Vin = request.Vin?.Trim() ?? string.Empty;
            entity.TruckEconomicNumber = request.TruckEconomicNumber?.Trim() ?? string.Empty;
            entity.DriverName = request.DriverName?.Trim() ?? string.Empty;
            entity.LicensePlates = request.LicensePlates?.Trim() ?? string.Empty;
            entity.OperationType = opType;
            entity.BlockName = request.BlockName?.Trim() ?? string.Empty;
            entity.StallName = request.StallName?.Trim() ?? string.Empty;
            entity.RowName = request.RowName?.Trim() ?? string.Empty;
            entity.WarehouseLocation = request.WarehouseLocation?.Trim() ?? string.Empty;
            entity.VesselDepartureDate = request.VesselDepartureDate;
            entity.Status = status;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User;
        }
        else
        {
            entity = new YardVehicleMovementRecord
            {
                CompanyId = request.CompanyId,
                ParkingTerminalId = request.ParkingTerminalId,
                Vin = request.Vin?.Trim() ?? string.Empty,
                TruckEconomicNumber = request.TruckEconomicNumber?.Trim() ?? string.Empty,
                DriverName = request.DriverName?.Trim() ?? string.Empty,
                LicensePlates = request.LicensePlates?.Trim() ?? string.Empty,
                OperationType = opType,
                BlockName = request.BlockName?.Trim() ?? string.Empty,
                StallName = request.StallName?.Trim() ?? string.Empty,
                RowName = request.RowName?.Trim() ?? string.Empty,
                WarehouseLocation = request.WarehouseLocation?.Trim() ?? string.Empty,
                VesselDepartureDate = request.VesselDepartureDate,
                Status = status,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User
            };

            await _dbContext.YardVehicleMovements.AddAsync(entity, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = new YardVehicleMovementLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ParkingTerminalId,
            entity.Vin,
            entity.TruckEconomicNumber,
            entity.DriverName,
            entity.LicensePlates,
            entity.OperationType,
            entity.BlockName,
            entity.StallName,
            entity.RowName,
            entity.WarehouseLocation,
            entity.VesselDepartureDate,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<YardVehicleMovementLegacyDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteYardVehicleMovementLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificadores inválidos para eliminación.");

        var entity = await _dbContext.YardVehicleMovements
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<string>.Failure($"No se encontró el movimiento de patio con ID {id}.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Movimiento de patio con ID {id} eliminado exitosamente.");
    }

    public async Task<Result<YardVehicleMovementLegacyDto>> GetYardVehicleMovementByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<YardVehicleMovementLegacyDto>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.YardVehicleMovements
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (entity == null)
            return Result<YardVehicleMovementLegacyDto>.Failure($"No se encontró el movimiento de patio con ID {id}.");

        var dto = new YardVehicleMovementLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.ParkingTerminalId,
            entity.Vin,
            entity.TruckEconomicNumber,
            entity.DriverName,
            entity.LicensePlates,
            entity.OperationType,
            entity.BlockName,
            entity.StallName,
            entity.RowName,
            entity.WarehouseLocation,
            entity.VesselDepartureDate,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

        return Result<YardVehicleMovementLegacyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<YardVehicleMovementLegacyDto>>> GetYardVehicleMovementsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<YardVehicleMovementLegacyDto>>.Failure("El identificador de empresa debe ser mayor a 0.");

        var list = await _dbContext.YardVehicleMovements
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new YardVehicleMovementLegacyDto(
                x.Id,
                x.CompanyId,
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
                x.VesselDepartureDate,
                x.Status,
                x.CreatedAtUtc,
                x.CreatedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<YardVehicleMovementLegacyDto>>.Success(list);
    }
}
