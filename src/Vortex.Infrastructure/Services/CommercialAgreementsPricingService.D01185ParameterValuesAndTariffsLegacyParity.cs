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

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>> ListPricingSystemParameterValuesLegacyAsync(
        int companyId, int? parameterId = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        await EnsureDefaultPricingSystemParametersSeededAsync(companyId, ct);

        var query =
            from v in _dbContext.PricingSystemParameterValueRecords.AsNoTracking()
            join p in _dbContext.PricingSystemParameterExtendedRecords.AsNoTracking()
                on v.PricingSystemParameterId equals p.Id
            where v.CompanyId == companyId && !v.IsDeleted && v.StatusReg == 1 && !p.IsDeleted
            select new PricingSystemParameterValueLegacyDto(
                v.Id, v.CompanyId, v.PricingSystemParameterId, p.Code, p.Name,
                v.StartEffectiveDateUtc, v.Value, v.Reference, v.StatusReg);

        if (parameterId.HasValue && parameterId.Value > 0)
            query = query.Where(x => x.PricingSystemParameterId == parameterId.Value);

        var rows = await query.OrderBy(x => x.ParameterCode).ThenByDescending(x => x.StartEffectiveDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>> GetPricingSystemParameterValueHistoryLegacyAsync(
        int companyId, int parameterId, CancellationToken ct = default)
    {
        if (companyId <= 0 || parameterId <= 0)
            return Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>.Failure("CompanyId y ParameterId son obligatorios.", "VALIDATION_ERROR");

        await EnsureDefaultPricingSystemParametersSeededAsync(companyId, ct);

        var rows = await (
            from v in _dbContext.PricingSystemParameterValueRecords.AsNoTracking()
            join p in _dbContext.PricingSystemParameterExtendedRecords.AsNoTracking()
                on v.PricingSystemParameterId equals p.Id
            where v.CompanyId == companyId && v.PricingSystemParameterId == parameterId && !v.IsDeleted && v.StatusReg == 1 && !p.IsDeleted
            orderby v.StartEffectiveDateUtc descending, v.Id descending
            select new PricingSystemParameterValueLegacyDto(
                v.Id, v.CompanyId, v.PricingSystemParameterId, p.Code, p.Name,
                v.StartEffectiveDateUtc, v.Value, v.Reference, v.StatusReg)
        ).ToListAsync(ct);

        return Result<IReadOnlyList<PricingSystemParameterValueLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingSystemParameterValueLegacyDto>> SavePricingSystemParameterValueLegacyAsync(
        SavePricingSystemParameterValueLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.PricingSystemParameterId <= 0)
            return Result<PricingSystemParameterValueLegacyDto>.Failure("CompanyId y PricingSystemParameterId son obligatorios.", "VALIDATION_ERROR");
        if (request.Value <= 0m)
            return Result<PricingSystemParameterValueLegacyDto>.Failure("Ingrese un valor mayor a 0", "INVALID_VALUE");

        var param = await _dbContext.PricingSystemParameterExtendedRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.PricingSystemParameterId && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
        if (param is null)
            return Result<PricingSystemParameterValueLegacyDto>.Failure($"Parámetro sistema #{request.PricingSystemParameterId} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var effectiveDate = request.StartEffectiveDateUtc?.Date ?? now.Date;
        var reference = request.Reference?.Trim() ?? string.Empty;

        PricingSystemParameterValueRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.PricingSystemParameterValueRecords
                .FirstOrDefaultAsync(v => v.Id == request.Id && v.CompanyId == request.CompanyId && !v.IsDeleted, ct);
            if (existing is null)
                return Result<PricingSystemParameterValueLegacyDto>.Failure($"Valor #{request.Id} no encontrado.", "NOT_FOUND");

            existing.PricingSystemParameterId = param.Id;
            existing.StartEffectiveDateUtc = effectiveDate;
            existing.Value = request.Value;
            existing.Reference = reference;
            existing.StatusReg = 1;
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;
            entity = existing;
        }
        else
        {
            entity = new PricingSystemParameterValueRecord
            {
                CompanyId = request.CompanyId,
                PricingSystemParameterId = param.Id,
                StartEffectiveDateUtc = effectiveDate,
                Value = request.Value,
                Reference = reference,
                StatusReg = 1,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.PricingSystemParameterValueRecords.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PricingSystemParameterValueLegacyDto>.Success(new PricingSystemParameterValueLegacyDto(
            entity.Id, entity.CompanyId, entity.PricingSystemParameterId, param.Code, param.Name,
            entity.StartEffectiveDateUtc, entity.Value, entity.Reference, entity.StatusReg));
    }

    public async Task<Result<string>> DeletePricingSystemParameterValueLegacyAsync(
        int companyId, int id, string? user = null, CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingSystemParameterValueRecords
            .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted && v.StatusReg == 1, ct);
        if (entity is null)
            return Result<string>.Failure($"Valor #{id} no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado con exito");
    }

    public Task<Result<PricingTariffPerKmCatalogsLegacyDto>> GetPricingTariffPerKmCatalogsLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<PricingTariffPerKmCatalogsLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR"));

        var catalog = new PricingTariffPerKmCatalogsLegacyDto(
            TripTypes: [new(1, "LOCAL", "Local"), new(2, "FORANEO", "Foráneo"), new(3, "DEDICADO", "Dedicado")],
            CargoTypes: [new(1, "GENERAL", "Carga General"), new(2, "REFRIGERADO", "Refrigerado"), new(3, "HAZMAT", "Material Peligroso"), new(4, "AUTOMOTRIZ", "Automotriz")],
            TripModalities: [new(1, "SENCILLO", "Sencillo"), new(2, "FULL", "Full Doble Remolque")]);
        return Task.FromResult(Result<PricingTariffPerKmCatalogsLegacyDto>.Success(catalog));
    }

    public async Task<Result<IReadOnlyList<PricingTariffPerKmLegacyDto>>> ListPricingTariffsPerKmLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PricingTariffPerKmLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _dbContext.PricingTariffPerKmRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.StatusReg == 1)
            .OrderBy(t => t.TripTypeName).ThenBy(t => t.CargoTypeName).ThenBy(t => t.TripModalityName)
            .Select(t => MapTariffDto(t))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PricingTariffPerKmLegacyDto>>.Success(rows);
    }

    public async Task<Result<PricingTariffPerKmLegacyDto>> SavePricingTariffPerKmLegacyAsync(
        SavePricingTariffPerKmLegacyRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.TripTypeId <= 0 || request.CargoTypeId <= 0 || request.TripModalityId <= 0)
            return Result<PricingTariffPerKmLegacyDto>.Failure("Seleccione Tipo Viaje, Tipo Carga y Modalidad válidos.", "VALIDATION_ERROR");
        if (request.PricePerKm < 0m || request.DriverPayPerKm < 0m || request.FixedPay < 0m || request.PercentagePay < 0m || request.PercentagePay > 100m)
            return Result<PricingTariffPerKmLegacyDto>.Failure("Los montos y porcentajes deben ser válidos (>= 0).", "VALIDATION_ERROR");

        bool duplicate = await _dbContext.PricingTariffPerKmRecords
            .AsNoTracking()
            .AnyAsync(t => t.CompanyId == request.CompanyId && !t.IsDeleted && t.StatusReg == 1
                        && t.TripTypeId == request.TripTypeId && t.CargoTypeId == request.CargoTypeId
                        && t.TripModalityId == request.TripModalityId && t.Id != request.Id, ct);
        if (duplicate)
            return Result<PricingTariffPerKmLegacyDto>.Failure("Ya existe una tarifa configurada para esa combinación.", "DUPLICATE_TARIFF");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var tripName = string.IsNullOrWhiteSpace(request.TripTypeName) ? $"TIPO-{request.TripTypeId}" : request.TripTypeName.Trim();
        var cargoName = string.IsNullOrWhiteSpace(request.CargoTypeName) ? $"CARGA-{request.CargoTypeId}" : request.CargoTypeName.Trim();
        var modName = string.IsNullOrWhiteSpace(request.TripModalityName) ? $"MOD-{request.TripModalityId}" : request.TripModalityName.Trim();

        PricingTariffPerKmRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.PricingTariffPerKmRecords
                .FirstOrDefaultAsync(t => t.Id == request.Id && t.CompanyId == request.CompanyId && !t.IsDeleted, ct);
            if (existing is null)
                return Result<PricingTariffPerKmLegacyDto>.Failure($"Tarifa #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new PricingTariffPerKmRecord { CompanyId = request.CompanyId, StatusReg = 1, CreatedBy = actor, CreatedAtUtc = now };
            _dbContext.PricingTariffPerKmRecords.Add(entity);
        }

        entity.TripTypeId = request.TripTypeId;
        entity.TripTypeName = tripName;
        entity.CargoTypeId = request.CargoTypeId;
        entity.CargoTypeName = cargoName;
        entity.TripModalityId = request.TripModalityId;
        entity.TripModalityName = modName;
        entity.PricePerKm = request.PricePerKm;
        entity.DriverPayPerKm = request.DriverPayPerKm;
        entity.FixedPay = request.FixedPay;
        entity.PercentagePay = request.PercentagePay;
        entity.StatusReg = 1;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PricingTariffPerKmLegacyDto>.Success(MapTariffDto(entity));
    }

    public async Task<Result<string>> DeletePricingTariffPerKmLegacyAsync(
        int companyId, int id, string? user = null, CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador y empresa son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PricingTariffPerKmRecords
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted && t.StatusReg == 1, ct);
        if (entity is null)
            return Result<string>.Failure($"Tarifa #{id} no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.StatusReg = 4;
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Eliminado con exito");
    }

    private static PricingTariffPerKmLegacyDto MapTariffDto(PricingTariffPerKmRecord t) => new(
        t.Id, t.CompanyId, t.TripTypeId, t.TripTypeName, t.CargoTypeId, t.CargoTypeName,
        t.TripModalityId, t.TripModalityName, t.PricePerKm, t.DriverPayPerKm, t.FixedPay, t.PercentagePay, t.StatusReg);
}
