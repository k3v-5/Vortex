using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    #region Asignaciones / Resguardos

    public async Task<Result<IEnumerable<MobileTelephonyAssignmentDto>>> GetAssignmentsAsync(
        string? status = null,
        int? employeeId = null,
        CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.MobileTelephonyAssignments
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        if (employeeId.HasValue)
        {
            query = query.Where(x => x.EmployeeId == employeeId.Value);
        }

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => MapToAssignmentDto(x))
            .ToListAsync(ct);

        return Result<IEnumerable<MobileTelephonyAssignmentDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyAssignmentDto>> GetAssignmentByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (assignment == null)
        {
            return Result<MobileTelephonyAssignmentDto>.Failure($"Asignación con ID {id} no encontrada.");
        }

        return Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<MobileTelephonyAssignmentDto>> CreateAssignmentAsync(CreateMobileTelephonyAssignmentDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonyAssignmentDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var policy = _policyProvider.GetPolicy<IMobileTelephonyPolicy>(companyId);

        MobileTelephonyDevice? device = null;
        if (dto.DeviceId.HasValue)
        {
            device = await _dbContext.MobileTelephonyDevices
                .FirstOrDefaultAsync(x => x.Id == dto.DeviceId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (device == null)
            {
                return Result<MobileTelephonyAssignmentDto>.Failure($"Dispositivo con ID {dto.DeviceId.Value} no encontrado.");
            }
        }

        MobileTelephonySimChip? chip = null;
        if (dto.SimChipId.HasValue)
        {
            chip = await _dbContext.MobileTelephonySimChips
                .FirstOrDefaultAsync(x => x.Id == dto.SimChipId.Value && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (chip == null)
            {
                return Result<MobileTelephonyAssignmentDto>.Failure($"Chip SIM con ID {dto.SimChipId.Value} no encontrado.");
            }
        }

        if (device != null)
        {
            var (isAllowed, reason) = policy.ValidateDeviceAssignment(device, chip);
            if (!isAllowed)
            {
                return Result<MobileTelephonyAssignmentDto>.Failure($"Asignación rechazada por política corporativa: {reason}");
            }
        }
        else if (chip != null && chip.Status != "DISPONIBLE")
        {
            return Result<MobileTelephonyAssignmentDto>.Failure($"El chip telefónico {chip.PhoneNumber} no está disponible (Estatus: {chip.Status}).");
        }

        var currentYear = DateTime.UtcNow.Year;
        var seq = await _dbContext.MobileTelephonyAssignments
            .CountAsync(x => x.CompanyId == companyId && x.AssignmentFolio.StartsWith($"TEL-{currentYear}-"), ct) + 1;
        var folio = $"TEL-{currentYear}-{seq:D4}";

        var assignment = new MobileTelephonyAssignment
        {
            CompanyId = companyId,
            AssignmentFolio = folio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName?.Trim() ?? string.Empty,
            SimChipId = dto.SimChipId,
            SimChipPhoneNumber = chip?.PhoneNumber ?? string.Empty,
            DeviceId = dto.DeviceId,
            DeviceModelAndImei = device != null ? $"{device.Brand} {device.Model} ({device.Imei})" : string.Empty,
            AssignedToThirdParty = dto.AssignedToThirdParty,
            ThirdPartySpecification = dto.ThirdPartySpecification?.Trim(),
            UtilityVehicleId = dto.UtilityVehicleId,
            UtilityVehicleEconomicNumber = dto.UtilityVehicleEconomicNumber?.Trim(),
            AssignmentDateUtc = DateTime.UtcNow,
            Status = "ACTIVO",
            DigitalBailmentToken = string.IsNullOrWhiteSpace(dto.DigitalBailmentToken) ? Guid.NewGuid().ToString("N")[..16].ToUpperInvariant() : dto.DigitalBailmentToken.Trim(),
            DriverSignatureUrl = dto.DriverSignatureUrl,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        if (device != null)
        {
            device.Status = "ASIGNADO";
            device.UpdatedAtUtc = DateTime.UtcNow;
            device.UpdatedBy = "SYSTEM";
        }

        if (chip != null)
        {
            chip.Status = "ASIGNADO";
            chip.UpdatedAtUtc = DateTime.UtcNow;
            chip.UpdatedBy = "SYSTEM";
        }

        _dbContext.MobileTelephonyAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Asignación de telefonía {Folio} registrada para empleado {Emp}", assignment.AssignmentFolio, assignment.EmployeeFullName);
        return Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<MobileTelephonyAssignmentDto>> ProcessReturnAsync(int id, ProcessAssignmentReturnDto dto, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (assignment == null)
        {
            return Result<MobileTelephonyAssignmentDto>.Failure($"Asignación con ID {id} no encontrada.");
        }

        if (assignment.Status != "ACTIVO")
        {
            return Result<MobileTelephonyAssignmentDto>.Failure($"La asignación {assignment.AssignmentFolio} ya fue concluida previamente (Estatus: {assignment.Status}).");
        }

        assignment.Status = "DEVUELTO";
        assignment.ReturnDateUtc = DateTime.UtcNow;
        assignment.ReturnCondition = string.IsNullOrWhiteSpace(dto.ReturnCondition) ? "BUENO" : dto.ReturnCondition.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            assignment.Notes = string.IsNullOrWhiteSpace(assignment.Notes)
                ? dto.Notes
                : $"{assignment.Notes} | Retorno: {dto.Notes}";
        }
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = "SYSTEM";

        if (assignment.DeviceId.HasValue)
        {
            var device = await _dbContext.MobileTelephonyDevices
                .FirstOrDefaultAsync(x => x.Id == assignment.DeviceId.Value && x.CompanyId == companyId, ct);
            if (device != null)
            {
                device.Status = "DISPONIBLE";
                device.UpdatedAtUtc = DateTime.UtcNow;
                device.UpdatedBy = "SYSTEM";
            }
        }

        if (assignment.SimChipId.HasValue)
        {
            var chip = await _dbContext.MobileTelephonySimChips
                .FirstOrDefaultAsync(x => x.Id == assignment.SimChipId.Value && x.CompanyId == companyId, ct);
            if (chip != null)
            {
                chip.Status = "DISPONIBLE";
                chip.UpdatedAtUtc = DateTime.UtcNow;
                chip.UpdatedBy = "SYSTEM";
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Asignación {Folio} devuelta con condición {Condition}", assignment.AssignmentFolio, assignment.ReturnCondition);
        return Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    public async Task<Result<MobileTelephonyAssignmentDto>> ReportLossOrDamageAsync(int id, ReportLossOrDamageDto dto, CancellationToken ct = default)
    {
        var validator = new ReportLossOrDamageDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyAssignmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var assignment = await _dbContext.MobileTelephonyAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (assignment == null)
        {
            return Result<MobileTelephonyAssignmentDto>.Failure($"Asignación con ID {id} no encontrada.");
        }

        var policy = _policyProvider.GetPolicy<IMobileTelephonyPolicy>(companyId);

        decimal commercialValue = 0m;
        MobileTelephonyDevice? device = null;
        if (assignment.DeviceId.HasValue)
        {
            device = await _dbContext.MobileTelephonyDevices
                .FirstOrDefaultAsync(x => x.Id == assignment.DeviceId.Value && x.CompanyId == companyId, ct);
            if (device != null)
            {
                commercialValue = device.CommercialValue;
                device.Status = dto.Status == "EXTRAVIADO_ROBADO" ? "EXTRAVIO_ROBO" : "EN_REPARACION";
                device.UpdatedAtUtc = DateTime.UtcNow;
                device.UpdatedBy = "SYSTEM";
            }
        }

        if (assignment.SimChipId.HasValue && dto.Status == "EXTRAVIADO_ROBADO")
        {
            var chip = await _dbContext.MobileTelephonySimChips
                .FirstOrDefaultAsync(x => x.Id == assignment.SimChipId.Value && x.CompanyId == companyId, ct);
            if (chip != null)
            {
                chip.Status = "SUSPENDIDO_TEMPORAL";
                chip.UpdatedAtUtc = DateTime.UtcNow;
                chip.UpdatedBy = "SYSTEM";
            }
        }

        decimal deduction = policy.CalculateLossDamageDeduction(
            commercialValue,
            dto.HasPoliceReport,
            dto.IsNegligentDamage,
            dto.EmployeeMonthlySalary);

        assignment.Status = dto.Status;
        assignment.DeductionAmountPayroll = deduction;
        assignment.DeductionReason = dto.DeductionReason ?? $"Incidencia: {dto.Status}. Descuento LFT Art. 110.";
        if (!string.IsNullOrWhiteSpace(dto.Notes))
        {
            assignment.Notes = string.IsNullOrWhiteSpace(assignment.Notes)
                ? dto.Notes
                : $"{assignment.Notes} | Reporte: {dto.Notes}";
        }
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogWarning("Incidencia reportada en asignación {Folio}: {Status}. Deducción calculada: ${Deduction} MXN", assignment.AssignmentFolio, assignment.Status, deduction);
        return Result<MobileTelephonyAssignmentDto>.Success(MapToAssignmentDto(assignment));
    }

    #endregion
}
