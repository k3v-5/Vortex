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

public partial class TreasuryService
{
    public async Task<Result<List<ClientDepositReturnLegacyDto>>> ListClientDepositReturnsLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? clientName = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ClientDepositReturnLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.ClientDepositReturnRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (startDateUtc.HasValue)
            query = query.Where(x => x.DepositDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.DepositDateUtc <= endDateUtc.Value);

        if (!string.IsNullOrWhiteSpace(clientName))
            query = query.Where(x => x.ClientName.Contains(clientName.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(x => x.DepositDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<ClientDepositReturnLegacyDto>>.Success(rows.Select(MapClientDepositReturnDto).ToList());
    }

    public async Task<Result<ClientDepositReturnLegacyDto>> UpsertClientDepositReturnLegacyAsync(
        UpsertClientDepositReturnLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertClientDepositReturnLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ClientDepositReturnLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var folio = request.DepositFolio.Trim();
        var nowUtc = DateTime.UtcNow;
        var existing = await _context.ClientDepositReturnRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.DepositFolio == folio, ct);

        if (existing == null)
        {
            existing = new ClientDepositReturnRecord
            {
                CompanyId = request.CompanyId,
                DepositFolio = folio,
                Status = "ACTIVO",
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _context.ClientDepositReturnRecords.Add(existing);
        }

        existing.ClientName = request.ClientName.Trim();
        existing.DepositDateUtc = request.DepositDateUtc;
        existing.Amount = request.Amount;
        existing.UpdatedBy = request.User.Trim();
        existing.UpdatedAtUtc = nowUtc;

        await _context.SaveChangesAsync(ct);
        return Result<ClientDepositReturnLegacyDto>.Success(MapClientDepositReturnDto(existing));
    }

    public async Task<Result<int>> CancelClientDepositReturnsLegacyAsync(
        CancelClientDepositReturnsLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CancelClientDepositReturnsLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var ids = request.DepositIds.Distinct().ToList();
        var items = await _context.ClientDepositReturnRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && ids.Contains(x.Id) && x.Status == "ACTIVO")
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<int>.Failure("No hay depósitos activos seleccionados para cancelar.", "NO_ACTIVE_DEPOSITS");

        var nowUtc = DateTime.UtcNow;
        var actor = request.User.Trim();
        foreach (var item in items)
        {
            item.Status = "CANCELADO";
            item.AccountingAccountId = request.AccountingAccountId;
            item.CancellationDateUtc = request.CancellationDateUtc;
            item.PolicyId = 800000 + item.Id;
            item.UpdatedBy = actor;
            item.UpdatedAtUtc = nowUtc;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(items.Count);
    }

    public async Task<Result<int>> UncancelClientDepositReturnsLegacyAsync(
        UncancelClientDepositReturnsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.DepositIds == null || request.DepositIds.Count == 0)
            return Result<int>.Failure("CompanyId y DepositIds son obligatorios.", "VALIDATION_ERROR");

        var ids = request.DepositIds.Distinct().ToList();
        var items = await _context.ClientDepositReturnRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && ids.Contains(x.Id) && x.Status == "CANCELADO")
            .ToListAsync(ct);

        if (items.Count == 0)
            return Result<int>.Failure("No hay depósitos cancelados para revertir.", "NO_CANCELLED_DEPOSITS");

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var item in items)
        {
            item.Status = "ACTIVO";
            item.AccountingAccountId = null;
            item.CancellationDateUtc = null;
            item.PolicyId = null;
            item.UpdatedBy = actor;
            item.UpdatedAtUtc = nowUtc;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(items.Count);
    }

    private static ClientDepositReturnLegacyDto MapClientDepositReturnDto(ClientDepositReturnRecord x)
    {
        return new ClientDepositReturnLegacyDto(
            x.Id, x.CompanyId, x.DepositFolio, x.ClientName, x.DepositDateUtc,
            x.Amount, x.Status, x.AccountingAccountId, x.PolicyId, x.CancellationDateUtc);
    }
}
