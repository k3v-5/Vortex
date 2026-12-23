using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.DriverTravelExpenses.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverTravelExpenseService
{
    public async Task<TeamAdvanceSplitDetailDto> GetTeamAdvanceSplitDetailsAsync(
        int conceptId,
        int operator1Id,
        int? operator2Id,
        string? tripLogIds,
        int companyId,
        CancellationToken ct = default)
    {
        var op1 = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == operator1Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        Employee? op2 = null;
        if (operator2Id is > 0)
        {
            op2 = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == operator2Id.Value && e.CompanyId == companyId && !e.IsDeleted, ct);
        }

        var query = _context.DriverTravelAdvances
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.OperatorEmployeeId == operator1Id && a.Status != DriverAdvanceStatus.CANCELADO);

        if (!string.IsNullOrWhiteSpace(tripLogIds))
        {
            var parsedIds = tripLogIds
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();

            if (parsedIds.Count > 0)
                query = query.Where(a => a.AssignmentOrderId.HasValue && parsedIds.Contains(a.AssignmentOrderId.Value));
        }

        var advances = await query.ToListAsync(ct);
        var items = advances.Select(a =>
        {
            var baseAmount = a.OriginalAmountBeforeSplit ?? (a.AuthorizedAmount > 0 ? a.AuthorizedAmount : a.RequestedAmount);
            return new TeamAdvanceSplitItemDto(
                a.Id,
                "ANTICIPO_VIAJE",
                baseAmount,
                a.AuthorizedAmount > 0 ? a.AuthorizedAmount : a.RequestedAmount,
                0m
            );
        }).ToList();

        return new TeamAdvanceSplitDetailDto(
            operator1Id,
            op1?.FullName ?? $"OPERADOR #{operator1Id}",
            op2?.Id ?? operator2Id,
            op2?.FullName,
            conceptId > 0 ? $"CONCEPTO #{conceptId}" : "ANTICIPO OPERADOR",
            items
        );
    }

    public async Task<SplitTeamAdvanceResultDto> SplitTeamAdvanceAsync(
        SplitTeamAdvancePayload payload,
        int companyId,
        CancellationToken ct = default)
    {
        if (payload.Operator2Id is null or <= 0)
        {
            return new SplitTeamAdvanceResultDto(false, "No se puede dividir el anticipo sin un segundo operador", 0);
        }

        var op2Id = payload.Operator2Id.Value;
        var op2 = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == op2Id && e.CompanyId == companyId && !e.IsDeleted, ct);
        var op2Name = op2?.FullName ?? $"OPERADOR #{op2Id}";
        var performer = string.IsNullOrWhiteSpace(payload.User) ? "SYSTEM" : payload.User.Trim();

        int updatedCount = 0;
        foreach (var item in payload.Items ?? [])
        {
            var original = await _context.DriverTravelAdvances
                .FirstOrDefaultAsync(a => a.Id == item.AdvanceId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (original == null) continue;

            original.OriginalAmountBeforeSplit ??= original.AuthorizedAmount > 0 ? original.AuthorizedAmount : original.RequestedAmount;
            original.AuthorizedAmount = item.MontoTitular;
            original.DisbursedAmount = item.MontoTitular;
            original.BalanceAmount = item.MontoTitular - original.VerifiedAmount;
            original.UpdatedAtUtc = DateTime.UtcNow;
            original.UpdatedBy = performer;

            var child = await _context.DriverTravelAdvances
                .FirstOrDefaultAsync(a => a.ParentAdvanceId == original.Id && a.OperatorEmployeeId == op2Id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (item.MontoTeam > 0)
            {
                if (child != null)
                {
                    child.RequestedAmount = item.MontoTeam;
                    child.AuthorizedAmount = item.MontoTeam;
                    child.DisbursedAmount = item.MontoTeam;
                    child.BalanceAmount = item.MontoTeam - child.VerifiedAmount;
                    child.UpdatedAtUtc = DateTime.UtcNow;
                    child.UpdatedBy = performer;
                }
                else
                {
                    child = new DriverTravelAdvance
                    {
                        CompanyId = companyId,
                        Folio = $"{original.Folio}-T2",
                        OperatorEmployeeId = op2Id,
                        OperatorName = op2Name,
                        UnitId = original.UnitId,
                        UnitEconomicNumber = original.UnitEconomicNumber,
                        AssignmentOrderId = original.AssignmentOrderId,
                        RouteName = original.RouteName,
                        OriginCity = original.OriginCity,
                        DestinationCity = original.DestinationCity,
                        RequestDateUtc = original.RequestDateUtc,
                        DepartureDateUtc = original.DepartureDateUtc,
                        EstimatedReturnDateUtc = original.EstimatedReturnDateUtc,
                        ActualReturnDateUtc = original.ActualReturnDateUtc,
                        RequestedAmount = item.MontoTeam,
                        AuthorizedAmount = item.MontoTeam,
                        DisbursedAmount = item.MontoTeam,
                        VerifiedAmount = 0m,
                        BalanceAmount = item.MontoTeam,
                        Status = original.Status,
                        ParentAdvanceId = original.Id,
                        OriginalAmountBeforeSplit = original.OriginalAmountBeforeSplit,
                        Comments = $"División Team B1 de anticipo {original.Folio}",
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = performer
                    };
                    _context.DriverTravelAdvances.Add(child);
                }
            }

            updatedCount++;
        }

        if (updatedCount == 0)
        {
            return new SplitTeamAdvanceResultDto(false, "Ocurrió un error, contacte a soporte.", 0);
        }

        await _context.SaveChangesAsync(ct);
        return new SplitTeamAdvanceResultDto(true, "Guardado correctamente.", updatedCount);
    }
}
