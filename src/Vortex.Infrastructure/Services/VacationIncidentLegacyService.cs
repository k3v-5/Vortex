using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public sealed partial class VacationIncidentLegacyService : IVacationIncidentLegacyService
{
    private readonly VortexDbContext _db;
    private readonly IValidator<SaveVacationPeriodCatalogRequest> _periodValidator;
    private readonly IValidator<SaveEmployeeVacationIncidentRequest> _incidentValidator;

    public VacationIncidentLegacyService(
        VortexDbContext db,
        IValidator<SaveVacationPeriodCatalogRequest> periodValidator,
        IValidator<SaveEmployeeVacationIncidentRequest> incidentValidator)
    {
        _db = db;
        _periodValidator = periodValidator;
        _incidentValidator = incidentValidator;
    }

    public async Task<Result<IReadOnlyList<VacationPeriodCatalogDto>>> ListVacationPeriodsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<VacationPeriodCatalogDto>>.Failure("Empresa requerida.", "VALIDATION");

        var rows = await _db.VacationFiscalPeriodCatalogs
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.StartYear)
            .ToListAsync(ct);

        return Result<IReadOnlyList<VacationPeriodCatalogDto>>.Success(rows.Select(MapPeriodDto).ToList());
    }

    public async Task<Result<VacationPeriodCatalogDto>> SaveVacationPeriodAsync(
        SaveVacationPeriodCatalogRequest request,
        CancellationToken ct = default)
    {
        var vr = await _periodValidator.ValidateAsync(request, ct);
        if (!vr.IsValid)
            return Result<VacationPeriodCatalogDto>.Failure(string.Join(" ", vr.Errors.Select(e => e.ErrorMessage)), "VALIDATION");

        var duplicate = await _db.VacationFiscalPeriodCatalogs
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.StartYear == request.StartYear && x.EndYear == request.EndYear && x.Id != request.Id && !x.IsDeleted, ct);

        if (duplicate != null)
            return Result<VacationPeriodCatalogDto>.Failure($"El periodo {request.StartYear}-{request.EndYear} ya existe.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var label = $"{request.StartYear}-{request.EndYear}";

        VacationFiscalPeriodCatalog entity;
        if (request.Id > 0)
        {
            var found = await _db.VacationFiscalPeriodCatalogs
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.Id == request.Id && !x.IsDeleted, ct);
            if (found == null)
                return Result<VacationPeriodCatalogDto>.Failure("Periodo vacacional no encontrado.", "NOT_FOUND");
            entity = found;
            entity.StartYear = request.StartYear;
            entity.EndYear = request.EndYear;
            entity.PeriodLabel = label;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }
        else
        {
            entity = new VacationFiscalPeriodCatalog
            {
                CompanyId = request.CompanyId,
                StartYear = request.StartYear,
                EndYear = request.EndYear,
                PeriodLabel = label,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.VacationFiscalPeriodCatalogs.Add(entity);
        }

        await _db.SaveChangesAsync(ct);
        return Result<VacationPeriodCatalogDto>.Success(MapPeriodDto(entity));
    }

    public async Task<Result<EmployeeVacationInfoDto>> GetEmployeeVacationInfoAsync(
        int companyId,
        int employeeId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || employeeId <= 0)
            return Result<EmployeeVacationInfoDto>.Failure("Empresa y trabajador requeridos.", "VALIDATION");

        var emp = await _db.Employees
            .Include(e => e.Employment)
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CompanyId == companyId && e.Id == employeeId && !e.IsDeleted, ct);

        if (emp == null)
            return Result<EmployeeVacationInfoDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var periods = await _db.EmployeeVacationPeriodBalances
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.EmployeeId == employeeId && !b.IsDeleted)
            .ToListAsync(ct);

        var catalogIds = periods.Select(p => p.VacationPeriodId).Distinct().ToList();
        var catalogs = catalogIds.Count == 0
            ? new Dictionary<int, string>()
            : await _db.VacationFiscalPeriodCatalogs
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && catalogIds.Contains(c.Id) && !c.IsDeleted)
                .ToDictionaryAsync(c => c.Id, c => c.PeriodLabel, ct);

        var balanceDtos = periods
            .Select(b => new EmployeeVacationPeriodBalanceDto(
                b.Id, b.CompanyId, b.EmployeeId, b.VacationPeriodId,
                catalogs.TryGetValue(b.VacationPeriodId, out var lbl) ? lbl : $"Periodo #{b.VacationPeriodId}",
                b.SeniorityYears, b.EntitledDays, b.ProportionalDays, b.VacationBonusDays,
                b.VacationBonusAmount, b.RemainingBalanceDays, b.Status))
            .OrderByDescending(b => b.PeriodLabel)
            .ToList();

        var legacyBalance = await _db.VacationLeaveBalances
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.EmployeeId == employeeId && !b.IsDeleted, ct);

        var hireDate = emp.Employment?.HireDate ?? emp.CreatedAtUtc;
        int seniority = balanceDtos.FirstOrDefault()?.SeniorityYears ?? legacyBalance?.SeniorityYears ?? Math.Max(1, (int)((DateTime.UtcNow - hireDate).TotalDays / 365.0));
        int entitled = balanceDtos.Sum(b => b.EntitledDays) > 0 ? balanceDtos.Sum(b => b.EntitledDays) : (legacyBalance?.TotalEarnedDays ?? 12);
        int proportional = balanceDtos.Sum(b => b.ProportionalDays);
        decimal bonus = balanceDtos.Sum(b => b.VacationBonusAmount) > 0 ? balanceDtos.Sum(b => b.VacationBonusAmount) : (legacyBalance?.VacationBonusAmount ?? 0m);
        decimal remaining = balanceDtos.Count > 0 ? balanceDtos.Sum(b => b.RemainingBalanceDays) : (legacyBalance?.RemainingDaysBalance ?? entitled);

        return Result<EmployeeVacationInfoDto>.Success(new EmployeeVacationInfoDto(
            emp.Id,
            companyId,
            emp.EmployeeNumber,
            $"{emp.FirstName} {emp.LastName}".Trim(),
            hireDate,
            seniority,
            entitled,
            proportional,
            bonus,
            remaining,
            balanceDtos));
    }

    public async Task<Result<EmployeeVacationPeriodBalanceDto>> SaveEmployeePeriodBalanceAsync(
        SaveEmployeeVacationPeriodBalanceRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.EmployeeId <= 0 || request.VacationPeriodId <= 0)
            return Result<EmployeeVacationPeriodBalanceDto>.Failure("Empresa, trabajador y periodo son requeridos.", "VALIDATION");

        var empExists = await _db.Employees.IgnoreQueryFilters().AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, ct);
        if (!empExists)
            return Result<EmployeeVacationPeriodBalanceDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var period = await _db.VacationFiscalPeriodCatalogs.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.VacationPeriodId && !p.IsDeleted, ct);
        if (period == null)
            return Result<EmployeeVacationPeriodBalanceDto>.Failure("Periodo vacacional no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.ActorUser) ? "SYSTEM" : request.ActorUser.Trim();
        var entity = await _db.EmployeeVacationPeriodBalances
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(b => b.CompanyId == request.CompanyId && b.EmployeeId == request.EmployeeId && b.VacationPeriodId == request.VacationPeriodId && !b.IsDeleted, ct);

        if (entity == null)
        {
            entity = new EmployeeVacationPeriodBalance
            {
                CompanyId = request.CompanyId,
                EmployeeId = request.EmployeeId,
                VacationPeriodId = request.VacationPeriodId,
                SeniorityYears = request.SeniorityYears,
                EntitledDays = request.EntitledDays,
                ProportionalDays = request.ProportionalDays,
                VacationBonusDays = request.VacationBonusDays,
                VacationBonusAmount = request.VacationBonusAmount,
                RemainingBalanceDays = request.RemainingBalanceDays,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _db.EmployeeVacationPeriodBalances.Add(entity);
        }
        else
        {
            entity.SeniorityYears = request.SeniorityYears;
            entity.EntitledDays = request.EntitledDays;
            entity.ProportionalDays = request.ProportionalDays;
            entity.VacationBonusDays = request.VacationBonusDays;
            entity.VacationBonusAmount = request.VacationBonusAmount;
            entity.RemainingBalanceDays = request.RemainingBalanceDays;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _db.SaveChangesAsync(ct);
        return Result<EmployeeVacationPeriodBalanceDto>.Success(new EmployeeVacationPeriodBalanceDto(
            entity.Id, entity.CompanyId, entity.EmployeeId, entity.VacationPeriodId, period.PeriodLabel,
            entity.SeniorityYears, entity.EntitledDays, entity.ProportionalDays, entity.VacationBonusDays,
            entity.VacationBonusAmount, entity.RemainingBalanceDays, entity.Status));
    }

    private static VacationPeriodCatalogDto MapPeriodDto(VacationFiscalPeriodCatalog x) => new(
        x.Id, x.CompanyId, x.StartYear, x.EndYear, x.PeriodLabel, x.Status);
}
