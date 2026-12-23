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

public partial class ReeferColdChainService
{
    public async Task<Result<ReeferUnitAssetDto>> UpdateReeferUnitAssetLegacyAsync(
        UpdateReeferUnitAssetLegacyRequest dto,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || dto.Id <= 0)
            return Result<ReeferUnitAssetDto>.Failure("Identificador de empresa o termógrafo inválido.", "VALIDATION");

        var entity = await _dbContext.ReeferUnitAssets
            .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<ReeferUnitAssetDto>.Failure("Equipo termógrafo / reefer no encontrado.", "NOT_FOUND");

        var code = dto.EquipmentCode.Trim().ToUpperInvariant();
        var duplicateCode = await _dbContext.ReeferUnitAssets
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Id != dto.Id && x.EquipmentCode == code, ct);
        if (duplicateCode)
            return Result<ReeferUnitAssetDto>.Failure($"El código de equipo {code} ya existe en otro activo.", "CONFLICT");

        entity.EquipmentCode = code;
        entity.SerialNumber = dto.SerialNumber.Trim().ToUpperInvariant();
        entity.Brand = dto.Brand.Trim().ToUpperInvariant();
        entity.Model = dto.Model.Trim().ToUpperInvariant();
        entity.ModelYear = dto.ModelYear;
        entity.RefrigerantType = dto.RefrigerantType.Trim().ToUpperInvariant();
        entity.SupportedZonesCount = dto.SupportedZonesCount;
        entity.EngineHoursAccumulated = dto.EngineHoursAccumulated;
        entity.ElectricStandbyHoursAccumulated = dto.ElectricStandbyHoursAccumulated;
        entity.AssignedTrailerEconomicNumber = (dto.AssignedTrailerEconomicNumber ?? string.Empty).Trim().ToUpperInvariant();
        entity.AuxiliaryTankCapacityLiters = dto.AuxiliaryTankCapacityLiters;
        entity.TelematicsModemImei = (dto.TelematicsModemImei ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(dto.OperationalStatus))
            entity.OperationalStatus = dto.OperationalStatus.Trim().ToUpperInvariant();
        entity.LastServiceDateUtc = dto.LastServiceDateUtc;
        entity.NextServiceDueHours = dto.NextServiceDueHours;
        entity.Notes = (dto.Notes ?? string.Empty).Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<ReeferUnitAssetDto>.Success(MapReeferAssetToDto(entity));
    }

    public async Task<Result<string>> DeleteReeferUnitAssetLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de termógrafo inválido.", "VALIDATION");

        var entity = await _dbContext.ReeferUnitAssets
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Equipo termógrafo / reefer no encontrado.", "NOT_FOUND");

        var inActiveTrip = await _dbContext.ColdChainTripOrders
            .AnyAsync(t => t.CompanyId == companyId && !t.IsDeleted && t.ReeferUnitAssetId == id
                           && t.ColdChainStatus != "FINALIZADA" && t.ColdChainStatus != "CANCELADA", ct);
        if (inActiveTrip)
            return Result<string>.Failure("No se puede dar de baja el equipo porque tiene un viaje de cadena fría activo.", "CONFLICT");

        entity.IsDeleted = true;
        entity.OperationalStatus = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Equipo termógrafo / reefer eliminado correctamente.");
    }

    public async Task<Result<IReadOnlyList<FleetUnitSubTypeClassLegacyDto>>> GetUnitSubTypeClassesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FleetUnitSubTypeClassLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var items = await _dbContext.FleetUnitSubTypeClasses
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => new FleetUnitSubTypeClassLegacyDto(x.Id, x.CompanyId, x.Name, x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FleetUnitSubTypeClassLegacyDto>>.Success(items);
    }

    public async Task<Result<FleetUnitSubTypeClassLegacyDto>> SaveUnitSubTypeClassLegacyAsync(
        SaveFleetUnitSubTypeClassLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FleetUnitSubTypeClassLegacyDto>.Failure("CompanyId inválido.", "VALIDATION");

        var name = (request.Name ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(name))
            return Result<FleetUnitSubTypeClassLegacyDto>.Failure("El nombre de clase es obligatorio.", "VALIDATION");

        var duplicate = await _dbContext.FleetUnitSubTypeClasses
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Id != request.Id && x.Name == name, ct);
        if (duplicate)
            return Result<FleetUnitSubTypeClassLegacyDto>.Failure($"Ya existe la clase de subtipo {name}.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        FleetUnitSubTypeClass entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.FleetUnitSubTypeClasses
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct)
                ?? null!;
            if (entity == null)
                return Result<FleetUnitSubTypeClassLegacyDto>.Failure("Clase de subtipo no encontrada.", "NOT_FOUND");

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new FleetUnitSubTypeClass
            {
                CompanyId = companyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.FleetUnitSubTypeClasses.Add(entity);
        }

        entity.Name = name;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();

        await _dbContext.SaveChangesAsync(ct);
        return Result<FleetUnitSubTypeClassLegacyDto>.Success(
            new FleetUnitSubTypeClassLegacyDto(entity.Id, entity.CompanyId, entity.Name, entity.Status));
    }

    public async Task<Result<string>> DeleteUnitSubTypeClassLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de clase inválido.", "VALIDATION");

        var entity = await _dbContext.FleetUnitSubTypeClasses
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Clase de subtipo no encontrada.", "NOT_FOUND");

        var inUse = await _dbContext.FleetUnitSubTypeCatalogItems
            .AnyAsync(s => s.CompanyId == companyId && !s.IsDeleted && s.SubTypeClassId == id, ct);
        if (inUse)
            return Result<string>.Failure("No se puede eliminar la clase porque existen subtipos de unidad vinculados.", "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Clase de subtipo eliminada correctamente.");
    }

    public async Task<Result<IReadOnlyList<ReeferUnitSubTypeLegacyDto>>> GetReeferUnitSubTypesLegacyAsync(
        int companyId,
        bool onlyRefrigerated = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ReeferUnitSubTypeLegacyDto>>.Failure("CompanyId inválido.", "VALIDATION");

        var query = _dbContext.FleetUnitSubTypeCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (onlyRefrigerated)
            query = query.Where(x => x.IsRefrigerated);

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new ReeferUnitSubTypeLegacyDto(
                x.Id,
                x.CompanyId,
                x.Name,
                x.VehicleLoadCapacity,
                x.SubTypeClassId,
                x.SubTypeClassName,
                x.IsRefrigerated,
                x.ShowInServiceRequest,
                x.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ReeferUnitSubTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<ReeferUnitSubTypeLegacyDto>> SaveReeferUnitSubTypeLegacyAsync(
        SaveReeferUnitSubTypeLegacyRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ReeferUnitSubTypeLegacyDto>.Failure("CompanyId inválido.", "VALIDATION");

        var name = (request.Name ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(name))
            return Result<ReeferUnitSubTypeLegacyDto>.Failure("El nombre del subtipo de unidad es obligatorio.", "VALIDATION");

        string className = string.Empty;
        if (request.SubTypeClassId.HasValue && request.SubTypeClassId.Value > 0)
        {
            var cls = await _dbContext.FleetUnitSubTypeClasses
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == request.SubTypeClassId.Value && c.CompanyId == companyId && !c.IsDeleted, ct);
            if (cls == null)
                return Result<ReeferUnitSubTypeLegacyDto>.Failure("La clase de subtipo seleccionada no existe.", "NOT_FOUND");
            className = cls.Name;
        }

        var duplicate = await _dbContext.FleetUnitSubTypeCatalogItems
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Id != request.Id && x.Name == name, ct);
        if (duplicate)
            return Result<ReeferUnitSubTypeLegacyDto>.Failure($"Ya existe el subtipo {name}.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        FleetUnitSubTypeCatalogItem entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.FleetUnitSubTypeCatalogItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct)
                ?? null!;
            if (entity == null)
                return Result<ReeferUnitSubTypeLegacyDto>.Failure("Subtipo de unidad no encontrado.", "NOT_FOUND");

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new FleetUnitSubTypeCatalogItem
            {
                CompanyId = companyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.FleetUnitSubTypeCatalogItems.Add(entity);
        }

        entity.Name = name;
        entity.VehicleLoadCapacity = request.VehicleLoadCapacity;
        entity.SubTypeClassId = request.SubTypeClassId;
        entity.SubTypeClassName = className;
        entity.IsRefrigerated = request.IsRefrigerated;
        entity.ShowInServiceRequest = request.ShowInServiceRequest;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();

        await _dbContext.SaveChangesAsync(ct);
        return Result<ReeferUnitSubTypeLegacyDto>.Success(new ReeferUnitSubTypeLegacyDto(
            entity.Id, entity.CompanyId, entity.Name, entity.VehicleLoadCapacity,
            entity.SubTypeClassId, entity.SubTypeClassName, entity.IsRefrigerated,
            entity.ShowInServiceRequest, entity.Status));
    }

    public async Task<Result<string>> DeleteReeferUnitSubTypeLegacyAsync(
        int id,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de subtipo inválido.", "VALIDATION");

        var entity = await _dbContext.FleetUnitSubTypeCatalogItems
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Subtipo de unidad no encontrado.", "NOT_FOUND");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Subtipo de unidad eliminado correctamente.");
    }

    private static ReeferUnitAssetDto MapReeferAssetToDto(ReeferUnitAsset a) =>
        new(a.Id, a.CompanyId, a.EquipmentCode, a.SerialNumber, a.Brand, a.Model, a.ModelYear,
            a.RefrigerantType, a.SupportedZonesCount, a.EngineHoursAccumulated,
            a.ElectricStandbyHoursAccumulated, a.AssignedTrailerEconomicNumber,
            a.AuxiliaryTankCapacityLiters, a.TelematicsModemImei, a.OperationalStatus,
            a.LastServiceDateUtc, a.NextServiceDueHours, a.Notes);
}
