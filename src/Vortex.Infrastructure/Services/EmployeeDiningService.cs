using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Application.Tenancy;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeDiningService : IEmployeeDiningService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly IValidator<CreateIndustrialDiningFacilityDto> _facilityValidator;
    private readonly IValidator<CreateMealServiceShiftDto> _shiftValidator;
    private readonly IValidator<IssueMealVoucherDto> _voucherValidator;
    private readonly IValidator<RedeemMealVoucherDto> _redeemValidator;
    private readonly IValidator<RegisterMealConsumptionDto> _consumptionValidator;
    private readonly IValidator<GenerateCateringSettlementDto> _settlementValidator;
    private readonly IValidator<ApproveCateringSettlementDto> _approveSettlementValidator;
    private readonly ILogger<EmployeeDiningService> _logger;

    private const decimal DailyMinimumWageGeneral = 248.93m;

    public EmployeeDiningService(
        VortexDbContext context,
        ITenantPolicyProvider tenantPolicyProvider,
        IValidator<CreateIndustrialDiningFacilityDto> facilityValidator,
        IValidator<CreateMealServiceShiftDto> shiftValidator,
        IValidator<IssueMealVoucherDto> voucherValidator,
        IValidator<RedeemMealVoucherDto> redeemValidator,
        IValidator<RegisterMealConsumptionDto> consumptionValidator,
        IValidator<GenerateCateringSettlementDto> settlementValidator,
        IValidator<ApproveCateringSettlementDto> approveSettlementValidator,
        ILogger<EmployeeDiningService> logger)
    {
        _context = context;
        _tenantPolicyProvider = tenantPolicyProvider;
        _facilityValidator = facilityValidator;
        _shiftValidator = shiftValidator;
        _voucherValidator = voucherValidator;
        _redeemValidator = redeemValidator;
        _consumptionValidator = consumptionValidator;
        _settlementValidator = settlementValidator;
        _approveSettlementValidator = approveSettlementValidator;
        _logger = logger;
    }

    public async Task<Result<DiningDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken ct = default)
    {
        try
        {
            var facilitiesQuery = _context.IndustrialDiningFacilities.AsNoTracking();
            var vouchersQuery = _context.EmployeeMealVouchers.AsNoTracking();
            var consumptionsQuery = _context.MealConsumptionRecords.AsNoTracking();
            var settlementsQuery = _context.CateringVendorSettlements.AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                facilitiesQuery = facilitiesQuery.Where(f => f.CompanyId == companyId.Value);
                vouchersQuery = vouchersQuery.Where(v => v.CompanyId == companyId.Value);
                consumptionsQuery = consumptionsQuery.Where(c => c.CompanyId == companyId.Value);
                settlementsQuery = settlementsQuery.Where(s => s.CompanyId == companyId.Value);
            }

            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            int totalFacilities = await facilitiesQuery.CountAsync(f => f.IsActive, ct);
            int activeVouchers = await vouchersQuery.CountAsync(v => v.Status == VoucherStatus.Emitido, ct);

            var monthlyConsumptions = await consumptionsQuery
                .Where(c => c.ConsumptionDateUtc >= startOfMonth)
                .ToListAsync(ct);

            int totalConsumptionsThisMonth = monthlyConsumptions.Count;
            decimal totalMealsCost = monthlyConsumptions.Sum(c => c.TotalMealCost);
            decimal totalCompanySubsidy = monthlyConsumptions.Sum(c => c.SubsidizedAmountByCompany);
            decimal totalEmployeeDeduction = monthlyConsumptions.Sum(c => c.ChargedAmountToEmployee);

            int suspectedFraudEvents = await consumptionsQuery.CountAsync(c => c.IsFraudSuspect, ct);
            int pendingSettlements = await settlementsQuery.CountAsync(s => s.Status == CateringSettlementStatus.Borrador || s.Status == CateringSettlementStatus.Conciliado || s.Status == CateringSettlementStatus.EnDisputa, ct);

            var dashboard = new DiningDashboardSummaryDto(
                TotalDiningFacilities: totalFacilities,
                ActiveVouchersCount: activeVouchers,
                TotalConsumptionsThisMonth: totalConsumptionsThisMonth,
                TotalMealsCostThisMonth: totalMealsCost,
                TotalCompanySubsidyThisMonth: totalCompanySubsidy,
                TotalEmployeePayrollDeductionThisMonth: totalEmployeeDeduction,
                SuspectedFraudEventsCount: suspectedFraudEvents,
                PendingCateringSettlementsCount: pendingSettlements
            );

            return Result<DiningDashboardSummaryDto>.Success(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de dashboard de comedores industriales");
            return Result<DiningDashboardSummaryDto>.Failure($"Error al obtener el dashboard: {ex.Message}");
        }
    }

    private static IndustrialDiningFacilityResponseDto MapFacilityToDto(IndustrialDiningFacility f)
    {
        return new IndustrialDiningFacilityResponseDto(
            f.Id,
            f.CompanyId,
            f.FacilityCode,
            f.FacilityName,
            f.OperatingYardLocation,
            f.SeatingCapacity,
            f.IsActive,
            f.CateringVendorId,
            f.CateringVendorName,
            f.CateringVendorRfc,
            f.ContactPhone,
            f.Notes,
            f.CreatedAtUtc,
            f.Shifts?.Select(s => MapShiftToDto(s)).ToList() ?? new List<MealServiceShiftResponseDto>()
        );
    }

    private static MealServiceShiftResponseDto MapShiftToDto(MealServiceShift s)
    {
        return new MealServiceShiftResponseDto(
            s.Id,
            s.DiningFacilityId,
            s.ShiftName,
            s.ServiceType.ToString(),
            s.StartTime,
            s.EndTime,
            s.FullMealPriceToCompany,
            s.StandardEmployeeCostShare,
            s.StandardCompanySubsidyAmount,
            s.IsActive,
            s.Notes
        );
    }

    private static EmployeeMealVoucherResponseDto MapVoucherToDto(EmployeeMealVoucher v)
    {
        return new EmployeeMealVoucherResponseDto(
            v.Id,
            v.CompanyId,
            v.VoucherFolio,
            v.EmployeeId,
            v.EmployeeNumber,
            v.EmployeeFullName,
            v.JobPosition,
            v.IsLongHaulDriver,
            v.DiningFacilityId,
            v.ServiceType.ToString(),
            v.ValidDateUtc,
            v.Status.ToString(),
            v.QrSecurityToken,
            v.RfidBadgeTag,
            v.AgreedMealPrice,
            v.CompanySubsidyAmount,
            v.EmployeePayrollDeductionAmount,
            v.RedeemedAtUtc,
            v.RedeemedAtFacilityName,
            v.Notes,
            v.CreatedAtUtc
        );
    }

    private static MealConsumptionRecordResponseDto MapConsumptionToDto(MealConsumptionRecord c)
    {
        return new MealConsumptionRecordResponseDto(
            c.Id,
            c.CompanyId,
            c.ConsumptionFolio,
            c.DiningFacilityId,
            c.DiningFacility?.FacilityName ?? $"Comedor #{c.DiningFacilityId}",
            c.MealVoucherId,
            c.EmployeeId,
            c.EmployeeNumber,
            c.EmployeeFullName,
            c.Department,
            c.ConsumptionDateUtc,
            c.ServiceType.ToString(),
            c.MenuDescription,
            c.TotalMealCost,
            c.SubsidizedAmountByCompany,
            c.ChargedAmountToEmployee,
            c.IsExemptFromSbcIntegration,
            c.IsDeductedFromPayroll,
            c.PayrollPeriodReference,
            c.IsFraudSuspect,
            c.FraudAlertReason,
            c.Notes,
            c.CreatedAtUtc
        );
    }

    private static CateringVendorSettlementResponseDto MapSettlementToDto(CateringVendorSettlement s)
    {
        return new CateringVendorSettlementResponseDto(
            s.Id,
            s.CompanyId,
            s.SettlementFolio,
            s.DiningFacilityId,
            s.CateringVendorId,
            s.CateringVendorName,
            s.FiscalYear,
            s.FiscalMonth,
            s.TotalMealsRecordedByFacility,
            s.TotalMealsInvoicedByVendor,
            s.DiscrepancyMealsCount,
            s.FacilityTotalAmount,
            s.VendorInvoicedAmount,
            s.DiscrepancyAmount,
            s.FinalApprovedPaymentAmount,
            s.Status.ToString(),
            s.VendorInvoiceUuid,
            s.BankDisbursementReference,
            s.Notes,
            s.CreatedAtUtc
        );
    }
}
