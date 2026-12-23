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
    public async Task<Result<HeavyVehicleModelLegacyResponse>> GetHeavyVehicleModelLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var record = await _dbContext.HeavyVehicleModelDetailRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<HeavyVehicleModelLegacyResponse>.Failure("Modelo de vehículo pesado no encontrado.");
        }

        return Result<HeavyVehicleModelLegacyResponse>.Success(new HeavyVehicleModelLegacyResponse(
            record.Id,
            record.Codigo,
            record.Modelo,
            record.Descripcion,
            record.Fabricante,
            record.Marca,
            record.Alto,
            record.Largo,
            record.Peso,
            record.TipoVehiculo,
            record.Coeficiente,
            record.LineaModelo,
            record.StatusReg));
    }

    public async Task<Result<IReadOnlyList<HeavyVehicleModelLegacyResponse>>> ListHeavyVehicleModelsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.HeavyVehicleModelDetailRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.Codigo)
            .Select(m => new HeavyVehicleModelLegacyResponse(
                m.Id,
                m.Codigo,
                m.Modelo,
                m.Descripcion,
                m.Fabricante,
                m.Marca,
                m.Alto,
                m.Largo,
                m.Peso,
                m.TipoVehiculo,
                m.Coeficiente,
                m.LineaModelo,
                m.StatusReg))
            .ToListAsync(ct);

        return Result<IReadOnlyList<HeavyVehicleModelLegacyResponse>>.Success(list);
    }

    public async Task<Result<VehicleModelLegacyOperationResult>> SaveHeavyVehicleModelLegacyAsync(
        int companyId,
        SaveHeavyVehicleModelLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Codigo))
        {
            return Result<VehicleModelLegacyOperationResult>.Failure("El código del modelo es requerido.");
        }

        string code = request.Codigo.Trim().ToUpperInvariant();
        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();

        var duplicate = await _dbContext.HeavyVehicleModelDetailRecords
            .AsNoTracking()
            .AnyAsync(m => m.CompanyId == companyId &&
                           m.Fabricante == request.Fabricante &&
                           m.Codigo == code &&
                           m.StatusReg &&
                           m.Id != request.Id, ct);

        if (duplicate)
        {
            return Result<VehicleModelLegacyOperationResult>.Failure($"El Codigo {code} del Modelo ya Existe.");
        }

        if (request.Id <= 0)
        {
            var newRecord = new HeavyVehicleModelDetailRecord
            {
                CompanyId = companyId,
                Codigo = code,
                Modelo = request.Modelo.Trim().ToUpperInvariant(),
                Descripcion = request.Descripcion?.Trim().ToUpperInvariant(),
                Fabricante = request.Fabricante,
                Marca = request.Marca,
                Alto = request.Alto,
                Largo = request.Largo,
                Peso = request.Peso,
                TipoVehiculo = request.TipoVehiculo?.Trim().ToUpperInvariant(),
                Coeficiente = request.Coeficiente,
                LineaModelo = request.LineaModelo?.Trim().ToUpperInvariant(),
                StatusReg = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _dbContext.HeavyVehicleModelDetailRecords.AddAsync(newRecord, ct);
            await _dbContext.SaveChangesAsync(ct);

            string msg = $"El registro <b>{newRecord.Id}</b> fue Agregado!.";
            return Result<VehicleModelLegacyOperationResult>.Success(new VehicleModelLegacyOperationResult(true, msg, newRecord.Id));
        }
        else
        {
            var existing = await _dbContext.HeavyVehicleModelDetailRecords
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == request.Id, ct);

            if (existing == null)
            {
                return Result<VehicleModelLegacyOperationResult>.Failure("Modelo de vehículo pesado no encontrado para actualizar.");
            }

            existing.Codigo = code;
            existing.Modelo = request.Modelo.Trim().ToUpperInvariant();
            existing.Descripcion = request.Descripcion?.Trim().ToUpperInvariant();
            existing.Fabricante = request.Fabricante;
            existing.Marca = request.Marca;
            existing.Alto = request.Alto;
            existing.Largo = request.Largo;
            existing.Peso = request.Peso;
            existing.TipoVehiculo = request.TipoVehiculo?.Trim().ToUpperInvariant();
            existing.Coeficiente = request.Coeficiente;
            existing.LineaModelo = request.LineaModelo?.Trim().ToUpperInvariant();
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);

            string msg = $"El registro <b>{existing.Id}</b> fue actualizado!.";
            return Result<VehicleModelLegacyOperationResult>.Success(new VehicleModelLegacyOperationResult(true, msg, existing.Id));
        }
    }

    public async Task<Result<string>> DeleteHeavyVehicleModelLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.HeavyVehicleModelDetailRecords
            .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Modelo de vehículo pesado no encontrado.");
        }

        record.StatusReg = false;
        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"El registro <b>{id}</b> fue eliminado!.");
    }

    public async Task<Result<IReadOnlyList<VehicleModelOccupationTariffResponse>>> ListOccupationTariffsLegacyAsync(
        int companyId,
        int modelId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.VehicleModelOccupationTariffRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ModelId == modelId)
            .OrderBy(t => t.Id)
            .Select(t => new VehicleModelOccupationTariffResponse(
                t.Id,
                t.ModelId,
                t.ClientId,
                t.ClientName,
                t.Coeficiente))
            .ToListAsync(ct);

        return Result<IReadOnlyList<VehicleModelOccupationTariffResponse>>.Success(list);
    }

    public async Task<Result<VehicleModelLegacyOperationResult>> SaveOccupationTariffLegacyAsync(
        int companyId,
        SaveOccupationTariffLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.ClientId <= 0)
        {
            return Result<VehicleModelLegacyOperationResult>.Failure("Seleccionar un Cliente");
        }

        if (request.Coeficiente <= 0)
        {
            return Result<VehicleModelLegacyOperationResult>.Failure("Intoduzca el coeficiente");
        }

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();

        var record = new VehicleModelOccupationTariffRecord
        {
            CompanyId = companyId,
            ModelId = request.ModelId,
            ClientId = request.ClientId,
            Coeficiente = request.Coeficiente,
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _dbContext.VehicleModelOccupationTariffRecords.AddAsync(record, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<VehicleModelLegacyOperationResult>.Success(new VehicleModelLegacyOperationResult(true, "Tarifa de ocupación guardada exitosamente.", record.Id));
    }

    public async Task<Result<string>> DeleteOccupationTariffLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        var record = await _dbContext.VehicleModelOccupationTariffRecords
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Id == id, ct);

        if (record == null)
        {
            return Result<string>.Failure("Tarifa de ocupación no encontrada.");
        }

        record.IsDeleted = true;
        record.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        record.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Tarifa de ocupación {id} eliminada.");
    }
}
