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

public partial class TreasuryService
{
    public async Task<Result<PagedResult<TripComplementaryExpenseAuthorizationDto>>> SearchTripComplementaryExpensesLegacyAsync(
        TripComplementaryExpenseAuthorizationSearchRequest request,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = ResolveEffectiveCompanyId(request.CompanyId);
        var query = _context.TripComplementaryExpenseAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == effectiveCompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.ExpenseType))
        {
            query = query.Where(x => x.ExpenseTypeCode == request.ExpenseType);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(x =>
                x.TripFolio.Contains(term) ||
                x.DispatchOrderFolio.Contains(term) ||
                x.UnitNumber.Contains(term) ||
                x.OperatorName.Contains(term) ||
                x.ExpenseConcept.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TripComplementaryExpenseAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.ExpenseTypeCode,
                x.ExpenseConcept,
                x.TripFolio,
                x.DispatchOrderFolio,
                x.UnitNumber,
                x.OperatorEmployeeId,
                x.OperatorName,
                x.Amount,
                x.CurrencyCode,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Remarks))
            .ToListAsync(ct);

        return Result<PagedResult<TripComplementaryExpenseAuthorizationDto>>.Success(
            new PagedResult<TripComplementaryExpenseAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<TripComplementaryExpenseActionResult>> AuthorizeTripComplementaryExpenseLegacyAsync(
        AuthorizeTripComplementaryExpenseRequest request,
        string username,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = ResolveEffectiveCompanyId(request.CompanyId);
        var record = await _context.TripComplementaryExpenseAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == effectiveCompanyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<TripComplementaryExpenseActionResult>.Failure("Gasto complementario no encontrado.");
        }

        var action = request.Action.ToUpperInvariant();

        if (record.AuthorizationStatus == "AUTORIZADO" && action == "AUTORIZAR")
        {
            return Result<TripComplementaryExpenseActionResult>.Failure("EL GASTO YA FUE AUTORIZADO.");
        }

        if (record.AuthorizationStatus == "ELIMINADO")
        {
            return Result<TripComplementaryExpenseActionResult>.Failure("EL GASTO YA FUE ELIMINADO.");
        }

        if (record.AuthorizationStatus == "RECHAZADO" && action == "AUTORIZAR")
        {
            return Result<TripComplementaryExpenseActionResult>.Failure("EL GASTO YA FUE RECHAZADO.");
        }

        record.AuthorizationStatus = action switch
        {
            "AUTORIZAR" => "AUTORIZADO",
            "RECHAZAR" => "RECHAZADO",
            "CANCELAR" => "CANCELADO",
            _ => "PENDIENTE"
        };

        record.AuthorizedBy = username;
        record.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Remarks))
        {
            record.Remarks = request.Remarks;
        }

        await _context.SaveChangesAsync(ct);

        return Result<TripComplementaryExpenseActionResult>.Success(
            new TripComplementaryExpenseActionResult(true, $"Gasto complementario procesado como '{record.AuthorizationStatus}'.", record.AuthorizationStatus));
    }

    public async Task<Result<PagedResult<PerDiemViaticosAuthorizationDto>>> SearchPerDiemViaticosLegacyAsync(
        PerDiemViaticosAuthorizationSearchRequest request,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = ResolveEffectiveCompanyId(request.CompanyId);
        var query = _context.PerDiemViaticosAuthorizationRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == effectiveCompanyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(x => x.AuthorizationStatus == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.EmployeeTerm))
        {
            var term = request.EmployeeTerm.Trim();
            query = query.Where(x =>
                x.EmployeeName.Contains(term) ||
                x.TravelPurpose.Contains(term) ||
                x.RequestedBy.Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 25;

        var items = await query
            .OrderByDescending(x => x.RequestedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PerDiemViaticosAuthorizationDto(
                x.Id,
                x.CompanyId,
                x.EmployeeId,
                x.EmployeeName,
                x.TravelPurpose,
                x.DepartureDate,
                x.ReturnDate,
                x.TransportMode,
                x.RequestedAmount,
                x.AuthorizedAmount,
                x.CurrencyCode,
                x.AuthorizationStatus,
                x.AuthorizedBy,
                x.AuthorizedAtUtc,
                x.RequestedBy,
                x.RequestedAtUtc,
                x.Comments))
            .ToListAsync(ct);

        return Result<PagedResult<PerDiemViaticosAuthorizationDto>>.Success(
            new PagedResult<PerDiemViaticosAuthorizationDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<PerDiemViaticosActionResult>> AuthorizePerDiemViaticosLegacyAsync(
        AuthorizePerDiemViaticosRequest request,
        string username,
        CancellationToken ct = default)
    {
        var effectiveCompanyId = ResolveEffectiveCompanyId(request.CompanyId);
        var record = await _context.PerDiemViaticosAuthorizationRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == effectiveCompanyId && !x.IsDeleted, ct);

        if (record == null)
        {
            return Result<PerDiemViaticosActionResult>.Failure("Solicitud de viáticos no encontrada.");
        }

        var decision = request.Decision.ToUpperInvariant();

        if (record.AuthorizationStatus == "AUTORIZADO" && decision == "AUTORIZAR")
        {
            return Result<PerDiemViaticosActionResult>.Failure("El viático ya fue autorizado previamente.");
        }

        if (decision == "AUTORIZAR")
        {
            record.AuthorizationStatus = "AUTORIZADO";
            record.AuthorizedAmount = request.AuthorizedAmount > 0 ? request.AuthorizedAmount : record.RequestedAmount;
        }
        else if (decision == "RECHAZAR")
        {
            record.AuthorizationStatus = "RECHAZADO";
            record.AuthorizedAmount = 0m;
        }
        else
        {
            record.AuthorizationStatus = "CANCELADO";
            record.AuthorizedAmount = 0m;
        }

        record.AuthorizedBy = username;
        record.AuthorizedAtUtc = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.Comments))
        {
            record.Comments = request.Comments;
        }

        await _context.SaveChangesAsync(ct);

        return Result<PerDiemViaticosActionResult>.Success(
            new PerDiemViaticosActionResult(true, $"Solicitud de viáticos procesada como '{record.AuthorizationStatus}'.", record.AuthorizationStatus));
    }
}
