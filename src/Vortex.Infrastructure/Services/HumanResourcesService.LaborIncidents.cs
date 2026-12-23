using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class HumanResourcesService
{
    public async Task<Result<PagedResult<EmployeeLaborIncidentResponseDto>>> GetLaborIncidentsAsync(LaborIncidentFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = filter.CompanyId ?? 1;
            var query = _context.EmployeeLaborIncidents
                .Where(i => i.CompanyId == effectiveCompanyId && !i.IsDeleted)
                .AsQueryable();

            if (filter.EmployeeId.HasValue)
                query = query.Where(i => i.EmployeeId == filter.EmployeeId.Value);

            if (!string.IsNullOrEmpty(filter.IncidentType))
                query = query.Where(i => i.IncidentType.ToString() == filter.IncidentType);

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(i => i.Status.ToString() == filter.Status);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                string term = filter.SearchTerm.ToLower();
                query = query.Where(i => i.IncidentFolio.ToLower().Contains(term) || i.EmployeeFullName.ToLower().Contains(term) || i.ReasonOrCause.ToLower().Contains(term));
            }

            int page = filter.Page ?? 1;
            int pageSize = filter.PageSize ?? 50;
            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(i => i.IncidentDateUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(i => new EmployeeLaborIncidentResponseDto(
                    i.Id,
                    i.CompanyId,
                    i.EmployeeId,
                    i.EmployeeNumber,
                    i.EmployeeFullName,
                    i.IncidentFolio,
                    i.IncidentType.ToString(),
                    i.IncidentDateUtc,
                    i.TotalDays,
                    i.TotalHours,
                    i.ReasonOrCause,
                    i.SatAbsenceCode,
                    i.ImssAbsenceCode,
                    i.DeductionOrBonusAmount,
                    i.Status.ToString(),
                    i.AuthorizedBy,
                    i.AuthorizedAtUtc,
                    i.PayrollPeriodId,
                    i.Notes,
                    i.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<EmployeeLaborIncidentResponseDto>>.Success(new PagedResult<EmployeeLaborIncidentResponseDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar incidencias laborales");
            return Result<PagedResult<EmployeeLaborIncidentResponseDto>>.Failure($"Error al consultar incidencias: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeLaborIncidentResponseDto>> CreateLaborIncidentAsync(RegisterLaborIncidentDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            if (!Enum.TryParse<LaborIncidentType>(dto.IncidentType, true, out var incType))
                incType = LaborIncidentType.PermisoConGoce;

            if (incType == LaborIncidentType.FaltaInjustificada)
            {
                var pastAbsencesCount = await _context.EmployeeLaborIncidents
                    .CountAsync(i => i.CompanyId == dto.CompanyId
                        && i.EmployeeId == dto.EmployeeId
                        && i.IncidentType == LaborIncidentType.FaltaInjustificada
                        && i.IncidentDateUtc >= dto.IncidentDateUtc.AddDays(-30)
                        && !i.IsDeleted, cancellationToken);

                int tolerance = policy.GetUnjustifiedAbsenceToleranceBeforeSanction();
                if (pastAbsencesCount >= tolerance)
                {
                    _logger.LogWarning("Empleado {EmpId} excede tolerancia de faltas ({Count} >= {Tol})", dto.EmployeeId, pastAbsencesCount + 1, tolerance);
                }
            }

            string folio = $"INC-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var incident = new EmployeeLaborIncident
            {
                CompanyId = dto.CompanyId,
                EmployeeId = dto.EmployeeId,
                EmployeeNumber = dto.EmployeeNumber,
                EmployeeFullName = dto.EmployeeFullName,
                IncidentFolio = folio,
                IncidentType = incType,
                IncidentDateUtc = dto.IncidentDateUtc,
                TotalDays = dto.TotalDays,
                TotalHours = dto.TotalHours,
                ReasonOrCause = dto.ReasonOrCause,
                SatAbsenceCode = dto.SatAbsenceCode ?? (incType == LaborIncidentType.FaltaInjustificada ? "01" : "02"),
                ImssAbsenceCode = dto.ImssAbsenceCode ?? (incType == LaborIncidentType.FaltaInjustificada ? "AUS" : "INC"),
                DeductionOrBonusAmount = dto.DeductionOrBonusAmount,
                Status = IncidentApprovalStatus.Pendiente,
                PayrollPeriodId = dto.PayrollPeriodId,
                Notes = dto.Notes ?? string.Empty
            };

            _context.EmployeeLaborIncidents.Add(incident);
            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeLaborIncidentResponseDto(
                incident.Id,
                incident.CompanyId,
                incident.EmployeeId,
                incident.EmployeeNumber,
                incident.EmployeeFullName,
                incident.IncidentFolio,
                incident.IncidentType.ToString(),
                incident.IncidentDateUtc,
                incident.TotalDays,
                incident.TotalHours,
                incident.ReasonOrCause,
                incident.SatAbsenceCode,
                incident.ImssAbsenceCode,
                incident.DeductionOrBonusAmount,
                incident.Status.ToString(),
                incident.AuthorizedBy,
                incident.AuthorizedAtUtc,
                incident.PayrollPeriodId,
                incident.Notes,
                incident.CreatedAtUtc
            );

            return Result<EmployeeLaborIncidentResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar incidencia laboral");
            return Result<EmployeeLaborIncidentResponseDto>.Failure($"Error al registrar incidencia: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeLaborIncidentResponseDto>> AuthorizeLaborIncidentAsync(AuthorizeLaborIncidentDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var incident = await _context.EmployeeLaborIncidents
                .FirstOrDefaultAsync(i => i.Id == dto.IncidentId && i.CompanyId == effectiveCompanyId && !i.IsDeleted, cancellationToken);

            if (incident == null)
                return Result<EmployeeLaborIncidentResponseDto>.Failure("Incidencia no encontrada.");

            incident.Status = dto.Action == "AUTORIZAR" ? IncidentApprovalStatus.Autorizada : IncidentApprovalStatus.Rechazada;
            incident.AuthorizedBy = dto.AuthorizedBy;
            incident.AuthorizedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(dto.Notes))
                incident.Notes = $"{incident.Notes} | {dto.Notes}".Trim();

            incident.UpdatedAtUtc = DateTime.UtcNow;
            incident.UpdatedBy = dto.AuthorizedBy;

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeLaborIncidentResponseDto(
                incident.Id,
                incident.CompanyId,
                incident.EmployeeId,
                incident.EmployeeNumber,
                incident.EmployeeFullName,
                incident.IncidentFolio,
                incident.IncidentType.ToString(),
                incident.IncidentDateUtc,
                incident.TotalDays,
                incident.TotalHours,
                incident.ReasonOrCause,
                incident.SatAbsenceCode,
                incident.ImssAbsenceCode,
                incident.DeductionOrBonusAmount,
                incident.Status.ToString(),
                incident.AuthorizedBy,
                incident.AuthorizedAtUtc,
                incident.PayrollPeriodId,
                incident.Notes,
                incident.CreatedAtUtc
            );

            return Result<EmployeeLaborIncidentResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar incidencia");
            return Result<EmployeeLaborIncidentResponseDto>.Failure($"Error al autorizar incidencia: {ex.Message}");
        }
    }
}
