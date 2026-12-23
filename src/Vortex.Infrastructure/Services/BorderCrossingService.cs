using Vortex.Common.Results;
using Vortex.Application.Features.BorderCrossing.DTOs;
using Vortex.Application.Features.BorderCrossing.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class BorderCrossingService : IBorderCrossingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public BorderCrossingService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
    }

    public async Task<Result<IReadOnlyList<BorderCrossingTransferDto>>> GetTransfersAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.BorderCrossingTransfers
                .AsNoTracking()
                .Include(t => t.Segments)
                .Where(t => t.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status) && status != "TODOS")
            {
                query = query.Where(t => t.Status == status);
            }

            var transfers = await query
                .OrderByDescending(t => t.MovementDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = transfers.Select(MapTransferToDto).ToList();
            return Result<IReadOnlyList<BorderCrossingTransferDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<BorderCrossingTransferDto>>.Failure($"Error al consultar cruces transfer: {ex.Message}");
        }
    }

    public async Task<Result<BorderCrossingTransferDto>> GetTransferByIdAsync(int companyId, int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var transfer = await _dbContext.BorderCrossingTransfers
                .AsNoTracking()
                .Include(t => t.Segments)
                .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId, cancellationToken);

            if (transfer == null)
            {
                return Result<BorderCrossingTransferDto>.Failure($"Cruce transfer con ID {id} no encontrado.", "NOT_FOUND");
            }

            return Result<BorderCrossingTransferDto>.Success(MapTransferToDto(transfer));
        }
        catch (Exception ex)
        {
            return Result<BorderCrossingTransferDto>.Failure($"Error al consultar detalle de cruce transfer: {ex.Message}");
        }
    }

    public async Task<Result<BorderCrossingTransferDto>> CreateTransferAsync(int companyId, CreateBorderCrossingRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var countToday = await _dbContext.BorderCrossingTransfers
                .CountAsync(t => t.CompanyId == companyId, cancellationToken);

            string folio = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{(countToday + 1):D3}";

            var transfer = new BorderCrossingTransfer(
                id: 0,
                companyId: companyId,
                folio: folio,
                movementType: request.MovementType,
                originLocation: request.OriginLocation,
                destinationLocation: request.DestinationLocation,
                borderPortName: request.BorderPortName,
                crossingCost: request.CrossingCost,
                currency: request.Currency,
                exchangeRate: request.ExchangeRate ?? 18.50m,
                tractorEconomicNumber: request.TractorEconomicNumber,
                trailerEconomicNumber: request.TrailerEconomicNumber,
                operatorName: request.OperatorName,
                isInHouseTractor: request.IsInHouseTractor)
            {
                AssignmentOrderId = request.AssignmentOrderId,
                OrderFolio = request.OrderFolio,
                CustomsBrokerName = request.CustomsBrokerName,
                EntryNumberOrPedimento = request.EntryNumberOrPedimento,
                TransferVendorName = request.TransferVendorName ?? string.Empty,
                ConfirmedAtUtc = DateTime.UtcNow
            };

            transfer.Segments.Add(new BorderCrossingSegment(0, 0, 1, "Salida de Patio a Caseta de Puente", 12.0) { Status = "COMPLETADO", StartedAtUtc = DateTime.UtcNow, CompletedAtUtc = DateTime.UtcNow.AddMinutes(20) });
            transfer.Segments.Add(new BorderCrossingSegment(0, 0, 2, "Cruce de Puente Internacional e Inspección Fiscal", 8.0) { Status = "EN_CURSO", StartedAtUtc = DateTime.UtcNow.AddMinutes(20) });
            transfer.Segments.Add(new BorderCrossingSegment(0, 0, 3, "Tránsito y Arribo a Bodega Destino", 15.0) { Status = "PENDIENTE" });

            _dbContext.BorderCrossingTransfers.Add(transfer);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<BorderCrossingTransferDto>.Success(MapTransferToDto(transfer));
        }
        catch (Exception ex)
        {
            return Result<BorderCrossingTransferDto>.Failure($"Error al programar cruce transfer: {ex.Message}");
        }
    }

    public async Task<Result<BorderCrossingTransferDto>> UpdateTransferStatusAsync(int companyId, int id, string status, CancellationToken cancellationToken = default)
    {
        try
        {
            var transfer = await _dbContext.BorderCrossingTransfers
                .Include(t => t.Segments)
                .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId, cancellationToken);

            if (transfer == null)
            {
                return Result<BorderCrossingTransferDto>.Failure($"Cruce transfer con ID {id} no encontrado.", "NOT_FOUND");
            }

            transfer.Status = status;
            if (status == "COMPLETADO")
            {
                transfer.CompletedAtUtc = DateTime.UtcNow;
                foreach (var seg in transfer.Segments)
                {
                    seg.Status = "COMPLETADO";
                    seg.CompletedAtUtc = DateTime.UtcNow;
                }
            }
            else if (status == "EN_TRANSITO" && transfer.DepartureFromYardAtUtc == null)
            {
                transfer.DepartureFromYardAtUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<BorderCrossingTransferDto>.Success(MapTransferToDto(transfer));
        }
        catch (Exception ex)
        {
            return Result<BorderCrossingTransferDto>.Failure($"Error al actualizar estatus de cruce transfer: {ex.Message}");
        }
    }

    public async Task<Result<BorderCrossingTransferDto>> MarkDryRunAsync(int companyId, MarkDryRunRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var transfer = await _dbContext.BorderCrossingTransfers
                .Include(t => t.Segments)
                .FirstOrDefaultAsync(t => t.Id == request.TransferId && t.CompanyId == companyId, cancellationToken);

            if (transfer == null)
            {
                return Result<BorderCrossingTransferDto>.Failure($"Cruce transfer con ID {request.TransferId} no encontrado.", "NOT_FOUND");
            }

            var policy = _policyProvider.GetPolicy<IBorderCrossingPolicy>(companyId);
            var chargeResult = policy.CalculateDryRunCharge(transfer, request.Reason);

            transfer.IsDryRun = true;
            transfer.DryRunReason = request.Reason;
            transfer.DryRunChargeAmount = chargeResult.ChargeAmountMxn;
            transfer.Status = "MOVIMIENTO_EN_FALSO";
            transfer.Notes = $"{transfer.Notes} [MOVIMIENTO EN FALSO: {chargeResult.Message}]".Trim();

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<BorderCrossingTransferDto>.Success(MapTransferToDto(transfer));
        }
        catch (Exception ex)
        {
            return Result<BorderCrossingTransferDto>.Failure($"Error al registrar movimiento en falso: {ex.Message}");
        }
    }

    public async Task<Result<ProfitabilityExecutiveSummaryDto>> GetProfitabilitySummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await _dbContext.TripProfitabilityRecords
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId)
                .OrderByDescending(r => r.CompletionDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = records.Select(MapProfitabilityToDto).ToList();

            decimal totalRev = records.Sum(r => r.TotalRevenueMxn);
            decimal totalCosts = records.Sum(r => r.TotalDirectCostsMxn);
            decimal totalProfit = totalRev - totalCosts;
            double avgMargin = totalRev > 0 ? (double)(totalProfit / totalRev) * 100.0 : 0.0;
            double totalKm = records.Sum(r => r.TotalDistanceKm);

            decimal avgRevPerKm = totalKm > 0 ? totalRev / (decimal)totalKm : 0.0m;
            decimal avgCostPerKm = totalKm > 0 ? totalCosts / (decimal)totalKm : 0.0m;

            var summary = new ProfitabilityExecutiveSummaryDto(
                TotalTripsAnalyzed: records.Count,
                TotalRevenueMxn: totalRev,
                TotalDirectCostsMxn: totalCosts,
                TotalGrossProfitMxn: totalProfit,
                AverageMarginPercent: avgMargin,
                AverageRevenuePerKm: avgRevPerKm,
                AverageCostPerKm: avgCostPerKm,
                HighlyProfitableTripsCount: records.Count(r => r.ProfitabilityEvaluation == "ALTAMENTE_RENTABLE"),
                LowMarginTripsCount: records.Count(r => r.ProfitabilityEvaluation == "MARGEN_BAJO"),
                DeficitTripsCount: records.Count(r => r.ProfitabilityEvaluation == "DEFICITARIO"),
                RecentTrips: dtos);

            return Result<ProfitabilityExecutiveSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<ProfitabilityExecutiveSummaryDto>.Failure($"Error al consultar resumen de rentabilidad ejecutiva: {ex.Message}");
        }
    }

    public async Task<Result<TripProfitabilityRecordDto>> CreateTripProfitabilityAsync(int companyId, CalculateTripProfitabilityRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IBorderCrossingPolicy>(companyId);

            decimal totalCosts = request.FuelCostMxn + request.TollsCostMxn + request.OperatorWagesMxn + request.BorderTransferCostMxn + request.OtherDirectCostsMxn;
            decimal totalRev = request.FreightRevenueMxn + request.AccessorialRevenueMxn;

            var eval = policy.EvaluateTripProfitability(totalRev, totalCosts, request.TotalDistanceKm);

            var record = new TripProfitabilityRecord(
                id: 0,
                companyId: companyId,
                assignmentOrderId: request.AssignmentOrderId,
                orderFolio: request.OrderFolio,
                customerName: request.CustomerName,
                routeName: request.RouteName,
                totalDistanceKm: request.TotalDistanceKm,
                freightRevenueMxn: request.FreightRevenueMxn,
                fuelCostMxn: request.FuelCostMxn,
                tollsCostMxn: request.TollsCostMxn,
                operatorWagesMxn: request.OperatorWagesMxn,
                borderTransferCostMxn: request.BorderTransferCostMxn)
            {
                AccessorialRevenueMxn = request.AccessorialRevenueMxn,
                OtherDirectCostsMxn = request.OtherDirectCostsMxn,
                ProfitabilityEvaluation = eval.EvaluationCategory
            };

            _dbContext.TripProfitabilityRecords.Add(record);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<TripProfitabilityRecordDto>.Success(MapProfitabilityToDto(record));
        }
        catch (Exception ex)
        {
            return Result<TripProfitabilityRecordDto>.Failure($"Error al registrar análisis de rentabilidad: {ex.Message}");
        }
    }

    private static BorderCrossingTransferDto MapTransferToDto(BorderCrossingTransfer entity)
    {
        return new BorderCrossingTransferDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            Folio: entity.Folio,
            AssignmentOrderId: entity.AssignmentOrderId,
            OrderFolio: entity.OrderFolio,
            MovementType: entity.MovementType,
            Status: entity.Status,
            MovementDateUtc: entity.MovementDateUtc,
            TractorEconomicNumber: entity.TractorEconomicNumber,
            TrailerEconomicNumber: entity.TrailerEconomicNumber,
            OperatorName: entity.OperatorName,
            IsInHouseTractor: entity.IsInHouseTractor,
            TransferVendorName: entity.TransferVendorName,
            OriginLocation: entity.OriginLocation,
            DestinationLocation: entity.DestinationLocation,
            BorderPortName: entity.BorderPortName,
            CustomsBrokerName: entity.CustomsBrokerName,
            EntryNumberOrPedimento: entity.EntryNumberOrPedimento,
            DistanceKm: entity.DistanceKm,
            CrossingCost: entity.CrossingCost,
            Currency: entity.Currency,
            ExchangeRate: entity.ExchangeRate,
            CrossingCostMxn: entity.CrossingCostMxn,
            IsDryRun: entity.IsDryRun,
            DryRunReason: entity.DryRunReason,
            DryRunChargeAmount: entity.DryRunChargeAmount,
            ConfirmedAtUtc: entity.ConfirmedAtUtc,
            CompletedAtUtc: entity.CompletedAtUtc,
            Notes: entity.Notes,
            Segments: entity.Segments.Select(s => new BorderCrossingSegmentDto(
                Id: s.Id,
                SequenceNumber: s.SequenceNumber,
                SegmentName: s.SegmentName,
                Status: s.Status,
                StartedAtUtc: s.StartedAtUtc,
                CompletedAtUtc: s.CompletedAtUtc,
                DistanceKm: s.DistanceKm,
                Notes: s.Notes)).ToList());
    }

    private static TripProfitabilityRecordDto MapProfitabilityToDto(TripProfitabilityRecord entity)
    {
        return new TripProfitabilityRecordDto(
            Id: entity.Id,
            CompanyId: entity.CompanyId,
            AssignmentOrderId: entity.AssignmentOrderId,
            OrderFolio: entity.OrderFolio,
            CustomerName: entity.CustomerName,
            RouteName: entity.RouteName,
            CompletionDateUtc: entity.CompletionDateUtc,
            TotalDistanceKm: entity.TotalDistanceKm,
            FreightRevenueMxn: entity.FreightRevenueMxn,
            AccessorialRevenueMxn: entity.AccessorialRevenueMxn,
            TotalRevenueMxn: entity.TotalRevenueMxn,
            FuelCostMxn: entity.FuelCostMxn,
            TollsCostMxn: entity.TollsCostMxn,
            OperatorWagesMxn: entity.OperatorWagesMxn,
            BorderTransferCostMxn: entity.BorderTransferCostMxn,
            OtherDirectCostsMxn: entity.OtherDirectCostsMxn,
            TotalDirectCostsMxn: entity.TotalDirectCostsMxn,
            GrossProfitMxn: entity.GrossProfitMxn,
            ProfitMarginPercent: entity.ProfitMarginPercent,
            RevenuePerKm: entity.RevenuePerKm,
            CostPerKm: entity.CostPerKm,
            MarginPerKm: entity.MarginPerKm,
            ProfitabilityEvaluation: entity.ProfitabilityEvaluation);
    }
}
