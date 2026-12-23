using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService
{
    public async Task<Result<MobileTelephonyCorporateAccountDto>> GetCorporateAccountByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonyCorporateAccountDto>.Failure("Identificador de empresa o cuenta inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyCorporateAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        if (entity == null)
            return Result<MobileTelephonyCorporateAccountDto>.Failure("Cuenta corporativa no encontrada.", "NOT_FOUND");

        return Result<MobileTelephonyCorporateAccountDto>.Success(MapCorporateAccountDto(entity));
    }

    public async Task<Result<MobileTelephonyCorporateAccountDto>> SaveCorporateAccountLegacyAsync(
        SaveMobileTelephonyCorporateAccountLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<MobileTelephonyCorporateAccountDto>.Failure("CompanyId es requerido.", "VALIDATION");

        var accountNumber = (request.AccountNumber ?? string.Empty).Trim().ToUpperInvariant();
        var description = (request.AccountDescription ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(accountNumber) || string.IsNullOrWhiteSpace(description))
            return Result<MobileTelephonyCorporateAccountDto>.Failure("El número de cuenta y descripción son obligatorios.", "VALIDATION");

        var duplicate = await _dbContext.MobileTelephonyCorporateAccounts
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id && x.AccountNumber == accountNumber, cancellationToken);
        if (duplicate)
            return Result<MobileTelephonyCorporateAccountDto>.Failure($"Ya existe la cuenta corporativa {accountNumber}.", "CONFLICT");

        var actor = NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        MobileTelephonyCorporateAccount entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.MobileTelephonyCorporateAccounts
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken)
                ?? null!;
            if (entity == null)
                return Result<MobileTelephonyCorporateAccountDto>.Failure("Cuenta corporativa no encontrada.", "NOT_FOUND");

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new MobileTelephonyCorporateAccount
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.MobileTelephonyCorporateAccounts.Add(entity);
        }

        entity.AccountNumber = accountNumber;
        entity.AccountDescription = description;
        entity.IsParentAccount = request.IsParentAccount;
        entity.CarrierName = string.IsNullOrWhiteSpace(request.CarrierName) ? "TELCEL" : request.CarrierName.Trim().ToUpperInvariant();
        entity.CreditLimitAmount = request.CreditLimitAmount;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        entity.Notes = request.Notes?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyCorporateAccountDto>.Success(MapCorporateAccountDto(entity));
    }

    public async Task<Result<string>> DeleteCorporateAccountLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de cuenta inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyCorporateAccounts
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<string>.Failure("Cuenta corporativa no encontrada.", "NOT_FOUND");

        var inUseByChip = await _dbContext.MobileTelephonySimChips
            .AnyAsync(c => c.CompanyId == companyId && !c.IsDeleted
                           && (c.CorporateAccountId == id
                               || c.ParentAccountId == id
                               || c.CorporateAccountNumber == entity.AccountNumber
                               || c.ParentAccountNumber == entity.AccountNumber), cancellationToken);
        if (inUseByChip)
            return Result<string>.Failure("No se puede eliminar la cuenta porque existen líneas/chips vinculados.", "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Cuenta corporativa eliminada correctamente.");
    }

    public async Task<Result<MobileTelephonyDeviceDto>> GetDeviceByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonyDeviceDto>.Failure("Identificador de equipo inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return entity == null
            ? Result<MobileTelephonyDeviceDto>.Failure("Equipo telefónico no encontrado.", "NOT_FOUND")
            : Result<MobileTelephonyDeviceDto>.Success(MapDeviceDto(entity));
    }

    public async Task<Result<MobileTelephonyDeviceDto>> SaveDeviceLegacyAsync(
        SaveMobileTelephonyDeviceLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<MobileTelephonyDeviceDto>.Failure("CompanyId es requerido.", "VALIDATION");

        if (request.PurchaseDateUtc.Date > DateTime.UtcNow.Date)
            return Result<MobileTelephonyDeviceDto>.Failure("La fecha de compra no puede ser mayor a la fecha actual.", "VALIDATION");

        var imei = (request.Imei ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(imei))
            return Result<MobileTelephonyDeviceDto>.Failure("El IMEI del equipo es obligatorio.", "VALIDATION");

        var duplicateImei = await _dbContext.MobileTelephonyDevices
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id && x.Imei == imei, cancellationToken);
        if (duplicateImei)
            return Result<MobileTelephonyDeviceDto>.Failure($"El IMEI {imei} ya está registrado en el inventario.", "CONFLICT");

        var actor = NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        MobileTelephonyDevice entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.MobileTelephonyDevices
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken)
                ?? null!;
            if (entity == null)
                return Result<MobileTelephonyDeviceDto>.Failure("Equipo telefónico no encontrado.", "NOT_FOUND");

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new MobileTelephonyDevice
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.MobileTelephonyDevices.Add(entity);
        }

        entity.Brand = request.Brand.Trim().ToUpperInvariant();
        entity.Model = request.Model.Trim().ToUpperInvariant();
        entity.Imei = imei;
        entity.SerialNumber = (request.SerialNumber ?? string.Empty).Trim().ToUpperInvariant();
        entity.InternalStorage = string.IsNullOrWhiteSpace(request.InternalStorage) ? "64GB" : request.InternalStorage.Trim().ToUpperInvariant();
        entity.HasSdSlot = request.HasSdSlot;
        entity.Processor = (request.Processor ?? string.Empty).Trim().ToUpperInvariant();
        entity.FrontCamera = (request.FrontCamera ?? string.Empty).Trim().ToUpperInvariant();
        entity.RearCamera = (request.RearCamera ?? string.Empty).Trim().ToUpperInvariant();
        entity.CommercialValue = request.CommercialValue;
        entity.PurchaseDateUtc = request.PurchaseDateUtc;
        entity.Supplier = (request.Supplier ?? string.Empty).Trim().ToUpperInvariant();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "DISPONIBLE" : request.Status.Trim().ToUpperInvariant();
        entity.DeviceType = string.IsNullOrWhiteSpace(request.DeviceType) ? "SMARTPHONE" : request.DeviceType.Trim().ToUpperInvariant();
        entity.OperatingSystem = string.IsNullOrWhiteSpace(request.OperatingSystem) ? "Android 14" : request.OperatingSystem.Trim();
        entity.BatteryHealthPercentage = request.BatteryHealthPercentage <= 0 ? 100 : request.BatteryHealthPercentage;
        entity.MacAddressWifi = (request.MacAddressWifi ?? string.Empty).Trim().ToUpperInvariant();
        entity.MdmEnrolled = request.MdmEnrolled;
        entity.Notes = request.Notes?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyDeviceDto>.Success(MapDeviceDto(entity));
    }

    public async Task<Result<string>> DeleteDeviceLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de equipo inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyDevices
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<string>.Failure("Equipo telefónico no encontrado.", "NOT_FOUND");

        var hasActiveAssignment = await _dbContext.MobileTelephonyAssignments
            .AnyAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.DeviceId == id
                           && a.Status != "DEVUELTO" && a.Status != "CANCELADO", cancellationToken);
        if (hasActiveAssignment)
            return Result<string>.Failure("No se puede eliminar el equipo porque cuenta con una asignación activa.", "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "BAJA";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Equipo telefónico eliminado correctamente.");
    }

    public async Task<Result<MobileTelephonyDataPlanDto>> GetDataPlanByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<MobileTelephonyDataPlanDto>.Failure("Identificador de plan inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyDataPlans
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);

        return entity == null
            ? Result<MobileTelephonyDataPlanDto>.Failure("Plan tarifario no encontrado.", "NOT_FOUND")
            : Result<MobileTelephonyDataPlanDto>.Success(MapDataPlanDto(entity));
    }

    public async Task<Result<MobileTelephonyDataPlanDto>> SaveDataPlanLegacyAsync(
        SaveMobileTelephonyDataPlanLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<MobileTelephonyDataPlanDto>.Failure("CompanyId es requerido.", "VALIDATION");

        if (request.MonthlyRentPrice < 0m)
            return Result<MobileTelephonyDataPlanDto>.Failure("El costo mensual no puede ser negativo.", "VALIDATION");

        var planName = (request.PlanName ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(planName))
            return Result<MobileTelephonyDataPlanDto>.Failure("El nombre del plan es obligatorio.", "VALIDATION");

        var duplicate = await _dbContext.MobileTelephonyDataPlans
            .AnyAsync(x => x.CompanyId == request.CompanyId && !x.IsDeleted && x.Id != request.Id && x.PlanName == planName, cancellationToken);
        if (duplicate)
            return Result<MobileTelephonyDataPlanDto>.Failure($"Ya existe un plan tarifario llamado {planName}.", "CONFLICT");

        var actor = NormalizeActor(request.User);
        var now = DateTime.UtcNow;
        MobileTelephonyDataPlan entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.MobileTelephonyDataPlans
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, cancellationToken)
                ?? null!;
            if (entity == null)
                return Result<MobileTelephonyDataPlanDto>.Failure("Plan tarifario no encontrado.", "NOT_FOUND");

            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new MobileTelephonyDataPlan
            {
                CompanyId = request.CompanyId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.MobileTelephonyDataPlans.Add(entity);
        }

        entity.PlanName = planName;
        entity.IncludedMinutesAllCarriers = string.IsNullOrWhiteSpace(request.IncludedMinutesAllCarriers) ? "ILIMITADOS" : request.IncludedMinutesAllCarriers.Trim().ToUpperInvariant();
        entity.IncludedMinutesVpn = string.IsNullOrWhiteSpace(request.IncludedMinutesVpn) ? "ILIMITADOS" : request.IncludedMinutesVpn.Trim().ToUpperInvariant();
        entity.IncludedSms = string.IsNullOrWhiteSpace(request.IncludedSms) ? "ILIMITADOS" : request.IncludedSms.Trim().ToUpperInvariant();
        entity.IncludedDataGigabytes = string.IsNullOrWhiteSpace(request.IncludedDataGigabytes) ? "10GB" : request.IncludedDataGigabytes.Trim().ToUpperInvariant();
        entity.MonthlyRentPrice = request.MonthlyRentPrice;
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant();
        entity.IsUnlimitedSocialMedia = request.IsUnlimitedSocialMedia;
        entity.SpeedThrottleAfterCapKbps = request.SpeedThrottleAfterCapKbps > 0 ? request.SpeedThrottleAfterCapKbps : 512;
        entity.Notes = request.Notes?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyDataPlanDto>.Success(MapDataPlanDto(entity));
    }

    public async Task<Result<string>> DeleteDataPlanLegacyAsync(
        int companyId,
        int id,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<string>.Failure("Identificador de plan inválido.", "VALIDATION");

        var entity = await _dbContext.MobileTelephonyDataPlans
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, cancellationToken);
        if (entity == null)
            return Result<string>.Failure("Plan tarifario no encontrado.", "NOT_FOUND");

        var inUseByChip = await _dbContext.MobileTelephonySimChips
            .AnyAsync(c => c.CompanyId == companyId && !c.IsDeleted && c.DataPlanId == id, cancellationToken);
        if (inUseByChip)
            return Result<string>.Failure("No se puede eliminar el plan porque existen chips asignados al mismo.", "CONFLICT");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = NormalizeActor(user);

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Plan tarifario eliminado correctamente.");
    }

    private static string NormalizeActor(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

    private static MobileTelephonyCorporateAccountDto MapCorporateAccountDto(MobileTelephonyCorporateAccount a) =>
        new(a.Id, a.CompanyId, a.AccountNumber, a.AccountDescription, a.IsParentAccount,
            a.CarrierName, a.CreditLimitAmount, a.Status, a.Notes, a.CreatedAtUtc);

    private static MobileTelephonyDeviceDto MapDeviceDto(MobileTelephonyDevice d) =>
        new(d.Id, d.CompanyId, d.Brand, d.Model, d.Imei, d.SerialNumber, d.InternalStorage,
            d.HasSdSlot, d.Processor, d.FrontCamera, d.RearCamera, d.CommercialValue,
            d.PurchaseDateUtc, d.Supplier, d.Status, d.DeviceType, d.OperatingSystem,
            d.BatteryHealthPercentage, d.MacAddressWifi, d.MdmEnrolled, d.Notes, d.CreatedAtUtc);

    private static MobileTelephonyDataPlanDto MapDataPlanDto(MobileTelephonyDataPlan p) =>
        new(p.Id, p.CompanyId, p.PlanName, p.IncludedMinutesAllCarriers, p.IncludedMinutesVpn,
            p.IncludedSms, p.IncludedDataGigabytes, p.MonthlyRentPrice, p.Status,
            p.IsUnlimitedSocialMedia, p.SpeedThrottleAfterCapKbps, p.Notes, p.CreatedAtUtc);
}
