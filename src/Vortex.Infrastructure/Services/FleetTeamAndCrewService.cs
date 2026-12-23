using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Tenancy;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.FleetTeams.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService : IFleetTeamAndCrewService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<FleetTeamAndCrewService> _logger;
    private readonly IValidator<CreateOrUpdateFleetTeamCrewRequest> _teamValidator;
    private readonly IValidator<CreateOrUpdateUnitStatusRequest> _statusValidator;
    private readonly IValidator<RecordUnitStatusTransitionRequest> _transitionValidator;
    private readonly IValidator<CreateOrUpdateUnitGroupRequest> _groupValidator;
    private readonly IValidator<CreateOrUpdateUnitCategoryRequest> _categoryValidator;
    private readonly IValidator<CreateOrUpdateForeignUnitRequest> _foreignUnitValidator;
    private readonly IValidator<RegisterShiftLogRequest> _shiftValidator;
    private readonly IValidator<ModifyAssignedUnitOrOperatorRequest> _modifyValidator;

    public FleetTeamAndCrewService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<FleetTeamAndCrewService> logger,
        IValidator<CreateOrUpdateFleetTeamCrewRequest> teamValidator,
        IValidator<CreateOrUpdateUnitStatusRequest> statusValidator,
        IValidator<RecordUnitStatusTransitionRequest> transitionValidator,
        IValidator<CreateOrUpdateUnitGroupRequest> groupValidator,
        IValidator<CreateOrUpdateUnitCategoryRequest> categoryValidator,
        IValidator<CreateOrUpdateForeignUnitRequest> foreignUnitValidator,
        IValidator<RegisterShiftLogRequest> shiftValidator,
        IValidator<ModifyAssignedUnitOrOperatorRequest> modifyValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _teamValidator = teamValidator;
        _statusValidator = statusValidator;
        _transitionValidator = transitionValidator;
        _groupValidator = groupValidator;
        _categoryValidator = categoryValidator;
        _foreignUnitValidator = foreignUnitValidator;
        _shiftValidator = shiftValidator;
        _modifyValidator = modifyValidator;
    }

    private int ResolveCompanyId(int? companyId) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1);

    public async Task<Result<IReadOnlyList<FleetTeamCrewDto>>> GetTeamsAsync(int? companyId = null, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var query = _dbContext.FleetTeamCrews
                .AsNoTracking()
                .Where(t => t.CompanyId == cid && !t.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(t => t.Status == status);

            var list = await query
                .OrderByDescending(t => t.Id)
                .Select(t => new FleetTeamCrewDto(
                    t.Id,
                    t.CompanyId,
                    t.TeamCode,
                    t.Name,
                    t.TractorUnitId,
                    t.TractorUnitEconomicNumber,
                    t.PrimaryOperatorId,
                    t.PrimaryOperatorName,
                    t.SecondaryOperatorId,
                    t.SecondaryOperatorName,
                    t.Trailer1Id,
                    t.Trailer1EconomicNumber,
                    t.Trailer2Id,
                    t.Trailer2EconomicNumber,
                    t.DollyId,
                    t.DollyEconomicNumber,
                    t.OperatingBaseId,
                    t.OperatingBaseName,
                    t.ProjectId,
                    t.ProjectName,
                    t.IsMultipleTripsAllowed,
                    t.IsSpecializedHazmat,
                    t.IsRefrigeratedCertified,
                    t.Status,
                    t.Comments,
                    t.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetTeamCrewDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar tripulaciones Team para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<FleetTeamCrewDto>>.Failure($"Error al consultar tripulaciones Team: {ex.Message}");
        }
    }

    public async Task<Result<FleetTeamCrewDto>> GetTeamByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var t = await _dbContext.FleetTeamCrews
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

            if (t == null)
                return Result<FleetTeamCrewDto>.Failure($"No se encontró la tripulación Team con ID {id}.");

            var dto = new FleetTeamCrewDto(
                t.Id,
                t.CompanyId,
                t.TeamCode,
                t.Name,
                t.TractorUnitId,
                t.TractorUnitEconomicNumber,
                t.PrimaryOperatorId,
                t.PrimaryOperatorName,
                t.SecondaryOperatorId,
                t.SecondaryOperatorName,
                t.Trailer1Id,
                t.Trailer1EconomicNumber,
                t.Trailer2Id,
                t.Trailer2EconomicNumber,
                t.DollyId,
                t.DollyEconomicNumber,
                t.OperatingBaseId,
                t.OperatingBaseName,
                t.ProjectId,
                t.ProjectName,
                t.IsMultipleTripsAllowed,
                t.IsSpecializedHazmat,
                t.IsRefrigeratedCertified,
                t.Status,
                t.Comments,
                t.CreatedAtUtc
            );

            return Result<FleetTeamCrewDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tripulación Team {Id}", id);
            return Result<FleetTeamCrewDto>.Failure($"Error al obtener tripulación: {ex.Message}");
        }
    }

    public async Task<Result<FleetTeamCrewDto>> CreateOrUpdateTeamAsync(CreateOrUpdateFleetTeamCrewRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _teamValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetTeamCrewDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);
            var policy = _policyProvider.GetPolicy<IFleetTeamAndCrewPolicy>(cid);

            FleetTeamCrew? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.FleetTeamCrews
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == cid && !x.IsDeleted, ct);

                if (entity == null)
                    return Result<FleetTeamCrewDto>.Failure($"No se encontró la tripulación con ID {request.Id.Value}.");

                entity.TeamCode = request.TeamCode.Trim();
                entity.Name = request.Name.Trim();
                entity.TractorUnitId = request.TractorUnitId;
                entity.TractorUnitEconomicNumber = request.TractorUnitEconomicNumber.Trim();
                entity.PrimaryOperatorId = request.PrimaryOperatorId;
                entity.PrimaryOperatorName = request.PrimaryOperatorName.Trim();
                entity.SecondaryOperatorId = request.SecondaryOperatorId;
                entity.SecondaryOperatorName = request.SecondaryOperatorName?.Trim() ?? string.Empty;
                entity.Trailer1Id = request.Trailer1Id;
                entity.Trailer1EconomicNumber = request.Trailer1EconomicNumber?.Trim() ?? string.Empty;
                entity.Trailer2Id = request.Trailer2Id;
                entity.Trailer2EconomicNumber = request.Trailer2EconomicNumber?.Trim() ?? string.Empty;
                entity.DollyId = request.DollyId;
                entity.DollyEconomicNumber = request.DollyEconomicNumber?.Trim() ?? string.Empty;
                entity.OperatingBaseId = request.OperatingBaseId;
                entity.OperatingBaseName = request.OperatingBaseName?.Trim() ?? string.Empty;
                entity.ProjectId = request.ProjectId;
                entity.ProjectName = request.ProjectName?.Trim() ?? string.Empty;
                entity.IsMultipleTripsAllowed = request.IsMultipleTripsAllowed;
                entity.IsSpecializedHazmat = request.IsSpecializedHazmat;
                entity.IsRefrigeratedCertified = request.IsRefrigeratedCertified;
                entity.Status = request.Status ?? "Activo";
                entity.Comments = request.Comments?.Trim() ?? string.Empty;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }
            else
            {
                var existingCode = await _dbContext.FleetTeamCrews
                    .AsNoTracking()
                    .AnyAsync(x => x.CompanyId == cid && x.TeamCode == request.TeamCode.Trim() && !x.IsDeleted, ct);

                if (existingCode)
                    return Result<FleetTeamCrewDto>.Failure($"Ya existe una tripulación con el código {request.TeamCode}.");

                entity = new FleetTeamCrew
                {
                    CompanyId = cid,
                    TeamCode = request.TeamCode.Trim(),
                    Name = request.Name.Trim(),
                    TractorUnitId = request.TractorUnitId,
                    TractorUnitEconomicNumber = request.TractorUnitEconomicNumber.Trim(),
                    PrimaryOperatorId = request.PrimaryOperatorId,
                    PrimaryOperatorName = request.PrimaryOperatorName.Trim(),
                    SecondaryOperatorId = request.SecondaryOperatorId,
                    SecondaryOperatorName = request.SecondaryOperatorName?.Trim() ?? string.Empty,
                    Trailer1Id = request.Trailer1Id,
                    Trailer1EconomicNumber = request.Trailer1EconomicNumber?.Trim() ?? string.Empty,
                    Trailer2Id = request.Trailer2Id,
                    Trailer2EconomicNumber = request.Trailer2EconomicNumber?.Trim() ?? string.Empty,
                    DollyId = request.DollyId,
                    DollyEconomicNumber = request.DollyEconomicNumber?.Trim() ?? string.Empty,
                    OperatingBaseId = request.OperatingBaseId,
                    OperatingBaseName = request.OperatingBaseName?.Trim() ?? string.Empty,
                    ProjectId = request.ProjectId,
                    ProjectName = request.ProjectName?.Trim() ?? string.Empty,
                    IsMultipleTripsAllowed = request.IsMultipleTripsAllowed,
                    IsSpecializedHazmat = request.IsSpecializedHazmat,
                    IsRefrigeratedCertified = request.IsRefrigeratedCertified,
                    Status = request.Status ?? "Activo",
                    Comments = request.Comments?.Trim() ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetTeamCrews.Add(entity);
            }

            if (!policy.ValidateTeamComposition(entity, out var teamError))
                return Result<FleetTeamCrewDto>.Failure(teamError);

            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetTeamCrewDto(
                entity.Id,
                entity.CompanyId,
                entity.TeamCode,
                entity.Name,
                entity.TractorUnitId,
                entity.TractorUnitEconomicNumber,
                entity.PrimaryOperatorId,
                entity.PrimaryOperatorName,
                entity.SecondaryOperatorId,
                entity.SecondaryOperatorName,
                entity.Trailer1Id,
                entity.Trailer1EconomicNumber,
                entity.Trailer2Id,
                entity.Trailer2EconomicNumber,
                entity.DollyId,
                entity.DollyEconomicNumber,
                entity.OperatingBaseId,
                entity.OperatingBaseName,
                entity.ProjectId,
                entity.ProjectName,
                entity.IsMultipleTripsAllowed,
                entity.IsSpecializedHazmat,
                entity.IsRefrigeratedCertified,
                entity.Status,
                entity.Comments,
                entity.CreatedAtUtc
            );

            return Result<FleetTeamCrewDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar tripulación Team {TeamCode}", request.TeamCode);
            return Result<FleetTeamCrewDto>.Failure($"Error al guardar tripulación: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeactivateTeamAsync(int id, string? reason = null, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.FleetTeamCrews
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

            if (entity == null)
                return Result<bool>.Failure($"No se encontró la tripulación con ID {id}.");

            entity.Status = "Inactivo";
            entity.Comments = $"{entity.Comments} | Desactivado: {reason}".TrimStart(' ', '|');
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desactivar tripulación {Id}", id);
            return Result<bool>.Failure($"Error al desactivar tripulación: {ex.Message}");
        }
    }

    public async Task<Result<FleetTeamSummaryDto>> GetSummaryAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);

            var totalTeams = await _dbContext.FleetTeamCrews
                .CountAsync(t => t.CompanyId == cid && !t.IsDeleted, ct);

            var activeTeams = await _dbContext.FleetTeamCrews
                .CountAsync(t => t.CompanyId == cid && t.Status == "Activo" && !t.IsDeleted, ct);

            var inRouteTeams = await _dbContext.FleetTeamCrews
                .CountAsync(t => t.CompanyId == cid && t.Status == "EnRuta" && !t.IsDeleted, ct);

            var foreignUnits = await _dbContext.FleetForeignUnitTransfers
                .CountAsync(f => f.CompanyId == cid && !f.IsDeleted, ct);

            var statuses = await _dbContext.FleetUnitOperationalStatuses
                .CountAsync(s => s.CompanyId == cid && s.IsActive && !s.IsDeleted, ct);

            var groups = await _dbContext.FleetUnitGroups
                .CountAsync(g => g.CompanyId == cid && g.IsActive && !g.IsDeleted, ct);

            var categories = await _dbContext.FleetUnitCategories
                .CountAsync(c => c.CompanyId == cid && c.IsActive && !c.IsDeleted, ct);

            var summary = new FleetTeamSummaryDto(
                totalTeams,
                activeTeams,
                inRouteTeams,
                foreignUnits,
                statuses,
                groups,
                categories
            );

            return Result<FleetTeamSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar resumen ejecutivo de tripulaciones y unidades");
            return Result<FleetTeamSummaryDto>.Failure($"Error al generar resumen: {ex.Message}");
        }
    }
}
