using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CommercialChannels.Dtos;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CommercialChannelsExecutiveService
{
    public async Task<Result<IReadOnlyList<FleetFuelElectronicCardDto>>> GetFuelCardsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.FleetFuelElectronicCards
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderBy(x => x.AssignedEconomicNumber)
            .Select(x => new FleetFuelElectronicCardDto(
                x.Id,
                x.CompanyId,
                x.CardNumberMasked,
                x.CardProviderName,
                x.AssignedTractorPlates,
                x.AssignedEconomicNumber,
                x.MonthlySpendingLimitMxn,
                x.CurrentMonthSpentMxn,
                x.AvailableBalanceMxn,
                x.ExpirationDateUtc,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FleetFuelElectronicCardDto>>.Success(list);
    }

    public async Task<Result<FleetFuelElectronicCardDto>> AssignFuelCardAsync(AssignFuelCardRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialChannelsExecutivePolicy>(CurrentCompanyId);
        decimal maxLimit = policy.GetMaxMonthlyFuelCardSpendingLimit();

        if (request.MonthlySpendingLimitMxn > maxLimit)
        {
            return Result<FleetFuelElectronicCardDto>.Failure($"El límite mensual solicitado (${request.MonthlySpendingLimitMxn:N2} MXN) excede el máximo permitido por la política (${maxLimit:N2} MXN).");
        }

        var entity = new FleetFuelElectronicCard
        {
            CompanyId = CurrentCompanyId,
            CardNumberMasked = request.CardNumberMasked.Trim(),
            CardProviderName = request.CardProviderName.Trim(),
            AssignedTractorPlates = request.AssignedTractorPlates.Trim(),
            AssignedEconomicNumber = request.AssignedEconomicNumber.Trim(),
            MonthlySpendingLimitMxn = request.MonthlySpendingLimitMxn,
            CurrentMonthSpentMxn = 0,
            AvailableBalanceMxn = request.MonthlySpendingLimitMxn,
            ExpirationDateUtc = request.ExpirationDateUtc,
            Status = "ACTIVA",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.FleetFuelElectronicCards.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new FleetFuelElectronicCardDto(
            entity.Id,
            entity.CompanyId,
            entity.CardNumberMasked,
            entity.CardProviderName,
            entity.AssignedTractorPlates,
            entity.AssignedEconomicNumber,
            entity.MonthlySpendingLimitMxn,
            entity.CurrentMonthSpentMxn,
            entity.AvailableBalanceMxn,
            entity.ExpirationDateUtc,
            entity.Status
        );

        return Result<FleetFuelElectronicCardDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<WeeklyKilometerLogDto>>> GetWeeklyKilometersAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.WeeklyKilometerLogs
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.CalendarYear)
            .ThenByDescending(x => x.CalendarWeekNumber)
            .Select(x => new WeeklyKilometerLogDto(
                x.Id,
                x.CompanyId,
                x.TractorEconomicNumber,
                x.CalendarWeekNumber,
                x.CalendarYear,
                x.StartOdometerKm,
                x.EndOdometerKm,
                x.TotalTraveledKm,
                x.LitersConsumedDiesel,
                x.FuelEfficiencyKmPerLiter,
                x.RouteCorridor,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<WeeklyKilometerLogDto>>.Success(list);
    }

    public async Task<Result<WeeklyKilometerLogDto>> LogWeeklyKilometersAsync(LogWeeklyKilometersRequest request, CancellationToken cancellationToken = default)
    {
        decimal totalKm = request.EndOdometerKm - request.StartOdometerKm;
        if (totalKm < 0)
        {
            return Result<WeeklyKilometerLogDto>.Failure("El odómetro final no puede ser menor al odómetro inicial.");
        }

        decimal efficiency = request.LitersConsumedDiesel > 0 ? Math.Round(totalKm / request.LitersConsumedDiesel, 2) : 0m;

        var entity = new WeeklyKilometerLog
        {
            CompanyId = CurrentCompanyId,
            TractorEconomicNumber = request.TractorEconomicNumber.Trim(),
            CalendarWeekNumber = request.CalendarWeekNumber,
            CalendarYear = request.CalendarYear,
            StartOdometerKm = request.StartOdometerKm,
            EndOdometerKm = request.EndOdometerKm,
            TotalTraveledKm = totalKm,
            LitersConsumedDiesel = request.LitersConsumedDiesel,
            FuelEfficiencyKmPerLiter = efficiency,
            RouteCorridor = request.RouteCorridor.Trim(),
            Status = "AUDITADO",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.WeeklyKilometerLogs.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new WeeklyKilometerLogDto(
            entity.Id,
            entity.CompanyId,
            entity.TractorEconomicNumber,
            entity.CalendarWeekNumber,
            entity.CalendarYear,
            entity.StartOdometerKm,
            entity.EndOdometerKm,
            entity.TotalTraveledKm,
            entity.LitersConsumedDiesel,
            entity.FuelEfficiencyKmPerLiter,
            entity.RouteCorridor,
            entity.Status
        );

        return Result<WeeklyKilometerLogDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<OperatorDailySalesSummaryDto>>> GetOperatorDailySalesAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.OperatorDailySalesSummaries
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.OperationalDateUtc)
            .Select(x => new OperatorDailySalesSummaryDto(
                x.Id,
                x.CompanyId,
                x.OperatorId,
                x.OperatorFullName,
                x.OperationalDateUtc,
                x.CompletedTripsCount,
                x.FreightBilledAmountMxn,
                x.AccessorialsAmountMxn,
                x.TotalDailyRevenueMxn,
                x.DriverEarnedCommissionMxn,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OperatorDailySalesSummaryDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<BusinessUnitPerformanceSummaryDto>>> GetBusinessUnitPerformanceAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.BusinessUnitPerformanceSummaries
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderBy(x => x.BusinessUnitName)
            .Select(x => new BusinessUnitPerformanceSummaryDto(
                x.Id,
                x.CompanyId,
                x.BusinessUnitCode,
                x.BusinessUnitName,
                x.FiscalMonth,
                x.FiscalYear,
                x.GrossRevenuesMxn,
                x.OperatingCostsMxn,
                x.OperatingMarginMxn,
                x.ProfitMarginPercent,
                x.ActiveFleetCount,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<BusinessUnitPerformanceSummaryDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<TraineeOperatorPayrollPeriodDto>>> GetTraineePayrollPeriodsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dbContext.TraineeOperatorPayrollPeriods
            .AsNoTracking()
            .Where(x => x.CompanyId == CurrentCompanyId && !x.IsDeleted)
            .OrderByDescending(x => x.StartDateUtc)
            .Select(x => new TraineeOperatorPayrollPeriodDto(
                x.Id,
                x.CompanyId,
                x.PeriodCode,
                x.TrainingProgramType,
                x.StartDateUtc,
                x.EndDateUtc,
                x.EnrolledTraineesCount,
                x.TotalDisbursedPayrollMxn,
                x.AverageGraduationGrade,
                x.Status
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<TraineeOperatorPayrollPeriodDto>>.Success(list);
    }

    public async Task<Result<TraineeOperatorPayrollPeriodDto>> CreateTraineePayrollPeriodAsync(CreateTraineePayrollPeriodRequest request, CancellationToken cancellationToken = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<ICommercialChannelsExecutivePolicy>(CurrentCompanyId);
        decimal minGrade = policy.GetMinTraineeGraduationGrade();

        var entity = new TraineeOperatorPayrollPeriod
        {
            CompanyId = CurrentCompanyId,
            PeriodCode = request.PeriodCode.Trim(),
            TrainingProgramType = request.TrainingProgramType,
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            EnrolledTraineesCount = request.EnrolledTraineesCount,
            TotalDisbursedPayrollMxn = request.TotalDisbursedPayrollMxn,
            AverageGraduationGrade = request.AverageGraduationGrade,
            Status = request.AverageGraduationGrade >= minGrade ? "PAGADO" : "OBSERVACIONES_AUDITORIA",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TraineeOperatorPayrollPeriods.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new TraineeOperatorPayrollPeriodDto(
            entity.Id,
            entity.CompanyId,
            entity.PeriodCode,
            entity.TrainingProgramType,
            entity.StartDateUtc,
            entity.EndDateUtc,
            entity.EnrolledTraineesCount,
            entity.TotalDisbursedPayrollMxn,
            entity.AverageGraduationGrade,
            entity.Status
        );

        return Result<TraineeOperatorPayrollPeriodDto>.Success(dto);
    }
}
