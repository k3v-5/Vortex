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

public partial class DriverTravelExpenseService
{
    public async Task<Result<IReadOnlyList<PendingViaticoForUnionDto>>> ListPendingViaticosForUnionLegacyAsync(
        int companyId,
        int? employeeId = null,
        string? filter = null,
        CancellationToken ct = default)
    {
        var query = _context.DriverTravelAdvances
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted &&
                        a.Status != DriverAdvanceStatus.CANCELADO &&
                        a.Status != DriverAdvanceStatus.LIQUIDADO);

        if (employeeId is > 0)
            query = query.Where(a => a.OperatorEmployeeId == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(a =>
                a.Folio.ToLower().Contains(term) ||
                a.OperatorName.ToLower().Contains(term));
        }

        var rows = await query
            .OrderByDescending(a => a.Id)
            .Select(a => new PendingViaticoForUnionDto(
                a.Id, a.Folio, a.OperatorEmployeeId, a.OperatorName, a.RequestDateUtc,
                a.RequestedAmount, a.AuthorizedAmount, a.DisbursedAmount, a.VerifiedAmount,
                a.BalanceAmount, a.VerifiedAmount - a.AuthorizedAmount, a.Status.ToString(),
                a.IsConsolidated, a.ParentAdvanceId))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PendingViaticoForUnionDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<JoinedViaticoUnionItemDto>>> ListJoinedViaticoUnionLinksLegacyAsync(
        int companyId,
        int masterAdvanceId,
        CancellationToken ct = default)
    {
        var links = await _context.DriverTravelConsolidationLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.MasterAdvanceId == masterAdvanceId && !l.IsDeleted)
            .OrderByDescending(l => l.Id)
            .ToListAsync(ct);

        var joinedIds = links.Select(l => l.JoinedAdvanceId).ToList();
        var folios = await _context.DriverTravelAdvances
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && joinedIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a.Folio, ct);

        var result = links.Select(l => new JoinedViaticoUnionItemDto(
            l.Id, l.MasterAdvanceId, l.JoinedAdvanceId,
            folios.TryGetValue(l.JoinedAdvanceId, out var f) ? f : $"VIA-{l.JoinedAdvanceId}",
            l.JoinedRequestedAmount, l.JoinedDisbursedAmount, l.JoinedVerifiedAmount,
            l.JoinedBalanceAmount, l.Notes, l.CreatedAtUtc, l.CreatedBy)).ToList();

        return Result<IReadOnlyList<JoinedViaticoUnionItemDto>>.Success(result);
    }

    public async Task<Result<ViaticosUnionResultDto>> SaveViaticosUnionLegacyAsync(
        int companyId,
        SaveViaticosUnionRequest request,
        string user,
        CancellationToken ct = default)
    {
        var childIds = request.ChildAdvanceIds?.Distinct().Where(id => id > 0).ToList() ?? [];
        if (request.MasterAdvanceId <= 0 || childIds.Count == 0)
            return Result<ViaticosUnionResultDto>.Failure("Se requiere la solicitud maestra y al menos una solicitud hija para unir.");

        if (childIds.Contains(request.MasterAdvanceId))
            return Result<ViaticosUnionResultDto>.Failure("No es posible unir una solicitud consigo misma.");

        var master = await _context.DriverTravelAdvances
            .FirstOrDefaultAsync(a => a.Id == request.MasterAdvanceId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (master is null || master.Status is DriverAdvanceStatus.CANCELADO or DriverAdvanceStatus.LIQUIDADO)
            return Result<ViaticosUnionResultDto>.Failure("La solicitud maestra no existe o no admite unión en su estatus actual.");

        var children = await _context.DriverTravelAdvances
            .Where(a => a.CompanyId == companyId && childIds.Contains(a.Id) && !a.IsDeleted)
            .ToListAsync(ct);

        if (children.Count != childIds.Count)
            return Result<ViaticosUnionResultDto>.Failure("Una o más solicitudes a unir no existen o pertenecen a otra empresa.");

        if (children.Any(c => c.Status is DriverAdvanceStatus.CANCELADO or DriverAdvanceStatus.LIQUIDADO))
            return Result<ViaticosUnionResultDto>.Failure("No es posible unir solicitudes en estatus CANCELADO o LIQUIDADO.");

        var alreadyLinked = await _context.DriverTravelConsolidationLinks
            .AnyAsync(l => l.CompanyId == companyId && childIds.Contains(l.JoinedAdvanceId) && !l.IsDeleted, ct);
        if (alreadyLinked)
            return Result<ViaticosUnionResultDto>.Failure("Al menos una de las solicitudes seleccionadas ya se encuentra unida a otro expediente.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var child in children)
        {
            _context.DriverTravelConsolidationLinks.Add(new DriverTravelConsolidationLink
            {
                CompanyId = companyId,
                MasterAdvanceId = master.Id,
                JoinedAdvanceId = child.Id,
                JoinedRequestedAmount = child.RequestedAmount,
                JoinedAuthorizedAmount = child.AuthorizedAmount,
                JoinedDisbursedAmount = child.DisbursedAmount,
                JoinedVerifiedAmount = child.VerifiedAmount,
                JoinedBalanceAmount = child.BalanceAmount,
                Notes = request.Notes?.Trim() ?? string.Empty,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            });

            master.RequestedAmount += child.RequestedAmount;
            master.AuthorizedAmount += child.AuthorizedAmount;
            master.DisbursedAmount += child.DisbursedAmount;
            master.VerifiedAmount += child.VerifiedAmount;

            child.ParentAdvanceId = master.Id;
            child.IsConsolidated = true;
            child.Status = DriverAdvanceStatus.CANCELADO;
            child.CancellationReason = $"Unido a solicitud de viático #{master.Id} ({master.Folio})";
            child.UpdatedAtUtc = DateTime.UtcNow;
            child.UpdatedBy = normalizedUser;
        }

        master.BalanceAmount = master.DisbursedAmount - master.VerifiedAmount;
        master.IsConsolidated = true;
        master.UpdatedAtUtc = DateTime.UtcNow;
        master.UpdatedBy = normalizedUser;

        await _context.SaveChangesAsync(ct);

        var links = (await ListJoinedViaticoUnionLinksLegacyAsync(companyId, master.Id, ct)).Value ?? [];
        return Result<ViaticosUnionResultDto>.Success(new ViaticosUnionResultDto(
            master.Id,
            children.Count,
            master.RequestedAmount,
            master.DisbursedAmount,
            master.VerifiedAmount,
            master.BalanceAmount,
            links));
    }
}
