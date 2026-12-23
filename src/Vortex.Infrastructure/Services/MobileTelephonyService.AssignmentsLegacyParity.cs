using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    public async Task<Result<MobileTelephonyAssignmentDto>> GetAssignmentByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonyAssignmentDto>.Failure("Empresa e identificador de asignación son obligatorios.");

        var assignment = await _dbContext.MobileTelephonyAssignments.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return assignment is null
            ? Result<MobileTelephonyAssignmentDto>.Failure($"Asignación {id} no encontrada.")
            : Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<MobileTelephonyAssignmentDto>> SaveAssignmentLegacyAsync(
        SaveMobileTelephonyAssignmentLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new SaveMobileTelephonyAssignmentLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MobileTelephonyAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        string employeeName = string.Empty;
        if (request.EmployeeId.HasValue && request.EmployeeId.Value > 0)
        {
            var emp = await _dbContext.Employees.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId.Value && e.CompanyId == request.CompanyId && !e.IsDeleted, cancellationToken);
            if (emp is null)
                return Result<MobileTelephonyAssignmentDto>.Failure($"Trabajador {request.EmployeeId.Value} no encontrado.");
            employeeName = emp.FullName;
        }

        string utilityEco = string.Empty;
        if (request.UtilityVehicleId.HasValue && request.UtilityVehicleId.Value > 0)
        {
            var unit = await _dbContext.Units.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.UtilityVehicleId.Value && u.CompanyId == request.CompanyId && !u.IsDeleted, cancellationToken);
            if (unit is null)
                return Result<MobileTelephonyAssignmentDto>.Failure($"Unidad utilitaria {request.UtilityVehicleId.Value} no encontrada.");
            utilityEco = unit.EconomicNumber;
        }

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        MobileTelephonyAssignment entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.MobileTelephonyAssignments
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);
            if (existing is null)
                return Result<MobileTelephonyAssignmentDto>.Failure($"Asignación {request.Id} no encontrada.");
            entity = existing;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = now;
        }
        else
        {
            entity = new MobileTelephonyAssignment
            {
                CompanyId = request.CompanyId,
                AssignmentFolio = $"RESG-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                DigitalBailmentToken = Guid.NewGuid().ToString("N").ToUpperInvariant(),
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.MobileTelephonyAssignments.Add(entity);
        }

        var swapResult = await ReconcileAssignmentDeviceAndChipAsync(entity, request, actor, now, cancellationToken);
        if (!swapResult.IsSuccess)
            return Result<MobileTelephonyAssignmentDto>.Failure(swapResult.Error!);

        entity.EmployeeId = request.EmployeeId;
        entity.EmployeeFullName = employeeName;
        entity.AssignedToThirdParty = request.AssignedToThirdParty;
        entity.ThirdPartySpecification = request.ThirdPartySpecification?.Trim();
        entity.UtilityVehicleId = request.UtilityVehicleId;
        entity.UtilityVehicleEconomicNumber = utilityEco;
        entity.AssignmentDateUtc = request.AssignmentDateUtc ?? (entity.AssignmentDateUtc == default ? now : entity.AssignmentDateUtc);
        if (!string.IsNullOrWhiteSpace(request.Status))
            entity.Status = request.Status.Trim().ToUpperInvariant();
        entity.Notes = request.Notes?.Trim() ?? entity.Notes;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(entity));
    }

    public async Task<Result<string>> DetachDeviceFromAssignmentLegacyAsync(
        int companyId,
        int assignmentId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<string>.Failure("Empresa y asignación son obligatorios.");

        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (assignment is null)
            return Result<string>.Failure($"Asignación {assignmentId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        if (assignment.DeviceId.HasValue)
        {
            var device = await _dbContext.MobileTelephonyDevices
                .FirstOrDefaultAsync(d => d.Id == assignment.DeviceId.Value && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);
            if (device is not null)
            {
                device.Status = "DISPONIBLE";
                device.UpdatedBy = actor;
                device.UpdatedAtUtc = now;
            }
        }

        assignment.DeviceId = null;
        assignment.DeviceModelAndImei = string.Empty;
        assignment.UpdatedBy = actor;
        assignment.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Equipo desvinculado de la asignación y marcado como DISPONIBLE.");
    }

    public async Task<Result<string>> DetachChipFromAssignmentLegacyAsync(
        int companyId,
        int assignmentId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<string>.Failure("Empresa y asignación son obligatorios.");

        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (assignment is null)
            return Result<string>.Failure($"Asignación {assignmentId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        if (assignment.SimChipId.HasValue)
        {
            var chip = await _dbContext.MobileTelephonySimChips
                .FirstOrDefaultAsync(c => c.Id == assignment.SimChipId.Value && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);
            if (chip is not null)
            {
                chip.Status = "DISPONIBLE";
                chip.UpdatedBy = actor;
                chip.UpdatedAtUtc = now;
            }
        }

        assignment.SimChipId = null;
        assignment.SimChipPhoneNumber = string.Empty;
        assignment.UpdatedBy = actor;
        assignment.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Chip SIM desvinculado de la asignación y marcado como DISPONIBLE.");
    }

    public async Task<Result<string>> DeleteAssignmentLegacyAsync(
        int companyId,
        int assignmentId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<string>.Failure("Empresa y asignación son obligatorios.");

        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(a => a.Id == assignmentId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (assignment is null)
            return Result<string>.Failure($"Asignación {assignmentId} no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        if (assignment.DeviceId.HasValue)
        {
            var device = await _dbContext.MobileTelephonyDevices.FirstOrDefaultAsync(d => d.Id == assignment.DeviceId.Value && d.CompanyId == companyId, cancellationToken);
            if (device is not null)
            {
                device.Status = "DISPONIBLE";
                device.UpdatedBy = actor;
                device.UpdatedAtUtc = now;
            }
        }

        if (assignment.SimChipId.HasValue)
        {
            var chip = await _dbContext.MobileTelephonySimChips.FirstOrDefaultAsync(c => c.Id == assignment.SimChipId.Value && c.CompanyId == companyId, cancellationToken);
            if (chip is not null)
            {
                chip.Status = "DISPONIBLE";
                chip.UpdatedBy = actor;
                chip.UpdatedAtUtc = now;
            }
        }

        var links = await _dbContext.MobileTelephonyAssignmentAccessories
            .Where(l => l.CompanyId == companyId && l.AssignmentId == assignmentId && !l.IsDeleted)
            .ToListAsync(cancellationToken);
        var accessoryIds = links.Select(l => l.AccessoryId).Distinct().ToList();
        var accessories = accessoryIds.Count == 0
            ? new Dictionary<int, MobileTelephonyAccessory>()
            : await _dbContext.MobileTelephonyAccessories.Where(a => a.CompanyId == companyId && accessoryIds.Contains(a.Id)).ToDictionaryAsync(a => a.Id, cancellationToken);

        foreach (var link in links)
        {
            link.Status = "ELIMINADO";
            link.IsDeleted = true;
            link.DeletedBy = actor;
            link.DeletedAtUtc = now;
            if (accessories.TryGetValue(link.AccessoryId, out var acc))
            {
                acc.Status = "DISPONIBLE";
                acc.CurrentAssignmentId = null;
                acc.UpdatedBy = actor;
                acc.UpdatedAtUtc = now;
            }
        }

        assignment.Status = "ELIMINADO";
        assignment.IsDeleted = true;
        assignment.DeletedBy = actor;
        assignment.DeletedAtUtc = now;
        assignment.UpdatedBy = actor;
        assignment.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Asignación de telefonía eliminada y recursos liberados.");
    }

    private async Task<Result<bool>> ReconcileAssignmentDeviceAndChipAsync(
        MobileTelephonyAssignment entity,
        SaveMobileTelephonyAssignmentLegacyRequest request,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        if (entity.DeviceId != request.DeviceId)
        {
            if (entity.DeviceId.HasValue)
            {
                var oldDevice = await _dbContext.MobileTelephonyDevices.FirstOrDefaultAsync(d => d.Id == entity.DeviceId.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);
                if (oldDevice is not null)
                {
                    oldDevice.Status = "DISPONIBLE";
                    oldDevice.UpdatedBy = actor;
                    oldDevice.UpdatedAtUtc = now;
                }
            }

            if (request.DeviceId.HasValue && request.DeviceId.Value > 0)
            {
                var newDevice = await _dbContext.MobileTelephonyDevices.FirstOrDefaultAsync(d => d.Id == request.DeviceId.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);
                if (newDevice is null)
                    return Result<bool>.Failure($"Equipo {request.DeviceId.Value} no encontrado.");
                if (newDevice.Status != "DISPONIBLE")
                    return Result<bool>.Failure($"El equipo {newDevice.Brand} {newDevice.Model} no está DISPONIBLE ({newDevice.Status}).");

                newDevice.Status = "ASIGNADO";
                newDevice.UpdatedBy = actor;
                newDevice.UpdatedAtUtc = now;
                entity.DeviceId = newDevice.Id;
                entity.DeviceModelAndImei = $"{newDevice.Brand} {newDevice.Model} ({newDevice.Imei})";
            }
            else
            {
                entity.DeviceId = null;
                entity.DeviceModelAndImei = string.Empty;
            }
        }

        if (entity.SimChipId != request.SimChipId)
        {
            if (entity.SimChipId.HasValue)
            {
                var oldChip = await _dbContext.MobileTelephonySimChips.FirstOrDefaultAsync(c => c.Id == entity.SimChipId.Value && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
                if (oldChip is not null)
                {
                    oldChip.Status = "DISPONIBLE";
                    oldChip.UpdatedBy = actor;
                    oldChip.UpdatedAtUtc = now;
                }
            }

            if (request.SimChipId.HasValue && request.SimChipId.Value > 0)
            {
                var newChip = await _dbContext.MobileTelephonySimChips.FirstOrDefaultAsync(c => c.Id == request.SimChipId.Value && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
                if (newChip is null)
                    return Result<bool>.Failure($"Chip SIM {request.SimChipId.Value} no encontrado.");
                if (newChip.Status != "DISPONIBLE")
                    return Result<bool>.Failure($"El chip SIM {newChip.PhoneNumber} no está DISPONIBLE ({newChip.Status}).");

                newChip.Status = "ASIGNADO";
                newChip.UpdatedBy = actor;
                newChip.UpdatedAtUtc = now;
                entity.SimChipId = newChip.Id;
                entity.SimChipPhoneNumber = newChip.PhoneNumber;
            }
            else
            {
                entity.SimChipId = null;
                entity.SimChipPhoneNumber = string.Empty;
            }
        }

        return Result<bool>.Success(true);
    }
}
