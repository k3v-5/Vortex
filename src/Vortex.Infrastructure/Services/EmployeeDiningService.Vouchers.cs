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
    public async Task<Result<EmployeeMealVoucherResponseDto>> IssueVoucherAsync(IssueMealVoucherDto dto, CancellationToken ct = default)
    {
        var validation = await _voucherValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<EmployeeMealVoucherResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var facility = await _context.IndustrialDiningFacilities.FindAsync(new object[] { dto.DiningFacilityId }, ct);
            if (facility == null)
                return Result<EmployeeMealVoucherResponseDto>.Failure($"Comedor industrial con Id {dto.DiningFacilityId} no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<IDiningPolicy>(dto.CompanyId);
            var costSplit = policy.CalculateMealCostSplit(dto.MealPrice, dto.IsLongHaulDriver, (MealServiceType)dto.ServiceType, DailyMinimumWageGeneral);

            int totalCount = await _context.EmployeeMealVouchers.CountAsync(v => v.CompanyId == dto.CompanyId, ct);
            string folio = $"VAL-{DateTime.UtcNow:yyyyMM}-{totalCount + 1:D5}";
            string qrToken = $"QR-{dto.CompanyId}-{Guid.NewGuid():N}".ToUpperInvariant();

            var voucher = new EmployeeMealVoucher
            {
                CompanyId = dto.CompanyId,
                VoucherFolio = folio,
                EmployeeId = dto.EmployeeId,
                EmployeeNumber = dto.EmployeeNumber.Trim(),
                EmployeeFullName = dto.EmployeeFullName.Trim(),
                JobPosition = dto.JobPosition.Trim(),
                IsLongHaulDriver = dto.IsLongHaulDriver,
                DiningFacilityId = dto.DiningFacilityId,
                ServiceType = (MealServiceType)dto.ServiceType,
                ValidDateUtc = dto.ValidDateUtc.ToUniversalTime(),
                Status = VoucherStatus.Emitido,
                QrSecurityToken = qrToken,
                RfidBadgeTag = dto.RfidBadgeTag?.Trim(),
                AgreedMealPrice = dto.MealPrice,
                CompanySubsidyAmount = costSplit.CompanySubsidy,
                EmployeePayrollDeductionAmount = costSplit.EmployeeCostShare,
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.EmployeeMealVouchers.Add(voucher);
            await _context.SaveChangesAsync(ct);

            return Result<EmployeeMealVoucherResponseDto>.Success(MapVoucherToDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al emitir cupón de alimentos para empleado {Number}", dto.EmployeeNumber);
            return Result<EmployeeMealVoucherResponseDto>.Failure($"Error al emitir cupón: {ex.Message}");
        }
    }

    public async Task<Result<MealConsumptionRecordResponseDto>> RedeemVoucherAsync(RedeemMealVoucherDto dto, int? companyId, CancellationToken ct = default)
    {
        var validation = await _redeemValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<MealConsumptionRecordResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var voucher = await _context.EmployeeMealVouchers
                .FirstOrDefaultAsync(v => v.QrSecurityToken == dto.QrSecurityToken, ct);

            if (voucher == null)
                return Result<MealConsumptionRecordResponseDto>.Failure("Código QR de vale no reconocido o no encontrado en el sistema.");

            if (voucher.Status != VoucherStatus.Emitido)
                return Result<MealConsumptionRecordResponseDto>.Failure($"El vale '{voucher.VoucherFolio}' no puede ser canjeado porque su estado actual es {voucher.Status}.");

            var facility = await _context.IndustrialDiningFacilities.FindAsync(new object[] { dto.DiningFacilityId }, ct);
            if (facility == null)
                return Result<MealConsumptionRecordResponseDto>.Failure($"Comedor con Id {dto.DiningFacilityId} no existe.");

            var policy = _tenantPolicyProvider.GetPolicy<IDiningPolicy>(voucher.CompanyId);

            bool isFraud = false;
            string? fraudReason = null;
            var fourHoursAgo = DateTime.UtcNow.AddHours(-4);

            var recentConsumption = await _context.MealConsumptionRecords
                .Where(c => c.CompanyId == voucher.CompanyId && c.EmployeeId == voucher.EmployeeId && c.ConsumptionDateUtc >= fourHoursAgo)
                .OrderByDescending(c => c.ConsumptionDateUtc)
                .FirstOrDefaultAsync(ct);

            if (recentConsumption != null && !policy.CanRedeemMultipleMealsPerShift())
            {
                isFraud = true;
                fraudReason = $"Doble consumo detectado: Empleado ya registró consumo ({recentConsumption.ConsumptionFolio}) hace menos de 4 horas en turno {recentConsumption.ServiceType}.";
                _logger.LogWarning("ALERTA DE FRAUDE EN COMEDOR: Empleado {EmployeeId} ({Name}) - {Reason}", voucher.EmployeeId, voucher.EmployeeFullName, fraudReason);
            }

            voucher.Status = VoucherStatus.Canjeado;
            voucher.RedeemedAtUtc = DateTime.UtcNow;
            voucher.RedeemedAtFacilityName = facility.FacilityName;
            voucher.UpdatedAtUtc = DateTime.UtcNow;
            voucher.UpdatedBy = "SYSTEM";

            int consumptionsCount = await _context.MealConsumptionRecords.CountAsync(c => c.CompanyId == voucher.CompanyId, ct);
            string consumptionFolio = $"CON-{DateTime.UtcNow:yyyyMM}-{consumptionsCount + 1:D5}";

            bool isExemptSbc = policy.IsExemptFromSbcIntegration(voucher.EmployeePayrollDeductionAmount, DailyMinimumWageGeneral);

            var record = new MealConsumptionRecord
            {
                CompanyId = voucher.CompanyId,
                ConsumptionFolio = consumptionFolio,
                DiningFacilityId = facility.Id,
                DiningFacility = facility,
                MealVoucherId = voucher.Id,
                EmployeeId = voucher.EmployeeId,
                EmployeeNumber = voucher.EmployeeNumber,
                EmployeeFullName = voucher.EmployeeFullName,
                Department = voucher.JobPosition,
                ConsumptionDateUtc = DateTime.UtcNow,
                ServiceType = voucher.ServiceType,
                MenuDescription = $"Canje de Cupón Digital {voucher.VoucherFolio} - {voucher.ServiceType}",
                TotalMealCost = voucher.AgreedMealPrice,
                SubsidizedAmountByCompany = voucher.CompanySubsidyAmount,
                ChargedAmountToEmployee = voucher.EmployeePayrollDeductionAmount,
                IsExemptFromSbcIntegration = isExemptSbc,
                IsDeductedFromPayroll = voucher.EmployeePayrollDeductionAmount > 0,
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
            _logger.LogError(ex, "Error al canjear vale de comedor con token {Token}", dto.QrSecurityToken);
            return Result<MealConsumptionRecordResponseDto>.Failure($"Error al canjear vale: {ex.Message}");
        }
    }

    public async Task<Result<List<EmployeeMealVoucherResponseDto>>> GetVouchersByEmployeeAsync(int employeeId, int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.EmployeeMealVouchers
                .AsNoTracking()
                .Where(v => v.EmployeeId == employeeId);

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(v => v.CompanyId == companyId.Value);

            var list = await query
                .OrderByDescending(v => v.CreatedAtUtc)
                .Select(v => MapVoucherToDto(v))
                .ToListAsync(ct);

            return Result<List<EmployeeMealVoucherResponseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar vales de empleado {EmployeeId}", employeeId);
            return Result<List<EmployeeMealVoucherResponseDto>>.Failure($"Error al consultar vales: {ex.Message}");
        }
    }

    public async Task<Result<List<EmployeeMealVoucherResponseDto>>> GetActiveVouchersAsync(int? companyId, CancellationToken ct = default)
    {
        try
        {
            var query = _context.EmployeeMealVouchers
                .AsNoTracking()
                .Where(v => v.Status == VoucherStatus.Emitido);

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(v => v.CompanyId == companyId.Value);

            var list = await query
                .OrderByDescending(v => v.CreatedAtUtc)
                .Take(100)
                .Select(v => MapVoucherToDto(v))
                .ToListAsync(ct);

            return Result<List<EmployeeMealVoucherResponseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar vales activos");
            return Result<List<EmployeeMealVoucherResponseDto>>.Failure($"Error al listar vales: {ex.Message}");
        }
    }
}
