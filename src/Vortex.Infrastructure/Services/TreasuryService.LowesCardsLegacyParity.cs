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
    public async Task<Result<IReadOnlyList<LowesCorporateCardLegacyDto>>> GetLowesCardsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<LowesCorporateCardLegacyDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var cards = await _context.LowesCorporateCards.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);
        var activeAssignments = await _context.LowesCardWorkerAssignments.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO")
            .ToListAsync(ct);
        var empIds = activeAssignments.Select(x => x.EmployeeId).Distinct().ToList();
        var employees = empIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Employees.AsNoTracking().Where(e => empIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.FullName, ct);

        var result = cards.Select(c =>
        {
            var assign = activeAssignments.FirstOrDefault(a => a.LowesCardId == c.Id);
            var empName = assign is not null && employees.TryGetValue(assign.EmployeeId, out var n) ? n : null;
            return new LowesCorporateCardLegacyDto(
                c.Id, c.CompanyId, c.CardNumber, c.RegistrationDateUtc, c.Status, c.DeactivationReason,
                assign?.EmployeeId, empName, c.CreatedAtUtc);
        }).ToList();

        return Result<IReadOnlyList<LowesCorporateCardLegacyDto>>.Success(result);
    }

    public async Task<Result<LowesCorporateCardLegacyDto>> GetLowesCardByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        var listResult = await GetLowesCardsLegacyAsync(companyId, ct);
        if (!listResult.IsSuccess)
            return Result<LowesCorporateCardLegacyDto>.Failure(listResult.Error!);

        var item = listResult.Value!.FirstOrDefault(x => x.Id == id);
        return item is null
            ? Result<LowesCorporateCardLegacyDto>.Failure($"Tarjeta Lowe's {id} no encontrada.")
            : Result<LowesCorporateCardLegacyDto>.Success(item);
    }

    public async Task<Result<LowesCorporateCardLegacyDto>> SaveLowesCardLegacyAsync(
        SaveLowesCardLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveLowesCardLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<LowesCorporateCardLegacyDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var cardNumber = request.CardNumber.Trim();
        var duplicateExists = await _context.LowesCorporateCards.AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.CardNumber == cardNumber && x.Id != request.Id && !x.IsDeleted, ct);
        if (duplicateExists)
            return Result<LowesCorporateCardLegacyDto>.Failure(DuplicateCardMessage);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        LowesCorporateCard entity;
        if (request.Id > 0)
        {
            var existing = await _context.LowesCorporateCards.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing is null)
                return Result<LowesCorporateCardLegacyDto>.Failure($"Tarjeta Lowe's {request.Id} no encontrada.");

            existing.CardNumber = cardNumber;
            existing.RegistrationDateUtc = request.RegistrationDateUtc;
            existing.Status = string.IsNullOrWhiteSpace(request.Status) ? existing.Status : request.Status.Trim().ToUpperInvariant();
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            entity = existing;
        }
        else
        {
            entity = new LowesCorporateCard
            {
                CompanyId = request.CompanyId,
                CardNumber = cardNumber,
                RegistrationDateUtc = request.RegistrationDateUtc,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.LowesCorporateCards.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return await GetLowesCardByIdLegacyAsync(request.CompanyId, entity.Id, ct);
    }

    public async Task<Result<string>> AssignLowesCardWorkerLegacyAsync(
        AssignLowesCardWorkerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.LowesCardId <= 0 || request.EmployeeId <= 0)
            return Result<string>.Failure("Empresa, tarjeta Lowe's y trabajador son obligatorios.");

        var cardExists = await _context.LowesCorporateCards.AsNoTracking()
            .AnyAsync(x => x.Id == request.LowesCardId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (!cardExists)
            return Result<string>.Failure($"Tarjeta Lowe's {request.LowesCardId} no encontrada.");

        var empExists = await _context.Employees.AsNoTracking()
            .AnyAsync(x => x.Id == request.EmployeeId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (!empExists)
            return Result<string>.Failure($"Trabajador {request.EmployeeId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var currentActive = await _context.LowesCardWorkerAssignments
            .Where(x => x.CompanyId == request.CompanyId && x.LowesCardId == request.LowesCardId && x.Status == "ACTIVO" && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var prev in currentActive)
        {
            prev.Status = "FINALIZADO";
            prev.AssignmentEndUtc = now;
            prev.UpdatedBy = actor;
            prev.UpdatedAtUtc = now;
        }

        _context.LowesCardWorkerAssignments.Add(new LowesCardWorkerAssignment
        {
            CompanyId = request.CompanyId,
            LowesCardId = request.LowesCardId,
            EmployeeId = request.EmployeeId,
            AssignmentStartUtc = request.AssignmentStartUtc ?? now,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = now
        });

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarjeta Lowe's asignada correctamente al trabajador.");
    }

    public async Task<Result<string>> DeleteLowesCardLegacyAsync(
        DeleteLowesCardLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.Id <= 0)
            return Result<string>.Failure("Empresa e identificador son obligatorios.");

        var entity = await _context.LowesCorporateCards
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Tarjeta Lowe's {request.Id} no encontrada.");

        var isAssigned = await _context.LowesCardWorkerAssignments.AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.LowesCardId == request.Id && x.Status == "ACTIVO" && !x.IsDeleted, ct);
        if (isAssigned)
            return Result<string>.Failure(AssignedCardDeleteBlockedMessage);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.Status = "ELIMINADO";
        entity.DeactivationReason = request.Motive?.Trim();
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = entity.DeletedAtUtc;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarjeta Lowe's eliminada correctamente.");
    }
}
