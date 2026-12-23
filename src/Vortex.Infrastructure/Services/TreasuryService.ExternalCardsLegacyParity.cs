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
    private const string DuplicateCardMessage =
        "La tarjeta que intenta dar de alta ya existe en el sistema, NO se guardará.";

    private const string AssignedCardDeleteBlockedMessage =
        "La tarjeta que intenta eliminar ya esta relacionada a un trabajador, NO se eliminara.";

    public async Task<Result<IReadOnlyList<ExternalCardSystemDto>>> GetExternalCardSystemsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalCardSystemDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var list = await _context.ExternalCardSystemCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.IsActive && x.HasCards)
            .OrderBy(x => x.SystemName)
            .Select(x => new ExternalCardSystemDto(x.Id, x.CompanyId, x.ExternalSystemCode, x.SystemName, x.HasCards, x.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalCardSystemDto>>.Success(list);
    }

    public async Task<Result<ExternalCardSystemDto>> SaveExternalCardSystemLegacyAsync(
        SaveExternalCardSystemLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<ExternalCardSystemDto>.Failure("El identificador de empresa debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.ExternalSystemCode) || string.IsNullOrWhiteSpace(request.SystemName))
            return Result<ExternalCardSystemDto>.Failure("El código y nombre del sistema externo son obligatorios.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var code = request.ExternalSystemCode.Trim().ToUpperInvariant();
        var entity = request.Id > 0
            ? await _context.ExternalCardSystemCatalogItems.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct)
            : await _context.ExternalCardSystemCatalogItems.FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.ExternalSystemCode == code && !x.IsDeleted, ct);

        if (request.Id > 0 && entity is null)
            return Result<ExternalCardSystemDto>.Failure($"Sistema externo {request.Id} no encontrado.");

        if (entity is null)
        {
            entity = new ExternalCardSystemCatalogItem
            {
                CompanyId = request.CompanyId,
                ExternalSystemCode = code,
                SystemName = request.SystemName.Trim(),
                HasCards = request.HasCards,
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.ExternalCardSystemCatalogItems.Add(entity);
        }
        else
        {
            entity.ExternalSystemCode = code;
            entity.SystemName = request.SystemName.Trim();
            entity.HasCards = request.HasCards;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);
        return Result<ExternalCardSystemDto>.Success(new ExternalCardSystemDto(entity.Id, entity.CompanyId, entity.ExternalSystemCode, entity.SystemName, entity.HasCards, entity.IsActive));
    }

    public async Task<Result<IReadOnlyList<ExternalCardProductDto>>> GetExternalCardProductsLegacyAsync(
        int companyId,
        int externalSystemId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || externalSystemId <= 0)
            return Result<IReadOnlyList<ExternalCardProductDto>>.Failure("Empresa y sistema externo son obligatorios.");

        var list = await _context.ExternalCardProductCatalogItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.ExternalSystemId == externalSystemId && !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.ProductName)
            .Select(x => new ExternalCardProductDto(x.Id, x.CompanyId, x.ExternalSystemId, x.ProductCode, x.ProductName, x.DefaultCardType, x.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ExternalCardProductDto>>.Success(list);
    }

    public async Task<Result<ExternalCardProductDto>> SaveExternalCardProductLegacyAsync(
        SaveExternalCardProductLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ExternalSystemId <= 0)
            return Result<ExternalCardProductDto>.Failure("Empresa y sistema externo son obligatorios.");

        var systemExists = await _context.ExternalCardSystemCatalogItems
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.ExternalSystemId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (!systemExists)
            return Result<ExternalCardProductDto>.Failure($"Sistema externo {request.ExternalSystemId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var code = request.ProductCode.Trim().ToUpperInvariant();
        var entity = request.Id > 0
            ? await _context.ExternalCardProductCatalogItems.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct)
            : await _context.ExternalCardProductCatalogItems.FirstOrDefaultAsync(x => x.CompanyId == request.CompanyId && x.ExternalSystemId == request.ExternalSystemId && x.ProductCode == code && !x.IsDeleted, ct);

        if (request.Id > 0 && entity is null)
            return Result<ExternalCardProductDto>.Failure($"Producto {request.Id} no encontrado.");

        if (entity is null)
        {
            entity = new ExternalCardProductCatalogItem
            {
                CompanyId = request.CompanyId,
                ExternalSystemId = request.ExternalSystemId,
                ProductCode = code,
                ProductName = request.ProductName.Trim(),
                DefaultCardType = request.DefaultCardType?.Trim() ?? string.Empty,
                IsActive = true,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.ExternalCardProductCatalogItems.Add(entity);
        }
        else
        {
            entity.ProductCode = code;
            entity.ProductName = request.ProductName.Trim();
            entity.DefaultCardType = request.DefaultCardType?.Trim() ?? entity.DefaultCardType;
            entity.UpdatedBy = actor;
            entity.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);
        return Result<ExternalCardProductDto>.Success(new ExternalCardProductDto(entity.Id, entity.CompanyId, entity.ExternalSystemId, entity.ProductCode, entity.ProductName, entity.DefaultCardType, entity.IsActive));
    }

    public async Task<Result<IReadOnlyList<ExternalSystemCardLegacyDto>>> GetExternalCardsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ExternalSystemCardLegacyDto>>.Failure("El identificador de empresa debe ser mayor a cero.");

        var cards = await _context.ExternalSystemCards.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        var systems = await _context.ExternalCardSystemCatalogItems.AsNoTracking()
            .Where(x => x.CompanyId == companyId).ToDictionaryAsync(x => x.Id, x => x.SystemName, ct);
        var products = await _context.ExternalCardProductCatalogItems.AsNoTracking()
            .Where(x => x.CompanyId == companyId).ToDictionaryAsync(x => x.Id, x => x.ProductName, ct);
        var activeAssignments = await _context.ExternalSystemCardWorkerAssignments.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && x.Status == "ACTIVO")
            .ToListAsync(ct);
        var empIds = activeAssignments.Select(x => x.EmployeeId).Distinct().ToList();
        var employees = empIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Employees.AsNoTracking().Where(e => empIds.Contains(e.Id)).ToDictionaryAsync(e => e.Id, e => e.FullName, ct);

        var result = cards.Select(c =>
        {
            var assign = activeAssignments.FirstOrDefault(a => a.ExternalCardId == c.Id);
            var empName = assign is not null && employees.TryGetValue(assign.EmployeeId, out var n) ? n : null;
            return new ExternalSystemCardLegacyDto(
                c.Id, c.CompanyId, c.CardNumber, c.RegistrationDateUtc, c.ExternalSystemId,
                systems.TryGetValue(c.ExternalSystemId, out var sysName) ? sysName : string.Empty,
                c.ProductId, c.ProductId.HasValue && products.TryGetValue(c.ProductId.Value, out var pName) ? pName : null,
                c.CardType, c.Status, assign?.EmployeeId, empName, c.CreatedAtUtc);
        }).ToList();

        return Result<IReadOnlyList<ExternalSystemCardLegacyDto>>.Success(result);
    }

    public async Task<Result<ExternalSystemCardLegacyDto>> GetExternalCardByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || id <= 0)
            return Result<ExternalSystemCardLegacyDto>.Failure("Empresa e identificador de tarjeta son obligatorios.");

        var cardsResult = await GetExternalCardsLegacyAsync(companyId, ct);
        if (!cardsResult.IsSuccess)
            return Result<ExternalSystemCardLegacyDto>.Failure(cardsResult.Error!);

        var item = cardsResult.Value!.FirstOrDefault(x => x.Id == id);
        return item is null
            ? Result<ExternalSystemCardLegacyDto>.Failure($"Tarjeta externa {id} no encontrada.")
            : Result<ExternalSystemCardLegacyDto>.Success(item);
    }

    public async Task<Result<ExternalSystemCardLegacyDto>> SaveExternalCardLegacyAsync(
        SaveExternalCardLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveExternalCardLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<ExternalSystemCardLegacyDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var system = await _context.ExternalCardSystemCatalogItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.ExternalSystemId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (system is null)
            return Result<ExternalSystemCardLegacyDto>.Failure($"Sistema externo {request.ExternalSystemId} no encontrado.");

        ExternalCardProductCatalogItem? product = null;
        if (request.ProductId.HasValue && request.ProductId.Value > 0)
        {
            product = await _context.ExternalCardProductCatalogItems.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.ProductId.Value && x.CompanyId == request.CompanyId && x.ExternalSystemId == request.ExternalSystemId && !x.IsDeleted, ct);
            if (product is null)
                return Result<ExternalSystemCardLegacyDto>.Failure($"Producto {request.ProductId.Value} no válido para el sistema {system.SystemName}.");
        }

        var normalizedCard = request.CardNumber.Trim();
        var duplicateExists = await _context.ExternalSystemCards.AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.CardNumber == normalizedCard && x.Id != request.Id && !x.IsDeleted, ct);
        if (duplicateExists)
            return Result<ExternalSystemCardLegacyDto>.Failure(DuplicateCardMessage);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var cardType = !string.IsNullOrWhiteSpace(request.CardType) ? request.CardType.Trim() : (product?.DefaultCardType ?? string.Empty);

        ExternalSystemCardRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.ExternalSystemCards.FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing is null)
                return Result<ExternalSystemCardLegacyDto>.Failure($"Tarjeta externa {request.Id} no encontrada.");

            existing.CardNumber = normalizedCard;
            existing.RegistrationDateUtc = request.RegistrationDateUtc;
            existing.ExternalSystemId = request.ExternalSystemId;
            existing.ProductId = product?.Id;
            existing.CardType = cardType;
            existing.Status = string.IsNullOrWhiteSpace(request.Status) ? existing.Status : request.Status.Trim().ToUpperInvariant();
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            entity = existing;
        }
        else
        {
            entity = new ExternalSystemCardRecord
            {
                CompanyId = request.CompanyId,
                CardNumber = normalizedCard,
                RegistrationDateUtc = request.RegistrationDateUtc,
                ExternalSystemId = request.ExternalSystemId,
                ProductId = product?.Id,
                CardType = cardType,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.ExternalSystemCards.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return await GetExternalCardByIdLegacyAsync(request.CompanyId, entity.Id, ct);
    }

    public async Task<Result<string>> AssignExternalCardWorkerLegacyAsync(
        AssignExternalCardWorkerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.ExternalCardId <= 0 || request.EmployeeId <= 0)
            return Result<string>.Failure("Empresa, tarjeta y trabajador son obligatorios.");

        var cardExists = await _context.ExternalSystemCards.AsNoTracking()
            .AnyAsync(x => x.Id == request.ExternalCardId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (!cardExists)
            return Result<string>.Failure($"Tarjeta externa {request.ExternalCardId} no encontrada.");

        var empExists = await _context.Employees.AsNoTracking()
            .AnyAsync(x => x.Id == request.EmployeeId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (!empExists)
            return Result<string>.Failure($"Trabajador {request.EmployeeId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var currentActive = await _context.ExternalSystemCardWorkerAssignments
            .Where(x => x.CompanyId == request.CompanyId && x.ExternalCardId == request.ExternalCardId && x.Status == "ACTIVO" && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var prev in currentActive)
        {
            prev.Status = "FINALIZADO";
            prev.AssignmentEndUtc = now;
            prev.UpdatedBy = actor;
            prev.UpdatedAtUtc = now;
        }

        _context.ExternalSystemCardWorkerAssignments.Add(new ExternalSystemCardWorkerAssignment
        {
            CompanyId = request.CompanyId,
            ExternalCardId = request.ExternalCardId,
            EmployeeId = request.EmployeeId,
            AssignmentStartUtc = request.AssignmentStartUtc ?? now,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = now
        });

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarjeta asignada correctamente al trabajador.");
    }

    public async Task<Result<string>> DeleteExternalCardLegacyAsync(
        DeleteExternalCardLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.Id <= 0)
            return Result<string>.Failure("Empresa e identificador son obligatorios.");

        var entity = await _context.ExternalSystemCards
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity is null)
            return Result<string>.Failure($"Tarjeta externa {request.Id} no encontrada.");

        var isAssigned = await _context.ExternalSystemCardWorkerAssignments.AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.ExternalCardId == request.Id && x.Status == "ACTIVO" && !x.IsDeleted, ct);
        if (isAssigned)
            return Result<string>.Failure(AssignedCardDeleteBlockedMessage);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        entity.Status = "ELIMINADO";
        entity.DeactivationReason = request.Reason?.Trim();
        entity.IsDeleted = true;
        entity.DeletedBy = actor;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;
        entity.UpdatedAtUtc = entity.DeletedAtUtc;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Tarjeta externa eliminada correctamente.");
    }
}
