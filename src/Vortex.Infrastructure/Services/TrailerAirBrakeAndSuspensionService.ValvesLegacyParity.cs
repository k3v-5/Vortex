using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TrailerAirBrakeAndSuspensionService
{
    public async Task<Result<PneumaticValveConfigDto>> GetPneumaticValveByIdLegacyAsync(
        long companyId,
        long id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
        {
            return Result<PneumaticValveConfigDto>.Failure("Empresa e identificador de válvula requeridos.");
        }

        var entity = await _dbContext.PneumaticValveConfigs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == id, ct);

        if (entity is null)
        {
            return Result<PneumaticValveConfigDto>.Failure("Configuración de válvula neumática no encontrada.");
        }

        return Result<PneumaticValveConfigDto>.Success(MapPneumaticValveDto(entity));
    }

    public async Task<Result<PneumaticValveConfigDto>> SavePneumaticValveLegacyAsync(
        SavePneumaticValveLegacyRequest request,
        CancellationToken ct = default)
    {
        var validator = new SavePneumaticValveLegacyRequestValidator();
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            return Result<PneumaticValveConfigDto>.Failure(validation.Errors[0].ErrorMessage);
        }

        var normalizedCode = request.ValveCode.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var utcNow = DateTime.UtcNow;

        var duplicateExists = await _dbContext.PneumaticValveConfigs
            .IgnoreQueryFilters()
            .AnyAsync(v => !v.IsDeleted
                && v.CompanyId == request.CompanyId
                && v.ValveCode.ToUpper() == normalizedCode
                && v.Id != request.Id, ct);

        if (duplicateExists)
        {
            return Result<PneumaticValveConfigDto>.Failure(
                $"Ya existe una válvula neumática con el código '{normalizedCode}' para esta empresa.");
        }

        PneumaticValveConfig entity;
        string action;

        if (request.Id > 0)
        {
            entity = await _dbContext.PneumaticValveConfigs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == request.CompanyId && v.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
            {
                return Result<PneumaticValveConfigDto>.Failure("Configuración de válvula neumática no encontrada.");
            }

            entity.ValveCode = normalizedCode;
            entity.ValveType = request.ValveType.Trim();
            entity.Manufacturer = request.Manufacturer.Trim();
            entity.PartNumber = request.PartNumber.Trim().ToUpperInvariant();
            entity.OperatingPressurePsi = request.OperatingPressurePsi;
            entity.RelayCrackPressurePsi = request.RelayCrackPressurePsi;
            entity.AbsBlinkCode = request.AbsBlinkCode?.Trim();
            entity.Status = string.IsNullOrWhiteSpace(request.Status) ? entity.Status : request.Status.Trim().ToUpperInvariant();
            entity.LastServiceDate = request.LastServiceDate ?? entity.LastServiceDate;
            entity.Notes = request.Notes?.Trim();
            entity.UpdatedAtUtc = utcNow;
            entity.UpdatedBy = actor;
            action = "UPDATE_VALVE";
        }
        else
        {
            entity = new PneumaticValveConfig
            {
                CompanyId = request.CompanyId,
                ValveCode = normalizedCode,
                ValveType = request.ValveType.Trim(),
                Manufacturer = request.Manufacturer.Trim(),
                PartNumber = request.PartNumber.Trim().ToUpperInvariant(),
                OperatingPressurePsi = request.OperatingPressurePsi,
                RelayCrackPressurePsi = request.RelayCrackPressurePsi,
                AbsBlinkCode = request.AbsBlinkCode?.Trim(),
                Status = string.IsNullOrWhiteSpace(request.Status) ? "OPERATIVA" : request.Status.Trim().ToUpperInvariant(),
                LastServiceDate = request.LastServiceDate,
                Notes = request.Notes?.Trim(),
                CreatedBy = actor,
                CreatedAtUtc = utcNow
            };
            _dbContext.PneumaticValveConfigs.Add(entity);
            action = "CREATE_VALVE";
        }

        await _dbContext.SaveChangesAsync(ct);

        _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
        {
            CompanyId = request.CompanyId,
            EntityName = nameof(PneumaticValveConfig),
            EntityId = entity.Id,
            Action = action,
            TrailerNumber = normalizedCode,
            PerformedBy = actor,
            TimestampUtc = utcNow,
            Details = $"ValveType={entity.ValveType}; Psi={entity.OperatingPressurePsi:N2}; RelayCrack={entity.RelayCrackPressurePsi:N2}",
            CreatedBy = actor,
            CreatedAtUtc = utcNow
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<PneumaticValveConfigDto>.Success(MapPneumaticValveDto(entity));
    }

    public async Task<Result<string>> DeletePneumaticValveLegacyAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
        {
            return Result<string>.Failure("Empresa e identificador de válvula requeridos.");
        }

        var entity = await _dbContext.PneumaticValveConfigs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(v => !v.IsDeleted && v.CompanyId == companyId && v.Id == id, ct);

        if (entity is null)
        {
            return Result<string>.Failure("Configuración de válvula neumática no encontrada.");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var utcNow = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = utcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = utcNow;
        entity.UpdatedBy = actor;

        _dbContext.TrailerBrakeAuditLogs.Add(new TrailerBrakeAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(PneumaticValveConfig),
            EntityId = entity.Id,
            Action = "DECOMMISSION_VALVE",
            TrailerNumber = entity.ValveCode,
            PerformedBy = actor,
            TimestampUtc = utcNow,
            Details = $"Baja lógica de válvula neumática {entity.ValveCode} ({entity.ValveType}).",
            CreatedBy = actor,
            CreatedAtUtc = utcNow
        });

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success($"Válvula neumática {entity.ValveCode} dada de baja correctamente.");
    }

    private static PneumaticValveConfigDto MapPneumaticValveDto(PneumaticValveConfig entity) => new(
        entity.Id,
        entity.CompanyId,
        entity.ValveCode,
        entity.ValveType,
        entity.Manufacturer,
        entity.PartNumber,
        entity.OperatingPressurePsi,
        entity.RelayCrackPressurePsi,
        entity.AbsBlinkCode,
        entity.Status,
        entity.LastServiceDate,
        entity.Notes);
}
