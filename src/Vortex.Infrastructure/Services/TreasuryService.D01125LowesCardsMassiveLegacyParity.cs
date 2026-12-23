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
    public async Task<Result<IReadOnlyList<LowesCardWorkerAssignmentItemDto>>> GetLowesCardWorkerAssignmentsAsync(
        LowesCardWorkerAssignmentFilterDto filter,
        CancellationToken ct = default)
    {
        var companyId = filter.CompanyId ?? (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

        var query = _context.LowesCardWorkerAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (filter.CardId.HasValue && filter.CardId.Value > 0)
        {
            query = query.Where(a => a.LowesCardId == filter.CardId.Value);
        }

        if (filter.Filtro == "ASIGNADOS")
        {
            query = query.Where(a => a.Status == "ACTIVO" && (!a.AssignmentEndUtc.HasValue || a.AssignmentEndUtc.Value > DateTime.UtcNow));
        }

        var assignments = await query
            .OrderByDescending(a => a.AssignmentStartUtc)
            .Take(300)
            .ToListAsync(ct);

        var cardIds = assignments.Select(a => a.LowesCardId).Distinct().ToList();
        var cards = await _context.LowesCorporateCards
            .AsNoTracking()
            .Where(c => cardIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, ct);

        var employeeIds = assignments.Select(a => a.EmployeeId).Distinct().ToList();
        var employees = await _context.Employees
            .AsNoTracking()
            .Where(w => employeeIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => !string.IsNullOrEmpty(w.FullName) ? w.FullName : $"{w.FirstName} {w.LastName}".Trim(), ct);

        var dtos = assignments.Select(a =>
        {
            cards.TryGetValue(a.LowesCardId, out var card);
            employees.TryGetValue(a.EmployeeId, out var workerName);

            return new LowesCardWorkerAssignmentItemDto(
                AssignmentId: a.Id,
                CardId: a.LowesCardId,
                CardNumber: card?.CardNumber ?? $"CARD-{a.LowesCardId}",
                EmployeeId: a.EmployeeId,
                EmployeeName: workerName ?? $"Trabajador #{a.EmployeeId}",
                AssignmentStartUtc: a.AssignmentStartUtc,
                AssignmentEndUtc: a.AssignmentEndUtc,
                Status: a.Status,
                DeactivationReason: card?.DeactivationReason
            );
        }).ToList();

        if (!string.IsNullOrWhiteSpace(filter.WorkerSearch))
        {
            var search = filter.WorkerSearch.Trim().ToUpperInvariant();
            dtos = dtos.Where(d => d.EmployeeName.ToUpperInvariant().Contains(search)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(filter.CardNumber))
        {
            var cardSearch = filter.CardNumber.Trim();
            dtos = dtos.Where(d => d.CardNumber.Contains(cardSearch)).ToList();
        }

        return Result<IReadOnlyList<LowesCardWorkerAssignmentItemDto>>.Success(dtos);
    }

    public async Task<Result<LowesCardWorkerAssignmentItemDto>> SaveLowesCardAssignmentAsync(
        SaveLowesCardAssignmentRequest request,
        string username,
        CancellationToken ct = default)
    {
        var card = await _context.LowesCorporateCards
            .FirstOrDefaultAsync(c => c.Id == request.CardId && !c.IsDeleted, ct);

        if (card == null)
        {
            return Result<LowesCardWorkerAssignmentItemDto>.Failure($"Tarjeta Lowe's #{request.CardId} no encontrada.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        var assignment = new LowesCardWorkerAssignment
        {
            CompanyId = request.CompanyId,
            LowesCardId = request.CardId,
            EmployeeId = request.EmployeeId,
            AssignmentStartUtc = request.AssignmentStartUtc,
            AssignmentEndUtc = request.AssignmentEndUtc,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _context.LowesCardWorkerAssignments.Add(assignment);
        card.Status = "ASIGNADA";
        card.UpdatedAtUtc = now;
        card.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(w => w.Id == request.EmployeeId, ct);

        var dto = new LowesCardWorkerAssignmentItemDto(
            AssignmentId: assignment.Id,
            CardId: card.Id,
            CardNumber: card.CardNumber,
            EmployeeId: request.EmployeeId,
            EmployeeName: employee != null ? (!string.IsNullOrEmpty(employee.FullName) ? employee.FullName : $"{employee.FirstName} {employee.LastName}".Trim()) : $"Trabajador #{request.EmployeeId}",
            AssignmentStartUtc: assignment.AssignmentStartUtc,
            AssignmentEndUtc: assignment.AssignmentEndUtc,
            Status: assignment.Status,
            DeactivationReason: card.DeactivationReason
        );

        return Result<LowesCardWorkerAssignmentItemDto>.Success(dto);
    }

    public async Task<Result<bool>> BajaLowesCardAsync(
        LowesCardBajaRequest request,
        string username,
        CancellationToken ct = default)
    {
        var card = await _context.LowesCorporateCards
            .FirstOrDefaultAsync(c => c.Id == request.CardId && !c.IsDeleted, ct);

        if (card == null)
        {
            return Result<bool>.Failure($"Tarjeta Lowe's #{request.CardId} no encontrada.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        card.Status = "BAJA";
        card.DeactivationReason = request.MotivoBaja;
        card.UpdatedAtUtc = now;
        card.UpdatedBy = user;

        var activeAssignments = await _context.LowesCardWorkerAssignments
            .Where(a => a.LowesCardId == request.CardId && a.Status == "ACTIVO" && !a.IsDeleted)
            .ToListAsync(ct);

        foreach (var assignment in activeAssignments)
        {
            assignment.Status = "BAJA";
            assignment.AssignmentEndUtc = now;
            assignment.UpdatedAtUtc = now;
            assignment.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateLowesCardAssignmentEndDateAsync(
        UpdateLowesCardAssignmentEndDateRequest request,
        string username,
        CancellationToken ct = default)
    {
        var assignment = await _context.LowesCardWorkerAssignments
            .FirstOrDefaultAsync(a => a.Id == request.AssignmentId && !a.IsDeleted, ct);

        if (assignment == null)
        {
            return Result<bool>.Failure($"Asignación #{request.AssignmentId} no encontrada.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        assignment.AssignmentEndUtc = request.AssignmentEndUtc;
        assignment.UpdatedAtUtc = DateTime.UtcNow;
        assignment.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> BatchSaveLowesCardAssignmentsAsync(
        BatchSaveLowesCardAssignmentRequest request,
        string username,
        CancellationToken ct = default)
    {
        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;
        var savedCount = 0;

        foreach (var item in request.Items)
        {
            var card = await _context.LowesCorporateCards
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.CardNumber == item.CardNumber && !c.IsDeleted, ct);

            if (card == null)
            {
                card = new LowesCorporateCard
                {
                    CompanyId = request.CompanyId,
                    CardNumber = item.CardNumber,
                    RegistrationDateUtc = now,
                    Status = "ASIGNADA",
                    CreatedAtUtc = now,
                    CreatedBy = user
                };
                _context.LowesCorporateCards.Add(card);
                await _context.SaveChangesAsync(ct);
            }

            var employee = await _context.Employees
                .FirstOrDefaultAsync(w => w.CompanyId == request.CompanyId &&
                                         (w.Rfc == item.EmployeeCodeOrRfc || w.EmployeeNumber == item.EmployeeCodeOrRfc || w.Id.ToString() == item.EmployeeCodeOrRfc) &&
                                         !w.IsDeleted, ct);

            var employeeId = employee?.Id ?? 1;

            var assignment = new LowesCardWorkerAssignment
            {
                CompanyId = request.CompanyId,
                LowesCardId = card.Id,
                EmployeeId = employeeId,
                AssignmentStartUtc = item.AssignmentStartUtc,
                AssignmentEndUtc = item.AssignmentEndUtc,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = user
            };

            _context.LowesCardWorkerAssignments.Add(assignment);
            savedCount++;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(savedCount);
    }
}
