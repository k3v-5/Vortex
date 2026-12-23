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
    public async Task<Result<PagedResult<EmployeeVacationBalanceResponseDto>>> GetVacationBalancesAsync(int? companyId, int page = 1, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var query = _context.EmployeeVacationBalances
                .Where(b => b.CompanyId == effectiveCompanyId && !b.IsDeleted)
                .OrderBy(b => b.EmployeeFullName);

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new EmployeeVacationBalanceResponseDto(
                    b.Id,
                    b.CompanyId,
                    b.EmployeeId,
                    b.EmployeeNumber,
                    b.EmployeeFullName,
                    b.JobPosition,
                    b.Department,
                    b.HireDateUtc,
                    b.SeniorityYears,
                    b.EntitledVacationDays,
                    b.DaysEnjoyed,
                    b.DaysPendingEnjoyment,
                    b.DailyBaseSalary,
                    b.VacationBonusPercentage,
                    b.VacationBonusAmount,
                    b.IsActive,
                    b.Notes,
                    b.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<PagedResult<EmployeeVacationBalanceResponseDto>>.Success(new PagedResult<EmployeeVacationBalanceResponseDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar saldos de vacaciones");
            return Result<PagedResult<EmployeeVacationBalanceResponseDto>>.Failure($"Error al consultar saldos de vacaciones: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeVacationBalanceResponseDto>> GetVacationBalanceByIdAsync(int id, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var b = await _context.EmployeeVacationBalances
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == effectiveCompanyId && !x.IsDeleted, cancellationToken);

            if (b == null)
                return Result<EmployeeVacationBalanceResponseDto>.Failure("Saldo de vacaciones no encontrado.");

            var dto = new EmployeeVacationBalanceResponseDto(
                b.Id,
                b.CompanyId,
                b.EmployeeId,
                b.EmployeeNumber,
                b.EmployeeFullName,
                b.JobPosition,
                b.Department,
                b.HireDateUtc,
                b.SeniorityYears,
                b.EntitledVacationDays,
                b.DaysEnjoyed,
                b.DaysPendingEnjoyment,
                b.DailyBaseSalary,
                b.VacationBonusPercentage,
                b.VacationBonusAmount,
                b.IsActive,
                b.Notes,
                b.CreatedAtUtc
            );

            return Result<EmployeeVacationBalanceResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar saldo de vacaciones por Id");
            return Result<EmployeeVacationBalanceResponseDto>.Failure($"Error al consultar saldo de vacaciones: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeVacationBalanceResponseDto>> CreateOrUpdateVacationBalanceAsync(CreateEmployeeVacationBalanceDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            var today = DateTime.UtcNow;
            int seniorityYears = today.Year - dto.HireDateUtc.Year;
            if (dto.HireDateUtc.Date > today.AddYears(-seniorityYears)) seniorityYears--;
            if (seniorityYears < 0) seniorityYears = 0;

            int entitledDays = policy.CalculateEntitledVacationDays(seniorityYears);
            decimal bonusPercentage = policy.GetVacationBonusPercentage();
            decimal bonusAmount = Math.Round(dto.DailyBaseSalary * entitledDays * (bonusPercentage / 100m), 2);

            var existing = await _context.EmployeeVacationBalances
                .FirstOrDefaultAsync(b => b.CompanyId == dto.CompanyId && b.EmployeeId == dto.EmployeeId && !b.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.SeniorityYears = seniorityYears;
                existing.EntitledVacationDays = entitledDays;
                existing.DaysPendingEnjoyment = Math.Max(0, entitledDays - existing.DaysEnjoyed);
                existing.DailyBaseSalary = dto.DailyBaseSalary;
                existing.VacationBonusPercentage = bonusPercentage;
                existing.VacationBonusAmount = bonusAmount;
                existing.Department = dto.Department;
                existing.JobPosition = dto.JobPosition;
                existing.Notes = dto.Notes ?? existing.Notes;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing = new EmployeeVacationBalance
                {
                    CompanyId = dto.CompanyId,
                    EmployeeId = dto.EmployeeId,
                    EmployeeNumber = dto.EmployeeNumber,
                    EmployeeFullName = dto.EmployeeFullName,
                    JobPosition = dto.JobPosition,
                    Department = dto.Department,
                    HireDateUtc = dto.HireDateUtc,
                    SeniorityYears = seniorityYears,
                    EntitledVacationDays = entitledDays,
                    DaysEnjoyed = 0,
                    DaysPendingEnjoyment = entitledDays,
                    DailyBaseSalary = dto.DailyBaseSalary,
                    VacationBonusPercentage = bonusPercentage,
                    VacationBonusAmount = bonusAmount,
                    IsActive = true,
                    Notes = dto.Notes ?? string.Empty
                };
                _context.EmployeeVacationBalances.Add(existing);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var responseDto = new EmployeeVacationBalanceResponseDto(
                existing.Id,
                existing.CompanyId,
                existing.EmployeeId,
                existing.EmployeeNumber,
                existing.EmployeeFullName,
                existing.JobPosition,
                existing.Department,
                existing.HireDateUtc,
                existing.SeniorityYears,
                existing.EntitledVacationDays,
                existing.DaysEnjoyed,
                existing.DaysPendingEnjoyment,
                existing.DailyBaseSalary,
                existing.VacationBonusPercentage,
                existing.VacationBonusAmount,
                existing.IsActive,
                existing.Notes,
                existing.CreatedAtUtc
            );

            return Result<EmployeeVacationBalanceResponseDto>.Success(responseDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar saldo de vacaciones");
            return Result<EmployeeVacationBalanceResponseDto>.Failure($"Error al guardar saldo de vacaciones: {ex.Message}");
        }
    }
}
