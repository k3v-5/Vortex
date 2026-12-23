using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetTeamAndCrewService
{
    public async Task<Result<IReadOnlyList<FleetUnitGroupDto>>> GetUnitGroupsAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var list = await _dbContext.FleetUnitGroups
                .AsNoTracking()
                .Where(g => g.CompanyId == cid && !g.IsDeleted)
                .OrderBy(g => g.Name)
                .Select(g => new FleetUnitGroupDto(
                    g.Id,
                    g.CompanyId,
                    g.GroupCode,
                    g.Name,
                    g.Description,
                    g.OperatingBase,
                    g.DedicatedClient,
                    g.TotalUnits,
                    g.IsActive
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetUnitGroupDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar grupos de unidades");
            return Result<IReadOnlyList<FleetUnitGroupDto>>.Failure($"Error al consultar grupos: {ex.Message}");
        }
    }

    public async Task<Result<FleetUnitGroupDto>> CreateOrUpdateUnitGroupAsync(CreateOrUpdateUnitGroupRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _groupValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetUnitGroupDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);

            FleetUnitGroup? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.FleetUnitGroups
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == cid && !x.IsDeleted, ct);

                if (entity == null)
                    return Result<FleetUnitGroupDto>.Failure($"No se encontró el grupo con ID {request.Id.Value}.");

                entity.GroupCode = request.GroupCode.Trim();
                entity.Name = request.Name.Trim();
                entity.Description = request.Description?.Trim() ?? string.Empty;
                entity.OperatingBase = request.OperatingBase?.Trim() ?? string.Empty;
                entity.DedicatedClient = request.DedicatedClient?.Trim() ?? string.Empty;
                entity.TotalUnits = request.TotalUnits;
                entity.IsActive = request.IsActive;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }
            else
            {
                entity = new FleetUnitGroup
                {
                    CompanyId = cid,
                    GroupCode = request.GroupCode.Trim(),
                    Name = request.Name.Trim(),
                    Description = request.Description?.Trim() ?? string.Empty,
                    OperatingBase = request.OperatingBase?.Trim() ?? string.Empty,
                    DedicatedClient = request.DedicatedClient?.Trim() ?? string.Empty,
                    TotalUnits = request.TotalUnits,
                    IsActive = request.IsActive,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetUnitGroups.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetUnitGroupDto(
                entity.Id,
                entity.CompanyId,
                entity.GroupCode,
                entity.Name,
                entity.Description,
                entity.OperatingBase,
                entity.DedicatedClient,
                entity.TotalUnits,
                entity.IsActive
            );

            return Result<FleetUnitGroupDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar grupo de unidades {GroupCode}", request.GroupCode);
            return Result<FleetUnitGroupDto>.Failure($"Error al guardar grupo: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<FleetUnitCategoryDto>>> GetUnitCategoriesAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var list = await _dbContext.FleetUnitCategories
                .AsNoTracking()
                .Where(c => c.CompanyId == cid && !c.IsDeleted)
                .OrderBy(c => c.Name)
                .Select(c => new FleetUnitCategoryDto(
                    c.Id,
                    c.CompanyId,
                    c.CategoryCode,
                    c.Name,
                    c.Description,
                    c.AxleConfiguration,
                    c.MaxGrossWeightTon,
                    c.AppliesToFleet,
                    c.IsActive
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetUnitCategoryDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar categorías de unidades");
            return Result<IReadOnlyList<FleetUnitCategoryDto>>.Failure($"Error al consultar categorías: {ex.Message}");
        }
    }

    public async Task<Result<FleetUnitCategoryDto>> CreateOrUpdateUnitCategoryAsync(CreateOrUpdateUnitCategoryRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _categoryValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetUnitCategoryDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);

            FleetUnitCategory? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.FleetUnitCategories
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == cid && !x.IsDeleted, ct);

                if (entity == null)
                    return Result<FleetUnitCategoryDto>.Failure($"No se encontró la categoría con ID {request.Id.Value}.");

                entity.CategoryCode = request.CategoryCode.Trim();
                entity.Name = request.Name.Trim();
                entity.Description = request.Description?.Trim() ?? string.Empty;
                entity.AxleConfiguration = request.AxleConfiguration?.Trim() ?? "6x4";
                entity.MaxGrossWeightTon = request.MaxGrossWeightTon;
                entity.AppliesToFleet = request.AppliesToFleet;
                entity.IsActive = request.IsActive;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }
            else
            {
                entity = new FleetUnitCategory
                {
                    CompanyId = cid,
                    CategoryCode = request.CategoryCode.Trim(),
                    Name = request.Name.Trim(),
                    Description = request.Description?.Trim() ?? string.Empty,
                    AxleConfiguration = request.AxleConfiguration?.Trim() ?? "6x4",
                    MaxGrossWeightTon = request.MaxGrossWeightTon,
                    AppliesToFleet = request.AppliesToFleet,
                    IsActive = request.IsActive,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetUnitCategories.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetUnitCategoryDto(
                entity.Id,
                entity.CompanyId,
                entity.CategoryCode,
                entity.Name,
                entity.Description,
                entity.AxleConfiguration,
                entity.MaxGrossWeightTon,
                entity.AppliesToFleet,
                entity.IsActive
            );

            return Result<FleetUnitCategoryDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar categoría de unidades {CategoryCode}", request.CategoryCode);
            return Result<FleetUnitCategoryDto>.Failure($"Error al guardar categoría: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<FleetForeignUnitTransferDto>>> GetForeignUnitsAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var cid = ResolveCompanyId(companyId);
            var list = await _dbContext.FleetForeignUnitTransfers
                .AsNoTracking()
                .Where(f => f.CompanyId == cid && !f.IsDeleted)
                .OrderByDescending(f => f.Id)
                .Select(f => new FleetForeignUnitTransferDto(
                    f.Id,
                    f.CompanyId,
                    f.UnitEconomicNumber,
                    f.Vin,
                    f.UsDotNumber,
                    f.McNumber,
                    f.ForeignPlateState,
                    f.ForeignPlateNumber,
                    f.SctCrossBorderPermit,
                    f.CarrierOwner,
                    f.CrossBorderStatus,
                    f.PermitExpirationDateUtc,
                    f.Notes
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<FleetForeignUnitTransferDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar unidades extranjeras / transfer");
            return Result<IReadOnlyList<FleetForeignUnitTransferDto>>.Failure($"Error al consultar unidades transfer: {ex.Message}");
        }
    }

    public async Task<Result<FleetForeignUnitTransferDto>> CreateOrUpdateForeignUnitAsync(CreateOrUpdateForeignUnitRequest request, int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var validation = await _foreignUnitValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Result<FleetForeignUnitTransferDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));

            var cid = ResolveCompanyId(companyId);

            FleetForeignUnitTransfer? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.FleetForeignUnitTransfers
                    .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == cid && !x.IsDeleted, ct);

                if (entity == null)
                    return Result<FleetForeignUnitTransferDto>.Failure($"No se encontró la unidad extranjera con ID {request.Id.Value}.");

                entity.UnitEconomicNumber = request.UnitEconomicNumber.Trim();
                entity.Vin = request.Vin.Trim();
                entity.UsDotNumber = request.UsDotNumber?.Trim() ?? string.Empty;
                entity.McNumber = request.McNumber?.Trim() ?? string.Empty;
                entity.ForeignPlateState = request.ForeignPlateState?.Trim() ?? "TX";
                entity.ForeignPlateNumber = request.ForeignPlateNumber?.Trim() ?? string.Empty;
                entity.SctCrossBorderPermit = request.SctCrossBorderPermit?.Trim() ?? string.Empty;
                entity.CarrierOwner = request.CarrierOwner?.Trim() ?? string.Empty;
                entity.CrossBorderStatus = request.CrossBorderStatus ?? "Vigente";
                entity.PermitExpirationDateUtc = request.PermitExpirationDateUtc;
                entity.Notes = request.Notes?.Trim() ?? string.Empty;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = "SYSTEM";
            }
            else
            {
                entity = new FleetForeignUnitTransfer
                {
                    CompanyId = cid,
                    UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
                    Vin = request.Vin.Trim(),
                    UsDotNumber = request.UsDotNumber?.Trim() ?? string.Empty,
                    McNumber = request.McNumber?.Trim() ?? string.Empty,
                    ForeignPlateState = request.ForeignPlateState?.Trim() ?? "TX",
                    ForeignPlateNumber = request.ForeignPlateNumber?.Trim() ?? string.Empty,
                    SctCrossBorderPermit = request.SctCrossBorderPermit?.Trim() ?? string.Empty,
                    CarrierOwner = request.CarrierOwner?.Trim() ?? string.Empty,
                    CrossBorderStatus = request.CrossBorderStatus ?? "Vigente",
                    PermitExpirationDateUtc = request.PermitExpirationDateUtc,
                    Notes = request.Notes?.Trim() ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };

                _dbContext.FleetForeignUnitTransfers.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new FleetForeignUnitTransferDto(
                entity.Id,
                entity.CompanyId,
                entity.UnitEconomicNumber,
                entity.Vin,
                entity.UsDotNumber,
                entity.McNumber,
                entity.ForeignPlateState,
                entity.ForeignPlateNumber,
                entity.SctCrossBorderPermit,
                entity.CarrierOwner,
                entity.CrossBorderStatus,
                entity.PermitExpirationDateUtc,
                entity.Notes
            );

            return Result<FleetForeignUnitTransferDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar unidad extranjera {UnitEco}", request.UnitEconomicNumber);
            return Result<FleetForeignUnitTransferDto>.Failure($"Error al guardar unidad extranjera: {ex.Message}");
        }
    }
}
