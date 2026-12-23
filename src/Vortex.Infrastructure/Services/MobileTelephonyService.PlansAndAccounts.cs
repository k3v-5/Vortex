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
    #region Planes Tarifarios

    public async Task<Result<IEnumerable<MobileTelephonyDataPlanDto>>> GetPlansAsync(string? status = null, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.MobileTelephonyDataPlans
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var list = await query
            .OrderBy(x => x.MonthlyRentPrice)
            .Select(x => MapToDataPlanDto(x))
            .ToListAsync(ct);

        return Result<IEnumerable<MobileTelephonyDataPlanDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyDataPlanDto>> CreatePlanAsync(CreateMobileTelephonyDataPlanDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonyDataPlanDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyDataPlanDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var plan = new MobileTelephonyDataPlan
        {
            CompanyId = companyId,
            PlanName = dto.PlanName.Trim(),
            IncludedMinutesAllCarriers = string.IsNullOrWhiteSpace(dto.IncludedMinutesAllCarriers) ? "Ilimitados" : dto.IncludedMinutesAllCarriers.Trim(),
            IncludedMinutesVpn = string.IsNullOrWhiteSpace(dto.IncludedMinutesVpn) ? "Ilimitados" : dto.IncludedMinutesVpn.Trim(),
            IncludedSms = string.IsNullOrWhiteSpace(dto.IncludedSms) ? "Ilimitados" : dto.IncludedSms.Trim(),
            IncludedDataGigabytes = string.IsNullOrWhiteSpace(dto.IncludedDataGigabytes) ? "10GB" : dto.IncludedDataGigabytes.Trim(),
            MonthlyRentPrice = dto.MonthlyRentPrice,
            Status = "ACTIVO",
            IsUnlimitedSocialMedia = dto.IsUnlimitedSocialMedia,
            SpeedThrottleAfterCapKbps = dto.SpeedThrottleAfterCapKbps <= 0 ? 512 : dto.SpeedThrottleAfterCapKbps,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MobileTelephonyDataPlans.Add(plan);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MobileTelephonyDataPlanDto>.Success(MapToDataPlanDto(plan));
    }

    public async Task<Result<MobileTelephonyDataPlanDto>> UpdatePlanAsync(int id, UpdateMobileTelephonyDataPlanDto dto, CancellationToken ct = default)
    {
        var validator = new UpdateMobileTelephonyDataPlanDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyDataPlanDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var plan = await _dbContext.MobileTelephonyDataPlans
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (plan == null)
        {
            return Result<MobileTelephonyDataPlanDto>.Failure($"Plan tarifario con ID {id} no encontrado.");
        }

        plan.PlanName = dto.PlanName.Trim();
        plan.IncludedMinutesAllCarriers = dto.IncludedMinutesAllCarriers.Trim();
        plan.IncludedMinutesVpn = dto.IncludedMinutesVpn.Trim();
        plan.IncludedSms = dto.IncludedSms.Trim();
        plan.IncludedDataGigabytes = dto.IncludedDataGigabytes.Trim();
        plan.MonthlyRentPrice = dto.MonthlyRentPrice;
        plan.Status = dto.Status.Trim().ToUpperInvariant();
        plan.IsUnlimitedSocialMedia = dto.IsUnlimitedSocialMedia;
        plan.SpeedThrottleAfterCapKbps = dto.SpeedThrottleAfterCapKbps;
        plan.Notes = dto.Notes;
        plan.UpdatedAtUtc = DateTime.UtcNow;
        plan.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<MobileTelephonyDataPlanDto>.Success(MapToDataPlanDto(plan));
    }

    #endregion

    #region Cuentas Corporativas

    public async Task<Result<IEnumerable<MobileTelephonyCorporateAccountDto>>> GetAccountsAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var list = await _dbContext.MobileTelephonyCorporateAccounts
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.AccountNumber)
            .Select(x => new MobileTelephonyCorporateAccountDto(
                x.Id,
                x.CompanyId,
                x.AccountNumber,
                x.AccountDescription,
                x.IsParentAccount,
                x.CarrierName,
                x.CreditLimitAmount,
                x.Status,
                x.Notes,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IEnumerable<MobileTelephonyCorporateAccountDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyCorporateAccountDto>> CreateAccountAsync(CreateMobileTelephonyCorporateAccountDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonyCorporateAccountDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyCorporateAccountDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var account = new MobileTelephonyCorporateAccount
        {
            CompanyId = companyId,
            AccountNumber = dto.AccountNumber.Trim(),
            AccountDescription = dto.AccountDescription.Trim(),
            IsParentAccount = dto.IsParentAccount,
            CarrierName = dto.CarrierName.Trim(),
            CreditLimitAmount = dto.CreditLimitAmount,
            Status = "ACTIVO",
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MobileTelephonyCorporateAccounts.Add(account);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MobileTelephonyCorporateAccountDto>.Success(new MobileTelephonyCorporateAccountDto(
            account.Id,
            account.CompanyId,
            account.AccountNumber,
            account.AccountDescription,
            account.IsParentAccount,
            account.CarrierName,
            account.CreditLimitAmount,
            account.Status,
            account.Notes,
            account.CreatedAtUtc
        ));
    }

    #endregion

    #region Accesorios

    public async Task<Result<IEnumerable<MobileTelephonyAccessoryDto>>> GetAccessoriesAsync(string? status = null, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.MobileTelephonyAccessories
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        var list = await query
            .OrderBy(x => x.AccessoryType)
            .Select(x => new MobileTelephonyAccessoryDto(
                x.Id,
                x.CompanyId,
                x.AccessoryType,
                x.Brand,
                x.SerialNumber,
                x.ConditionState,
                x.Description,
                x.CommercialValue,
                x.Supplier,
                x.PurchaseDateUtc,
                x.Status,
                x.CurrentAssignmentId,
                x.Notes,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IEnumerable<MobileTelephonyAccessoryDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyAccessoryDto>> CreateAccessoryAsync(CreateMobileTelephonyAccessoryDto dto, CancellationToken ct = default)
    {
        var validator = new CreateMobileTelephonyAccessoryDtoValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return Result<MobileTelephonyAccessoryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var companyId = GetEffectiveCompanyId();
        var accessory = new MobileTelephonyAccessory
        {
            CompanyId = companyId,
            AccessoryType = dto.AccessoryType.Trim().ToUpperInvariant(),
            Brand = dto.Brand.Trim(),
            SerialNumber = dto.SerialNumber?.Trim() ?? string.Empty,
            ConditionState = string.IsNullOrWhiteSpace(dto.ConditionState) ? "NUEVO" : dto.ConditionState.Trim().ToUpperInvariant(),
            Description = dto.Description?.Trim() ?? string.Empty,
            CommercialValue = dto.CommercialValue,
            Supplier = dto.Supplier?.Trim() ?? string.Empty,
            PurchaseDateUtc = dto.PurchaseDateUtc == default ? DateTime.UtcNow : dto.PurchaseDateUtc,
            Status = dto.CurrentAssignmentId.HasValue ? "ASIGNADO" : "DISPONIBLE",
            CurrentAssignmentId = dto.CurrentAssignmentId,
            Notes = dto.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.MobileTelephonyAccessories.Add(accessory);
        await _dbContext.SaveChangesAsync(ct);

        return Result<MobileTelephonyAccessoryDto>.Success(new MobileTelephonyAccessoryDto(
            accessory.Id,
            accessory.CompanyId,
            accessory.AccessoryType,
            accessory.Brand,
            accessory.SerialNumber,
            accessory.ConditionState,
            accessory.Description,
            accessory.CommercialValue,
            accessory.Supplier,
            accessory.PurchaseDateUtc,
            accessory.Status,
            accessory.CurrentAssignmentId,
            accessory.Notes,
            accessory.CreatedAtUtc
        ));
    }

    #endregion
}
