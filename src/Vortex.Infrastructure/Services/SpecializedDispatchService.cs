using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SpecializedDispatch.Dtos;
using Vortex.Application.Features.SpecializedDispatch.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedDispatchService : ISpecializedDispatchService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<SpecializedDispatchService> _logger;

    public SpecializedDispatchService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<SpecializedDispatchService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<SpecializedDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var activeDispatches = await _dbContext.SpecializedDispatchOrders
                .CountAsync(d => d.CompanyId == companyId && !d.IsDeleted && d.Status != "COMPLETADO" && d.Status != "CANCELADO", ct);

            var pendingReturns = await _dbContext.ReturnTripOrders
                .CountAsync(r => r.CompanyId == companyId && !r.IsDeleted && (r.ReturnStatus == "BORRADOR" || r.ReturnStatus == "AUTORIZADO" || r.ReturnStatus == "ASIGNADO"), ct);

            var unitsHeld = await _dbContext.UnitClientRetentionHolds
                .Where(h => h.CompanyId == companyId && !h.IsDeleted && h.ReleaseStatus == "RETENIDA")
                .ToListAsync(ct);

            var policy = _policyProvider.GetPolicy<ISpecializedDispatchPolicy>(companyId);
            var maxFreeHours = policy.GetMaxAllowedFreeHoursAtClient(companyId);
            var hourlyRate = policy.GetHourlyDemurrageCharge(companyId);

            decimal totalDemurrage = unitsHeld.Sum(h =>
            {
                var excessHours = Math.Max(0m, h.HoursOnSite - maxFreeHours);
                return excessHours * hourlyRate;
            });

            var myScaniaSynced = await _dbContext.MyScaniaTelemetrySnapshots
                .CountAsync(s => s.CompanyId == companyId && !s.IsDeleted && s.SyncStatus == "SINCRONIZADO", ct);

            var routesCount = await _dbContext.SpecialRoutes
                .CountAsync(r => r.CompanyId == companyId && !r.IsDeleted && r.IsActive, ct);

            return Result<SpecializedDispatchSummaryDto>.Success(new SpecializedDispatchSummaryDto(
                TotalActiveDispatches: activeDispatches,
                PendingReverseLogistics: pendingReturns,
                UnitsHeldAtClients: unitsHeld.Count,
                MyScaniaSyncedUnits: myScaniaSynced,
                SpecialRoutesCount: routesCount,
                TotalDemurrageEstimated: totalDemurrage
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular el resumen de despacho especializado para empresa {CompanyId}", companyId);
            return Result<SpecializedDispatchSummaryDto>.Failure($"Error al obtener el resumen: {ex.Message}");
        }
    }

    public async Task<Result<List<SpecializedDispatchOrderDto>>> GetDispatchesAsync(int companyId, string? dispatchType = null, string? status = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SpecializedDispatchOrders
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(dispatchType))
            {
                var normType = dispatchType.Trim().ToUpperInvariant();
                query = query.Where(d => d.DispatchType.ToUpper() == normType);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var normStatus = status.Trim().ToUpperInvariant();
                query = query.Where(d => d.Status.ToUpper() == normStatus);
            }

            var list = await query
                .OrderByDescending(d => d.CreatedAtUtc)
                .Select(d => new SpecializedDispatchOrderDto(
                    d.Id,
                    d.Folio,
                    d.ServiceOrderId,
                    d.TripReference,
                    d.CustomerId,
                    d.CustomerName,
                    d.OriginLocation,
                    d.DestinationLocation,
                    d.DispatchType,
                    d.Status,
                    d.VehicleCount,
                    d.CotizacionId,
                    d.UnitId,
                    d.UnitEconomicNumber,
                    d.OperatorId,
                    d.OperatorName,
                    d.DepartureDateUtc,
                    d.ArrivalDateUtc,
                    d.IsReverseLogistics,
                    d.AgreementCode,
                    d.Notes,
                    d.CompanyId,
                    d.CreatedAtUtc
                ))
                .ToListAsync(ct);

            return Result<List<SpecializedDispatchOrderDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar despachos especializados para empresa {CompanyId}", companyId);
            return Result<List<SpecializedDispatchOrderDto>>.Failure($"Error al consultar despachos: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedDispatchOrderDto>> GetDispatchByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var d = await _dbContext.SpecializedDispatchOrders
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (d == null)
            {
                return Result<SpecializedDispatchOrderDto>.Failure("La orden de despacho especializada no existe.");
            }

            return Result<SpecializedDispatchOrderDto>.Success(new SpecializedDispatchOrderDto(
                d.Id,
                d.Folio,
                d.ServiceOrderId,
                d.TripReference,
                d.CustomerId,
                d.CustomerName,
                d.OriginLocation,
                d.DestinationLocation,
                d.DispatchType,
                d.Status,
                d.VehicleCount,
                d.CotizacionId,
                d.UnitId,
                d.UnitEconomicNumber,
                d.OperatorId,
                d.OperatorName,
                d.DepartureDateUtc,
                d.ArrivalDateUtc,
                d.IsReverseLogistics,
                d.AgreementCode,
                d.Notes,
                d.CompanyId,
                d.CreatedAtUtc
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener despacho {Id} para empresa {CompanyId}", id, companyId);
            return Result<SpecializedDispatchOrderDto>.Failure($"Error al obtener despacho: {ex.Message}");
        }
    }

    public async Task<Result<SpecializedDispatchOrderDto>> CreateDispatchAsync(int companyId, string user, CreateSpecializedDispatchRequest req, CancellationToken ct = default)
    {
        try
        {
            var count = await _dbContext.SpecializedDispatchOrders
                .CountAsync(d => d.CompanyId == companyId, ct);
            var folio = $"DISP-{DateTime.UtcNow:yyyyMM}-{(count + 1):D4}";

            var entity = new SpecializedDispatchOrder
            {
                Folio = folio,
                ServiceOrderId = req.ServiceOrderId,
                TripReference = req.TripReference.Trim(),
                CustomerId = req.CustomerId,
                CustomerName = req.CustomerName.Trim(),
                OriginLocation = req.OriginLocation.Trim(),
                DestinationLocation = req.DestinationLocation.Trim(),
                DispatchType = string.IsNullOrWhiteSpace(req.DispatchType) ? "ESTANDAR" : req.DispatchType.Trim().ToUpperInvariant(),
                Status = "PROGRAMADO",
                VehicleCount = Math.Max(1, req.VehicleCount),
                CotizacionId = req.CotizacionId,
                UnitId = req.UnitId,
                UnitEconomicNumber = req.UnitEconomicNumber?.Trim() ?? string.Empty,
                OperatorId = req.OperatorId,
                OperatorName = req.OperatorName?.Trim() ?? string.Empty,
                DepartureDateUtc = req.DepartureDateUtc,
                IsReverseLogistics = req.DispatchType?.Equals("RETORNO", StringComparison.OrdinalIgnoreCase) ?? false,
                AgreementCode = req.AgreementCode?.Trim() ?? string.Empty,
                Notes = req.Notes?.Trim() ?? string.Empty,
                CompanyId = companyId,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.SpecializedDispatchOrders.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            return await GetDispatchByIdAsync(entity.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear despacho especializado en empresa {CompanyId}", companyId);
            return Result<SpecializedDispatchOrderDto>.Failure($"Error al crear despacho: {ex.Message}");
        }
    }
}

