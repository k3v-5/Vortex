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
    public async Task<Result<List<IndustrialDiningFacilityResponseDto>>> GetFacilitiesAsync(int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.IndustrialDiningFacilities
                .AsNoTracking()
                .Include(f => f.Shifts)
                .AsQueryable();

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(f => f.CompanyId == companyId.Value);

            var list = await query
                .OrderBy(f => f.FacilityCode)
                .Select(f => MapFacilityToDto(f))
                .ToListAsync(ct);

            return Result<List<IndustrialDiningFacilityResponseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar comedores industriales");
            return Result<List<IndustrialDiningFacilityResponseDto>>.Failure($"Error al listar comedores: {ex.Message}");
        }
    }

    public async Task<Result<IndustrialDiningFacilityResponseDto>> GetFacilityByIdAsync(int id, int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.IndustrialDiningFacilities
                .AsNoTracking()
                .Include(f => f.Shifts)
                .Where(f => f.Id == id);

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(f => f.CompanyId == companyId.Value);

            var facility = await query.FirstOrDefaultAsync(ct);
            if (facility == null)
                return Result<IndustrialDiningFacilityResponseDto>.Failure($"Comedor con Id {id} no encontrado.");

            return Result<IndustrialDiningFacilityResponseDto>.Success(MapFacilityToDto(facility));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener comedor industrial por ID {Id}", id);
            return Result<IndustrialDiningFacilityResponseDto>.Failure($"Error al obtener comedor: {ex.Message}");
        }
    }

    public async Task<Result<IndustrialDiningFacilityResponseDto>> CreateFacilityAsync(CreateIndustrialDiningFacilityDto dto, CancellationToken ct = default)
    {
        var validation = await _facilityValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<IndustrialDiningFacilityResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            bool exists = await _context.IndustrialDiningFacilities
                .AnyAsync(f => f.CompanyId == dto.CompanyId && f.FacilityCode == dto.FacilityCode, ct);

            if (exists)
                return Result<IndustrialDiningFacilityResponseDto>.Failure($"Ya existe un comedor registrado con el código '{dto.FacilityCode}' para la empresa {dto.CompanyId}.");

            var facility = new IndustrialDiningFacility
            {
                CompanyId = dto.CompanyId,
                FacilityCode = dto.FacilityCode.Trim().ToUpperInvariant(),
                FacilityName = dto.FacilityName.Trim(),
                OperatingYardLocation = dto.OperatingYardLocation.Trim(),
                SeatingCapacity = dto.SeatingCapacity,
                IsActive = true,
                CateringVendorId = dto.CateringVendorId,
                CateringVendorName = dto.CateringVendorName.Trim(),
                CateringVendorRfc = dto.CateringVendorRfc.Trim().ToUpperInvariant(),
                ContactPhone = dto.ContactPhone?.Trim() ?? string.Empty,
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.IndustrialDiningFacilities.Add(facility);
            await _context.SaveChangesAsync(ct);

            return Result<IndustrialDiningFacilityResponseDto>.Success(MapFacilityToDto(facility));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear instalación de comedor industrial {Code}", dto.FacilityCode);
            return Result<IndustrialDiningFacilityResponseDto>.Failure($"Error al registrar comedor: {ex.Message}");
        }
    }

    public async Task<Result<MealServiceShiftResponseDto>> CreateShiftAsync(CreateMealServiceShiftDto dto, int? companyId, CancellationToken ct = default)
    {
        var validation = await _shiftValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<MealServiceShiftResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var facility = await _context.IndustrialDiningFacilities.FindAsync(new object[] { dto.DiningFacilityId }, ct);
            if (facility == null)
                return Result<MealServiceShiftResponseDto>.Failure($"Comedor con Id {dto.DiningFacilityId} no existe.");

            int effectiveCompanyId = companyId.HasValue && companyId.Value > 0 ? companyId.Value : facility.CompanyId;
            var policy = _tenantPolicyProvider.GetPolicy<IDiningPolicy>(effectiveCompanyId);
            var split = policy.CalculateMealCostSplit(dto.FullMealPriceToCompany, isLongHaulDriver: false, (MealServiceType)dto.ServiceType, DailyMinimumWageGeneral);

            var shift = new MealServiceShift
            {
                CompanyId = effectiveCompanyId,
                DiningFacilityId = dto.DiningFacilityId,
                ShiftName = dto.ShiftName.Trim(),
                ServiceType = (MealServiceType)dto.ServiceType,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                FullMealPriceToCompany = dto.FullMealPriceToCompany,
                StandardEmployeeCostShare = split.EmployeeCostShare,
                StandardCompanySubsidyAmount = split.CompanySubsidy,
                IsActive = true,
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.MealServiceShifts.Add(shift);
            await _context.SaveChangesAsync(ct);

            return Result<MealServiceShiftResponseDto>.Success(MapShiftToDto(shift));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar turno de servicio de alimentos en comedor {FacilityId}", dto.DiningFacilityId);
            return Result<MealServiceShiftResponseDto>.Failure($"Error al registrar turno: {ex.Message}");
        }
    }

    public async Task<Result<List<MealServiceShiftResponseDto>>> GetShiftsByFacilityAsync(int facilityId, int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.MealServiceShifts
                .AsNoTracking()
                .Where(s => s.DiningFacilityId == facilityId);

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(s => s.CompanyId == companyId.Value);

            var shifts = await query
                .OrderBy(s => s.StartTime)
                .Select(s => MapShiftToDto(s))
                .ToListAsync(ct);

            return Result<List<MealServiceShiftResponseDto>>.Success(shifts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener turnos de comedor {FacilityId}", facilityId);
            return Result<List<MealServiceShiftResponseDto>>.Failure($"Error al obtener turnos: {ex.Message}");
        }
    }
}
