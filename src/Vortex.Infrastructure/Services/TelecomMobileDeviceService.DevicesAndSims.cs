using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TelecomMobileDeviceService
{
    public async Task<Result<IReadOnlyList<TelecomMobileDeviceDto>>> GetDevicesAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TelecomMobileDevices.Where(d => !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL" && Enum.TryParse<TelecomDeviceStatus>(status, true, out var devStatus))
            query = query.Where(d => d.Status == devStatus);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(d => d.Imei.ToLower().Contains(s) || d.Brand.ToLower().Contains(s) || d.Model.ToLower().Contains(s) || d.SerialNumber.ToLower().Contains(s));
        }

        var list = await query
            .OrderBy(d => d.Brand)
            .ThenBy(d => d.Model)
            .Select(d => new TelecomMobileDeviceDto(
                d.Id,
                d.CompanyId,
                d.Imei,
                d.SerialNumber,
                d.Brand,
                d.Model,
                d.OperatingSystem,
                d.StorageCapacity,
                d.RamMemory,
                d.HasRuggedCase,
                d.PurchaseCost,
                d.PurchaseDate,
                d.VendorName,
                d.Status.ToString(),
                d.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomMobileDeviceDto>>.Success(list);
    }

    public async Task<Result<TelecomMobileDeviceDto>> GetDeviceByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var d = await _context.TelecomMobileDevices.FirstOrDefaultAsync(dev => dev.Id == id && !dev.IsDeleted, cancellationToken);
        if (d == null)
            return Result<TelecomMobileDeviceDto>.Failure("Dispositivo móvil no encontrado.");

        return Result<TelecomMobileDeviceDto>.Success(new TelecomMobileDeviceDto(
            d.Id,
            d.CompanyId,
            d.Imei,
            d.SerialNumber,
            d.Brand,
            d.Model,
            d.OperatingSystem,
            d.StorageCapacity,
            d.RamMemory,
            d.HasRuggedCase,
            d.PurchaseCost,
            d.PurchaseDate,
            d.VendorName,
            d.Status.ToString(),
            d.Notes
        ));
    }

    public async Task<Result<TelecomMobileDeviceDto>> CreateOrUpdateDeviceAsync(CreateOrUpdateTelecomMobileDevicePayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _deviceValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomMobileDeviceDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        TelecomMobileDevice? device;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            device = await _context.TelecomMobileDevices.FirstOrDefaultAsync(d => d.Id == payload.Id.Value && !d.IsDeleted, cancellationToken);
            if (device == null)
                return Result<TelecomMobileDeviceDto>.Failure("Dispositivo móvil no encontrado.");

            device.Imei = payload.Imei;
            device.SerialNumber = payload.SerialNumber;
            device.Brand = payload.Brand;
            device.Model = payload.Model;
            device.OperatingSystem = payload.OperatingSystem;
            device.StorageCapacity = payload.StorageCapacity;
            device.RamMemory = payload.RamMemory;
            device.HasRuggedCase = payload.HasRuggedCase;
            device.PurchaseCost = payload.PurchaseCost;
            device.PurchaseDate = payload.PurchaseDate;
            device.VendorName = payload.VendorName;
            device.Notes = payload.Notes;
            device.UpdatedAtUtc = DateTime.UtcNow;
            device.UpdatedBy = user;
        }
        else
        {
            var exists = await _context.TelecomMobileDevices.AnyAsync(d => d.CompanyId == CurrentCompanyId && d.Imei == payload.Imei && !d.IsDeleted, cancellationToken);
            if (exists)
                return Result<TelecomMobileDeviceDto>.Failure($"Ya existe un equipo registrado con el IMEI {payload.Imei}.");

            device = new TelecomMobileDevice
            {
                CompanyId = CurrentCompanyId,
                Imei = payload.Imei,
                SerialNumber = payload.SerialNumber,
                Brand = payload.Brand,
                Model = payload.Model,
                OperatingSystem = payload.OperatingSystem,
                StorageCapacity = payload.StorageCapacity,
                RamMemory = payload.RamMemory,
                HasRuggedCase = payload.HasRuggedCase,
                PurchaseCost = payload.PurchaseCost,
                PurchaseDate = payload.PurchaseDate,
                VendorName = payload.VendorName,
                Status = TelecomDeviceStatus.InStock,
                Notes = payload.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomMobileDevices.Add(device);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomMobileDeviceDto>.Success(new TelecomMobileDeviceDto(
            device.Id,
            device.CompanyId,
            device.Imei,
            device.SerialNumber,
            device.Brand,
            device.Model,
            device.OperatingSystem,
            device.StorageCapacity,
            device.RamMemory,
            device.HasRuggedCase,
            device.PurchaseCost,
            device.PurchaseDate,
            device.VendorName,
            device.Status.ToString(),
            device.Notes
        ));
    }

    public async Task<Result<IReadOnlyList<TelecomSimCardDto>>> GetSimCardsAsync(string? status = null, string? search = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TelecomSimCards.Where(s => !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL" && Enum.TryParse<TelecomSimStatus>(status, true, out var simStatus))
            query = query.Where(s => s.Status == simStatus);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(sim => sim.PhoneNumber.Contains(s) || sim.IccidSimNumber.ToLower().Contains(s) || sim.ShortVpnExtension.Contains(s));
        }

        var list = await query
            .OrderBy(s => s.PhoneNumber)
            .Select(s => new TelecomSimCardDto(
                s.Id,
                s.CompanyId,
                s.TelecomAccountId,
                s.TelecomDataPlanId,
                s.PhoneNumber,
                s.IccidSimNumber,
                s.ShortVpnExtension,
                s.BillingCutDay,
                s.CarrierProvider,
                s.ContractStartDate,
                s.ContractEndDate,
                s.Status.ToString(),
                s.Remarks
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomSimCardDto>>.Success(list);
    }

    public async Task<Result<TelecomSimCardDto>> CreateOrUpdateSimCardAsync(CreateOrUpdateTelecomSimCardPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _simValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomSimCardDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        TelecomSimCard? sim;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            sim = await _context.TelecomSimCards.FirstOrDefaultAsync(s => s.Id == payload.Id.Value && !s.IsDeleted, cancellationToken);
            if (sim == null)
                return Result<TelecomSimCardDto>.Failure("Tarjeta SIM no encontrada.");

            sim.TelecomAccountId = payload.TelecomAccountId;
            sim.TelecomDataPlanId = payload.TelecomDataPlanId;
            sim.PhoneNumber = payload.PhoneNumber;
            sim.IccidSimNumber = payload.IccidSimNumber;
            sim.ShortVpnExtension = payload.ShortVpnExtension;
            sim.BillingCutDay = payload.BillingCutDay;
            sim.CarrierProvider = payload.CarrierProvider;
            sim.ContractStartDate = payload.ContractStartDate;
            sim.ContractEndDate = payload.ContractEndDate;
            sim.Remarks = payload.Remarks;
            sim.UpdatedAtUtc = DateTime.UtcNow;
            sim.UpdatedBy = user;
        }
        else
        {
            sim = new TelecomSimCard
            {
                CompanyId = CurrentCompanyId,
                TelecomAccountId = payload.TelecomAccountId,
                TelecomDataPlanId = payload.TelecomDataPlanId,
                PhoneNumber = payload.PhoneNumber,
                IccidSimNumber = payload.IccidSimNumber,
                ShortVpnExtension = payload.ShortVpnExtension,
                BillingCutDay = payload.BillingCutDay,
                CarrierProvider = payload.CarrierProvider,
                ContractStartDate = payload.ContractStartDate,
                ContractEndDate = payload.ContractEndDate,
                Status = TelecomSimStatus.Available,
                Remarks = payload.Remarks,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomSimCards.Add(sim);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomSimCardDto>.Success(new TelecomSimCardDto(
            sim.Id,
            sim.CompanyId,
            sim.TelecomAccountId,
            sim.TelecomDataPlanId,
            sim.PhoneNumber,
            sim.IccidSimNumber,
            sim.ShortVpnExtension,
            sim.BillingCutDay,
            sim.CarrierProvider,
            sim.ContractStartDate,
            sim.ContractEndDate,
            sim.Status.ToString(),
            sim.Remarks
        ));
    }

    public async Task<Result<IReadOnlyList<TelecomAccessoryDto>>> GetAccessoriesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.TelecomAccessories
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.AccessoryType)
            .Select(a => new TelecomAccessoryDto(
                a.Id,
                a.CompanyId,
                a.AccessoryCode,
                a.AccessoryType,
                a.Brand,
                a.ModelOrPartNumber,
                a.CommercialValue,
                a.PhysicalCondition,
                a.IsAvailable
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomAccessoryDto>>.Success(list);
    }

    public async Task<Result<TelecomAccessoryDto>> CreateOrUpdateAccessoryAsync(CreateOrUpdateTelecomAccessoryPayload payload, string user, CancellationToken cancellationToken = default)
    {
        TelecomAccessory? acc;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            acc = await _context.TelecomAccessories.FirstOrDefaultAsync(a => a.Id == payload.Id.Value && !a.IsDeleted, cancellationToken);
            if (acc == null)
                return Result<TelecomAccessoryDto>.Failure("Accesorio no encontrado.");

            acc.AccessoryCode = payload.AccessoryCode;
            acc.AccessoryType = payload.AccessoryType;
            acc.Brand = payload.Brand;
            acc.ModelOrPartNumber = payload.ModelOrPartNumber;
            acc.CommercialValue = payload.CommercialValue;
            acc.PhysicalCondition = payload.PhysicalCondition;
            acc.UpdatedAtUtc = DateTime.UtcNow;
            acc.UpdatedBy = user;
        }
        else
        {
            acc = new TelecomAccessory
            {
                CompanyId = CurrentCompanyId,
                AccessoryCode = payload.AccessoryCode,
                AccessoryType = payload.AccessoryType,
                Brand = payload.Brand,
                ModelOrPartNumber = payload.ModelOrPartNumber,
                CommercialValue = payload.CommercialValue,
                PhysicalCondition = payload.PhysicalCondition,
                IsAvailable = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomAccessories.Add(acc);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomAccessoryDto>.Success(new TelecomAccessoryDto(
            acc.Id,
            acc.CompanyId,
            acc.AccessoryCode,
            acc.AccessoryType,
            acc.Brand,
            acc.ModelOrPartNumber,
            acc.CommercialValue,
            acc.PhysicalCondition,
            acc.IsAvailable
        ));
    }
}
