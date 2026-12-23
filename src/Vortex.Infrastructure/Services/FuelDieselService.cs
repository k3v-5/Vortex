using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Application.Features.FuelDiesel.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselService : IFuelDieselService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public FuelDieselService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider)
    {
        _context = context;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId == 0 ? 1 : _tenantContext.CurrentCompanyId;

    public async Task<FuelDieselSummaryKpisDto> GetSummaryKpisAsync(CancellationToken cancellationToken = default)
    {
        var activeVouchers = await _context.FuelDispatchVouchers
            .CountAsync(v => v.Status == "EMITIDO" || v.Status == "AUTORIZADO", cancellationToken);

        var pendingConciliation = await _context.FuelLoadingEvents
            .CountAsync(e => e.Status == "PENDIENTE_CONCILIAR", cancellationToken);

        var loadingsMonth = await _context.FuelLoadingEvents
            .Where(e => e.FuelDateUtc.Month == DateTime.UtcNow.Month && e.FuelDateUtc.Year == DateTime.UtcNow.Year)
            .ToListAsync(cancellationToken);

        var totalLiters = loadingsMonth.Sum(e => e.LitersLoaded);
        var totalAmount = loadingsMonth.Sum(e => e.TotalCost);

        var efficiencies = loadingsMonth
            .Where(e => e.EfficiencyKmL.HasValue && e.EfficiencyKmL.Value > 0)
            .Select(e => e.EfficiencyKmL!.Value)
            .ToList();

        var avgEff = efficiencies.Count > 0 ? Math.Round(efficiencies.Average(), 2) : 2.85m;

        var ecmAnomalies = await _context.FuelTelemetryEcmComparisons
            .CountAsync(c => c.DeviationSeverity != "NORMAL", cancellationToken);

        var approvedStations = await _context.FuelGasStationDispensaries
            .CountAsync(s => s.IsActive, cancellationToken);

        return new FuelDieselSummaryKpisDto(
            ActiveVouchersCount: activeVouchers,
            PendingConciliationLoadingsCount: pendingConciliation,
            TotalLitersLoadedMonth: Math.Round(totalLiters, 2),
            TotalFuelExpenditureMonth: Math.Round(totalAmount, 2),
            AverageFleetEfficiencyKmL: avgEff,
            EcmAnomaliesCount: ecmAnomalies,
            ApprovedStationsCount: approvedStations
        );
    }

    public async Task<List<FuelDispatchVoucherDto>> GetVouchersAsync(
        string? status = null,
        string? vehicleCode = null,
        int? driverId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.FuelDispatchVouchers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(v => v.Status == status);

        if (!string.IsNullOrWhiteSpace(vehicleCode))
            query = query.Where(v => v.VehicleCode == vehicleCode);

        if (driverId.HasValue && driverId.Value > 0)
            query = query.Where(v => v.DriverId == driverId.Value);

        var list = await query
            .OrderByDescending(v => v.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToVoucherDto).ToList();
    }

    public async Task<FuelDispatchVoucherDto?> GetVoucherByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _context.FuelDispatchVouchers.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        return item == null ? null : MapToVoucherDto(item);
    }

    public async Task<Result<FuelDispatchVoucherDto>> CreateVoucherAsync(
        CreateFuelDispatchVoucherRequest request,
        CancellationToken cancellationToken = default)
    {
        var policy = _policyProvider.GetPolicy<IFuelDieselPolicy>(CurrentCompanyId);

        var tankValidation = policy.ValidateMaxTankCapacity(request.VehicleCode, request.RequestedLiters);
        if (!tankValidation.IsValid)
        {
            return Result<FuelDispatchVoucherDto>.Failure(tankValidation.Reason);
        }

        var count = await _context.FuelDispatchVouchers.CountAsync(cancellationToken);
        var folio = $"VALE-DIESEL-{DateTime.UtcNow:yyyyMM}-{count + 1:D5}";

        var subtotal = Math.Round(request.RequestedLiters * request.UnitPrice, 2);
        var vat = Math.Round(subtotal * 0.16m, 2);
        var ieps = Math.Round(request.RequestedLiters * 0.65m, 2);
        var total = subtotal + vat;

        var voucher = new FuelDispatchVoucher
        {
            CompanyId = CurrentCompanyId,
            Folio = folio,
            VehicleCode = request.VehicleCode,
            DriverId = request.DriverId,
            DriverFullName = request.DriverFullName,
            TripFolio = request.TripFolio,
            GasStationId = request.GasStationId,
            GasStationName = request.GasStationName,
            FuelType = request.FuelType,
            RequestedLiters = request.RequestedLiters,
            ConfirmedLiters = 0m,
            UnitPrice = request.UnitPrice,
            SubtotalAmount = subtotal,
            VatPercentage = 16.0m,
            VatAmount = vat,
            IepsAmount = ieps,
            TotalAmount = total,
            OdometerReading = request.OdometerReading,
            OdometerEcm = request.OdometerEcm,
            Status = "EMITIDO",
            IsExternalPermit = request.IsExternalPermit,
            ExternalCarrierName = request.ExternalCarrierName,
            Notes = request.Notes,
            ValidityStartDateUtc = DateTime.UtcNow,
            ValidityEndDateUtc = DateTime.UtcNow.AddDays(5),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DISPATCHER"
        };

        _context.FuelDispatchVouchers.Add(voucher);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<FuelDispatchVoucherDto>.Success(MapToVoucherDto(voucher));
    }

    public async Task<Result<FuelDispatchVoucherDto>> AuthorizeVoucherAsync(
        AuthorizeFuelVoucherRequest request,
        CancellationToken cancellationToken = default)
    {
        var voucher = await _context.FuelDispatchVouchers
            .FirstOrDefaultAsync(v => v.Id == request.VoucherId, cancellationToken);

        if (voucher == null)
            return Result<FuelDispatchVoucherDto>.Failure("Vale de combustible no encontrado.");

        if (voucher.Status != "EMITIDO")
            return Result<FuelDispatchVoucherDto>.Failure($"No se puede autorizar un vale en estado {voucher.Status}.");

        voucher.ConfirmedLiters = request.ApprovedLiters;
        voucher.AuthorizedBy = request.AuthorizedBy;
        voucher.AuthorizedAtUtc = DateTime.UtcNow;
        voucher.Status = "AUTORIZADO";
        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = request.AuthorizedBy;
        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            voucher.Notes = $"{voucher.Notes} | Aut: {request.Notes}".Trim();
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FuelDispatchVoucherDto>.Success(MapToVoucherDto(voucher));
    }

    public async Task<Result<FuelDispatchVoucherDto>> CancelVoucherAsync(
        int voucherId,
        string cancelledBy,
        string cancellationReason,
        CancellationToken cancellationToken = default)
    {
        var voucher = await _context.FuelDispatchVouchers
            .FirstOrDefaultAsync(v => v.Id == voucherId, cancellationToken);

        if (voucher == null)
            return Result<FuelDispatchVoucherDto>.Failure("Vale no encontrado.");

        if (voucher.Status == "CARGADO" || voucher.Status == "CONCILIADO")
            return Result<FuelDispatchVoucherDto>.Failure("No se puede cancelar un vale que ya ha sido despachado o conciliado.");

        voucher.Status = "CANCELADO";
        voucher.CancelledBy = cancelledBy;
        voucher.CancelledAtUtc = DateTime.UtcNow;
        voucher.CancellationReason = cancellationReason;
        voucher.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<FuelDispatchVoucherDto>.Success(MapToVoucherDto(voucher));
    }
}
