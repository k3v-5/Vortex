using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService
{
    public async Task<Result<IReadOnlyList<FuelTripAuditItemDto>>> GetFuelTripAuditsAsync(
        FuelTripAuditFilterDto filter,
        CancellationToken ct = default)
    {
        var companyId = filter.CompanyId ?? (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var query = _context.FuelTripAuditRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter.AuditStatus) && filter.AuditStatus != "TODOS")
        {
            query = query.Where(a => a.AuditStatus == filter.AuditStatus);
        }

        if (!string.IsNullOrWhiteSpace(filter.UnitEconomicNumber))
        {
            var unitSearch = filter.UnitEconomicNumber.Trim();
            query = query.Where(a => a.UnitEconomicNumber.Contains(unitSearch));
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(a => a.AuditedAtUtc >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(a => a.AuditedAtUtc <= filter.EndDate.Value);
        }

        var list = await query
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(300)
            .Select(a => new FuelTripAuditItemDto(
                a.Id,
                a.CompanyId,
                a.SettlementId,
                a.SettlementFolio,
                a.UnitId,
                a.UnitEconomicNumber,
                a.OperatorId,
                a.OperatorName,
                a.TotalKmTraveled,
                a.TotalLitersLoaded,
                a.ActualEfficiencyKmPerLiter,
                a.TargetEfficiencyKmPerLiter,
                a.EfficiencyVariancePercent,
                a.FuelDeductionAmount,
                a.FuelBonusAmount,
                a.AuditStatus,
                a.AuditedAtUtc,
                a.AuditedBy
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<FuelTripAuditItemDto>>.Success(list);
    }

    public async Task<Result<FuelTripAuditItemDto>> RegisterFuelTripAuditAsync(
        RegisterFuelTripAuditRequest request,
        string username,
        CancellationToken ct = default)
    {
        var actualEfficiency = request.TotalLitersLoaded > 0m
            ? Math.Round(request.TotalKmTraveled / request.TotalLitersLoaded, 4)
            : 0m;

        var variance = request.TargetEfficiencyKmPerLiter > 0m
            ? Math.Round(((actualEfficiency - request.TargetEfficiencyKmPerLiter) / request.TargetEfficiencyKmPerLiter) * 100m, 4)
            : 0m;

        var status = variance >= 0m
            ? "VERDE"
            : (variance >= -5.0m ? "AMARILLO" : "ROJO");

        var deduction = 0m;
        if (actualEfficiency < request.TargetEfficiencyKmPerLiter && actualEfficiency > 0m)
        {
            var litersDeficit = (request.TotalKmTraveled / actualEfficiency) - (request.TotalKmTraveled / request.TargetEfficiencyKmPerLiter);
            deduction = Math.Round(litersDeficit * request.DieselPricePerLiter, 4);
        }

        var bonus = 0m;
        if (actualEfficiency > request.TargetEfficiencyKmPerLiter)
        {
            var litersSaved = (request.TotalKmTraveled / request.TargetEfficiencyKmPerLiter) - (request.TotalKmTraveled / actualEfficiency);
            bonus = Math.Round(litersSaved * request.BonusRatePerLiter, 4);
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        var entity = await _context.FuelTripAuditRecords
            .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId &&
                                      a.SettlementId == request.SettlementId &&
                                      !a.IsDeleted, ct);

        if (entity == null)
        {
            entity = new FuelTripAuditRecord
            {
                CompanyId = request.CompanyId,
                SettlementId = request.SettlementId,
                SettlementFolio = request.SettlementFolio,
                UnitId = request.UnitId,
                UnitEconomicNumber = request.UnitEconomicNumber,
                OperatorId = request.OperatorId,
                OperatorName = request.OperatorName,
                TotalKmTraveled = request.TotalKmTraveled,
                TotalLitersLoaded = request.TotalLitersLoaded,
                ActualEfficiencyKmPerLiter = actualEfficiency,
                TargetEfficiencyKmPerLiter = request.TargetEfficiencyKmPerLiter,
                EfficiencyVariancePercent = variance,
                FuelDeductionAmount = deduction,
                FuelBonusAmount = bonus,
                AuditStatus = status,
                AuditedAtUtc = now,
                AuditedBy = user,
                CreatedAtUtc = now,
                CreatedBy = user
            };
            _context.FuelTripAuditRecords.Add(entity);
        }
        else
        {
            entity.SettlementFolio = request.SettlementFolio;
            entity.UnitId = request.UnitId;
            entity.UnitEconomicNumber = request.UnitEconomicNumber;
            entity.OperatorId = request.OperatorId;
            entity.OperatorName = request.OperatorName;
            entity.TotalKmTraveled = request.TotalKmTraveled;
            entity.TotalLitersLoaded = request.TotalLitersLoaded;
            entity.ActualEfficiencyKmPerLiter = actualEfficiency;
            entity.TargetEfficiencyKmPerLiter = request.TargetEfficiencyKmPerLiter;
            entity.EfficiencyVariancePercent = variance;
            entity.FuelDeductionAmount = deduction;
            entity.FuelBonusAmount = bonus;
            entity.AuditStatus = status;
            entity.AuditedAtUtc = now;
            entity.AuditedBy = user;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);

        var dto = new FuelTripAuditItemDto(
            entity.Id,
            entity.CompanyId,
            entity.SettlementId,
            entity.SettlementFolio,
            entity.UnitId,
            entity.UnitEconomicNumber,
            entity.OperatorId,
            entity.OperatorName,
            entity.TotalKmTraveled,
            entity.TotalLitersLoaded,
            entity.ActualEfficiencyKmPerLiter,
            entity.TargetEfficiencyKmPerLiter,
            entity.EfficiencyVariancePercent,
            entity.FuelDeductionAmount,
            entity.FuelBonusAmount,
            entity.AuditStatus,
            entity.AuditedAtUtc,
            entity.AuditedBy
        );

        return Result<FuelTripAuditItemDto>.Success(dto);
    }

    public async Task<Result<FuelAuditSummaryDto>> GetFuelAuditSummaryAsync(
        int companyId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken ct = default)
    {
        var targetCompany = companyId > 0 ? companyId : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var query = _context.FuelTripAuditRecords
            .AsNoTracking()
            .Where(a => a.CompanyId == targetCompany && !a.IsDeleted);

        if (startDate.HasValue)
        {
            query = query.Where(a => a.AuditedAtUtc >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(a => a.AuditedAtUtc <= endDate.Value);
        }

        var list = await query.ToListAsync(ct);

        var summary = new FuelAuditSummaryDto(
            TotalAuditedTrips: list.Count,
            GreenCount: list.Count(a => a.AuditStatus == "VERDE"),
            YellowCount: list.Count(a => a.AuditStatus == "AMARILLO"),
            RedCount: list.Count(a => a.AuditStatus == "ROJO"),
            TotalDeductionsAmount: list.Sum(a => a.FuelDeductionAmount),
            TotalBonusAmount: list.Sum(a => a.FuelBonusAmount)
        );

        return Result<FuelAuditSummaryDto>.Success(summary);
    }
}
