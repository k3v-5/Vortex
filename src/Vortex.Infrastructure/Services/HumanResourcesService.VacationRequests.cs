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
    public async Task<Result<PagedResult<EmployeeVacationRequestResponseDto>>> GetVacationRequestsAsync(VacationRequestFilterDto filter, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = filter.CompanyId ?? 1;
            var query = _context.EmployeeVacationRequests
                .Where(r => r.CompanyId == effectiveCompanyId && !r.IsDeleted)
                .AsQueryable();

            if (filter.EmployeeId.HasValue)
                query = query.Where(r => r.EmployeeId == filter.EmployeeId.Value);

            if (!string.IsNullOrEmpty(filter.Status))
                query = query.Where(r => r.Status.ToString() == filter.Status);

            if (!string.IsNullOrEmpty(filter.SearchTerm))
            {
                string term = filter.SearchTerm.ToLower();
                query = query.Where(r => r.RequestFolio.ToLower().Contains(term) || r.EmployeeFullName.ToLower().Contains(term));
            }

            int page = filter.Page ?? 1;
            int pageSize = filter.PageSize ?? 50;
            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(r => r.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new EmployeeVacationRequestResponseDto(
                    r.Id,
                    r.CompanyId,
                    r.VacationBalanceId,
                    r.EmployeeId,
                    r.EmployeeFullName,
                    r.RequestFolio,
                    r.StartDateUtc,
                    r.EndDateUtc,
                    r.ReturnToWorkDateUtc,
                    r.DaysRequested,
                    r.VacationSalaryAmount,
                    r.VacationBonusCalculated,
                    r.SubstituteEmployeeId,
                    r.SubstituteEmployeeName,
                    r.Status.ToString(),
                    r.ApprovedByManager,
                    r.ApprovedByManagerAtUtc,
                    r.AuthorizedByHR,
                    r.AuthorizedByHRAtUtc,
                    r.Notes,
                    r.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<EmployeeVacationRequestResponseDto>>.Success(new PagedResult<EmployeeVacationRequestResponseDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar solicitudes de vacaciones");
            return Result<PagedResult<EmployeeVacationRequestResponseDto>>.Failure($"Error al consultar solicitudes: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeVacationRequestResponseDto>> SubmitVacationRequestAsync(SubmitVacationRequestDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            var balance = await _context.EmployeeVacationBalances
                .FirstOrDefaultAsync(b => b.Id == dto.VacationBalanceId && b.CompanyId == dto.CompanyId && !b.IsDeleted, cancellationToken);

            if (balance == null)
                return Result<EmployeeVacationRequestResponseDto>.Failure("No se encontró el saldo de vacaciones para este empleado.");

            if (dto.DaysRequested > balance.DaysPendingEnjoyment)
            {
                return Result<EmployeeVacationRequestResponseDto>.Failure($"Días solicitados ({dto.DaysRequested}) exceden el saldo disponible ({balance.DaysPendingEnjoyment} días).");
            }

            int daysAdvanceNotice = (dto.StartDateUtc.Date - DateTime.UtcNow.Date).Days;
            int requiredAdvanceDays = policy.GetDaysAdvanceNoticeForVacations();
            if (daysAdvanceNotice < requiredAdvanceDays)
            {
                return Result<EmployeeVacationRequestResponseDto>.Failure($"La política requiere al menos {requiredAdvanceDays} días de anticipación para solicitar vacaciones (anticipación recibida: {daysAdvanceNotice} días).");
            }

            if (policy.RequiresBackupDriverForVacation() && !dto.SubstituteEmployeeId.HasValue)
            {
                return Result<EmployeeVacationRequestResponseDto>.Failure("La política Seguridad/Empresarial exige designar un operador o empleado sustituto (Backup) para autorizar la solicitud de vacaciones.");
            }

            decimal vacationSalary = Math.Round(balance.DailyBaseSalary * dto.DaysRequested, 2);
            decimal vacationBonus = Math.Round(vacationSalary * (balance.VacationBonusPercentage / 100m), 2);
            string folio = $"VAC-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            var request = new EmployeeVacationRequest
            {
                CompanyId = dto.CompanyId,
                VacationBalanceId = dto.VacationBalanceId,
                EmployeeId = dto.EmployeeId,
                EmployeeFullName = dto.EmployeeFullName,
                RequestFolio = folio,
                StartDateUtc = dto.StartDateUtc,
                EndDateUtc = dto.EndDateUtc,
                ReturnToWorkDateUtc = dto.ReturnToWorkDateUtc,
                DaysRequested = dto.DaysRequested,
                VacationSalaryAmount = vacationSalary,
                VacationBonusCalculated = vacationBonus,
                SubstituteEmployeeId = dto.SubstituteEmployeeId,
                SubstituteEmployeeName = dto.SubstituteEmployeeName ?? string.Empty,
                Status = VacationRequestStatus.Solicitada,
                Notes = dto.Notes ?? string.Empty
            };

            _context.EmployeeVacationRequests.Add(request);
            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeVacationRequestResponseDto(
                request.Id,
                request.CompanyId,
                request.VacationBalanceId,
                request.EmployeeId,
                request.EmployeeFullName,
                request.RequestFolio,
                request.StartDateUtc,
                request.EndDateUtc,
                request.ReturnToWorkDateUtc,
                request.DaysRequested,
                request.VacationSalaryAmount,
                request.VacationBonusCalculated,
                request.SubstituteEmployeeId,
                request.SubstituteEmployeeName,
                request.Status.ToString(),
                request.ApprovedByManager,
                request.ApprovedByManagerAtUtc,
                request.AuthorizedByHR,
                request.AuthorizedByHRAtUtc,
                request.Notes,
                request.CreatedAtUtc
            );

            return Result<EmployeeVacationRequestResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar solicitud de vacaciones");
            return Result<EmployeeVacationRequestResponseDto>.Failure($"Error al solicitar vacaciones: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeVacationRequestResponseDto>> ApproveOrRejectVacationRequestAsync(ApproveVacationRequestDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var request = await _context.EmployeeVacationRequests
                .Include(r => r.VacationBalance)
                .FirstOrDefaultAsync(r => r.Id == dto.RequestId && r.CompanyId == effectiveCompanyId && !r.IsDeleted, cancellationToken);

            if (request == null)
                return Result<EmployeeVacationRequestResponseDto>.Failure("Solicitud de vacaciones no encontrada.");

            if (dto.Action == "RECHAZAR")
            {
                request.Status = VacationRequestStatus.Rechazada;
                request.Notes = $"{request.Notes} | Rechazada por {dto.ApproverName}: {dto.Notes}".Trim();
            }
            else 
            {
                if (dto.ApproverRole == "MANAGER")
                {
                    request.ApprovedByManager = dto.ApproverName;
                    request.ApprovedByManagerAtUtc = DateTime.UtcNow;
                    request.Status = VacationRequestStatus.AprobadaJefe;
                }
                else 
                {
                    request.AuthorizedByHR = dto.ApproverName;
                    request.AuthorizedByHRAtUtc = DateTime.UtcNow;
                    request.Status = VacationRequestStatus.AutorizadaRH;

                    if (request.VacationBalance != null)
                    {
                        request.VacationBalance.DaysEnjoyed += request.DaysRequested;
                        request.VacationBalance.DaysPendingEnjoyment = Math.Max(0, request.VacationBalance.EntitledVacationDays - request.VacationBalance.DaysEnjoyed);
                        request.VacationBalance.UpdatedAtUtc = DateTime.UtcNow;
                        request.VacationBalance.UpdatedBy = dto.ApproverName;
                    }
                }
            }

            request.UpdatedAtUtc = DateTime.UtcNow;
            request.UpdatedBy = dto.ApproverName;

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new EmployeeVacationRequestResponseDto(
                request.Id,
                request.CompanyId,
                request.VacationBalanceId,
                request.EmployeeId,
                request.EmployeeFullName,
                request.RequestFolio,
                request.StartDateUtc,
                request.EndDateUtc,
                request.ReturnToWorkDateUtc,
                request.DaysRequested,
                request.VacationSalaryAmount,
                request.VacationBonusCalculated,
                request.SubstituteEmployeeId,
                request.SubstituteEmployeeName,
                request.Status.ToString(),
                request.ApprovedByManager,
                request.ApprovedByManagerAtUtc,
                request.AuthorizedByHR,
                request.AuthorizedByHRAtUtc,
                request.Notes,
                request.CreatedAtUtc
            );

            return Result<EmployeeVacationRequestResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar aprobación de vacaciones");
            return Result<EmployeeVacationRequestResponseDto>.Failure($"Error al autorizar vacaciones: {ex.Message}");
        }
    }
}
