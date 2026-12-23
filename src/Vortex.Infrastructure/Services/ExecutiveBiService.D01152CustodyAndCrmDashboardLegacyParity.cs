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

public partial class ExecutiveBiService
{
    public async Task<Result<List<SatellitePatrimonialCustodyLegacyDto>>> ListSatelliteCustodiesLegacyAsync(
        int companyId,
        string? status = null,
        string? unitNumber = null,
        string? custodianCompany = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<SatellitePatrimonialCustodyLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.SatellitePatrimonialCustodyRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(unitNumber))
            query = query.Where(x => x.UnitNumber.Contains(unitNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(custodianCompany))
            query = query.Where(x => x.CustodianCompany.Contains(custodianCompany.Trim()));

        var rows = await query.OrderByDescending(x => x.DispatchedAtUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<SatellitePatrimonialCustodyLegacyDto>>.Success(rows.Select(MapCustodyDto).ToList());
    }

    public async Task<Result<SatellitePatrimonialCustodyLegacyDto>> UpsertSatelliteCustodyLegacyAsync(
        UpsertSatellitePatrimonialCustodyLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSatellitePatrimonialCustodyLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SatellitePatrimonialCustodyLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.CustodyFolio.Trim().ToUpperInvariant();
        var status = request.Status.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        SatellitePatrimonialCustodyRecord? entity = null;
        if (request.CustodyId is > 0)
        {
            entity = await _dbContext.SatellitePatrimonialCustodyRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.CustodyId.Value, ct);
        }
        else
        {
            entity = await _dbContext.SatellitePatrimonialCustodyRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.CustodyFolio == folio, ct);
        }

        if (entity == null)
        {
            entity = new SatellitePatrimonialCustodyRecord
            {
                CompanyId = request.CompanyId,
                CustodyFolio = folio,
                BitacoraFolio = request.BitacoraFolio.Trim().ToUpperInvariant(),
                UnitNumber = request.UnitNumber.Trim().ToUpperInvariant(),
                DriverName = request.DriverName.Trim(),
                CustodianCompany = request.CustodianCompany.Trim(),
                GuardianName = request.GuardianName.Trim(),
                GpsProvider = request.GpsProvider.Trim(),
                EscortPlate = string.IsNullOrWhiteSpace(request.EscortPlate) ? null : request.EscortPlate.Trim().ToUpperInvariant(),
                RouteOrigin = request.RouteOrigin.Trim(),
                RouteDestination = request.RouteDestination.Trim(),
                DispatchedAtUtc = request.DispatchedAtUtc,
                ReleasedAtUtc = status == "LIBERADA" ? nowUtc : null,
                CustodyFee = request.CustodyFee,
                Status = status,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.SatellitePatrimonialCustodyRecords.Add(entity);
        }
        else
        {
            entity.BitacoraFolio = request.BitacoraFolio.Trim().ToUpperInvariant();
            entity.UnitNumber = request.UnitNumber.Trim().ToUpperInvariant();
            entity.DriverName = request.DriverName.Trim();
            entity.CustodianCompany = request.CustodianCompany.Trim();
            entity.GuardianName = request.GuardianName.Trim();
            entity.GpsProvider = request.GpsProvider.Trim();
            entity.EscortPlate = string.IsNullOrWhiteSpace(request.EscortPlate) ? null : request.EscortPlate.Trim().ToUpperInvariant();
            entity.RouteOrigin = request.RouteOrigin.Trim();
            entity.RouteDestination = request.RouteDestination.Trim();
            entity.DispatchedAtUtc = request.DispatchedAtUtc;
            entity.CustodyFee = request.CustodyFee;
            entity.Status = status;
            if (status == "LIBERADA" && !entity.ReleasedAtUtc.HasValue)
                entity.ReleasedAtUtc = nowUtc;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<SatellitePatrimonialCustodyLegacyDto>.Success(MapCustodyDto(entity));
    }

    public async Task<Result<CrmExecutiveDashboardLegacyDto>> GetCrmExecutiveDashboardLegacyAsync(
        int companyId,
        int year,
        int month,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || year < 2020 || month is < 1 or > 12)
            return Result<CrmExecutiveDashboardLegacyDto>.Failure("CompanyId, Año y Mes son obligatorios.", "VALIDATION_ERROR");

        var periodStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var periodEnd = periodStart.AddMonths(1);
        var todayUtc = DateTime.UtcNow.Date;
        var tomorrowUtc = todayUtc.AddDays(1);

        var goal = await _dbContext.CrmExecutiveDashboardGoalRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.GoalYear == year && x.GoalMonth == month, ct);

