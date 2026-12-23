using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelCardAndDieselVoucherService
{
    public async Task<PagedResult<ElectronicFuelCardDto>> GetCardsAsync(
        string? search,
        string? provider,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.ElectronicFuelCards
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(c => c.CardNumber.ToLower().Contains(s) ||
                                     c.CardAlias.ToLower().Contains(s) ||
                                     (c.AssignedOperatorName != null && c.AssignedOperatorName.ToLower().Contains(s)) ||
                                     (c.AssignedUnitCode != null && c.AssignedUnitCode.ToLower().Contains(s)));
        }

        if (!string.IsNullOrWhiteSpace(provider))
        {
            query = query.Where(c => c.CardProvider == provider);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.CardStatus == status);
        }

        int totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(c => c.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapCardToDto(c))
            .ToListAsync(cancellationToken);

        return new PagedResult<ElectronicFuelCardDto>(items, totalCount, page, pageSize);
    }

    public async Task<Result<ElectronicFuelCardDto>> GetCardByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var card = await _dbContext.ElectronicFuelCards
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (card == null)
            return Result<ElectronicFuelCardDto>.Failure("Tarjeta de combustible no encontrada.");

        return Result<ElectronicFuelCardDto>.Success(MapCardToDto(card));
    }

    public async Task<Result<ElectronicFuelCardDto>> CreateCardAsync(CreateElectronicFuelCardRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _createCardValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return Result<ElectronicFuelCardDto>.Failure(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var policy = _tenantPolicyProvider.GetPolicy<IFuelCardAndDieselVoucherPolicy>(companyId);

        var existing = await _dbContext.ElectronicFuelCards
            .AnyAsync(c => c.CompanyId == companyId && c.CardNumber == request.CardNumber && !c.IsDeleted, cancellationToken);
        if (existing)
            return Result<ElectronicFuelCardDto>.Failure($"Ya existe una tarjeta de combustible registrada con el número {request.CardNumber}.");

        var card = new ElectronicFuelCard
        {
            CompanyId = companyId,
            CardNumber = request.CardNumber.Trim(),
            CardProvider = request.CardProvider.Trim().ToUpper(),
            CardAlias = request.CardAlias?.Trim() ?? string.Empty,
            AssignedOperatorId = request.AssignedOperatorId,
            AssignedOperatorName = request.AssignedOperatorName?.Trim(),
            AssignedUnitCode = request.AssignedUnitCode?.Trim().ToUpper(),
            DedicatedAccountName = request.DedicatedAccountName?.Trim() ?? string.Empty,
            CardStatus = request.AssignedOperatorId.HasValue ? "ACTIVA" : "SIN_ASIGNAR",
            CreditLimit = request.CreditLimit,
            DailyLimit = request.DailyLimit,
            BalanceAvailable = request.CreditLimit,
            ExpirationDateUtc = request.ExpirationDateUtc,
            AssignmentDateUtc = request.AssignedOperatorId.HasValue ? DateTime.UtcNow : null,
            CardNotes = request.CardNotes?.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SISTEMA"
        };

        card.TokenId = policy.GenerateCardSecurityToken(card);

        _dbContext.ElectronicFuelCards.Add(card);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("FUEL_CARD", card.Id, card.CardNumber, "CREADO",
            JsonSerializer.Serialize(new { card.CardProvider, card.CreditLimit, card.AssignedUnitCode }),
            card.TokenId, cancellationToken);

        return Result<ElectronicFuelCardDto>.Success(MapCardToDto(card));
    }

    public async Task<Result<ElectronicFuelCardDto>> AssignCardAsync(int id, AssignFuelCardRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _assignCardValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<ElectronicFuelCardDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var card = await _dbContext.ElectronicFuelCards
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (card == null)
            return Result<ElectronicFuelCardDto>.Failure("Tarjeta de combustible no encontrada.");

        card.AssignedOperatorId = request.AssignedOperatorId;
        card.AssignedOperatorName = request.AssignedOperatorName?.Trim();
        card.AssignedUnitCode = request.AssignedUnitCode?.Trim().ToUpper();
        if (!string.IsNullOrWhiteSpace(request.DedicatedAccountName))
            card.DedicatedAccountName = request.DedicatedAccountName.Trim();

        card.AssignmentDateUtc = DateTime.UtcNow;
        card.CardStatus = "ACTIVA";
        card.UpdatedAtUtc = DateTime.UtcNow;
        card.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("FUEL_CARD", card.Id, card.CardNumber, "ASIGNADO",
            JsonSerializer.Serialize(new { card.AssignedOperatorName, card.AssignedUnitCode, card.DedicatedAccountName }),
            card.TokenId ?? "N/A", cancellationToken);

        return Result<ElectronicFuelCardDto>.Success(MapCardToDto(card));
    }

    public async Task<Result<ElectronicFuelCardDto>> UpdateCardStatusAsync(int id, UpdateFuelCardStatusRequest request, CancellationToken cancellationToken = default)
    {
        var companyId = CurrentCompanyId;
        var card = await _dbContext.ElectronicFuelCards
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, cancellationToken);

        if (card == null)
            return Result<ElectronicFuelCardDto>.Failure("Tarjeta de combustible no encontrada.");

        var oldStatus = card.CardStatus;
        card.CardStatus = request.Status.Trim().ToUpper();
        if (!string.IsNullOrWhiteSpace(request.Notes))
            card.CardNotes = (card.CardNotes + " | " + request.Notes).Trim();

        card.UpdatedAtUtc = DateTime.UtcNow;
        card.UpdatedBy = "SISTEMA";

        await _dbContext.SaveChangesAsync(cancellationToken);

        await LogAuditAsync("FUEL_CARD", card.Id, card.CardNumber, "CAMBIO_ESTATUS",
            JsonSerializer.Serialize(new { oldStatus, newStatus = card.CardStatus, request.Notes }),
            card.TokenId ?? "N/A", cancellationToken);

        return Result<ElectronicFuelCardDto>.Success(MapCardToDto(card));
    }
}
