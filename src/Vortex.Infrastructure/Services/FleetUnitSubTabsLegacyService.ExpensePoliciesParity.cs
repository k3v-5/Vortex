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

public partial class FleetUnitSubTabsLegacyService
{
    public async Task<Result<IReadOnlyList<UnitTravelExpensePolicyDto>>> ListUnitExpensePoliciesAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitTravelExpensePolicyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.UnitTravelExpensePolicies
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.UnitEconomicNumber.ToUpper().Contains(term)
                || p.OwnerName.ToUpper().Contains(term)
                || p.FuelCardNumber.ToUpper().Contains(term)
                || p.PolicySummary.ToUpper().Contains(term));
        }

        var rows = await query.OrderBy(p => p.UnitEconomicNumber).ToListAsync(ct);
        return Result<IReadOnlyList<UnitTravelExpensePolicyDto>>.Success(rows.Select(MapExpensePolicy).ToList());
    }

    public async Task<Result<UnitTravelExpensePolicyDto>> GetUnitExpensePolicyByUnitAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitTravelExpensePolicyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var policy = await _context.UnitTravelExpensePolicies
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unitId && !p.IsDeleted, ct);

        return policy is null
            ? Result<UnitTravelExpensePolicyDto>.Failure("Política de viáticos para la unidad no encontrada.", "NOT_FOUND")
            : Result<UnitTravelExpensePolicyDto>.Success(MapExpensePolicy(policy));
    }

    public async Task<Result<IReadOnlyList<UnitTravelExpensePolicyHistoryDto>>> ListUnitExpensePolicyHistoryAsync(
        int companyId,
        int? unitId = null,
        int? policyId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<UnitTravelExpensePolicyHistoryDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.UnitTravelExpensePolicyHistories
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == companyId && !h.IsDeleted);
        if (unitId is > 0)
            query = query.Where(h => h.UnitId == unitId.Value);
        if (policyId is > 0)
            query = query.Where(h => h.PolicyId == policyId.Value);

        var rows = await query
            .OrderByDescending(h => h.VersionNumber)
            .ThenByDescending(h => h.RecordedAtUtc)
            .Select(h => new UnitTravelExpensePolicyHistoryDto(
                h.Id, h.CompanyId, h.PolicyId, h.UnitId, h.VersionNumber,
                h.ChangeReason, h.PreviousPolicySummary, h.NewPolicySummary,
                h.PreviousDailyCapMxn, h.NewDailyCapMxn, h.RecordedAtUtc, h.RecordedBy))
            .ToListAsync(ct);

        return Result<IReadOnlyList<UnitTravelExpensePolicyHistoryDto>>.Success(rows);
    }

    public async Task<Result<UnitTravelExpensePolicyDto>> SaveUnitExpensePolicyAsync(
        SaveUnitTravelExpensePolicyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitTravelExpensePolicyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");
        if (request.DailyAllowanceCapMxn < 0m || request.TollCapMxn < 0m || request.FuelCapMxn < 0m || request.OtherExpenseCapMxn < 0m)
            return Result<UnitTravelExpensePolicyDto>.Failure("Los topes de viáticos de la unidad no pueden ser negativos.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitTravelExpensePolicyDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var fuelCard = request.FuelCardNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!string.IsNullOrEmpty(fuelCard))
        {
            bool cardInUse = await _context.UnitTravelExpensePolicies
                .AsNoTracking()
                .IgnoreQueryFilters()
                .AnyAsync(p => p.CompanyId == request.CompanyId && !p.IsDeleted && p.UnitId != unit.Id && p.FuelCardNumber == fuelCard, ct);
            if (cardInUse)
                return Result<UnitTravelExpensePolicyDto>.Failure("La tarjeta asignada ya está vinculada a otra unidad activa.", "CONFLICT");
        }

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var policy = await _context.UnitTravelExpensePolicies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UnitId == unit.Id && !p.IsDeleted, ct);

        string prevSummary = policy?.PolicySummary ?? string.Empty;
        decimal prevDailyCap = policy?.DailyAllowanceCapMxn ?? 0m;

        if (policy is null)
        {
            policy = new UnitTravelExpensePolicyRecord
            {
                CompanyId = request.CompanyId,
                UnitId = unit.Id,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitTravelExpensePolicies.Add(policy);
        }
        else
        {
            policy.UpdatedBy = actor;
            policy.UpdatedAtUtc = now;
        }

        policy.UnitEconomicNumber = unit.EconomicNumber;
        policy.OwnerId = request.OwnerId;
        policy.OwnerName = request.OwnerName?.Trim() ?? string.Empty;
        policy.FuelCardNumber = fuelCard;
        policy.ElectronicTagNumber = request.ElectronicTagNumber?.Trim().ToUpperInvariant() ?? string.Empty;
        policy.DailyAllowanceCapMxn = request.DailyAllowanceCapMxn;
        policy.TollCapMxn = request.TollCapMxn;
        policy.FuelCapMxn = request.FuelCapMxn;
        policy.OtherExpenseCapMxn = request.OtherExpenseCapMxn;
        policy.PolicySummary = request.PolicySummary?.Trim() ?? string.Empty;
        policy.IsPolicyActive = request.IsPolicyActive;
        policy.EffectiveFromUtc = request.EffectiveFromUtc;
        policy.EffectiveToUtc = request.EffectiveToUtc;
        policy.AuthorizedBy = actor;
        policy.Status = request.IsPolicyActive ? "ACTIVO" : "INACTIVO";
        await _context.SaveChangesAsync(ct);

        int maxVer = await _context.UnitTravelExpensePolicyHistories
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == request.CompanyId && h.PolicyId == policy.Id)
            .Select(h => (int?)h.VersionNumber)
            .MaxAsync(ct) ?? 0;

        _context.UnitTravelExpensePolicyHistories.Add(new UnitTravelExpensePolicyHistoryRecord
        {
            CompanyId = request.CompanyId,
            PolicyId = policy.Id,
            UnitId = unit.Id,
            VersionNumber = maxVer + 1,
            ChangeReason = string.IsNullOrWhiteSpace(request.ChangeReason)
                ? (maxVer == 0 ? "ALTA_POLITICA" : "ACTUALIZACION_POLITICA")
                : request.ChangeReason.Trim().ToUpperInvariant(),
            PreviousPolicySummary = prevSummary,
            NewPolicySummary = policy.PolicySummary,
            PreviousDailyCapMxn = prevDailyCap,
            NewDailyCapMxn = policy.DailyAllowanceCapMxn,
            RecordedAtUtc = now,
            RecordedBy = actor,
            CreatedBy = actor,
            CreatedAtUtc = now
        });
        await _context.SaveChangesAsync(ct);

        return Result<UnitTravelExpensePolicyDto>.Success(MapExpensePolicy(policy));
    }

    public async Task<Result<string>> DeleteUnitExpensePolicyAsync(
        int companyId,
        int policyId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var policy = await _context.UnitTravelExpensePolicies
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == policyId && !p.IsDeleted, ct);
        if (policy is null)
            return Result<string>.Failure("Política de gastos de la unidad no encontrada.", "NOT_FOUND");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        int maxVer = await _context.UnitTravelExpensePolicyHistories
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(h => h.CompanyId == companyId && h.PolicyId == policy.Id)
            .Select(h => (int?)h.VersionNumber)
            .MaxAsync(ct) ?? 0;

        _context.UnitTravelExpensePolicyHistories.Add(new UnitTravelExpensePolicyHistoryRecord
        {
            CompanyId = companyId,
            PolicyId = policy.Id,
            UnitId = policy.UnitId,
            VersionNumber = maxVer + 1,
            ChangeReason = "BAJA_POLITICA",
            PreviousPolicySummary = policy.PolicySummary,
            NewPolicySummary = string.Empty,
            PreviousDailyCapMxn = policy.DailyAllowanceCapMxn,
            NewDailyCapMxn = 0m,
            RecordedAtUtc = now,
            RecordedBy = actor,
            CreatedBy = actor,
            CreatedAtUtc = now
        });

        policy.Status = "ELIMINADO";
        policy.IsPolicyActive = false;
        policy.IsDeleted = true;
        policy.DeletedAtUtc = now;
        policy.DeletedBy = actor;
        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Política de gastos de la unidad eliminada correctamente.");
    }

    private static UnitTravelExpensePolicyDto MapExpensePolicy(UnitTravelExpensePolicyRecord p) =>
        new(
            p.Id, p.CompanyId, p.UnitId, p.UnitEconomicNumber, p.OwnerId, p.OwnerName,
            p.FuelCardNumber, p.ElectronicTagNumber, p.DailyAllowanceCapMxn, p.TollCapMxn,
            p.FuelCapMxn, p.OtherExpenseCapMxn, p.PolicySummary, p.IsPolicyActive,
            p.EffectiveFromUtc, p.EffectiveToUtc, p.AuthorizedBy, p.Status);
}
