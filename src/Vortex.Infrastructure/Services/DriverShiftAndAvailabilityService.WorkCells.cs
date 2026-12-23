using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverShiftAndAvailabilityService
{
    #region 4. Células Operativas de Tráfico

    public async Task<Result<OperationalWorkCellDto>> CreateWorkCellAsync(
        CreateOperationalWorkCellRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new CreateOperationalWorkCellValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<OperationalWorkCellDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var codeNormalized = request.CellCode.Trim().ToUpperInvariant();
            var exists = await _dbContext.OperationalWorkCells
                .AnyAsync(c => c.CompanyId == request.CompanyId &&
                               c.CellCode == codeNormalized &&
                               !c.IsDeleted, ct);

            if (exists)
            {
                return Result<OperationalWorkCellDto>.Failure($"Ya existe una célula de trabajo con el código '{codeNormalized}'.");
            }

            var cell = new OperationalWorkCell
            {
                CompanyId = request.CompanyId,
                CellCode = codeNormalized,
                CellName = request.CellName.Trim(),
                SupervisorUserId = request.SupervisorUserId,
                SupervisorName = request.SupervisorName.Trim(),
                PrimaryOperatingZone = request.PrimaryOperatingZone.Trim(),
                TargetDriversCapacity = request.TargetDriversCapacity,
                Notes = request.Notes,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _dbContext.OperationalWorkCells.Add(cell);
            await _dbContext.SaveChangesAsync(ct);

            return Result<OperationalWorkCellDto>.Success(MapToDto(cell, 0));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear célula operativa con código {CellCode}", request.CellCode);
            return Result<OperationalWorkCellDto>.Failure($"Error al crear célula operativa: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<OperationalWorkCellDto>>> GetWorkCellsAsync(
        int companyId,
        bool? onlyActive = true,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.OperationalWorkCells
                .AsNoTracking()
                .Include(c => c.Assignments)
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (onlyActive.HasValue && onlyActive.Value)
            {
                query = query.Where(c => c.IsActive);
            }

            var cells = await query
                .OrderBy(c => c.CellCode)
                .ToListAsync(ct);

            var dtos = cells.Select(c => MapToDto(c, c.Assignments.Count(a => !a.IsDeleted && a.Status == "ACTIVE"))).ToList();
            return Result<IReadOnlyList<OperationalWorkCellDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar células de trabajo para empresa {CompanyId}", companyId);
            return Result<IReadOnlyList<OperationalWorkCellDto>>.Failure($"Error al consultar células: {ex.Message}");
        }
    }

    public async Task<Result<DriverCellAssignmentDto>> AssignDriverToCellAsync(
        AssignDriverToCellRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new AssignDriverToCellValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<DriverCellAssignmentDto>.Failure(
                    string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage)));
            }

            var cell = await _dbContext.OperationalWorkCells
                .Include(c => c.Assignments)
                .FirstOrDefaultAsync(c => c.Id == request.OperationalWorkCellId &&
                                         c.CompanyId == request.CompanyId &&
                                         !c.IsDeleted, ct);

            if (cell == null)
            {
                return Result<DriverCellAssignmentDto>.Failure("No se encontró la célula operativa especificada.");
            }

            var existingAssignments = await _dbContext.DriverCellAssignments
                .Where(a => a.DriverId == request.DriverId && a.Status == "ACTIVE" && !a.IsDeleted)
                .ToListAsync(ct);

            foreach (var old in existingAssignments)
            {
                old.Status = "REASSIGNED";
                old.UpdatedAtUtc = DateTime.UtcNow;
                old.UpdatedBy = request.CreatedBy;
            }

            var assignment = new DriverCellAssignment
            {
                OperationalWorkCellId = request.OperationalWorkCellId,
                DriverId = request.DriverId,
                DriverName = request.DriverName,
                DriverCategory = request.DriverCategory,
                IsPostureroGuard = request.IsPostureroGuard,
                DesignatedTractorId = request.DesignatedTractorId,
                DesignatedTractorEconomicNumber = request.DesignatedTractorEconomicNumber,
                DesignatedTrailerId = request.DesignatedTrailerId,
                DesignatedTrailerEconomicNumber = request.DesignatedTrailerEconomicNumber,
                IsTeamDrivingEligible = request.IsTeamDrivingEligible,
                TeamPartnerDriverId = request.TeamPartnerDriverId,
                TeamPartnerDriverName = request.TeamPartnerDriverName,
                AssignmentDateUtc = DateTime.UtcNow,
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _dbContext.DriverCellAssignments.Add(assignment);
            await _dbContext.SaveChangesAsync(ct);

            return Result<DriverCellAssignmentDto>.Success(MapToDto(assignment, cell.CellName));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al asignar conductor {DriverId} a célula {CellId}", request.DriverId, request.OperationalWorkCellId);
            return Result<DriverCellAssignmentDto>.Failure($"Error al asignar conductor a célula: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<DriverCellAssignmentDto>>> GetCellAssignmentsAsync(
        int cellId,
        CancellationToken ct = default)
    {
        try
        {
            var assignments = await _dbContext.DriverCellAssignments
                .AsNoTracking()
                .Include(a => a.OperationalWorkCell)
                .Where(a => a.OperationalWorkCellId == cellId && !a.IsDeleted)
                .OrderBy(a => a.DriverName)
                .ToListAsync(ct);

            var dtos = assignments.Select(a => MapToDto(a, a.OperationalWorkCell?.CellName ?? string.Empty)).ToList();
            return Result<IReadOnlyList<DriverCellAssignmentDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar asignaciones de célula {CellId}", cellId);
            return Result<IReadOnlyList<DriverCellAssignmentDto>>.Failure($"Error al consultar integrantes de célula: {ex.Message}");
        }
    }

    #endregion

    private static OperationalWorkCellDto MapToDto(OperationalWorkCell entity, int assignedDriversCount) =>
        new(
            entity.Id,
            entity.CompanyId,
            entity.CellCode,
            entity.CellName,
            entity.SupervisorUserId,
            entity.SupervisorName,
            entity.PrimaryOperatingZone,
            entity.TargetDriversCapacity,
            entity.Notes,
            entity.IsActive,
            assignedDriversCount,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );

    private static DriverCellAssignmentDto MapToDto(DriverCellAssignment entity, string cellName) =>
        new(
            entity.Id,
            entity.OperationalWorkCellId,
            cellName,
            entity.DriverId,
            entity.DriverName,
            entity.DriverCategory,
            entity.IsPostureroGuard,
            entity.DesignatedTractorId,
            entity.DesignatedTractorEconomicNumber,
            entity.DesignatedTrailerId,
            entity.DesignatedTrailerEconomicNumber,
            entity.IsTeamDrivingEligible,
            entity.TeamPartnerDriverId,
            entity.TeamPartnerDriverName,
            entity.AssignmentDateUtc,
            entity.Status,
            entity.CreatedAtUtc,
            entity.CreatedBy
        );
}
