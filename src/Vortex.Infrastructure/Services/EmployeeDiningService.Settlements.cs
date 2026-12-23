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
    public async Task<Result<CateringVendorSettlementResponseDto>> GenerateCateringSettlementAsync(GenerateCateringSettlementDto dto, CancellationToken ct = default)
    {
        var validation = await _settlementValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CateringVendorSettlementResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var facility = await _context.IndustrialDiningFacilities.FindAsync(new object[] { dto.DiningFacilityId }, ct);
            if (facility == null)
                return Result<CateringVendorSettlementResponseDto>.Failure($"Comedor con Id {dto.DiningFacilityId} no existe.");

            var startDate = new DateTime(dto.FiscalYear, dto.FiscalMonth, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = startDate.AddMonths(1).AddTicks(-1);

            var facilityConsumptions = await _context.MealConsumptionRecords
                .Where(c => c.CompanyId == dto.CompanyId && c.DiningFacilityId == dto.DiningFacilityId
                         && c.ConsumptionDateUtc >= startDate && c.ConsumptionDateUtc <= endDate)
                .ToListAsync(ct);

            int totalMealsRecorded = facilityConsumptions.Count;
            decimal facilityTotalAmount = facilityConsumptions.Sum(c => c.TotalMealCost);

            int discrepancyMeals = Math.Abs(totalMealsRecorded - dto.TotalMealsInvoicedByVendor);
            decimal discrepancyAmount = Math.Abs(facilityTotalAmount - dto.VendorInvoicedAmount);

            var policy = _tenantPolicyProvider.GetPolicy<IDiningPolicy>(dto.CompanyId);
            decimal allowedDiscrepancyPct = policy.MaximumAllowedDiscrepancyPercentage();

            decimal calculatedDiscrepancyPct = facilityTotalAmount > 0
                ? Math.Round((discrepancyAmount / facilityTotalAmount) * 100m, 2)
                : (dto.VendorInvoicedAmount > 0 ? 100m : 0m);

            CateringSettlementStatus status = calculatedDiscrepancyPct <= allowedDiscrepancyPct
                ? CateringSettlementStatus.Conciliado
                : CateringSettlementStatus.EnDisputa;

            decimal approvedPayment = facilityTotalAmount;

            int totalSettlements = await _context.CateringVendorSettlements.CountAsync(s => s.CompanyId == dto.CompanyId, ct);
            string folio = $"CONC-CAT-{dto.FiscalYear}{dto.FiscalMonth:D2}-{totalSettlements + 1:D4}";

            var settlement = new CateringVendorSettlement
            {
                CompanyId = dto.CompanyId,
                SettlementFolio = folio,
                DiningFacilityId = facility.Id,
                CateringVendorId = dto.CateringVendorId,
                CateringVendorName = dto.CateringVendorName.Trim(),
                FiscalYear = dto.FiscalYear,
                FiscalMonth = dto.FiscalMonth,
                TotalMealsRecordedByFacility = totalMealsRecorded,
                TotalMealsInvoicedByVendor = dto.TotalMealsInvoicedByVendor,
                DiscrepancyMealsCount = discrepancyMeals,
                FacilityTotalAmount = facilityTotalAmount,
                VendorInvoicedAmount = dto.VendorInvoicedAmount,
                DiscrepancyAmount = discrepancyAmount,
                FinalApprovedPaymentAmount = approvedPayment,
                Status = status,
                VendorInvoiceUuid = dto.VendorInvoiceUuid?.Trim(),
                Notes = dto.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            };

            _context.CateringVendorSettlements.Add(settlement);
            await _context.SaveChangesAsync(ct);

            return Result<CateringVendorSettlementResponseDto>.Success(MapSettlementToDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar expediente de conciliación de catering para {Year}/{Month}", dto.FiscalYear, dto.FiscalMonth);
            return Result<CateringVendorSettlementResponseDto>.Failure($"Error al generar conciliación: {ex.Message}");
        }
    }

    public async Task<Result<CateringVendorSettlementResponseDto>> ApproveCateringSettlementAsync(ApproveCateringSettlementDto dto, int? companyId, CancellationToken ct = default)
    {
        var validation = await _approveSettlementValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CateringVendorSettlementResponseDto>.Failure(string.Join(", ", validation.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var settlement = await _context.CateringVendorSettlements.FindAsync(new object[] { dto.SettlementId }, ct);
            if (settlement == null)
                return Result<CateringVendorSettlementResponseDto>.Failure($"Expediente de conciliación con Id {dto.SettlementId} no encontrado.");

            if (companyId.HasValue && companyId.Value > 0 && settlement.CompanyId != companyId.Value)
                return Result<CateringVendorSettlementResponseDto>.Failure("Acceso denegado: El expediente pertenece a otra empresa.");

            settlement.Status = CateringSettlementStatus.Aprobado;
            settlement.BankDisbursementReference = dto.BankDisbursementReference?.Trim();
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = dto.ApproverUser.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                settlement.Notes = $"{settlement.Notes} | Aprobado por {dto.ApproverUser.Trim()}: {dto.Notes.Trim()}".Trim(' ', '|');

            await _context.SaveChangesAsync(ct);

            return Result<CateringVendorSettlementResponseDto>.Success(MapSettlementToDto(settlement));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al aprobar conciliación con proveedor de catering Id {Id}", dto.SettlementId);
            return Result<CateringVendorSettlementResponseDto>.Failure($"Error al aprobar conciliación: {ex.Message}");
        }
    }

    public async Task<Result<List<CateringVendorSettlementResponseDto>>> GetSettlementsAsync(int? companyId, int? year, CancellationToken ct = default)
    {
        try
        {
            var query = _context.CateringVendorSettlements.AsNoTracking().AsQueryable();

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(s => s.CompanyId == companyId.Value);

            if (year.HasValue && year.Value > 0)
                query = query.Where(s => s.FiscalYear == year.Value);

            var list = await query
                .OrderByDescending(s => s.FiscalYear)
                .ThenByDescending(s => s.FiscalMonth)
                .Select(s => MapSettlementToDto(s))
                .ToListAsync(ct);

            return Result<List<CateringVendorSettlementResponseDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar conciliaciones con concesionarios de catering");
            return Result<List<CateringVendorSettlementResponseDto>>.Failure($"Error al listar conciliaciones: {ex.Message}");
        }
    }
}
