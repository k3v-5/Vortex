using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.Telecom.DTOs;
using Vortex.Application.Features.Telecom.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TelecomMobileDeviceService : ITelecomMobileDeviceService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdateTelecomAccountPayload> _accountValidator;
    private readonly IValidator<CreateOrUpdateTelecomDataPlanPayload> _planValidator;
    private readonly IValidator<CreateOrUpdateTelecomMobileDevicePayload> _deviceValidator;
    private readonly IValidator<CreateOrUpdateTelecomSimCardPayload> _simValidator;
    private readonly IValidator<AssignTelecomTerminalPayload> _assignValidator;
    private readonly IValidator<ReturnTelecomTerminalPayload> _returnValidator;
    private readonly IValidator<ConfigureTelecomMobileAppAccessPayload> _appAccessValidator;

    public TelecomMobileDeviceService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdateTelecomAccountPayload> accountValidator,
        IValidator<CreateOrUpdateTelecomDataPlanPayload> planValidator,
        IValidator<CreateOrUpdateTelecomMobileDevicePayload> deviceValidator,
        IValidator<CreateOrUpdateTelecomSimCardPayload> simValidator,
        IValidator<AssignTelecomTerminalPayload> assignValidator,
        IValidator<ReturnTelecomTerminalPayload> returnValidator,
        IValidator<ConfigureTelecomMobileAppAccessPayload> appAccessValidator)
    {
        _context = context;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _accountValidator = accountValidator;
        _planValidator = planValidator;
        _deviceValidator = deviceValidator;
        _simValidator = simValidator;
        _assignValidator = assignValidator;
        _returnValidator = returnValidator;
        _appAccessValidator = appAccessValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<TelecomSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var accounts = await _context.TelecomAccounts.CountAsync(c => !c.IsDeleted, cancellationToken);
        var plans = await _context.TelecomDataPlans.CountAsync(p => p.IsActive && !p.IsDeleted, cancellationToken);
        var inStock = await _context.TelecomMobileDevices.CountAsync(d => d.Status == TelecomDeviceStatus.InStock && !d.IsDeleted, cancellationToken);
        var assigned = await _context.TelecomMobileDevices.CountAsync(d => d.Status == TelecomDeviceStatus.Assigned && !d.IsDeleted, cancellationToken);
        var activeSims = await _context.TelecomSimCards.CountAsync(s => s.Status == TelecomSimStatus.Active && !s.IsDeleted, cancellationToken);
        var activeAssignments = await _context.TelecomAssignments.CountAsync(a => a.Status == "ACTIVA" && !a.IsDeleted, cancellationToken);
        var appUsers = await _context.TelecomMobileAppAccesses.CountAsync(u => u.IsAccessGranted && !u.IsDeleted, cancellationToken);

        return Result<TelecomSummaryDto>.Success(new TelecomSummaryDto(
            TotalAccounts: accounts,
            TotalActivePlans: plans,
            TotalDevicesInStock: inStock,
            TotalDevicesAssigned: assigned,
            TotalActiveSimCards: activeSims,
            TotalActiveAssignments: activeAssignments,
            TotalRegisteredAppUsers: appUsers
        ));
    }

    public async Task<Result<IReadOnlyList<TelecomAccountDto>>> GetAccountsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _context.TelecomAccounts
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.AccountNumber)
            .Select(a => new TelecomAccountDto(
                a.Id,
                a.CompanyId,
                a.AccountNumber,
                a.Description,
                a.CarrierName,
                a.IsParentAccount,
                a.ParentAccountId,
                a.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomAccountDto>>.Success(list);
    }

    public async Task<Result<TelecomAccountDto>> CreateOrUpdateAccountAsync(CreateOrUpdateTelecomAccountPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _accountValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomAccountDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        TelecomAccount? account;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            account = await _context.TelecomAccounts.FirstOrDefaultAsync(a => a.Id == payload.Id.Value && !a.IsDeleted, cancellationToken);
            if (account == null)
                return Result<TelecomAccountDto>.Failure("Cuenta de telecomunicaciones no encontrada.");

            account.AccountNumber = payload.AccountNumber;
            account.Description = payload.Description;
            account.CarrierName = payload.CarrierName;
            account.IsParentAccount = payload.IsParentAccount;
            account.ParentAccountId = payload.ParentAccountId;
            account.UpdatedAtUtc = DateTime.UtcNow;
            account.UpdatedBy = user;
        }
        else
        {
            account = new TelecomAccount
            {
                CompanyId = CurrentCompanyId,
                AccountNumber = payload.AccountNumber,
                Description = payload.Description,
                CarrierName = payload.CarrierName,
                IsParentAccount = payload.IsParentAccount,
                ParentAccountId = payload.ParentAccountId,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomAccounts.Add(account);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomAccountDto>.Success(new TelecomAccountDto(
            account.Id,
            account.CompanyId,
            account.AccountNumber,
            account.Description,
            account.CarrierName,
            account.IsParentAccount,
            account.ParentAccountId,
            account.IsActive
        ));
    }

    public async Task<Result<IReadOnlyList<TelecomDataPlanDto>>> GetDataPlansAsync(int? accountId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.TelecomDataPlans.Where(p => !p.IsDeleted);
        if (accountId.HasValue && accountId.Value > 0)
            query = query.Where(p => p.TelecomAccountId == accountId.Value);

        var list = await query
            .OrderBy(p => p.PlanName)
            .Select(p => new TelecomDataPlanDto(
                p.Id,
                p.CompanyId,
                p.TelecomAccountId,
                p.PlanName,
                p.MonthlyRentPrice,
                p.IncludedDataGigabytes,
                p.SmsIncluded,
                p.NationalMinutes,
                p.VpnOrCommunityMinutes,
                p.RoamingNorthAmericaIncluded,
                p.IsActive
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TelecomDataPlanDto>>.Success(list);
    }

    public async Task<Result<TelecomDataPlanDto>> CreateOrUpdateDataPlanAsync(CreateOrUpdateTelecomDataPlanPayload payload, string user, CancellationToken cancellationToken = default)
    {
        var val = await _planValidator.ValidateAsync(payload, cancellationToken);
        if (!val.IsValid)
            return Result<TelecomDataPlanDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        TelecomDataPlan? plan;
        if (payload.Id.HasValue && payload.Id.Value > 0)
        {
            plan = await _context.TelecomDataPlans.FirstOrDefaultAsync(p => p.Id == payload.Id.Value && !p.IsDeleted, cancellationToken);
            if (plan == null)
                return Result<TelecomDataPlanDto>.Failure("Plan tarifario no encontrado.");

            plan.TelecomAccountId = payload.TelecomAccountId;
            plan.PlanName = payload.PlanName;
            plan.MonthlyRentPrice = payload.MonthlyRentPrice;
            plan.IncludedDataGigabytes = payload.IncludedDataGigabytes;
            plan.SmsIncluded = payload.SmsIncluded;
            plan.NationalMinutes = payload.NationalMinutes;
            plan.VpnOrCommunityMinutes = payload.VpnOrCommunityMinutes;
            plan.RoamingNorthAmericaIncluded = payload.RoamingNorthAmericaIncluded;
            plan.UpdatedAtUtc = DateTime.UtcNow;
            plan.UpdatedBy = user;
        }
        else
        {
            plan = new TelecomDataPlan
            {
                CompanyId = CurrentCompanyId,
                TelecomAccountId = payload.TelecomAccountId,
                PlanName = payload.PlanName,
                MonthlyRentPrice = payload.MonthlyRentPrice,
                IncludedDataGigabytes = payload.IncludedDataGigabytes,
                SmsIncluded = payload.SmsIncluded,
                NationalMinutes = payload.NationalMinutes,
                VpnOrCommunityMinutes = payload.VpnOrCommunityMinutes,
                RoamingNorthAmericaIncluded = payload.RoamingNorthAmericaIncluded,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.TelecomDataPlans.Add(plan);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TelecomDataPlanDto>.Success(new TelecomDataPlanDto(
            plan.Id,
            plan.CompanyId,
            plan.TelecomAccountId,
            plan.PlanName,
            plan.MonthlyRentPrice,
            plan.IncludedDataGigabytes,
            plan.SmsIncluded,
            plan.NationalMinutes,
            plan.VpnOrCommunityMinutes,
            plan.RoamingNorthAmericaIncluded,
            plan.IsActive
        ));
    }
}
