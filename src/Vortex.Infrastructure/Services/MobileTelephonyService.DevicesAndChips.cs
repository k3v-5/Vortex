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

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    #region Dispositivos (Smartphones, Tablets, Rugerizados)

    public async Task<Result<IEnumerable<MobileTelephonyDeviceDto>>> GetDevicesAsync(
        string? status = null,
        string? deviceType = null,
        CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.MobileTelephonyDevices
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(deviceType))
        {
            query = query.Where(x => x.DeviceType == deviceType);
        }

        var list = await query
            .OrderByDescending(x => x.Id)
            .Select(x => MapToDeviceDto(x))
            .ToListAsync(ct);

        return Result<IEnumerable<MobileTelephonyDeviceDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyDeviceDto>> GetDeviceByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var device = await _dbContext.MobileTelephonyDevices
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (device == null)
        {
            return Result<MobileTelephonyDeviceDto>.Failure($"Dispositivo móvil con ID {id} no encontrado.");
        }

        return Result<MobileTelephonyDeviceDto>.Success(MapToDeviceDto(device));
    }

    public async Task<Result<MobileTelephonyDeviceDto>> CreateDeviceAsync(CreateMobileTelephonyDeviceDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonyDeviceDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyDeviceDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var existingImei = await _dbContext.MobileTelephonyDevices
            .AnyAsync(x => x.CompanyId == companyId && x.Imei == dto.Imei && !x.IsDeleted, ct);

        if (existingImei)
        {
            return Result<MobileTelephonyDeviceDto>.Failure($"Ya existe un dispositivo registrado con el IMEI {dto.Imei}.");
        }

        var device = new MobileTelephonyDevice
        {
            CompanyId = companyId,
            Brand = dto.Brand.Trim(),
            Model = dto.Model.Trim(),
            Imei = dto.Imei.Trim(),
            SerialNumber = dto.SerialNumber.Trim(),
            InternalStorage = string.IsNullOrWhiteSpace(dto.InternalStorage) ? "64GB" : dto.InternalStorage.Trim(),
            HasSdSlot = dto.HasSdSlot,
            Processor = dto.Processor?.Trim() ?? string.Empty,
            FrontCamera = dto.FrontCamera?.Trim() ?? string.Empty,
            RearCamera = dto.RearCamera?.Trim() ?? string.Empty,
            CommercialValue = dto.CommercialValue,
            PurchaseDateUtc = dto.PurchaseDateUtc == default ? DateTime.UtcNow : dto.PurchaseDateUtc,
            Supplier = dto.Supplier?.Trim() ?? string.Empty,
            Status = "DISPONIBLE",
            DeviceType = dto.DeviceType.Trim().ToUpperInvariant(),
            OperatingSystem = string.IsNullOrWhiteSpace(dto.OperatingSystem) ? "Android 14" : dto.OperatingSystem.Trim(),
            BatteryHealthPercentage = dto.BatteryHealthPercentage,
            MacAddressWifi = dto.MacAddressWifi?.Trim() ?? string.Empty,
            MdmEnrolled = dto.MdmEnrolled,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MobileTelephonyDevices.Add(device);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Dispositivo móvil {Brand} {Model} (IMEI: {Imei}) creado con ID {Id}", device.Brand, device.Model, device.Imei, device.Id);
        return Result<MobileTelephonyDeviceDto>.Success(MapToDeviceDto(device));
    }

    public async Task<Result<MobileTelephonyDeviceDto>> UpdateDeviceAsync(int id, UpdateMobileTelephonyDeviceDto dto, CancellationToken ct = default)
    {
        var validator = new UpdateMobileTelephonyDeviceDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyDeviceDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var device = await _dbContext.MobileTelephonyDevices
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (device == null)
        {
            return Result<MobileTelephonyDeviceDto>.Failure($"Dispositivo móvil con ID {id} no encontrado.");
        }

        device.Brand = dto.Brand.Trim();
        device.Model = dto.Model.Trim();
        device.InternalStorage = dto.InternalStorage.Trim();
        device.HasSdSlot = dto.HasSdSlot;
        device.CommercialValue = dto.CommercialValue;
        device.Status = dto.Status.Trim().ToUpperInvariant();
        device.BatteryHealthPercentage = dto.BatteryHealthPercentage;
        device.MdmEnrolled = dto.MdmEnrolled;
        device.Notes = dto.Notes;
        device.UpdatedAtUtc = DateTime.UtcNow;
        device.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<MobileTelephonyDeviceDto>.Success(MapToDeviceDto(device));
    }

    public async Task<Result<bool>> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var device = await _dbContext.MobileTelephonyDevices
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (device == null)
        {
            return Result<bool>.Failure($"Dispositivo móvil con ID {id} no encontrado.");
        }

        device.IsDeleted = true;
        device.DeletedAtUtc = DateTime.UtcNow;
        device.DeletedBy = "SYSTEM";
        device.Status = "BAJA_DEFINITIVA";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    #endregion

    #region Tarjetas SIM y Líneas Celulares

    public async Task<Result<IEnumerable<MobileTelephonySimChipDto>>> GetChipsAsync(
        string? status = null,
        string? carrier = null,
        CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.MobileTelephonySimChips
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(carrier))
        {
            query = query.Where(x => x.CarrierCompany == carrier);
        }

        var chips = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var planIds = chips.Where(c => c.DataPlanId.HasValue).Select(c => c.DataPlanId!.Value).Distinct().ToList();
        var plansDict = await _dbContext.MobileTelephonyDataPlans
            .Where(p => planIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.PlanName, ct);

        var list = chips.Select(c => MapToSimChipDto(c, c.DataPlanId.HasValue && plansDict.ContainsKey(c.DataPlanId.Value) ? plansDict[c.DataPlanId.Value] : null));
        return Result<IEnumerable<MobileTelephonySimChipDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonySimChipDto>> GetChipByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var chip = await _dbContext.MobileTelephonySimChips
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (chip == null)
        {
            return Result<MobileTelephonySimChipDto>.Failure($"Chip SIM con ID {id} no encontrado.");
        }

        string? planName = null;
        if (chip.DataPlanId.HasValue)
        {
            var plan = await _dbContext.MobileTelephonyDataPlans.FindAsync(new object[] { chip.DataPlanId.Value }, ct);
            planName = plan?.PlanName;
        }

        return Result<MobileTelephonySimChipDto>.Success(MapToSimChipDto(chip, planName));
    }

    public async Task<Result<MobileTelephonySimChipDto>> CreateChipAsync(CreateMobileTelephonySimChipDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonySimChipDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonySimChipDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var existingPhone = await _dbContext.MobileTelephonySimChips
            .AnyAsync(x => x.CompanyId == companyId && x.PhoneNumber == dto.PhoneNumber && !x.IsDeleted, ct);

        if (existingPhone)
        {
            return Result<MobileTelephonySimChipDto>.Failure($"Ya existe un chip registrado con el número telefónico {dto.PhoneNumber}.");
        }

        var existingIccid = await _dbContext.MobileTelephonySimChips
            .AnyAsync(x => x.CompanyId == companyId && x.SimCardIccid == dto.SimCardIccid && !x.IsDeleted, ct);

        if (existingIccid)
        {
            return Result<MobileTelephonySimChipDto>.Failure($"Ya existe un chip registrado con el ICCID {dto.SimCardIccid}.");
        }

        var chip = new MobileTelephonySimChip
        {
            CompanyId = companyId,
            DataPlanId = dto.DataPlanId,
            SimCardIccid = dto.SimCardIccid.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            NetworkShortNumber = dto.NetworkShortNumber?.Trim() ?? string.Empty,
            CarrierCompany = dto.CarrierCompany.Trim(),
            BillingCutoffDay = dto.BillingCutoffDay,
            CorporateAccountNumber = dto.CorporateAccountNumber?.Trim() ?? string.Empty,
            ParentAccountNumber = dto.ParentAccountNumber?.Trim() ?? string.Empty,
            PurchaseDateUtc = dto.PurchaseDateUtc == default ? DateTime.UtcNow : dto.PurchaseDateUtc,
            ContractAddendumDateUtc = dto.ContractAddendumDateUtc,
            Status = "DISPONIBLE",
            CorporateAccountId = dto.CorporateAccountId,
            ParentAccountId = dto.ParentAccountId,
            ApnConfiguration = string.IsNullOrWhiteSpace(dto.ApnConfiguration) ? "internet.itelcel.com" : dto.ApnConfiguration.Trim(),
            RoamingEnabled = dto.RoamingEnabled,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MobileTelephonySimChips.Add(chip);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Chip SIM {PhoneNumber} (ICCID: {Iccid}) creado con ID {Id}", chip.PhoneNumber, chip.SimCardIccid, chip.Id);
        return Result<MobileTelephonySimChipDto>.Success(MapToSimChipDto(chip, null));
    }

    public async Task<Result<MobileTelephonySimChipDto>> UpdateChipAsync(int id, UpdateMobileTelephonySimChipDto dto, CancellationToken ct = default)
    {
        var validator = new UpdateMobileTelephonySimChipDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonySimChipDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var chip = await _dbContext.MobileTelephonySimChips
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (chip == null)
        {
            return Result<MobileTelephonySimChipDto>.Failure($"Chip con ID {id} no encontrado.");
        }

        chip.DataPlanId = dto.DataPlanId;
        chip.NetworkShortNumber = dto.NetworkShortNumber?.Trim() ?? chip.NetworkShortNumber;
        chip.CarrierCompany = dto.CarrierCompany?.Trim() ?? chip.CarrierCompany;
        chip.BillingCutoffDay = dto.BillingCutoffDay;
        chip.CorporateAccountNumber = dto.CorporateAccountNumber?.Trim() ?? chip.CorporateAccountNumber;
        chip.Status = dto.Status.Trim().ToUpperInvariant();
        chip.ApnConfiguration = dto.ApnConfiguration?.Trim() ?? chip.ApnConfiguration;
        chip.RoamingEnabled = dto.RoamingEnabled;
        chip.Notes = dto.Notes;
        chip.UpdatedAtUtc = DateTime.UtcNow;
        chip.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<MobileTelephonySimChipDto>.Success(MapToSimChipDto(chip, null));
    }

    public async Task<Result<bool>> DeleteChipAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var chip = await _dbContext.MobileTelephonySimChips
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (chip == null)
        {
            return Result<bool>.Failure($"Chip con ID {id} no encontrado.");
        }

        chip.IsDeleted = true;
        chip.DeletedAtUtc = DateTime.UtcNow;
        chip.DeletedBy = "SYSTEM";
        chip.Status = "CANCELADO_BAJA";

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    #endregion
}
