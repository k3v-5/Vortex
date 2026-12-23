using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class SettlementService
{
    public async Task<Result<FuelAuditDto>> AuditSettlementFuelAsync(
        int settlementId,
        decimal fuelPricePerLiter = 24.50m,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var settlement = await _context.TripSettlements
                .Include(s => s.FuelSummary)
                .Include(s => s.Expenses)
                .Include(s => s.Advances)
                .FirstOrDefaultAsync(s => s.Id == settlementId, cancellationToken);

            if (settlement == null)
            {
                return Result<FuelAuditDto>.Failure($"Liquidación con ID {settlementId} no encontrada.");
            }

            var fuelLoads = await _context.FuelLoads
                .Where(f => f.AssignmentOrderId == settlement.AssignmentOrderId ||
                           (f.UnitId == settlement.UnitId && f.OperatorId == settlement.OperatorId && f.LoadDateUtc >= settlement.CreatedAtUtc.AddDays(-3)))
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var totalLiters = fuelLoads.Sum(f => f.Liters);
            if (totalLiters == 0m && settlement.FuelSummary != null && settlement.FuelSummary.TotalLitersLoaded > 0m)
            {
                totalLiters = settlement.FuelSummary.TotalLitersLoaded;
            }

            var policy = _policyProvider.GetPolicy<ITripSettlementPolicy>(settlement.CompanyId);
            var audit = policy.AuditFuelEfficiency(settlement.TotalKmTraveled, totalLiters, fuelPricePerLiter);

            settlement.FuelSummary ??= new TripSettlementFuelSummary
            {
                TripSettlementId = settlementId
            };

            settlement.FuelSummary.TotalLitersLoaded = totalLiters;
            settlement.FuelSummary.TotalFuelCost = totalLiters * fuelPricePerLiter;
            settlement.FuelSummary.ExpectedLiters = audit.ExpectedLiters;
            settlement.FuelSummary.ActualEfficiencyKmPerLiter = audit.ActualEfficiencyKmPerLiter;
            settlement.FuelSummary.TargetEfficiencyKmPerLiter = audit.TargetEfficiencyKmPerLiter;
            settlement.FuelSummary.FuelDeductionAmount = audit.FuelDeductionAmount;
            settlement.FuelSummary.FuelBonusAmount = audit.FuelBonusAmount;
            settlement.FuelSummary.AuditStatus = audit.Status;

            if (audit.FuelBonusAmount > 0m)
            {
                settlement.TotalBonusesAmount += audit.FuelBonusAmount;
            }

            settlement.RecalculateTotals();
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = _tenantContext.CurrentUser ?? "AUDITORIA";

            await _context.SaveChangesAsync(cancellationToken);

            var result = new FuelAuditDto(
                IsConforming: audit.IsConforming,
                ExpectedLiters: audit.ExpectedLiters,
                ActualLiters: audit.ActualLiters > 0m ? audit.ActualLiters : totalLiters,
                LitersVariance: audit.LitersVariance,
                ActualEfficiencyKmPerLiter: audit.ActualEfficiencyKmPerLiter,
                TargetEfficiencyKmPerLiter: audit.TargetEfficiencyKmPerLiter,
                EfficiencyVariancePercent: audit.EfficiencyVariancePercent,
                FuelDeductionAmount: audit.FuelDeductionAmount,
                FuelBonusAmount: audit.FuelBonusAmount,
                Status: audit.Status,
                Message: string.IsNullOrWhiteSpace(audit.Message) ? audit.Status : audit.Message);

            return Result<FuelAuditDto>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al auditar combustible para liquidación {Id}.", settlementId);
            return Result<FuelAuditDto>.Failure("No fue posible auditar el rendimiento de combustible.");
        }
    }

    public async Task<Result<IReadOnlyList<FuelLoadSummaryDto>>> GetFuelLoadsAsync(
        int? companyId = null,
        int? unitId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.FuelLoads
                .Include(f => f.Voucher)
                .AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                query = query.Where(f => f.CompanyId == companyId.Value);
            }

            if (unitId.HasValue && unitId.Value > 0)
            {
                query = query.Where(f => f.UnitId == unitId.Value);
            }

            var loads = await query
                .OrderByDescending(f => f.LoadDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = loads.Select(MapToFuelLoadSummaryDto).ToList();
            return Result<IReadOnlyList<FuelLoadSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar cargas de diésel.");
            return Result<IReadOnlyList<FuelLoadSummaryDto>>.Failure("No fue posible consultar las cargas de diésel.");
        }
    }

    public async Task<Result<FuelLoadDetailDto>> GetFuelLoadByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var load = await _context.FuelLoads
                .Include(f => f.Voucher)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

            if (load == null)
            {
                return Result<FuelLoadDetailDto>.Failure($"Carga de combustible con ID {id} no encontrada.");
            }

            return Result<FuelLoadDetailDto>.Success(MapToFuelLoadDetailDto(load));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar carga de diésel {Id}.", id);
            return Result<FuelLoadDetailDto>.Failure("Error al consultar la carga de combustible.");
        }
    }

    public async Task<Result<FuelLoadDetailDto>> CreateFuelLoadAsync(
        CreateFuelLoadRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createFuelLoadValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<FuelLoadDetailDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var unit = await _context.Units.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.UnitId, cancellationToken);
            var unitEconomic = unit?.EconomicNumber ?? $"ECO-{request.UnitId:D3}";

            var operatorName = $"Operador #{request.OperatorId}";
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == request.OperatorId, cancellationToken);
            if (employee != null)
            {
                operatorName = $"{employee.FirstName} {employee.LastName}".Trim();
            }

            var count = await _context.FuelLoads.CountAsync(cancellationToken);
            var folio = $"CD-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

            var load = new FuelLoad(
                id: 0,
                companyId: request.CompanyId,
                folio: folio,
                unitId: request.UnitId,
                unitEconomicNumber: unitEconomic,
                operatorId: request.OperatorId,
                operatorName: operatorName,
                odometerKm: request.OdometerKm,
                liters: request.Liters,
                pricePerLiter: request.PricePerLiter,
                sourceType: request.SourceType,
                stationName: request.StationName)
            {
                AssignmentOrderId = request.AssignmentOrderId,
                StationCity = request.StationCity,
                FuelType = request.FuelType,
                TicketOrInvoiceUuid = request.TicketOrInvoiceUuid,
                CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM",
                CreatedAtUtc = DateTime.UtcNow
            };

            if (!string.IsNullOrWhiteSpace(request.VoucherNumber))
            {
                load.Voucher = new SettlementFuelVoucher
                {
                    VoucherNumber = request.VoucherNumber,
                    AuthorizedLiters = request.Liters,
                    MaxAmountAuthorized = load.TotalAmount,
                    ExpirationDateUtc = DateTime.UtcNow.AddDays(7),
                    IsRedeemed = true,
                    RedeemedAtUtc = DateTime.UtcNow,
                    AuthorizedBy = _tenantContext.CurrentUser ?? "SISTEMA"
                };
            }

            _context.FuelLoads.Add(load);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Carga de diésel {Folio} registrada con éxito para unidad {Unit}.", load.Folio, load.UnitEconomicNumber);
            return Result<FuelLoadDetailDto>.Success(MapToFuelLoadDetailDto(load));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar carga de diésel para unidad {UnitId}.", request.UnitId);
            return Result<FuelLoadDetailDto>.Failure("No fue posible registrar la carga de combustible.");
        }
    }
}
