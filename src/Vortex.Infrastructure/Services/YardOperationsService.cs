using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsService : IYardOperationsService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateYardBayTerminalDto> _createLocationValidator;
    private readonly IValidator<UpdateYardBayTerminalDto> _updateLocationValidator;
    private readonly IValidator<CreateYardBaySlotDto> _createSlotValidator;
    private readonly IValidator<UpdateYardBaySlotDto> _updateSlotValidator;
    private readonly IValidator<AssignSlotOccupantDto> _assignOccupantValidator;
    private readonly IValidator<CreateYardGateAccessDto> _createGateAccessValidator;
    private readonly IValidator<CreateYardMovementOrderDto> _createMovementValidator;
    private readonly IValidator<StartMovementOrderDto> _startMovementValidator;
    private readonly IValidator<CompleteMovementOrderDto> _completeMovementValidator;
    private readonly IValidator<CreateYardManeuverRateDto> _createRateValidator;

    public YardOperationsService(
        VortexDbContext context,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateYardBayTerminalDto> createLocationValidator,
        IValidator<UpdateYardBayTerminalDto> updateLocationValidator,
        IValidator<CreateYardBaySlotDto> createSlotValidator,
        IValidator<UpdateYardBaySlotDto> updateSlotValidator,
        IValidator<AssignSlotOccupantDto> assignOccupantValidator,
        IValidator<CreateYardGateAccessDto> createGateAccessValidator,
        IValidator<CreateYardMovementOrderDto> createMovementValidator,
        IValidator<StartMovementOrderDto> startMovementValidator,
        IValidator<CompleteMovementOrderDto> completeMovementValidator,
        IValidator<CreateYardManeuverRateDto> createRateValidator)
    {
        _context = context;
        _policyProvider = policyProvider;
        _createLocationValidator = createLocationValidator;
        _updateLocationValidator = updateLocationValidator;
        _createSlotValidator = createSlotValidator;
        _updateSlotValidator = updateSlotValidator;
        _assignOccupantValidator = assignOccupantValidator;
        _createGateAccessValidator = createGateAccessValidator;
        _createMovementValidator = createMovementValidator;
        _startMovementValidator = startMovementValidator;
        _completeMovementValidator = completeMovementValidator;
        _createRateValidator = createRateValidator;
    }

    private int ResolveCompanyId(int? companyId) => companyId.HasValue && companyId.Value > 0 ? companyId.Value : 1;

    public async Task<IEnumerable<YardBayTerminalDto>> GetYardLocationsAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.YardBayTerminals.AsNoTracking().Where(y => y.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(y => y.Status == status);
        }

        var list = await query.OrderBy(y => y.YardName).ToListAsync(cancellationToken);
        return list.Select(MapLocationToDto);
    }

    public async Task<YardBayTerminalDto?> GetYardLocationByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var loc = await _context.YardBayTerminals.AsNoTracking()
            .FirstOrDefaultAsync(y => y.Id == id && y.CompanyId == targetCompanyId, cancellationToken);
        return loc == null ? null : MapLocationToDto(loc);
    }

    public async Task<YardBayTerminalDto> CreateYardLocationAsync(CreateYardBayTerminalDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _createLocationValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);

        var entity = new YardBayTerminal
        {
            CompanyId = targetCompanyId,
            YardCode = dto.YardCode.Trim().ToUpperInvariant(),
            YardName = dto.YardName.Trim(),
            Address = dto.Address.Trim(),
            City = dto.City.Trim(),
            State = dto.State.Trim(),
            TotalSlotsCapacity = dto.TotalSlotsCapacity,
            TotalRampBaysCapacity = dto.TotalRampBaysCapacity,
            YardType = dto.YardType,
            Status = "ACTIVO",
            ManagerContactName = dto.ManagerContactName,
            ContactPhone = dto.ContactPhone,
            Notes = dto.Notes
        };

        _context.YardBayTerminals.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapLocationToDto(entity);
    }

    public async Task<YardBayTerminalDto> UpdateYardLocationAsync(int id, UpdateYardBayTerminalDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _updateLocationValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = ResolveCompanyId(companyId);

        var entity = await _context.YardBayTerminals
            .FirstOrDefaultAsync(y => y.Id == id && y.CompanyId == targetCompanyId, cancellationToken)
            ?? throw new KeyNotFoundException($"El patio logístico con ID {id} no existe en la empresa {targetCompanyId}.");

        entity.YardName = dto.YardName.Trim();
        entity.Address = dto.Address.Trim();
        entity.City = dto.City.Trim();
        entity.State = dto.State.Trim();
        entity.TotalSlotsCapacity = dto.TotalSlotsCapacity;
        entity.TotalRampBaysCapacity = dto.TotalRampBaysCapacity;
        entity.YardType = dto.YardType;
        entity.Status = dto.Status;
        entity.ManagerContactName = dto.ManagerContactName;
        entity.ContactPhone = dto.ContactPhone;
        entity.Notes = dto.Notes;

        await _context.SaveChangesAsync(cancellationToken);
        return MapLocationToDto(entity);
    }

    public async Task<YardOperationsDashboardSummaryDto> GetDashboardSummaryAsync(int? yardLocationId = null, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = _policyProvider.GetPolicy<IYardOperationsPolicy>(targetCompanyId);

        var yardsCount = await _context.YardBayTerminals.CountAsync(y => y.CompanyId == targetCompanyId && y.Status == "ACTIVO", cancellationToken);

        var slotsQuery = _context.YardBaySlots.AsNoTracking().Where(s => s.CompanyId == targetCompanyId);
        var movesQuery = _context.YardMovementOrders.AsNoTracking().Where(m => m.CompanyId == targetCompanyId);
        var gateQuery = _context.YardGateAccesses.AsNoTracking().Where(g => g.CompanyId == targetCompanyId);

        if (yardLocationId.HasValue && yardLocationId.Value > 0)
        {
            slotsQuery = slotsQuery.Where(s => s.YardLocationId == yardLocationId.Value);
            movesQuery = movesQuery.Where(m => m.YardLocationId == yardLocationId.Value);
            gateQuery = gateQuery.Where(g => g.YardLocationId == yardLocationId.Value);
        }

        var slots = await slotsQuery.ToListAsync(cancellationToken);
        var totalSlots = slots.Count;
        var occupiedSlots = slots.Count(s => s.OccupancyStatus == "OCUPADO");
        var availableSlots = slots.Count(s => s.OccupancyStatus == "DISPONIBLE");

        var exceededDwell = slots.Count(s =>
            s.OccupancyStatus == "OCUPADO" &&
            s.OccupiedSinceUtc.HasValue &&
            policy.IsDwellTimeExceeded(DateTime.UtcNow - s.OccupiedSinceUtc.Value, s.SlotType));

        var activeMoves = await movesQuery.CountAsync(m => m.Status == "PENDIENTE" || m.Status == "EN_PROCESO", cancellationToken);

        var todayUtc = DateTime.UtcNow.Date;
        var completedToday = await movesQuery.CountAsync(m => m.Status == "COMPLETADO" && m.CompletedAtUtc >= todayUtc, cancellationToken);
        var gateToday = await gateQuery.CountAsync(g => g.AccessDateUtc >= todayUtc, cancellationToken);

        var occupancyRate = totalSlots > 0 ? Math.Round((double)occupiedSlots / totalSlots * 100.0, 1) : 0.0;

        return new YardOperationsDashboardSummaryDto(
            TotalYards: yardsCount,
            TotalBaysAndSlots: totalSlots,
            OccupiedSlots: occupiedSlots,
            AvailableSlots: availableSlots,
            SlotsWithExceededDwellTime: exceededDwell,
            ActiveMovementsCount: activeMoves,
            CompletedMovementsToday: completedToday,
            GateAccessesToday: gateToday,
            OverallOccupancyRatePercentage: occupancyRate
        );
    }

    private static YardBayTerminalDto MapLocationToDto(YardBayTerminal y) =>
        new(
            y.Id,
            y.CompanyId,
            y.YardCode,
            y.YardName,
            y.Address,
            y.City,
            y.State,
            y.TotalSlotsCapacity,
            y.TotalRampBaysCapacity,
            y.YardType,
            y.Status,
            y.ManagerContactName,
            y.ContactPhone,
            y.Notes,
            y.CreatedAtUtc
        );
}
