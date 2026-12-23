using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetAccessoryAndEquipmentService
{
    public async Task<IReadOnlyList<EquipmentAssignmentConfigurationDto>> GetEquipmentConfigurationsAsync(
        long companyId,
        long assignmentId,
        CancellationToken ct = default)
    {
        var items = await _dbContext.EquipmentAssignmentConfigurations
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && c.AssignmentId == assignmentId)
            .OrderBy(c => c.StartDate)
            .Select(c => new EquipmentAssignmentConfigurationDto(
                c.Id,
                c.CompanyId,
                c.AssignmentId,
                c.WorkerId,
                c.WorkerName,
                c.StartDate,
                c.ScheduleType,
                c.ScheduleValue,
                c.CreatedAtUtc))
            .ToListAsync(ct);

        return items;
    }

    public async Task<Result<EquipmentAssignmentConfigurationDto>> GetEquipmentConfigurationByIdAsync(
        long companyId,
        long id,
        CancellationToken ct = default)
    {
        var config = await _dbContext.EquipmentAssignmentConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id, ct);

        if (config == null)
            return Result<EquipmentAssignmentConfigurationDto>.Failure($"No se encontró la configuración con identificador {id}.");

        return Result<EquipmentAssignmentConfigurationDto>.Success(new EquipmentAssignmentConfigurationDto(
            config.Id,
            config.CompanyId,
            config.AssignmentId,
            config.WorkerId,
            config.WorkerName,
            config.StartDate,
            config.ScheduleType,
            config.ScheduleValue,
            config.CreatedAtUtc));
    }

    public async Task<Result<EquipmentAssignmentConfigurationDto>> SaveEquipmentConfigurationAsync(
        long companyId,
        SaveEquipmentConfigurationRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request == null)
            return Result<EquipmentAssignmentConfigurationDto>.Failure("No se pudo obtener la información del evento.");

        if (request.WorkerId <= 0)
            return Result<EquipmentAssignmentConfigurationDto>.Failure("Debe seleccionar un trabajador.");

        if (request.StartDate == default)
            return Result<EquipmentAssignmentConfigurationDto>.Failure("Debe ingresar una fecha de inicio válida.");

        var type = request.ScheduleType?.Trim().ToUpperInvariant() ?? string.Empty;
        if (type != "DIARIO" && type != "SEMANAL" && type != "MENSUAL")
            return Result<EquipmentAssignmentConfigurationDto>.Failure("La configuración debe ser Diaria, Semanal o Mensual.");

        var val = request.ScheduleValue?.Trim() ?? string.Empty;
        if (type == "DIARIO")
        {
            if (string.IsNullOrWhiteSpace(val) ||
                !DateTime.TryParseExact(val, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                return Result<EquipmentAssignmentConfigurationDto>.Failure("Debe ingresar una hora válida en formato HH:mm.");
            }
        }
        else if (type == "SEMANAL")
        {
            if (!int.TryParse(val, out int dia) || dia < 1 || dia > 7)
            {
                return Result<EquipmentAssignmentConfigurationDto>.Failure("Debe seleccionar un día de la semana válido.");
            }
        }
        else if (type == "MENSUAL")
        {
            if (!int.TryParse(val, out int mes) || mes < 1 || mes > 12)
            {
                return Result<EquipmentAssignmentConfigurationDto>.Failure("Debe seleccionar un mes válido.");
            }
        }

        var duplicateExists = await _dbContext.EquipmentAssignmentConfigurations
            .AnyAsync(c => c.CompanyId == companyId &&
                           c.AssignmentId == request.AssignmentId &&
                           c.ScheduleType == type &&
                           c.ScheduleValue == val &&
                           (!request.Id.HasValue || c.Id != request.Id.Value), ct);

        if (duplicateExists)
            return Result<EquipmentAssignmentConfigurationDto>.Failure("La configuración ya existe, favor de utilizar una diferente.");

        EquipmentAssignmentConfiguration config;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var existing = await _dbContext.EquipmentAssignmentConfigurations
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id.Value, ct);

            if (existing == null)
                return Result<EquipmentAssignmentConfigurationDto>.Failure($"No se encontró la configuración con identificador {request.Id.Value}.");

            existing.WorkerId = request.WorkerId;
            existing.WorkerName = request.WorkerName.Trim();
            existing.StartDate = request.StartDate;
            existing.ScheduleType = type;
            existing.ScheduleValue = val;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = user;
            config = existing;
        }
        else
        {
            config = new EquipmentAssignmentConfiguration
            {
                CompanyId = companyId,
                AssignmentId = request.AssignmentId,
                WorkerId = request.WorkerId,
                WorkerName = request.WorkerName.Trim(),
                StartDate = request.StartDate,
                ScheduleType = type,
                ScheduleValue = val,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            await _dbContext.EquipmentAssignmentConfigurations.AddAsync(config, ct);
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<EquipmentAssignmentConfigurationDto>.Success(new EquipmentAssignmentConfigurationDto(
            config.Id,
            config.CompanyId,
            config.AssignmentId,
            config.WorkerId,
            config.WorkerName,
            config.StartDate,
            config.ScheduleType,
            config.ScheduleValue,
            config.CreatedAtUtc));
    }

    public async Task<Result<bool>> DeleteEquipmentConfigurationAsync(
        long companyId,
        long id,
        string user,
        CancellationToken ct = default)
    {
        var config = await _dbContext.EquipmentAssignmentConfigurations
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id, ct);

        if (config == null)
            return Result<bool>.Failure($"No se encontró la configuración con identificador {id}.");

        config.IsDeleted = true;
        config.DeletedAtUtc = DateTime.UtcNow;
        config.DeletedBy = user;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