        var monthlyQuotes = await _dbContext.CrmSalesQuotationRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO"
                && x.QuoteDateUtc >= periodStart && x.QuoteDateUtc < periodEnd)
            .ToListAsync(ct);

        var actualSales = monthlyQuotes.Sum(q => q.TotalAmount);
        var opportunitiesCount = monthlyQuotes.Count;

        var contacts = await _dbContext.CrmContactDirectoryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive)
            .ToListAsync(ct);

        var prospectsCount = contacts.Count(c => !string.Equals(c.ContactType, "CLIENTE", StringComparison.OrdinalIgnoreCase));
        var activeClientsCount = contacts.Count(c => string.Equals(c.ContactType, "CLIENTE", StringComparison.OrdinalIgnoreCase));

        var pendingTasks = await _dbContext.CrmContactTaskFollowUpRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.Status == "ACTIVO")
            .OrderBy(x => x.ScheduledDateUtc)
            .Take(20)
            .Select(x => $"{x.Description} ({x.ScheduledDateUtc:dd/MM/yyyy})")
            .ToListAsync(ct);

        var newProspectsToday = contacts
            .Where(c => c.CreatedAtUtc >= todayUtc && c.CreatedAtUtc < tomorrowUtc)
            .Select(c => c.ContactName)
            .ToList();

        var monthlyGoal = goal?.MonthlySalesGoalAmount ?? 0m;
        var attainment = monthlyGoal > 0m ? Math.Round((actualSales / monthlyGoal) * 100m, 2) : 0m;

        return Result<CrmExecutiveDashboardLegacyDto>.Success(new CrmExecutiveDashboardLegacyDto(
            companyId,
            year,
            month,
            monthlyGoal,
            actualSales,
            attainment,
            opportunitiesCount,
            prospectsCount,
            activeClientsCount,
            pendingTasks,
            newProspectsToday));
    }

    public async Task<Result<CrmExecutiveDashboardLegacyDto>> SaveCrmExecutiveDashboardGoalLegacyAsync(
        SaveCrmExecutiveDashboardGoalLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveCrmExecutiveDashboardGoalLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<CrmExecutiveDashboardLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.CrmExecutiveDashboardGoalRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.GoalYear == request.GoalYear && x.GoalMonth == request.GoalMonth, ct);

        if (entity == null)
        {
            entity = new CrmExecutiveDashboardGoalRecord
            {
                CompanyId = request.CompanyId,
                GoalYear = request.GoalYear,
                GoalMonth = request.GoalMonth,
                MonthlySalesGoalAmount = request.MonthlySalesGoalAmount,
                MonthlyOpportunitiesTarget = request.MonthlyOpportunitiesTarget,
                MonthlyProspectsTarget = request.MonthlyProspectsTarget,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.CrmExecutiveDashboardGoalRecords.Add(entity);
        }
        else
        {
            entity.MonthlySalesGoalAmount = request.MonthlySalesGoalAmount;
            entity.MonthlyOpportunitiesTarget = request.MonthlyOpportunitiesTarget;
            entity.MonthlyProspectsTarget = request.MonthlyProspectsTarget;
            entity.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetCrmExecutiveDashboardLegacyAsync(request.CompanyId, request.GoalYear, request.GoalMonth, ct);
    }

    private static SatellitePatrimonialCustodyLegacyDto MapCustodyDto(SatellitePatrimonialCustodyRecord x) =>
        new(
            x.Id, x.CompanyId, x.CustodyFolio, x.BitacoraFolio, x.UnitNumber, x.DriverName,
            x.CustodianCompany, x.GuardianName, x.GpsProvider, x.EscortPlate,
            x.RouteOrigin, x.RouteDestination, x.DispatchedAtUtc, x.ReleasedAtUtc, x.CustodyFee, x.Status, x.Notes);
}
