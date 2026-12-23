using System;
using System.Collections.Generic;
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

public partial class EmployeeDiningService
{
    public async Task<Result<MealConsumptionRecordResponseDto>> CreateConsumptionAsync(RegisterMealConsumptionDto dto, CancellationToken ct = default)
    {
        var validation = await _consumptionValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<MealConsumptionRecordResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var facility = await _context.IndustrialDiningFacilities.FindAsync(new object[] { dto.DiningFacilityId }, ct);
            if (facility == null)
                return Result<MealConsumptionRecordResponseDto>.Failure($"Comedor industrial con Id {dto.DiningFacilityId} no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<IDiningPolicy>(dto.CompanyId);
            var costSplit = policy.CalculateMealCostSplit(dto.TotalMealCost, dto.IsLongHaulDriver, (MealServiceType)dto.ServiceType, DailyMinimumWageGeneral);

            bool isFraud = false;
            string? fraudReason = null;
            var fourHoursAgo = DateTime.UtcNow.AddHours(-4);

            var recentConsumption = await _context.MealConsumptionRecords
                .Where(c => c.CompanyId == dto.CompanyId && c.EmployeeId == dto.EmployeeId && c.ConsumptionDateUtc >= fourHoursAgo)
                .OrderByDescending(c => c.ConsumptionDateUtc)
                .FirstOrDefaultAsync(ct);

            if (recentConsumption != null && !policy.CanRedeemMultipleMealsPerShift())
            {
                isFraud = true;
                fraudReason = $"Doble consumo detectado: Colaborador ya consumió platillo ({recentConsumption.ConsumptionFolio}) en menos de 4 horas.";
                _logger.LogWarning("FRAUDE COMEDOR: Colaborador {EmployeeId} ({Name}) - {Reason}", dto.EmployeeId, dto.EmployeeFullName, fraudReason);
            }

            int consumptionsCount = await _context.MealConsumptionRecords.CountAsync(c => c.CompanyId == dto.CompanyId, ct);
            string folio = $"CON-{DateTime.UtcNow:yyyyMM}-{consumptionsCount + 1:D5}";

            var record = new MealConsumptionRecord
            {
                CompanyId = dto.CompanyId,
                ConsumptionFolio = folio,
                DiningFacilityId = facility.Id,
                DiningFacility = facility,
                MealVoucherId = dto.MealVoucherId,
                EmployeeId = dto.EmployeeId,
                EmployeeNumber = dto.EmployeeNumber.Trim(),
                EmployeeFullName = dto.EmployeeFullName.Trim(),
                Department = dto.Department.Trim(),
                ConsumptionDateUtc = DateTime.UtcNow,
                ServiceType = (MealServiceType)dto.ServiceType,
                MenuDescription = dto.MenuDescription.Trim(),
                TotalMealCost = dto.TotalMealCost,
                SubsidizedAmountByCompany = costSplit.CompanySubsidy,
                ChargedAmountToEmployee = costSplit.EmployeeCostShare,
                IsExemptFromSbcIntegration = costSplit.IsExemptFromSbc,
                IsDeductedFromPayroll = costSplit.EmployeeCostShare > 0,
                PayrollPeriodReference = $"QUINCENA-{DateTime.UtcNow:yyyyMM}",
                IsFraudSuspect = isFraud,
                FraudAlertReason = fraudReason,
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.MealConsumptionRecords.Add(record);
            await _context.SaveChangesAsync(ct);

            return Result<MealConsumptionRecordResponseDto>.Success(MapConsumptionToDto(record));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar consumo directo para empleado {Number}", dto.EmployeeNumber);
            return Result<MealConsumptionRecordResponseDto>.Failure($"Error al registrar consumo: {ex.Message}");
        }
    }

    public async Task<Result<PagedResult<MealConsumptionRecordResponseDto>>> GetConsumptionsPagedAsync(MealConsumptionFilterDto filter, CancellationToken ct = default)
    {
        try
        {
            var query = _context.MealConsumptionRecords
                .AsNoTracking()
                .Include(c => c.DiningFacility)
                .AsQueryable();

            if (filter.CompanyId.HasValue && filter.CompanyId.Value > 0)
                query = query.Where(c => c.CompanyId == filter.CompanyId.Value);

            if (filter.DiningFacilityId.HasValue && filter.DiningFacilityId.Value > 0)
                query = query.Where(c => c.DiningFacilityId == filter.DiningFacilityId.Value);

            if (filter.EmployeeId.HasValue && filter.EmployeeId.Value > 0)
                query = query.Where(c => c.EmployeeId == filter.EmployeeId.Value);

            if (filter.ServiceType.HasValue && filter.ServiceType.Value > 0)
                query = query.Where(c => (int)c.ServiceType == filter.ServiceType.Value);

            if (filter.OnlyFraudSuspects.HasValue && filter.OnlyFraudSuspects.Value)
                query = query.Where(c => c.IsFraudSuspect);

            if (filter.StartDateUtc.HasValue)
                query = query.Where(c => c.ConsumptionDateUtc >= filter.StartDateUtc.Value);

            if (filter.EndDateUtc.HasValue)
                query = query.Where(c => c.ConsumptionDateUtc <= filter.EndDateUtc.Value);

            int total = await query.CountAsync(ct);

            int page = filter.Page > 0 ? filter.Page : 1;
            int pageSize = filter.PageSize > 0 ? filter.PageSize : 25;

            var items = await query
                .OrderByDescending(c => c.ConsumptionDateUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => MapConsumptionToDto(c))
                .ToListAsync(ct);

            var paged = new PagedResult<MealConsumptionRecordResponseDto>(items, total, page, pageSize);
            return Result<PagedResult<MealConsumptionRecordResponseDto>>.Success(paged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar bitácora de consumos de comedor");
            return Result<PagedResult<MealConsumptionRecordResponseDto>>.Failure($"Error al consultar consumos: {ex.Message}");
        }
    }

    public async Task<Result<List<MealConsumptionRecordResponseDto>>> GetSuspectedFraudRecordsAsync(int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.MealConsumptionRecords
                .AsNoTracking()
                .Include(c => c.DiningFacility)
                .Where(c => c.IsFraudSuspect);

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(c => c.CompanyId == companyId.Value);

            var list = await query
                .OrderByDescending(c => c.ConsumptionDateUtc)
                .Select(c => MapConsumptionToDto(c))
                .ToListAsync(ct);

            return Result<List<MealConsumptionRecordResponseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar registros con sospecha de fraude en comedor");
            return Result<List<MealConsumptionRecordResponseDto>>.Failure($"Error al consultar alertas de fraude: {ex.Message}");
        }
    }
}
