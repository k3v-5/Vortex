using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Application.Features.Intermodal.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class IntermodalService : IIntermodalService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdateContainerPayload> _containerValidator;
    private readonly IValidator<CreateOrUpdateForeignUnitPayload> _foreignUnitValidator;
    private readonly IValidator<RegisterForeignBoxMovementPayload> _movementValidator;
    private readonly IValidator<CreateOrUpdateTeamCrewPayload> _teamCrewValidator;
    private readonly IValidator<CreateOrUpdateDollyLinkPayload> _dollyLinkValidator;
    private readonly ILogger<IntermodalService> _logger;

    public IntermodalService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdateContainerPayload> containerValidator,
        IValidator<CreateOrUpdateForeignUnitPayload> foreignUnitValidator,
        IValidator<RegisterForeignBoxMovementPayload> movementValidator,
        IValidator<CreateOrUpdateTeamCrewPayload> teamCrewValidator,
        IValidator<CreateOrUpdateDollyLinkPayload> dollyLinkValidator,
        ILogger<IntermodalService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _containerValidator = containerValidator;
        _foreignUnitValidator = foreignUnitValidator;
        _movementValidator = movementValidator;
        _teamCrewValidator = teamCrewValidator;
        _dollyLinkValidator = dollyLinkValidator;
        _logger = logger;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;
    private IIntermodalAndCrossBorderPolicy Policy => _policyProvider.GetPolicy<IIntermodalAndCrossBorderPolicy>(CurrentCompanyId);

    public async Task<IReadOnlyList<IntermodalContainerDto>> GetContainersAsync(string? status, CancellationToken ct = default)
    {
        var query = _dbContext.IntermodalContainers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            query = query.Where(c => c.Status == status);
        }

        var list = await query
            .OrderByDescending(c => c.Id)
            .ToListAsync(ct);

        return list.Select(MapToContainerDto).ToList();
    }

    public async Task<Result<IntermodalContainerDto>> GetContainerByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.IntermodalContainers.FindAsync(new object[] { id }, ct);
        if (entity == null)
            return Result<IntermodalContainerDto>.Failure($"No se encontró el contenedor con ID {id}.");

        return Result<IntermodalContainerDto>.Success(MapToContainerDto(entity));
    }

    public async Task<Result<IntermodalContainerDto>> CreateOrUpdateContainerAsync(int? id, CreateOrUpdateContainerPayload payload, CancellationToken ct = default)
    {
        var val = await _containerValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<IntermodalContainerDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        if (!Enum.TryParse<ContainerSizeType>(payload.SizeType, true, out var sizeType))
            sizeType = ContainerSizeType.DRY_40HC;

        IntermodalContainer? entity;
        if (id.HasValue && id.Value > 0)
        {
            entity = await _dbContext.IntermodalContainers.FindAsync(new object[] { id.Value }, ct);
            if (entity == null)
                return Result<IntermodalContainerDto>.Failure($"No se encontró el contenedor con ID {id.Value}.");
        }
        else
        {
            entity = new IntermodalContainer
            {
                CompanyId = CurrentCompanyId
            };
            _dbContext.IntermodalContainers.Add(entity);
        }

        entity.ContainerNumber = payload.ContainerNumber.Trim().ToUpperInvariant();
        entity.SizeType = sizeType;
        entity.ShippingLine = payload.ShippingLine.Trim();
        entity.OwnerOrLessor = payload.OwnerOrLessor.Trim();
        entity.TareWeightKg = payload.TareWeightKg;
        entity.MaxPayloadKg = payload.MaxPayloadKg;
        entity.SealNumber = payload.SealNumber?.Trim();
        entity.CustomsDeclarationNumber = payload.CustomsDeclarationNumber?.Trim();
        entity.CurrentLocationOrHub = payload.CurrentLocationOrHub.Trim();
        entity.Status = payload.Status.Trim();
        entity.IsDamaged = payload.IsDamaged;
        entity.DamageNotes = payload.DamageNotes?.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<IntermodalContainerDto>.Success(MapToContainerDto(entity));
    }

    public async Task<IReadOnlyList<ForeignUnitInterchangeDto>> GetForeignUnitsAsync(string? status, CancellationToken ct = default)
    {
        var query = _dbContext.ForeignUnitInterchanges.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            query = query.Where(u => u.InterchangeStatus == status);
        }

        var list = await query
            .OrderByDescending(u => u.Id)
            .ToListAsync(ct);

        return list.Select(MapToForeignUnitDto).ToList();
    }

    public async Task<Result<ForeignUnitInterchangeDto>> GetForeignUnitByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.ForeignUnitInterchanges.FindAsync(new object[] { id }, ct);
        if (entity == null)
            return Result<ForeignUnitInterchangeDto>.Failure($"No se encontró la unidad extranjera con ID {id}.");

        return Result<ForeignUnitInterchangeDto>.Success(MapToForeignUnitDto(entity));
    }

    public async Task<Result<ForeignUnitInterchangeDto>> CreateOrUpdateForeignUnitAsync(int? id, CreateOrUpdateForeignUnitPayload payload, CancellationToken ct = default)
    {
        var val = await _foreignUnitValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<ForeignUnitInterchangeDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        ForeignUnitInterchange? entity;
        if (id.HasValue && id.Value > 0)
        {
            entity = await _dbContext.ForeignUnitInterchanges.FindAsync(new object[] { id.Value }, ct);
            if (entity == null)
                return Result<ForeignUnitInterchangeDto>.Failure($"No se encontró la unidad extranjera con ID {id.Value}.");
        }
        else
        {
            entity = new ForeignUnitInterchange
            {
                CompanyId = CurrentCompanyId
            };
            _dbContext.ForeignUnitInterchanges.Add(entity);
        }

        entity.UnitEconomicNumber = payload.UnitEconomicNumber.Trim().ToUpperInvariant();
        entity.ForeignCarrierLine = payload.ForeignCarrierLine.Trim();
        entity.ForeignPlateNumber = payload.ForeignPlateNumber.Trim().ToUpperInvariant();
        entity.PlateState = payload.PlateState.Trim().ToUpperInvariant();
        entity.UnitType = payload.UnitType.Trim();
        entity.VinNumber = payload.VinNumber.Trim().ToUpperInvariant();
        entity.InterchangeStatus = payload.InterchangeStatus.Trim();
        entity.DotInspectionDateUtc = payload.DotInspectionDateUtc;
        entity.SctAuthorizationDateUtc = payload.SctAuthorizationDateUtc;
        entity.HasGpsTracking = payload.HasGpsTracking;
        entity.Notes = payload.Notes?.Trim();

        var (allowed, reason) = Policy.ValidateForeignBoxInterchange(entity);
        if (!allowed)
        {
            return Result<ForeignUnitInterchangeDto>.Failure($"Restricción de Política: {reason}");
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<ForeignUnitInterchangeDto>.Success(MapToForeignUnitDto(entity));
    }

    public async Task<IntermodalDashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var totalContainers = await _dbContext.IntermodalContainers.CountAsync(ct);
        var totalForeignUnits = await _dbContext.ForeignUnitInterchanges.CountAsync(ct);
        var totalMovements = await _dbContext.ForeignBoxMovements.CountAsync(ct);
        var totalTeams = await _dbContext.TeamDriverCrews.CountAsync(t => t.IsActive, ct);
        var totalFulls = await _dbContext.DollyTrailerLinks.CountAsync(d => d.IsActive, ct);
        var pendingCrossings = await _dbContext.ForeignBoxMovements.CountAsync(m => m.PendingCustomsClearance, ct);

        var costMxn = await _dbContext.ForeignBoxMovements.SumAsync(m => m.MovementCostMxn, ct);
        var costUsd = await _dbContext.ForeignBoxMovements.SumAsync(m => m.MovementCostUsd, ct);

        return new IntermodalDashboardSummaryDto(
            TotalContainersInYard: totalContainers,
            TotalForeignUnitsAuthorized: totalForeignUnits,
            ActiveForeignBoxMovements: totalMovements,
            ActiveTeamDriverCrews: totalTeams,
            ActiveFullDollyCombinations: totalFulls,
            PendingCustomsCrossingsCount: pendingCrossings,
            TotalMovementCostMxn: costMxn,
            TotalMovementCostUsd: costUsd
        );
    }

    private static IntermodalContainerDto MapToContainerDto(IntermodalContainer c) =>
        new(c.Id, c.CompanyId, c.ContainerNumber, c.SizeType.ToString(), c.ShippingLine, c.OwnerOrLessor,
            c.TareWeightKg, c.MaxPayloadKg, c.SealNumber, c.CustomsDeclarationNumber, c.CurrentLocationOrHub,
            c.Status, c.IsDamaged, c.DamageNotes, c.CreatedAtUtc);

    private static ForeignUnitInterchangeDto MapToForeignUnitDto(ForeignUnitInterchange u) =>
        new(u.Id, u.CompanyId, u.UnitEconomicNumber, u.ForeignCarrierLine, u.ForeignPlateNumber, u.PlateState,
            u.UnitType, u.VinNumber, u.InterchangeStatus, u.DotInspectionDateUtc, u.SctAuthorizationDateUtc,
            u.HasGpsTracking, u.Notes, u.CreatedAtUtc);
}
