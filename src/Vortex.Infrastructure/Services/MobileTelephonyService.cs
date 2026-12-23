using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class MobileTelephonyService : IMobileTelephonyService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<MobileTelephonyService> _logger;

    public MobileTelephonyService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        ILogger<MobileTelephonyService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    private int GetEffectiveCompanyId() =>
        _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    #region Resumen Ejecutivo / KPIs

    public async Task<Result<MobileTelephonyDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();

        var totalDevices = await _dbContext.MobileTelephonyDevices
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var availableDevices = await _dbContext.MobileTelephonyDevices
            .CountAsync(x => x.CompanyId == companyId && x.Status == "DISPONIBLE" && !x.IsDeleted, ct);

        var assignedDevices = await _dbContext.MobileTelephonyDevices
            .CountAsync(x => x.CompanyId == companyId && x.Status == "ASIGNADO" && !x.IsDeleted, ct);

        var repairDevices = await _dbContext.MobileTelephonyDevices
            .CountAsync(x => x.CompanyId == companyId && x.Status == "EN_REPARACION" && !x.IsDeleted, ct);

        var totalChips = await _dbContext.MobileTelephonySimChips
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var activeChips = await _dbContext.MobileTelephonySimChips
            .CountAsync(x => x.CompanyId == companyId && (x.Status == "DISPONIBLE" || x.Status == "ASIGNADO") && !x.IsDeleted, ct);

        var totalAssignments = await _dbContext.MobileTelephonyAssignments
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var activeAssignments = await _dbContext.MobileTelephonyAssignments
            .CountAsync(x => x.CompanyId == companyId && x.Status == "ACTIVO" && !x.IsDeleted, ct);

        var lostOrDamaged = await _dbContext.MobileTelephonyAssignments
            .CountAsync(x => x.CompanyId == companyId && (x.Status == "EXTRAVIADO_ROBADO" || x.Status == "DANADO_REPARACION") && !x.IsDeleted, ct);

        var totalCommercialValue = await _dbContext.MobileTelephonyDevices
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .SumAsync(x => x.CommercialValue, ct);

        var summary = new MobileTelephonyDashboardSummaryDto(
            totalDevices,
            availableDevices,
            assignedDevices,
            repairDevices,
            totalChips,
            activeChips,
            totalAssignments,
            activeAssignments,
            lostOrDamaged,
            totalCommercialValue
        );

        return Result<MobileTelephonyDashboardSummaryDto>.Success(summary);
    }

    #endregion

    #region Mappings

    private static MobileTelephonyDeviceDto MapToDeviceDto(MobileTelephonyDevice d) =>
        new(
            d.Id,
            d.CompanyId,
            d.Brand,
            d.Model,
            d.Imei,
            d.SerialNumber,
            d.InternalStorage,
            d.HasSdSlot,
            d.Processor,
            d.FrontCamera,
            d.RearCamera,
            d.CommercialValue,
            d.PurchaseDateUtc,
            d.Supplier,
            d.Status,
            d.DeviceType,
            d.OperatingSystem,
            d.BatteryHealthPercentage,
            d.MacAddressWifi,
            d.MdmEnrolled,
            d.Notes,
            d.CreatedAtUtc
        );

    private static MobileTelephonySimChipDto MapToSimChipDto(MobileTelephonySimChip c, string? planName) =>
        new(
            c.Id,
            c.CompanyId,
            c.DataPlanId,
            planName,
            c.SimCardIccid,
            c.PhoneNumber,
            c.NetworkShortNumber,
            c.CarrierCompany,
            c.BillingCutoffDay,
            c.CorporateAccountNumber,
            c.ParentAccountNumber,
            c.PurchaseDateUtc,
            c.ContractAddendumDateUtc,
            c.Status,
            c.CorporateAccountId,
            c.ParentAccountId,
            c.ApnConfiguration,
            c.RoamingEnabled,
            c.Notes,
            c.CreatedAtUtc
        );

    private static MobileTelephonyDataPlanDto MapToDataPlanDto(MobileTelephonyDataPlan p) =>
        new(
            p.Id,
            p.CompanyId,
            p.PlanName,
            p.IncludedMinutesAllCarriers,
            p.IncludedMinutesVpn,
            p.IncludedSms,
            p.IncludedDataGigabytes,
            p.MonthlyRentPrice,
            p.Status,
            p.IsUnlimitedSocialMedia,
            p.SpeedThrottleAfterCapKbps,
            p.Notes,
            p.CreatedAtUtc
        );

    private static MobileTelephonyAssignmentDto MapToAssignmentDto(MobileTelephonyAssignment a) =>
        new(
            a.Id,
            a.CompanyId,
            a.AssignmentFolio,
            a.EmployeeId,
            a.EmployeeFullName,
            a.SimChipId,
            a.SimChipPhoneNumber,
            a.DeviceId,
            a.DeviceModelAndImei,
            a.AssignedToThirdParty,
            a.ThirdPartySpecification,
            a.UtilityVehicleId,
            a.UtilityVehicleEconomicNumber,
            a.AssignmentDateUtc,
            a.ReturnDateUtc,
            a.ReturnCondition,
            a.Status,
            a.DigitalBailmentToken,
            a.DriverSignatureUrl,
            a.DeductionAmountPayroll,
            a.DeductionReason,
            a.Notes,
            a.CreatedAtUtc
        );

    #endregion
}
