using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService : IFuelAndDieselService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<FuelAndDieselService> _logger;

    public FuelAndDieselService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<FuelAndDieselService> logger)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    public async Task<Result<FuelSummaryKpiDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var vouchers = await _dbContext.DieselFuelVouchers
                .Where(v => v.CompanyId == companyId && !v.IsDeleted)
                .ToListAsync(ct);

            var charges = await _dbContext.FuelCharges
                .Where(c => c.CompanyId == companyId && !c.IsDeleted)
                .ToListAsync(ct);

            var reconciliations = await _dbContext.FuelVoucherChargeReconciliations
                .Where(r => r.CompanyId == companyId && !r.IsDeleted)
                .ToListAsync(ct);

            var kpis = new FuelSummaryKpiDto(
                TotalVouchersIssued: vouchers.Count,
                TotalLitersAuthorized: vouchers.Sum(v => v.AuthorizedLiters),
                PendingApprovalCount: vouchers.Count(v => v.RequiresApproval && v.Status == FuelVoucherStatus.Emitido),
                TotalChargesRecorded: charges.Count,
                TotalLitersCharged: charges.Sum(c => c.LitersCharged),
                TotalAmountCharged: charges.Sum(c => c.TotalAmount),
                ReconciledChargesCount: charges.Count(c => c.Status == FuelChargeStatus.ConciliadoTotal),
                UnmatchedChargesCount: charges.Count(c => c.FuelVoucherId == null),
                DispersedChargesCount: charges.Count(c => c.Status == FuelChargeStatus.DispersadoLiquidacion),
                TotalLitersVariance: reconciliations.Sum(r => r.LiterVariance)
            );

            return Result<FuelSummaryKpiDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de combustible para empresa {CompanyId}", companyId);
            return Result<FuelSummaryKpiDto>.Failure("Error al consultar KPIs de combustible.");
        }
    }

    public async Task<Result<List<FuelVoucherDto>>> GetFuelVouchersAsync(int companyId, FuelVoucherFilterDto filter, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.DieselFuelVouchers
                .Include(v => v.Charges)
                .Where(v => v.CompanyId == companyId && !v.IsDeleted);

            if (!string.IsNullOrWhiteSpace(filter.Filtro))
            {
                var term = filter.Filtro.Trim().ToLower();
                query = query.Where(v => v.Folio.ToLower().Contains(term) ||
                                         v.UnitCode.ToLower().Contains(term) ||
                                         v.DriverFullName.ToLower().Contains(term) ||
                                         v.StationName.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(filter.UnitCode))
            {
                query = query.Where(v => v.UnitCode == filter.UnitCode);
            }

            if (filter.DriverId.HasValue && filter.DriverId > 0)
            {
                query = query.Where(v => v.DriverId == filter.DriverId.Value);
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(v => v.Status == filter.Status.Value);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(v => v.CreatedAtUtc >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(v => v.CreatedAtUtc <= filter.EndDate.Value);
            }

            var vouchers = await query.OrderByDescending(v => v.Id).ToListAsync(ct);

            var dtos = vouchers.Select(MapVoucherToDto).ToList();
            return Result<List<FuelVoucherDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar vales de combustible para empresa {CompanyId}", companyId);
            return Result<List<FuelVoucherDto>>.Failure("Error al consultar vales de combustible.");
        }
    }

    public async Task<Result<FuelVoucherDto>> GetFuelVoucherByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        try
        {
            var voucher = await _dbContext.DieselFuelVouchers
                .Include(v => v.Charges)
                .FirstOrDefaultAsync(v => v.Id == id && v.CompanyId == companyId && !v.IsDeleted, ct);

            if (voucher == null)
                return Result<FuelVoucherDto>.Failure("El vale de combustible solicitado no existe.");

            return Result<FuelVoucherDto>.Success(MapVoucherToDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar vale {Id}", id);
            return Result<FuelVoucherDto>.Failure("Error al consultar vale de combustible.");
        }
    }

    private static FuelVoucherDto MapVoucherToDto(DieselFuelVoucher v) =>
        new(
            v.Id,
            v.CompanyId,
            v.Folio,
            v.UnitId,
            v.UnitCode,
            v.DriverId,
            v.DriverFullName,
            v.TripId,
            v.TripFolio,
            v.StationId,
            v.StationName,
            v.FuelType,
            v.AuthorizedLiters,
            v.UnitPrice,
            v.SubtotalAmount,
            v.IepsAmount,
            v.IvaAmount,
            v.EstimatedTotalAmount,
            v.Odometer,
            v.IsFullTankAllowed,
            v.RequiresApproval,
            v.ApprovalReason,
            v.ApprovedBy,
            v.ApprovedAtUtc,
            v.Status,
            v.CancellationReason,
            v.Notes,
            v.DigitalSecurityHashSha256,
            v.CreatedAtUtc,
            v.Charges?.Select(MapChargeToDto).ToList()
        );

    private static FuelChargeDto MapChargeToDto(FuelCharge c) =>
        new(
            c.Id,
            c.CompanyId,
            c.Folio,
            c.FuelVoucherId,
            c.FuelVoucher?.Folio,
            c.UnitId,
            c.UnitCode,
            c.DriverId,
            c.DriverFullName,
            c.TripId,
            c.TripFolio,
            c.StationId,
            c.StationName,
            c.TicketNumber,
            c.CardNumber,
            c.FuelType,
            c.LitersCharged,
            c.UnitPrice,
            c.SubtotalAmount,
            c.IepsAmount,
            c.IvaAmount,
            c.TotalAmount,
            c.Odometer,
            c.SourceLayoutBatchFolio,
            c.Status,
            c.DispatchedAtUtc,
            c.SettlementFolio,
            c.DispersedAtUtc,
            c.Notes,
            c.CreatedAtUtc
        );
}
