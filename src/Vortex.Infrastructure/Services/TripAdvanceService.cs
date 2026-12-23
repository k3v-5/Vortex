using System;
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
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService : ITripAdvanceService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<TripAdvanceService> _logger;

    public TripAdvanceService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<TripAdvanceService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<TripAdvanceDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var advances = await _dbContext.TripAdvanceRequests
                .Where(a => a.CompanyId == companyId && !a.IsDeleted)
                .ToListAsync(ct);

            var activeCount = advances.Count(a => a.Status != "COMPROBADO_CUADRADO" && a.Status != "RECHAZADO" && a.Status != "CANCELADO");
            var totalDisbursed = advances.Sum(a => a.TotalDisbursedAmount);
            var totalVouched = advances.Sum(a => a.TotalVouchedAmount);
            var pendingVouchers = Math.Max(0, totalDisbursed - totalVouched);
            var overdueCount = advances.Count(a => a.Status == "EN_COMPROBACION" && a.RequestDateUtc < DateTime.UtcNow.AddDays(-7));
            var dualPendingCount = advances.Count(a => a.RequiresDualAuthorization && string.IsNullOrEmpty(a.SecondAuthorizedBy) && a.Status != "RECHAZADO");

            var summary = new TripAdvanceDashboardSummaryDto(
                ActiveAdvancesCount: activeCount,
                TotalDisbursedMonthAmount: totalDisbursed,
                TotalVouchedMonthAmount: totalVouched,
                PendingVouchersAmount: pendingVouchers,
                OverdueVouchersCount: overdueCount,
                DualAuthorizationsPendingCount: dualPendingCount
            );

            return Result<TripAdvanceDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular el resumen de anticipos para la empresa {CompanyId}", companyId);
            return Result<TripAdvanceDashboardSummaryDto>.Failure($"Error al calcular el resumen: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<TripAdvanceRequestDto>>> GetAdvanceRequestsAsync(
        int companyId, string? status, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.TripAdvanceRequests
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(a => a.RequestDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => MapToRequestDto(a))
                .ToListAsync(ct);

            return Result<PagedResult<TripAdvanceRequestDto>>.Success(
                new PagedResult<TripAdvanceRequestDto>(items, totalCount, pageNumber, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar anticipos para la empresa {CompanyId}", companyId);
            return Result<PagedResult<TripAdvanceRequestDto>>.Failure($"Error al consultar anticipos: {ex.Message}");
        }
    }

    public async Task<Result<TripAdvanceRequestDto>> GetAdvanceRequestByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.TripAdvanceRequests
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (entity == null)
                return Result<TripAdvanceRequestDto>.Failure($"No se encontró la solicitud de anticipo con ID {id}.");

            return Result<TripAdvanceRequestDto>.Success(MapToRequestDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener anticipo {Id} para empresa {CompanyId}", id, companyId);
            return Result<TripAdvanceRequestDto>.Failure($"Error al obtener anticipo: {ex.Message}");
        }
    }

    public async Task<Result<TripAdvanceRequestDto>> CreateAdvanceRequestAsync(
        int companyId, CreateTripAdvanceRequestDto dto, string createdBy, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ITripAdvancePolicy>(companyId);

            var totalRequested = dto.TollCashAmount + dto.EmergencyFuelAmount + dto.MealsAndLodgingAmount +
                                dto.MinorManeuversAmount + dto.MechanicalTireRepairAmount + dto.CityTransitPermitsAmount;

            var entity = new TripAdvanceRequest
            {
                CompanyId = companyId,
                AssignmentOrderId = dto.AssignmentOrderId,
                AssignmentOrderFolio = dto.AssignmentOrderFolio,
                OperatorEmployeeId = dto.OperatorEmployeeId,
                OperatorName = dto.OperatorName,
                UnitEconomicNumber = dto.UnitEconomicNumber,
                RouteName = dto.RouteName,
                RequestDateUtc = DateTime.UtcNow,
                Currency = dto.Currency,
                ExchangeRate = dto.ExchangeRate,
                TollCashAmount = dto.TollCashAmount,
                EmergencyFuelAmount = dto.EmergencyFuelAmount,
                MealsAndLodgingAmount = dto.MealsAndLodgingAmount,
                MinorManeuversAmount = dto.MinorManeuversAmount,
                MechanicalTireRepairAmount = dto.MechanicalTireRepairAmount,
                CityTransitPermitsAmount = dto.CityTransitPermitsAmount,
                TotalRequestedAmount = totalRequested,
                TotalAuthorizedAmount = 0.0m,
                TotalDisbursedAmount = 0.0m,
                TotalVouchedAmount = 0.0m,
                BalanceDifferenceAmount = 0.0m,
                Status = "SOLICITADO",
                RequiresDualAuthorization = policy.RequiresDualAuthorization(totalRequested, dto.Currency),
                Observations = dto.Observations,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            var (isValid, errorMessage) = policy.ValidateAdvanceRequest(entity);
            if (!isValid)
            {
                return Result<TripAdvanceRequestDto>.Failure(errorMessage ?? "Solicitud de anticipo rechazada por política tenant.");
            }

            var count = await _dbContext.TripAdvanceRequests.CountAsync(a => a.CompanyId == companyId, ct);
            entity.AdvanceFolio = $"ANT-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            _dbContext.TripAdvanceRequests.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return Result<TripAdvanceRequestDto>.Success(MapToRequestDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear solicitud de anticipo para empresa {CompanyId}", companyId);
            return Result<TripAdvanceRequestDto>.Failure($"Error al crear anticipo: {ex.Message}");
        }
    }

    private static TripAdvanceRequestDto MapToRequestDto(TripAdvanceRequest a) => new(
        a.Id,
        a.CompanyId,
        a.AdvanceFolio,
        a.AssignmentOrderId,
        a.AssignmentOrderFolio,
        a.OperatorEmployeeId,
        a.OperatorName,
        a.UnitEconomicNumber,
        a.RouteName,
        a.RequestDateUtc,
        a.Currency,
        a.ExchangeRate,
        a.TollCashAmount,
        a.EmergencyFuelAmount,
        a.MealsAndLodgingAmount,
        a.MinorManeuversAmount,
        a.MechanicalTireRepairAmount,
        a.CityTransitPermitsAmount,
        a.TotalRequestedAmount,
        a.TotalAuthorizedAmount,
        a.TotalDisbursedAmount,
        a.TotalVouchedAmount,
        a.BalanceDifferenceAmount,
        a.Status,
        a.RequiresDualAuthorization,
        a.FirstAuthorizedBy,
        a.FirstAuthorizedAtUtc,
        a.SecondAuthorizedBy,
        a.SecondAuthorizedAtUtc,
        a.RejectionReason,
        a.Observations
    );

    private static TripAdvancePresetRateDto MapToPresetRateDto(TripAdvancePresetRate r) => new(
        r.Id,
        r.CompanyId,
        r.PresetCode,
        r.RouteOrigin,
        r.RouteDestination,
        r.VehicleConfiguration,
        r.IsLoadedTrip,
        r.SuggestedTollsCash,
        r.SuggestedEmergencyFuel,
        r.SuggestedMealsAndLodging,
        r.SuggestedManeuversAndScale,
        r.SuggestedMiscellaneous,
        r.TotalSuggestedAmount,
        r.Status,
        r.Notes
    );

    private static TripExpenseVoucherExpenseDto MapToVoucherDto(TripExpenseVoucherExpense v) => new(
        v.Id,
        v.CompanyId,
        v.TripAdvanceRequestId,
        v.ExpenseCategory,
        v.IsFiscalCfdi,
        v.CfdiUuid,
        v.VendorRfc,
        v.VendorBusinessName,
        v.InvoiceFolio,
        v.ExpenseDateUtc,
        v.SubtotalAmount,
        v.VatAmount,
        v.IepsAmount,
        v.RetentionAmount,
        v.TotalAmount,
        v.Currency,
        v.ExchangeRate,
        v.IsDeductible,
        v.NonDeductibleReason,
        v.IsFacilidadesAdministrativasRmf,
        v.AttachmentFileName,
        v.AttachmentUrl,
        v.Notes,
        v.ReviewStatus,
        v.ReviewedBy,
        v.ReviewedAtUtc,
        v.ObjectionReason
    );

    private static AdvanceLiquidationBalanceDto MapToBalanceDto(AdvanceLiquidationBalance b) => new(
        b.Id,
        b.CompanyId,
        b.TripAdvanceRequestId,
        b.AssignmentOrderId,
        b.OperatorEmployeeId,
        b.OperatorName,
        b.DisbursedAdvanceTotal,
        b.FiscalVouchedTotal,
        b.NonFiscalVouchedTotal,
        b.TotalVouchedAmount,
        b.NetBalanceDifference,
        b.BalanceResolutionType,
        b.SettlementAction,
        b.SettledAtUtc,
        b.SettledBy,
        b.Status,
        b.SettlementNotes
    );
}
